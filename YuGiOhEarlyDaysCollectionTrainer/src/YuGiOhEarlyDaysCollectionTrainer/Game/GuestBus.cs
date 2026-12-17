using System.Buffers.Binary;
using System.Globalization;

namespace YuGiOhEarlyDaysCollectionTrainer.Game;

/// <summary>
/// An address in the <b>emulated</b> machine, not in the host process. Game Boy addresses in the switchable
/// WRAM window (0xD000–0xDFFF) may carry an explicit CGB bank; <see cref="CurrentBank"/> means "whatever
/// bank the game has selected right now", which is the only bank a monochrome Game Boy has.
/// </summary>
public readonly record struct GuestAddress(uint Address, int Bank = GuestAddress.CurrentBank)
{
    public const int CurrentBank = -1;

    public GuestAddress Offset(int delta) => new((uint)(Address + delta), Bank);

    public override string ToString() => Bank == CurrentBank
        ? Address > 0xFFFF ? $"0x{Address:X8}" : $"${Address:X4}"
        : $"{Bank}:${Address:X4}";

    /// <summary>Parses <c>0x02011C2C</c>, <c>02011C2C</c>, <c>$CAE4</c>, <c>CAE4</c> or <c>2:D000</c>.</summary>
    public static bool TryParse(string? text, out GuestAddress address)
    {
        address = default;
        if (string.IsNullOrWhiteSpace(text)) return false;
        text = text.Trim();

        int bank = CurrentBank;
        int colon = text.IndexOf(':');
        if (colon > 0)
        {
            if (!int.TryParse(text[..colon], NumberStyles.Integer, CultureInfo.InvariantCulture, out bank) || bank < 0 || bank > 7)
                return false;
            text = text[(colon + 1)..];
        }

        text = text.TrimStart('$');
        if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) text = text[2..];
        if (text.Length == 0 || text.Length > 8) return false;
        if (!uint.TryParse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uint value)) return false;

        address = new GuestAddress(value, bank);
        return true;
    }
}

/// <summary>
/// Read/write access to the emulated machine's memory. Reads and writes are all-or-nothing: a short read is
/// a failed read, so a caller never acts on half a record.
/// </summary>
public interface IGuestBus
{
    Platform Platform { get; }

    /// <summary>Reads exactly <paramref name="count"/> bytes; false when any of them is unavailable.</summary>
    bool Read(GuestAddress address, byte[] buffer, int count);

    /// <summary>Writes every byte or reports failure.</summary>
    bool Write(GuestAddress address, byte[] data);
}

/// <summary>Little-endian helpers over <see cref="IGuestBus"/> — both emulated CPUs are little-endian.</summary>
public static class GuestBusExtensions
{
    public static byte[]? ReadBytes(this IGuestBus bus, GuestAddress address, int count)
    {
        var buf = new byte[count];
        return bus.Read(address, buf, count) ? buf : null;
    }

    public static bool TryReadValue(this IGuestBus bus, GuestAddress address, int width, out uint value)
    {
        value = 0;
        if (width is not (1 or 2 or 4)) return false;
        var buf = new byte[4];
        if (!bus.Read(address, buf, width)) return false;
        value = width switch
        {
            1 => buf[0],
            2 => BinaryPrimitives.ReadUInt16LittleEndian(buf),
            _ => BinaryPrimitives.ReadUInt32LittleEndian(buf),
        };
        return true;
    }

    public static bool WriteValue(this IGuestBus bus, GuestAddress address, int width, uint value)
    {
        if (width is not (1 or 2 or 4)) return false;
        var buf = new byte[width];
        switch (width)
        {
            case 1: buf[0] = (byte)value; break;
            case 2: BinaryPrimitives.WriteUInt16LittleEndian(buf, (ushort)value); break;
            default: BinaryPrimitives.WriteUInt32LittleEndian(buf, value); break;
        }
        return bus.Write(address, buf);
    }

    /// <summary>Largest value a field of this width can hold.</summary>
    public static uint MaxForWidth(int width) => width switch
    {
        1 => byte.MaxValue,
        2 => ushort.MaxValue,
        _ => uint.MaxValue,
    };
}
