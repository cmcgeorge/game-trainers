namespace YuGiOhEarlyDaysCollectionTrainer.Game;

/// <summary>Reads and writes the single-number fields and unlock-flag runs of a <see cref="GameProfile"/>.</summary>
public static class ValueOps
{
    /// <summary>
    /// Reads a field. A BCD field that does not hold decimal digits is reported as unreadable — outside a
    /// duel the life-point cells hold whatever was there before, and showing that as a number would mislead.
    /// </summary>
    public static bool TryRead(IGuestBus bus, ValueField field, out uint value)
    {
        if (!field.Bcd) return bus.TryReadValue(field.Address, field.Width, out value);
        value = 0;
        var raw = bus.ReadBytes(field.Address, field.Width);
        return raw is not null && TryDecodeBcd(raw, out value);
    }

    private static bool WriteRaw(IGuestBus bus, ValueField field, uint value) => field.Bcd
        ? bus.Write(field.Address, EncodeBcd(value, field.Width))
        : bus.WriteValue(field.Address, field.Width, value);

    /// <summary>Decodes little-endian packed BCD; false when any nibble is not a decimal digit.</summary>
    public static bool TryDecodeBcd(ReadOnlySpan<byte> raw, out uint value)
    {
        value = 0;
        uint scale = 1;
        foreach (byte b in raw)
        {
            int low = b & 0x0F, high = b >> 4;
            if (low > 9 || high > 9) return false;
            value += (uint)(low + high * 10) * scale;
            scale *= 100;
        }
        return true;
    }

    /// <summary>Encodes into <paramref name="width"/> bytes of little-endian packed BCD, saturating at all nines.</summary>
    public static byte[] EncodeBcd(uint value, int width)
    {
        var raw = new byte[width];
        ulong limit = 1;
        for (int i = 0; i < width; i++) limit *= 100;
        ulong v = Math.Min(value, limit - 1);
        for (int i = 0; i < width; i++)
        {
            int pair = (int)(v % 100);
            raw[i] = (byte)(pair / 10 << 4 | pair % 10);
            v /= 100;
        }
        return raw;
    }

    /// <summary>
    /// Writes a field, clamped to its range, and reads it back. A field that lies inside a checksummed save
    /// block is only written when that block's checksum already verifies, and the checksum is rewritten
    /// afterwards — otherwise the game would reject its own save on the next load.
    /// </summary>
    public static EditResult Write(IGuestBus bus, GameProfile profile, ValueField field, uint value)
    {
        uint clamped = Math.Clamp(value, field.Min, field.Max);
        bool guarded = Checksums.Covers(profile.Checksums, field.Address, field.Width);

        if (guarded)
        {
            foreach (var block in profile.Checksums)
            {
                if (Checksums.Verify(bus, block) != true)
                    return EditResult.Fail($"{field.Name} lives inside the checksummed save block, and that block does not verify right now — start or load a game first.");
            }
        }

        if (!TryRead(bus, field, out uint before))
            return EditResult.Fail(field.Bcd
                ? $"{field.Name} at {field.Address} does not hold decimal digits right now — it is only meaningful during a duel."
                : $"{field.Name} could not be read at {field.Address}.");
        if (before == clamped)
            return new EditResult(true, 0, $"{field.Name} is already {clamped:N0}.");

        if (!WriteRaw(bus, field, clamped))
            return EditResult.Fail($"Write to {field.Address} failed.");
        if (!TryRead(bus, field, out uint after) || after != clamped)
            return EditResult.Fail($"{field.Name} did not read back after the write.");

        if (guarded && !Checksums.Fix(bus, profile.Checksums))
            return new EditResult(false, 1, $"{field.Name} was written but the save checksum could not be rewritten — do not save in-game; reload instead.");

        string note = clamped == value ? "" : $" (clamped from {value:N0})";
        return new EditResult(true, 1, $"{field.Name}: {before:N0} → {clamped:N0}{note}.");
    }

    /// <summary>How many of the flags are currently set, or null when memory is unreadable.</summary>
    public static int? CountSet(IGuestBus bus, FlagArray flags)
    {
        var raw = bus.ReadBytes(flags.Address, flags.Count);
        return raw?.Count(b => b == flags.OnValue);
    }

    /// <summary>
    /// Sets every flag in the run. Refuses when the bytes are not all either clear or set, since that means
    /// the address does not currently hold the flag array.
    /// </summary>
    public static EditResult SetAll(IGuestBus bus, FlagArray flags)
    {
        var raw = bus.ReadBytes(flags.Address, flags.Count);
        if (raw is null) return EditResult.Fail($"{flags.Name}: memory at {flags.Address} could not be read.");
        if (raw.Any(b => b != 0 && b != flags.OnValue))
            return EditResult.Fail($"{flags.Name}: the bytes at {flags.Address} are not a run of 0/{flags.OnValue} flags — start or load a game first.");

        int changed = 0;
        for (int i = 0; i < raw.Length; i++)
        {
            if (raw[i] == flags.OnValue) continue;
            if (!bus.Write(flags.Address.Offset(i), [flags.OnValue]))
                return new EditResult(false, changed, $"{flags.Name}: write failed at {flags.Address.Offset(i)}.");
            changed++;
        }
        return new EditResult(true, changed, changed == 0 ? $"{flags.Name}: already unlocked." : $"{flags.Name}: unlocked {changed} of {flags.Count}.");
    }
}
