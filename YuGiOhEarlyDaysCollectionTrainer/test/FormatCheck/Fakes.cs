using System.Buffers.Binary;
using System.Text;
using GameTrainers.Common.Memory;
using YuGiOhEarlyDaysCollectionTrainer.Game;
using YuGiOhEarlyDaysCollectionTrainer.Memory;
using YuGiOhEarlyDaysCollectionTrainer.ViewModels;

namespace FormatCheck;

/// <summary>A sparse synthetic address space standing in for the game process.</summary>
public sealed class FakeProcess : IMemorySource
{
    private readonly SortedDictionary<ulong, byte[]> _blocks = [];

    public nuint ModuleBase { get; set; }
    public uint ModuleSize { get; set; }
    public int Writes { get; private set; }
    public int RegionWalks { get; private set; }

    /// <summary>Pages (by base address) that fail to read, to exercise salvage paths.</summary>
    public HashSet<ulong> BadPages { get; } = [];

    public byte[] Map(ulong address, int length)
    {
        var block = new byte[length];
        _blocks[address] = block;
        return block;
    }

    public void Unmap(ulong address) => _blocks.Remove(address);

    private bool Find(ulong address, int count, out byte[] block, out int offset)
    {
        foreach (var (start, bytes) in _blocks)
        {
            if (address >= start && address + (ulong)count <= start + (ulong)bytes.Length)
            {
                block = bytes;
                offset = (int)(address - start);
                return true;
            }
        }
        block = [];
        offset = 0;
        return false;
    }

    public IEnumerable<MemoryRegion> EnumerateRegions()
    {
        RegionWalks++;
        foreach (var (start, bytes) in _blocks)
            yield return new MemoryRegion((nuint)start, (nuint)bytes.Length);
    }

    public int Read(nuint address, byte[] buffer, int count)
    {
        if (!Find(address, count, out var block, out int offset)) return 0;
        if (BadPages.Count > 0)
        {
            for (ulong page = (ulong)address & ~0xFFFUL; page < (ulong)address + (ulong)count; page += 0x1000)
                if (BadPages.Contains(page)) return 0;
        }
        Array.Copy(block, offset, buffer, 0, count);
        return count;
    }

    public bool Write(nuint address, byte[] data)
    {
        if (!Find(address, data.Length, out var block, out int offset)) return false;
        Array.Copy(data, 0, block, offset, data.Length);
        Writes++;
        return true;
    }

    public void PutU64(ulong address, ulong value)
    {
        var b = new byte[8];
        BinaryPrimitives.WriteUInt64LittleEndian(b, value);
        Find(address, 8, out var block, out int offset);
        Array.Copy(b, 0, block, offset, 8);
    }

    public void PutU32(ulong address, uint value)
    {
        var b = new byte[4];
        BinaryPrimitives.WriteUInt32LittleEndian(b, value);
        Find(address, 4, out var block, out int offset);
        Array.Copy(b, 0, block, offset, 4);
    }

    public void PutBytes(ulong address, ReadOnlySpan<byte> data)
    {
        Find(address, data.Length, out var block, out int offset);
        data.CopyTo(block.AsSpan(offset));
    }

    public void PutAscii(ulong address, string text) => PutBytes(address, Encoding.ASCII.GetBytes(text + "\0"));
}

/// <summary>
/// Lays out a synthetic collection process the way the real one is laid out: a module with the two document
/// globals, the offline and online documents and contexts, and an emulator object with a SameBoy or mGBA
/// core behind it.
/// </summary>
public sealed class FakeCollection
{
    public const ulong Module = 0x7FF7_3000_0000;
    public const ulong OfflineDoc = 0x0000_0282_C7A0_0000;
    public const ulong OnlineDoc = 0x0000_0283_24D0_0000;
    public const ulong OfflineCtx = 0x0000_0283_2400_0000;
    public const ulong OnlineCtx = 0x0000_0283_2500_0000;
    public const ulong Emulator = 0x0000_0283_3400_0000;
    public const ulong RomIdText = 0x0000_0283_2510_0000;
    public const ulong GbRam = 0x0000_0283_3500_0000;
    public const ulong GbRom = 0x0000_0283_3900_0000;
    public const ulong GbaCore = 0x0000_0283_3480_0000;
    public const ulong GbaCpu = 0x0000_0283_2460_0000;
    public const ulong GbaBoard = 0x0000_0282_C3E0_0000;
    public const ulong Ewram = 0x0000_0283_3540_0000;
    public const ulong Iwram = 0x0000_0283_3550_0000;
    public const ulong GbaRom = 0x0000_0283_4500_0000;

