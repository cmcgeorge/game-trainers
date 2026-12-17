using System.Buffers.Binary;
using System.Text;
using YuGiOhEarlyDaysCollectionTrainer.Game;

namespace YuGiOhEarlyDaysCollectionTrainer.Memory;

public enum EmulatorKind
{
    SameBoy,
    Mgba,
}

/// <summary>
/// A located emulator instance: which ROM is running, on which core, and where the emulated machine's
/// memory sits in the host process. Every address is a host address valid only while the same ROM stays
/// loaded — the collection frees and reallocates the whole emulator when the player returns to the game
/// selector — which is why <see cref="EmulatorLocator.StillValid"/> is run before every write.
/// </summary>
public sealed record EmulatorSession(
    EmulatorKind Kind,
    string RomId,
    RomInfo? Rom,
    bool Online,
    string Method,
    nuint DocumentGlobal,
    nuint Document,
    nuint Context,
    nuint Emulator,
    nuint Core,
    nuint Ram,
    int RamSize,
    nuint Iwram,
    nuint Rom0,
    string CartridgeTitle)
{
    public Platform Platform => Kind == EmulatorKind.SameBoy ? Platform.GameBoy : Platform.GameBoyAdvance;

    /// <summary>True on a Game Boy Color machine, where 0xD000–0xDFFF is banked.</summary>
    public bool HasBankedRam => Kind == EmulatorKind.SameBoy && RamSize == SameBoyLayout.CgbRamSize;
}

public enum LocateStatus
{
    /// <summary>An emulator instance was found and validated.</summary>
    Found,

    /// <summary>The collection is running but sitting in its menus: no ROM is loaded.</summary>
    NoGameLoaded,

    /// <summary>Nothing in the process looks like the collection's emulator.</summary>
    NotFound,
}

public readonly record struct LocateResult(LocateStatus Status, EmulatorSession? Session, string Detail)
{
    public bool Found => Status == LocateStatus.Found && Session is not null;
}

/// <summary>
/// Finds the collection's emulator object in the attached process.
///
/// <para><b>Chain A — engine globals.</b> Two <c>.data</c> words hold the offline and online gameplay UI
/// documents (<see cref="GameFacts.OfflineDocumentRva"/>, <see cref="GameFacts.OnlineDocumentRva"/>);
/// <c>document + 0x50</c> is the gameplay context every enhancement hook receives, and the context's first
/// field is the emulator. The image is ASLR-relocated, so the RVAs are added to the module base the OS
/// reports and are only trusted when they land inside the mapped image.</para>
///
/// <para><b>Chain B — structural sweep.</b> For a build whose globals have moved: the emulator object opens
/// with its core's name as an inline string (<c>"sameboy"</c> / <c>"mgba"</c>), so the sweep looks for that,
/// validates the core behind it, then finds the context by looking for a pointer to the candidate whose
/// own document back-pointer closes the loop.</para>
///
/// <para>Both chains end in the same validator, which never accepts an address on shape alone: the
/// context's back-pointer must name a document that points back at it, the ROM id must be a printable
/// string, SameBoy's struct must carry its <c>'SAME'</c> magic and a legal RAM size, mGBA's board must name
/// the same CPU as its core, and the cartridge header behind the ROM pointer must be a real one.</para>
/// </summary>
public static class EmulatorLocator
{
    private const int ChunkSize = 1 << 20;
    private const int MaxSweepRegion = 1 << 30;

