using YuGiOhEarlyDaysCollectionTrainer.Game;

namespace YuGiOhEarlyDaysCollectionTrainer.Memory;

/// <summary>One contiguous run of emulated memory the trainer can address.</summary>
public sealed record GuestRegion(string Name, GuestAddress Start, int Length, bool Writable);

/// <summary>
/// Maps addresses in the emulated machine onto the host buffers of a located <see cref="EmulatorSession"/>.
///
/// <para><b>Game Boy.</b> SameBoy keeps work RAM in one host block: 0xC000–0xCFFF is its first 4 KiB and
/// 0xD000–0xDFFF is bank <i>n</i> at <c>n × 0x1000</c> (always bank 1 in monochrome mode, banks 1–7 on a
/// Game Boy Color). HRAM (0xFF80–0xFFFE) is inline in the emulator struct. Cartridge RAM and I/O are not
/// mapped: nothing the trainer edits lives there, and I/O writes have side effects.</para>
///
/// <para><b>Game Boy Advance.</b> EWRAM (0x02000000, 256 KiB) and IWRAM (0x03000000, 32 KiB) are mGBA's
/// two host blocks; the cartridge at 0x08000000 is readable but never written.</para>
/// </summary>
public sealed class LiveGuestBus : IGuestBus
{
    private readonly IMemorySource _mem;
    private readonly EmulatorSession _session;
    private readonly Func<string?> _writeBlocker;

    /// <param name="writeBlocker">
    /// Called before every write; a non-null string is the reason the write must not happen (session no
    /// longer valid, online play, read-only mode). The bus never writes without asking.
    /// </param>
    public LiveGuestBus(IMemorySource mem, EmulatorSession session, Func<string?> writeBlocker)
    {
        _mem = mem;
        _session = session;
        _writeBlocker = writeBlocker;
    }

    public Platform Platform => _session.Platform;

    /// <summary>Why the most recent write was refused, or null when it was attempted.</summary>
    public string? LastRefusal { get; private set; }

    public bool Read(GuestAddress address, byte[] buffer, int count)
    {
        if (count <= 0 || count > buffer.Length) return false;
        return TryTranslate(address, count, forWrite: false, out nuint host) && _mem.Read(host, buffer, count) == count;
    }

    public bool Write(GuestAddress address, byte[] data)
    {
        LastRefusal = _writeBlocker();
        if (LastRefusal is not null) return false;
        if (data.Length == 0) return true;
        return TryTranslate(address, data.Length, forWrite: true, out nuint host) && _mem.Write(host, data);
    }

    /// <summary>Translates a guest range to a host address. A range that leaves its region is refused, never clipped.</summary>
    public bool TryTranslate(GuestAddress address, int length, bool forWrite, out nuint host)
    {
        host = 0;
        if (length <= 0) return false;
        ulong start = address.Address, end = start + (ulong)length;

        if (_session.Kind == EmulatorKind.Mgba)
        {
            if (start >= MgbaLayout.EwramBase && end <= MgbaLayout.EwramBase + (ulong)MgbaLayout.EwramSize)
            {
                host = _session.Ram + (nuint)(start - MgbaLayout.EwramBase);
                return true;
            }
            if (start >= MgbaLayout.IwramBase && end <= MgbaLayout.IwramBase + (ulong)MgbaLayout.IwramSize)
            {
                host = _session.Iwram + (nuint)(start - MgbaLayout.IwramBase);
                return true;
            }
            if (!forWrite && start >= MgbaLayout.RomBase && end <= MgbaLayout.RomBase + 0x02000000UL)
            {
                host = _session.Rom0 + (nuint)(start - MgbaLayout.RomBase);
                return true;
            }
            return false;
        }

        if (start >= 0xC000 && end <= 0xD000)
        {
            host = _session.Ram + (nuint)(start - 0xC000);
            return true;
        }
        if (start >= 0xD000 && end <= 0xE000)
        {
            int bank = address.Bank;
            if (bank == GuestAddress.CurrentBank)
            {
                bank = 1;
                if (_session.HasBankedRam)
                {
                    var b = _mem.ReadExact(_session.Core + SameBoyLayout.CgbRamBankOffset, 1);
                    if (b is null) return false;
                    bank = Math.Max(1, b[0] & 7);
                }
            }
            int banks = _session.RamSize / 0x1000;
            if (bank < 1 || bank >= banks) return false;
            host = _session.Ram + (nuint)(bank * 0x1000) + (nuint)(start - 0xD000);
            return true;
        }
        if (start >= 0xFF80 && end <= 0xFFFF)
        {
            host = _session.Core + SameBoyLayout.HramOffset + (nuint)(start - 0xFF80);
            return true;
        }
        return false;
    }

    /// <summary>The writable RAM regions of the located machine — what the scanner walks.</summary>
    public static IReadOnlyList<GuestRegion> RamRegions(EmulatorSession session)
    {
        if (session.Kind == EmulatorKind.Mgba)
        {
            return
            [
                new GuestRegion("EWRAM", new GuestAddress(MgbaLayout.EwramBase), MgbaLayout.EwramSize, true),
                new GuestRegion("IWRAM", new GuestAddress(MgbaLayout.IwramBase), MgbaLayout.IwramSize, true),
            ];
        }

        var regions = new List<GuestRegion> { new("WRAM 0", new GuestAddress(0xC000), 0x1000, true) };
        if (session.HasBankedRam)
        {
            for (int bank = 1; bank < session.RamSize / 0x1000; bank++)
                regions.Add(new GuestRegion($"WRAM {bank}", new GuestAddress(0xD000, bank), 0x1000, true));
        }
        else
        {
            regions.Add(new GuestRegion("WRAM 1", new GuestAddress(0xD000, 1), 0x1000, true));
        }
        regions.Add(new GuestRegion("HRAM", new GuestAddress(0xFF80), SameBoyLayout.HramLength, true));
        return regions;
    }
}