    public FakeProcess Process { get; } = new();
    public bool IsGba { get; }

    public FakeCollection(string romId, bool gba, bool online = false, bool loaded = true, bool cgb = false)
    {
        IsGba = gba;
        var p = Process;
        ulong module = Module;
        p.ModuleBase = (nuint)module;
        p.ModuleSize = GameFacts.KnownSizeOfImage;

        p.Map(Module, (int)GameFacts.KnownSizeOfImage);
        p.PutU32(Module + 0x3C, 0x100);
        p.PutU32(Module + 0x100 + 8, GameFacts.KnownTimeDateStamp);
        p.PutU64(Module + GameFacts.OfflineDocumentRva, OfflineDoc);
        p.PutU64(Module + GameFacts.OnlineDocumentRva, OnlineDoc);

        p.Map(OfflineDoc, 0x100);
        p.Map(OnlineDoc, 0x100);
        p.Map(OfflineCtx, 0x400);
        p.Map(OnlineCtx, 0x400);
        p.PutU64(OfflineDoc + (ulong)GameFacts.DocumentContextOffset, OfflineCtx);
        p.PutU64(OnlineDoc + (ulong)GameFacts.DocumentContextOffset, OnlineCtx);
        p.PutU64(OfflineCtx + (ulong)GameFacts.ContextDocumentOffset, OfflineDoc);
        p.PutU64(OnlineCtx + (ulong)GameFacts.ContextDocumentOffset, OnlineDoc);

        p.Map(RomIdText, 0x40);
        p.PutAscii(RomIdText, romId);

        p.Map(Emulator, 0x1D8 + 0x9000);
        p.PutBytes(Emulator, Encoding.ASCII.GetBytes(gba ? GameFacts.MgbaName : GameFacts.SameBoyName));
        p.PutU64(Emulator + (ulong)GameFacts.EmulatorRead8Offset, Module + 0x19E1D0);
        p.PutU64(Emulator + (ulong)GameFacts.EmulatorWrite8Offset, Module + 0x19E230);

        if (gba)
        {
            p.Map(GbaCore, 0x600);
            p.Map(GbaCpu, 0x100);
            p.Map(GbaBoard, 0x2000);
            p.Map(Ewram, MgbaLayout.EwramSize);
            p.Map(Iwram, MgbaLayout.IwramSize);
            p.Map(GbaRom, 0x40_0000);
            p.PutU64(Emulator + (ulong)GameFacts.EmulatorCoreOffset, GbaCore);
            p.PutU64(GbaCore + MgbaLayout.CoreCpuOffset, GbaCpu);
            p.PutU64(GbaCore + MgbaLayout.CoreBoardOffset, GbaBoard);
            p.PutU64(GbaBoard + MgbaLayout.BoardCpuOffset, GbaCpu);
            p.PutU64(GbaBoard + MgbaLayout.BoardEwramOffset, Ewram);
            p.PutU64(GbaBoard + MgbaLayout.BoardIwramOffset, Iwram);
            p.PutU64(GbaBoard + MgbaLayout.BoardRomOffset, GbaRom);
            p.PutBytes(GbaRom + MgbaLayout.HeaderTitleOffset, Encoding.ASCII.GetBytes("YU-GI-OH!EDSAY5E"));
            p.PutBytes(GbaRom + MgbaLayout.HeaderFixedOffset, [MgbaLayout.HeaderFixedValue]);
        }
        else
        {
            ulong gb = Emulator + (ulong)GameFacts.EmulatorCoreOffset;
            int ramSize = cgb ? SameBoyLayout.CgbRamSize : SameBoyLayout.DmgRamSize;
            p.Map(GbRam, ramSize);
            p.Map(GbRom, 0x8000);
            p.PutU32(gb + SameBoyLayout.MagicOffset, SameBoyLayout.Magic);
            p.PutU32(gb + SameBoyLayout.VersionOffset, 13);
            p.PutBytes(gb + SameBoyLayout.CgbRamBankOffset, [1]);
            p.PutU32(gb + SameBoyLayout.RamSizeOffset, (uint)ramSize);
            p.PutU64(gb + SameBoyLayout.RamPointerOffset, GbRam);
            p.PutU64(gb + SameBoyLayout.RomPointerOffset, GbRom);
            p.PutBytes(GbRom + SameBoyLayout.CartridgeLogoOffset, SameBoyLayout.CartridgeLogoPrefix);
            p.PutBytes(GbRom + SameBoyLayout.CartridgeTitleOffset, Encoding.ASCII.GetBytes("YUGIOU"));
        }

        ulong ctx = online ? OnlineCtx : OfflineCtx;
        p.PutU64(ctx + (ulong)GameFacts.ContextRomIdOffset, RomIdText);
        if (loaded) p.PutU64(ctx + (ulong)GameFacts.ContextEmulatorOffset, Emulator);
    }