    /// <param name="allowSweep">
    /// When false only the engine-global chain is tried. The background re-locate uses this so that an idle
    /// collection is not swept end to end several times a second.
    /// </param>
    public static LocateResult Locate(IMemorySource mem, CancellationToken ct = default, bool allowSweep = true)
    {
        ArgumentNullException.ThrowIfNull(mem);

        int idleContexts = 0;
        var failures = new List<string>();

        // ---- Chain A ---------------------------------------------------------------------------
        if (mem.ModuleBase != 0)
        {
            foreach (var (rva, online) in new[] { (GameFacts.OnlineDocumentRva, true), (GameFacts.OfflineDocumentRva, false) })
            {
                if (mem.ModuleSize != 0 && rva + 8 > mem.ModuleSize) continue;
                nuint global = mem.ModuleBase + rva;
                if (!mem.TryReadPointer(global, out nuint document) || document == 0) continue;
                if (!TryContext(mem, document, out nuint context)) continue;

                if (!mem.TryReadPointer(context + GameFacts.ContextEmulatorOffset, out nuint emulator)) continue;
                if (emulator == 0)
                {
                    idleContexts++;
                    continue;
                }

                var session = BuildSession(mem, global, document, context, emulator, online,
                    $"engine global module+0x{rva:X}", out string why);
                if (session is not null) return new LocateResult(LocateStatus.Found, session, session.Method);
                failures.Add(why);
            }
        }

        // Both documents exist from start-up, so "no game loaded" is only believed when both were found
        // and both are idle. One alone could be a stale global in a build this trainer has not seen.
        if (idleContexts == 2 && failures.Count == 0)
        {
            return new LocateResult(LocateStatus.NoGameLoaded, null,
                "The collection is running but no game is loaded. Pick a title in PLAY GAMES and start it; the trainer picks it up by itself.");
        }

        // ---- Chain B ---------------------------------------------------------------------------
        if (!allowSweep)
        {
            return new LocateResult(LocateStatus.NotFound, null, failures.Count > 0
                ? "The engine globals did not lead to a valid emulator: " + failures[0]
                : "The engine globals did not lead to an emulator. Use Locate again to run the full sweep.");
        }

        var swept = Sweep(mem, ct, failures);
        if (swept is not null) return new LocateResult(LocateStatus.Found, swept, swept.Method);

        string detail = failures.Count > 0
            ? "An emulator-shaped object was found but failed validation: " + failures[0]
            : "No emulator instance was found in this process.";
        return new LocateResult(LocateStatus.NotFound, null, detail);
    }

    /// <summary>
    /// Re-walks the located session's chain. Cheap (a dozen small reads) and run before every write and on
    /// every poll: false means the player left the game, loaded a different ROM, or the process is gone.
    /// </summary>
    public static bool StillValid(IMemorySource mem, EmulatorSession session)
    {
        if (session.DocumentGlobal != 0)
        {
            if (!mem.TryReadPointer(session.DocumentGlobal, out nuint doc) || doc != session.Document) return false;
        }
        if (!TryContext(mem, session.Document, out nuint context) || context != session.Context) return false;
        if (!mem.TryReadPointer(context + GameFacts.ContextEmulatorOffset, out nuint emulator) || emulator != session.Emulator) return false;
        if (ReadRomId(mem, context) != session.RomId) return false;

        if (session.Kind == EmulatorKind.SameBoy)
        {
            return mem.TryReadUInt32(session.Core + SameBoyLayout.MagicOffset, out uint magic) && magic == SameBoyLayout.Magic
                && mem.TryReadPointer(session.Core + SameBoyLayout.RamPointerOffset, out nuint ram) && ram == session.Ram;
        }

        return mem.TryReadPointer(session.Emulator + GameFacts.EmulatorCoreOffset, out nuint core) && core != 0
            && mem.TryReadPointer(core + MgbaLayout.CoreBoardOffset, out nuint board) && board == session.Core
            && mem.TryReadPointer(board + MgbaLayout.BoardEwramOffset, out nuint ewram) && ewram == session.Ram;
    }

    /// <summary>
    /// True when a netplay session is running, read from the online document regardless of which session
    /// the trainer is attached to. Unknown (module base missing, unreadable) counts as "not online".
    /// </summary>
    public static bool OnlineSessionActive(IMemorySource mem)
    {
        if (mem.ModuleBase == 0) return false;
        if (mem.ModuleSize != 0 && GameFacts.OnlineDocumentRva + 8 > mem.ModuleSize) return false;
        return mem.TryReadPointer(mem.ModuleBase + GameFacts.OnlineDocumentRva, out nuint document) && document != 0
            && TryContext(mem, document, out nuint context)
            && mem.TryReadPointer(context + GameFacts.ContextEmulatorOffset, out nuint emulator) && emulator != 0;
    }

    /// <summary>Resolves a document to its context, requiring the context's back-pointer to close the loop.</summary>
    private static bool TryContext(IMemorySource mem, nuint document, out nuint context)
    {
        context = 0;
        return document != 0
            && mem.TryReadPointer(document + GameFacts.DocumentContextOffset, out context) && context != 0
            && mem.TryReadPointer(context + GameFacts.ContextDocumentOffset, out nuint back) && back == document;
    }

    private static string? ReadRomId(IMemorySource mem, nuint context)
    {
        if (!mem.TryReadPointer(context + GameFacts.ContextRomIdOffset, out nuint pointer) || pointer == 0) return null;
        string? id = mem.ReadAsciiZ(pointer, GameFacts.MaxRomIdLength);
        if (id is null) return null;
        foreach (char c in id)
            if (!(c is >= 'a' and <= 'z' or >= '0' and <= '9' or '_')) return null;
        return id;
    }

    private static EmulatorKind? ReadKind(IMemorySource mem, nuint emulator)
    {
        var raw = mem.ReadExact(emulator + GameFacts.EmulatorNameOffset, GameFacts.EmulatorNameLength);
        if (raw is null) return null;
        int end = Array.IndexOf(raw, (byte)0);
        if (end <= 0) return null;
        for (int i = end; i < raw.Length; i++)
            if (raw[i] != 0) return null;               // the name field is NUL-padded
        return Encoding.ASCII.GetString(raw, 0, end) switch
        {
            GameFacts.SameBoyName => EmulatorKind.SameBoy,
            GameFacts.MgbaName => EmulatorKind.Mgba,
            _ => null,
        };
    }

    private static EmulatorSession? BuildSession(IMemorySource mem, nuint global, nuint document, nuint context,
        nuint emulator, bool viaOnlineDocument, string method, out string why)
    {
        why = "";
        var kind = ReadKind(mem, emulator);
        if (kind is null)
        {
            why = $"the object at 0x{emulator:X} does not open with an emulator core name";
            return null;
        }

        string? romId = ReadRomId(mem, context);
        if (romId is null)
        {
            why = "the gameplay context has no readable ROM id";
            return null;
        }

        // The bus callbacks are code in the game's own image; a pointer anywhere else means this is not the object.
        if (mem.ModuleBase != 0)
        {
            if (!mem.TryReadPointer(emulator + GameFacts.EmulatorRead8Offset, out nuint read8) || !mem.InModule(read8)
                || !mem.TryReadPointer(emulator + GameFacts.EmulatorWrite8Offset, out nuint write8) || !mem.InModule(write8))
            {
                why = "the emulator's bus callbacks do not point into the game's module";
                return null;
            }
        }

        RomCatalog.TryParse(romId, out var rom);
        if (rom is not null && rom.Platform != (kind == EmulatorKind.SameBoy ? Platform.GameBoy : Platform.GameBoyAdvance))
        {
            why = $"ROM id {romId} does not belong on the {kind} core";
            return null;
        }

        bool online = viaOnlineDocument || romId.Contains("_online_", StringComparison.Ordinal);
        return kind == EmulatorKind.SameBoy
            ? BuildSameBoy(mem, global, document, context, emulator, romId, rom, online, method, out why)
            : BuildMgba(mem, global, document, context, emulator, romId, rom, online, method, out why);
    }