    /// <summary>The SameBoy struct's address.</summary>
    public static ulong Gb => Emulator + (ulong)GameFacts.EmulatorCoreOffset;
}

/// <summary>A dictionary-backed guest bus for exercising the game layer with no process at all.</summary>
public sealed class FakeBus(Platform platform) : IGuestBus
{
    private readonly List<(GuestAddress Start, byte[] Data)> _regions = [];

    public Platform Platform { get; } = platform;
    public bool FailWrites { get; set; }
    public List<(GuestAddress Address, int Length)> WriteLog { get; } = [];

    public byte[] Map(GuestAddress start, int length)
    {
        var data = new byte[length];
        _regions.Add((start, data));
        return data;
    }

    private bool Find(GuestAddress address, int count, out byte[] data, out int offset)
    {
        foreach (var (start, bytes) in _regions)
        {
            if (start.Bank == address.Bank && address.Address >= start.Address
                && address.Address + (ulong)count <= start.Address + (ulong)bytes.Length)
            {
                data = bytes;
                offset = (int)(address.Address - start.Address);
                return true;
            }
        }
        data = [];
        offset = 0;
        return false;
    }

    public bool Read(GuestAddress address, byte[] buffer, int count)
    {
        if (!Find(address, count, out var data, out int offset)) return false;
        Array.Copy(data, offset, buffer, 0, count);
        return true;
    }

    public bool Write(GuestAddress address, byte[] bytes)
    {
        if (FailWrites || !Find(address, bytes.Length, out var data, out int offset)) return false;
        Array.Copy(bytes, 0, data, offset, bytes.Length);
        WriteLog.Add((address, bytes.Length));
        return true;
    }
}

/// <summary>An <see cref="IGameHost"/> with everything settable.</summary>
public sealed class FakeHost : IGameHost
{
    public IGuestBus? Bus { get; set; }
    public EmulatorSession? Session { get; set; }
    public GameProfile? Profile { get; set; }
    public string? WriteBlockReason { get; set; }
    public List<string> Statuses { get; } = [];
    public string LastStatus => Statuses.Count == 0 ? "" : Statuses[^1];

    public void ReportStatus(string message) => Statuses.Add(message);

    public static EmulatorSession DummySession(string romId)
    {
        RomCatalog.TryParse(romId, out var rom);
        bool gba = rom?.Platform == Platform.GameBoyAdvance;
        return new EmulatorSession(gba ? EmulatorKind.Mgba : EmulatorKind.SameBoy, romId, rom, false, "test",
            0, 1, 2, 3, 4, 5, gba ? MgbaLayout.EwramSize : SameBoyLayout.CgbRamSize, 6, 7, "TEST");
    }
}