    private static EmulatorSession? BuildSameBoy(IMemorySource mem, nuint global, nuint document, nuint context,
        nuint emulator, string romId, RomInfo? rom, bool online, string method, out string why)
    {
        why = "";
        nuint gb = emulator + GameFacts.EmulatorCoreOffset;

        if (!mem.TryReadUInt32(gb + SameBoyLayout.MagicOffset, out uint magic) || magic != SameBoyLayout.Magic)
        {
            why = "SameBoy's 'SAME' magic is missing";
            return null;
        }
        if (!mem.TryReadUInt32(gb + SameBoyLayout.RamSizeOffset, out uint ramSize)
            || ramSize is not (SameBoyLayout.DmgRamSize or SameBoyLayout.CgbRamSize))
        {
            why = "SameBoy's RAM size is neither 8 KiB nor 32 KiB";
            return null;
        }
        if (!mem.TryReadPointer(gb + SameBoyLayout.RamPointerOffset, out nuint ram) || !Readable(mem, ram, (int)ramSize))
        {
            why = "SameBoy's work RAM is not readable";
            return null;
        }
        if (!mem.TryReadPointer(gb + SameBoyLayout.RomPointerOffset, out nuint romPtr))
        {
            why = "SameBoy's ROM pointer is not readable";
            return null;
        }
        var header = mem.ReadExact(romPtr + SameBoyLayout.CartridgeLogoOffset, 0x40);
        if (header is null || !header.AsSpan(0, 4).SequenceEqual(SameBoyLayout.CartridgeLogoPrefix))
        {
            why = "the cartridge behind SameBoy's ROM pointer has no Game Boy header";
            return null;
        }

        string title = AsciiField(header.AsSpan(SameBoyLayout.CartridgeTitleOffset - SameBoyLayout.CartridgeLogoOffset, 11));
        return new EmulatorSession(EmulatorKind.SameBoy, romId, rom, online, method, global, document, context,
            emulator, gb, ram, (int)ramSize, 0, romPtr, title);
    }

    private static EmulatorSession? BuildMgba(IMemorySource mem, nuint global, nuint document, nuint context,
        nuint emulator, string romId, RomInfo? rom, bool online, string method, out string why)
    {
        why = "";
        if (!mem.TryReadPointer(emulator + GameFacts.EmulatorCoreOffset, out nuint core) || core == 0
            || !mem.TryReadPointer(core + MgbaLayout.CoreCpuOffset, out nuint cpu) || cpu == 0
            || !mem.TryReadPointer(core + MgbaLayout.CoreBoardOffset, out nuint board) || board == 0)
        {
            why = "mGBA's core object is not readable";
            return null;
        }
        if (!mem.TryReadPointer(board + MgbaLayout.BoardCpuOffset, out nuint boardCpu) || boardCpu != cpu)
        {
            why = "mGBA's board does not name the same CPU as its core";
            return null;
        }
        if (!mem.TryReadPointer(board + MgbaLayout.BoardEwramOffset, out nuint ewram) || !Readable(mem, ewram, MgbaLayout.EwramSize)
            || !mem.TryReadPointer(board + MgbaLayout.BoardIwramOffset, out nuint iwram) || !Readable(mem, iwram, MgbaLayout.IwramSize))
        {
            why = "mGBA's work RAM is not readable";
            return null;
        }
        if (!mem.TryReadPointer(board + MgbaLayout.BoardRomOffset, out nuint romPtr))
        {
            why = "mGBA's ROM pointer is not readable";
            return null;
        }
        var header = mem.ReadExact(romPtr + MgbaLayout.HeaderTitleOffset, 0x20);
        if (header is null || header[MgbaLayout.HeaderFixedOffset - MgbaLayout.HeaderTitleOffset] != MgbaLayout.HeaderFixedValue)
        {
            why = "the cartridge behind mGBA's ROM pointer has no Game Boy Advance header";
            return null;
        }

        string title = AsciiField(header.AsSpan(0, 12)) + " / " + AsciiField(header.AsSpan(12, 4));
        return new EmulatorSession(EmulatorKind.Mgba, romId, rom, online, method, global, document, context,
            emulator, board, ewram, MgbaLayout.EwramSize, iwram, romPtr, title);
    }

    /// <summary>A block counts as readable when both its first and last bytes are.</summary>
    private static bool Readable(IMemorySource mem, nuint address, int length)
    {
        if (address == 0 || length <= 0) return false;
        var one = new byte[1];
        return mem.Read(address, one, 1) == 1 && mem.Read(address + (nuint)(length - 1), one, 1) == 1;
    }

    private static string AsciiField(ReadOnlySpan<byte> raw)
    {
        var sb = new StringBuilder(raw.Length);
        foreach (byte b in raw)
        {
            if (b == 0) break;
            sb.Append(b is >= 0x20 and <= 0x7E ? (char)b : '?');
        }
        return sb.ToString().TrimEnd();
    }

    // ---- Chain B ------------------------------------------------------------------------------

    private static EmulatorSession? Sweep(IMemorySource mem, CancellationToken ct, List<string> failures)
    {
        var names = new[]
        {
            PaddedName(GameFacts.SameBoyName),
            PaddedName(GameFacts.MgbaName),
        };

        // Pass 1: every aligned occurrence of a core name is a candidate emulator object.
        var candidates = new List<nuint>();
        foreach (nuint hit in FindAll(mem, names, ct))
        {
            if ((hit & 7) != 0) continue;
            if (ReadKind(mem, hit) is null) continue;
            if (!candidates.Contains(hit)) candidates.Add(hit);
            if (candidates.Count >= 16) break;
        }
        if (candidates.Count == 0) return null;

        // Pass 2: the context is whatever holds a pointer to a candidate in its first field and has a
        // document whose own context field points straight back.
        var needles = candidates.Select(c =>
        {
            var b = new byte[8];
            BinaryPrimitives.WriteUInt64LittleEndian(b, c);
            return b;
        }).ToArray();

        foreach (nuint hit in FindAll(mem, needles, ct))
        {
            if ((hit & 7) != 0) continue;
            nuint context = hit;
            if (!mem.TryReadPointer(context + GameFacts.ContextDocumentOffset, out nuint document) || document == 0) continue;
            if (!TryContext(mem, document, out nuint check) || check != context) continue;
            if (!mem.TryReadPointer(context, out nuint emulator) || emulator == 0) continue;

            var session = BuildSession(mem, 0, document, context, emulator, false, "structural sweep", out string why);
            if (session is not null) return session;
            if (why.Length > 0) failures.Add(why);
        }
        return null;
    }

    private static byte[] PaddedName(string name)
    {
        var b = new byte[GameFacts.EmulatorNameLength];
        Encoding.ASCII.GetBytes(name, b);
        return b;
    }

    /// <summary>Yields the host address of every occurrence of any needle, reading in overlapping chunks.</summary>
    private static IEnumerable<nuint> FindAll(IMemorySource mem, byte[][] needles, CancellationToken ct)
    {
        int overlap = needles.Max(n => n.Length) - 1;
        var buffer = new byte[ChunkSize + overlap];

        foreach (var region in mem.EnumerateRegions())
        {
            ct.ThrowIfCancellationRequested();
            if (region.Size > MaxSweepRegion) continue;
            if (mem.ModuleBase != 0 && region.Base >= mem.ModuleBase && region.Base < mem.ModuleBase + mem.ModuleSize) continue;

            nuint cursor = region.Base, end = region.Base + region.Size;
            while (cursor < end)
            {
                ct.ThrowIfCancellationRequested();
                int want = (int)Math.Min((nuint)buffer.Length, end - cursor);
                int got = ReadSalvaging(mem, cursor, buffer, want);
                if (got > 0)
                {
                    foreach (var needle in needles)
                    {
                        int from = 0;
                        while (from <= got - needle.Length)
                        {
                            int index = buffer.AsSpan(from, got - from).IndexOf(needle);
                            if (index < 0) break;
                            yield return cursor + (nuint)(from + index);
                            from += index + 1;
                        }
                    }
                }
                if (end - cursor <= (nuint)ChunkSize) break;
                cursor += (nuint)ChunkSize;
            }
        }
    }

    /// <summary>Reads a chunk; when the bulk read fails, salvages it page by page so one bad page does not hide a hit.</summary>
    private static int ReadSalvaging(IMemorySource mem, nuint address, byte[] buffer, int count)
    {
        if (mem.Read(address, buffer, count) == count) return count;

        const int Page = 4096;
        Array.Clear(buffer, 0, count);
        var page = new byte[Page];
        bool any = false;
        for (int offset = 0; offset < count; offset += Page)
        {
            int length = Math.Min(Page, count - offset);
            if (mem.Read(address + (nuint)offset, page, length) == length)
            {
                Array.Copy(page, 0, buffer, offset, length);
                any = true;
            }
        }
        return any ? count : 0;
    }
}
