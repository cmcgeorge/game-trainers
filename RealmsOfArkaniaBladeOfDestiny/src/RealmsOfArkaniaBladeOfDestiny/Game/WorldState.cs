using System.Buffers.Binary;

namespace RealmsOfArkaniaBladeOfDestiny.Game;

/// <summary>
/// Offsets and typed view for the 5,952-byte (0x1740) global game status block
/// located at <c>DGROUP:0x2B5C..0x429B</c> in live memory and at <c>+0x0014..+0x1753</c>
/// in <c>.GAM</c> save files.
/// </summary>
public static class WorldStateFormat
{
    public const int DgroupBaseOffset = 0x2B5C;
    public const int GamFileBaseOffset = 0x0014;
    public const int BlockSize = 0x1740; // 5,952 bytes
    public const int LivePrefixLength = 0x0090; // 144 bytes cover all group/location/coordinate/clock fields

    // Offsets relative to DgroupBaseOffset (0x2B5C) / GamFileBaseOffset (0x0014)
    public const int CurrentGroupRelOffset = 0x0001;      // u8 (DGROUP:0x2B5D, .GAM +0x0015)
    public const int GroupMemberCountsRelOffset = 0x0002; // u8[6] (DGROUP:0x2B5E..0x2B63)
    public const int TotalHeroesRelOffset = 0x0008;       // u8 (DGROUP:0x2B64, .GAM +0x001C)
    public const int DirectionRelOffset = 0x0009;         // u8 (DGROUP:0x2B65, .GAM +0x001D; 0=N, 1=E, 2=S, 3=W)
    public const int GroupDirectionsRelOffset = 0x000A;   // u8[6] (DGROUP:0x2B66..0x2B6B)
    public const int XTargetRelOffset = 0x0010;           // u16 (DGROUP:0x2B6C, .GAM +0x0024)
    public const int YTargetRelOffset = 0x0012;           // u16 (DGROUP:0x2B6E, .GAM +0x0026)
    public const int GroupXRelOffset = 0x0014;            // u16[6] (DGROUP:0x2B70..0x2B7B)
    public const int GroupYRelOffset = 0x0020;            // u16[6] (DGROUP:0x2B7C..0x2B87)
    public const int LocationTypeRelOffset = 0x002C;      // u8 (DGROUP:0x2B88, .GAM +0x0040)
    public const int GroupLocationsRelOffset = 0x002D;    // u8[6] (DGROUP:0x2B89..0x2B8E)
    public const int CurrentTownRelOffset = 0x0033;       // u8 (DGROUP:0x2B8F, .GAM +0x0047; 0=none, 1..52=town)
    public const int GroupTownsRelOffset = 0x0034;        // u8[6] (DGROUP:0x2B90..0x2B95)
    public const int DungeonIndexRelOffset = 0x003A;      // u8 (DGROUP:0x2B96, .GAM +0x004E)
    public const int GroupDungeonsRelOffset = 0x003B;     // u8[6] (DGROUP:0x2B97..0x2B9C)
    public const int DungeonLevelRelOffset = 0x0041;      // u8 (DGROUP:0x2B9D, .GAM +0x0055)
    public const int XPrevRelOffset = 0x004F;             // u16 (DGROUP:0x2BAB, .GAM +0x0063)
    public const int YPrevRelOffset = 0x0051;             // u16 (DGROUP:0x2BAD, .GAM +0x0065)
    public const int TimeOfDayRelOffset = 0x0087;         // s32 (DGROUP:0x2BE3, .GAM +0x009B; 0..129599)
    public const int DayOfWeekRelOffset = 0x008B;         // s8 (DGROUP:0x2BE7, .GAM +0x009F; 0..6)
    public const int DayOfMonthRelOffset = 0x008C;        // s8 (DGROUP:0x2BE8, .GAM +0x00A0; 1..30)
    public const int MonthRelOffset = 0x008D;             // s8 (DGROUP:0x2BE9, .GAM +0x00A1; 1..13)
    public const int YearRelOffset = 0x008E;              // s8 (DGROUP:0x2BEA, .GAM +0x00A2; e.g. 15 Hal)

    public static int ToDgroupOffset(int relativeOffset) => DgroupBaseOffset + relativeOffset;
    public static int ToGamFileOffset(int relativeOffset) => GamFileBaseOffset + relativeOffset;

    public static bool LooksLikeStatusPrefix(ReadOnlySpan<byte> prefix)
    {
        if (prefix.Length < LivePrefixLength) return false;

        byte curGroup = prefix[CurrentGroupRelOffset];
        if (curGroup >= GameFacts.GroupCount) return false;

        byte totalHeroes = prefix[TotalHeroesRelOffset];
        if (totalHeroes > GameFacts.TotalHeroSlots) return false;

        byte direction = prefix[DirectionRelOffset];
        if (direction > 3) return false;

        byte town = prefix[CurrentTownRelOffset];
        if (town > 52) return false;

        int time = BinaryPrimitives.ReadInt32LittleEndian(prefix.Slice(TimeOfDayRelOffset, 4));
        if (time < 0 || time >= GameFacts.TicksPerDay * 2) return false;

        sbyte month = (sbyte)prefix[MonthRelOffset];
        sbyte day = (sbyte)prefix[DayOfMonthRelOffset];
        sbyte year = (sbyte)prefix[YearRelOffset];

        // Before a game is loaded on the title screen, the status block can be all zeros;
        // once a game is active, month is 1..13, day is 1..30 (or 1..5 in month 13), year is 14..50.
        if (month != 0 || day != 0 || year != 0)
        {
            if (month < 1 || month > 13) return false;
            int maxDay = month == 13 ? 5 : 30;
            if (day < 1 || day > maxDay) return false;
            if (year < 1 || year > 100) return false;
        }

        return true;
    }
}

public sealed class WorldStateRecord
{
    private readonly byte[] _prefix = new byte[WorldStateFormat.LivePrefixLength];
    private readonly bool[] _dirty = new bool[WorldStateFormat.LivePrefixLength];

    public WorldStateRecord(ReadOnlySpan<byte> initialPrefix = default)
    {
        if (!initialPrefix.IsEmpty)
        {
            int len = Math.Min(initialPrefix.Length, _prefix.Length);
            initialPrefix.Slice(0, len).CopyTo(_prefix);
        }
    }

    public ReadOnlySpan<byte> RawPrefix => _prefix;

    public void ReplaceFrom(ReadOnlySpan<byte> source, bool preserveDirty = false)
    {
        int len = Math.Min(source.Length, _prefix.Length);
        if (preserveDirty && len > WorldStateFormat.CurrentGroupRelOffset)
        {
            byte incomingGroup = Math.Min(source[WorldStateFormat.CurrentGroupRelOffset], (byte)(GameFacts.GroupCount - 1));
            if (incomingGroup != CurrentGroup)
            {
                // Active group switched in-game; discard group-scoped pending edits so they are never
                // paired with the wrong group slot.
                ClearDirtyRange(WorldStateFormat.DirectionRelOffset, WorldStateFormat.DungeonLevelRelOffset - WorldStateFormat.DirectionRelOffset + 1);
            }
        }
        for (int i = 0; i < len; i++)
        {
            if (preserveDirty && _dirty[i]) continue;
            _prefix[i] = source[i];
        }
        if (!preserveDirty)
            ClearDirty();
    }

    public bool HasDirtyBytes => Array.IndexOf(_dirty, true) >= 0;
    public bool IsByteDirty(int relOffset) => (uint)relOffset < (uint)_dirty.Length && _dirty[relOffset];
    public bool IsRangeDirty(int relOffset, int length)
    {
        int end = Math.Min(_prefix.Length, relOffset + length);
        for (int i = Math.Max(0, relOffset); i < end; i++)
        {
            if (_dirty[i])
                return true;
        }
        return false;
    }

    public bool HasGroupScopedDirtyBytes =>
        IsRangeDirty(WorldStateFormat.DirectionRelOffset, WorldStateFormat.DungeonLevelRelOffset - WorldStateFormat.DirectionRelOffset + 1);

    public void ClearDirty() => Array.Clear(_dirty);

    public void ClearDirtyRange(int relOffset, int length)
    {
        int end = Math.Min(_prefix.Length, relOffset + length);
        for (int i = Math.Max(0, relOffset); i < end; i++)
            _dirty[i] = false;
    }

    public IReadOnlyList<(int RelOffset, int Length)> GetDirtyRanges()
    {
        var list = new List<(int RelOffset, int Length)>();
        int i = 0;
        while (i < _prefix.Length)
        {
            if (!_dirty[i]) { i++; continue; }
            int start = i;
            while (i < _prefix.Length && _dirty[i]) i++;
            list.Add((start, i - start));
        }
        return list;
    }

    public byte CurrentGroup => Math.Min(_prefix[WorldStateFormat.CurrentGroupRelOffset], (byte)(GameFacts.GroupCount - 1));

    public byte TotalHeroes
    {
        get => _prefix[WorldStateFormat.TotalHeroesRelOffset];
        set => SetU8(WorldStateFormat.TotalHeroesRelOffset, Math.Clamp(value, (byte)0, (byte)GameFacts.TotalHeroSlots));
    }

    public byte Direction
    {
        get => _prefix[WorldStateFormat.DirectionRelOffset];
        set
        {
            byte clamped = (byte)(value & 0x03);
            SetU8(WorldStateFormat.DirectionRelOffset, clamped);
            SetU8(WorldStateFormat.GroupDirectionsRelOffset + CurrentGroup, clamped);
        }
    }

    public ushort X
    {
        get => BinaryPrimitives.ReadUInt16LittleEndian(_prefix.AsSpan(WorldStateFormat.XTargetRelOffset, 2));
        set
        {
            ushort clamped = Math.Clamp(value, (ushort)0, (ushort)255);
            SetU16(WorldStateFormat.XTargetRelOffset, clamped);
            SetU16(WorldStateFormat.GroupXRelOffset + CurrentGroup * 2, clamped);
        }
    }

    public ushort Y
    {
        get => BinaryPrimitives.ReadUInt16LittleEndian(_prefix.AsSpan(WorldStateFormat.YTargetRelOffset, 2));
        set
        {
            ushort clamped = Math.Clamp(value, (ushort)0, (ushort)255);
            SetU16(WorldStateFormat.YTargetRelOffset, clamped);
            SetU16(WorldStateFormat.GroupYRelOffset + CurrentGroup * 2, clamped);
        }
    }

    public ushort XPrev => BinaryPrimitives.ReadUInt16LittleEndian(_prefix.AsSpan(WorldStateFormat.XPrevRelOffset, 2));
    public ushort YPrev => BinaryPrimitives.ReadUInt16LittleEndian(_prefix.AsSpan(WorldStateFormat.YPrevRelOffset, 2));

    public byte LocationType => _prefix[WorldStateFormat.LocationTypeRelOffset];

    public byte CurrentTown
    {
        get => _prefix[WorldStateFormat.CurrentTownRelOffset];
        set
        {
            byte clamped = Math.Clamp(value, (byte)0, (byte)52);
            SetU8(WorldStateFormat.CurrentTownRelOffset, clamped);
            SetU8(WorldStateFormat.GroupTownsRelOffset + CurrentGroup, clamped);
        }
    }

    public byte DungeonIndex => _prefix[WorldStateFormat.DungeonIndexRelOffset];
    public byte DungeonLevel => _prefix[WorldStateFormat.DungeonLevelRelOffset];

    public int TimeOfDay
    {
        get => BinaryPrimitives.ReadInt32LittleEndian(_prefix.AsSpan(WorldStateFormat.TimeOfDayRelOffset, 4));
        set => SetI32(WorldStateFormat.TimeOfDayRelOffset, Math.Clamp(value, 0, GameFacts.TicksPerDay - 1));
    }

    public int Hour
    {
        get => Math.Clamp(TimeOfDay / GameFacts.TicksPerHour, 0, 23);
        set => TimeOfDay = GameFacts.ClockToTicks(value, Minute);
    }

    public int Minute
    {
        get => Math.Clamp((TimeOfDay % GameFacts.TicksPerHour) / GameFacts.TicksPerMinute, 0, 59);
        set => TimeOfDay = GameFacts.ClockToTicks(Hour, value);
    }

    public sbyte DayOfWeek
    {
        get => (sbyte)_prefix[WorldStateFormat.DayOfWeekRelOffset];
        set => SetS8(WorldStateFormat.DayOfWeekRelOffset, Math.Clamp(value, (sbyte)0, (sbyte)6));
    }

    public sbyte DayOfMonth
    {
        get => (sbyte)_prefix[WorldStateFormat.DayOfMonthRelOffset];
        set
        {
            sbyte maxDay = Month == 13 ? (sbyte)5 : (sbyte)30;
            SetS8(WorldStateFormat.DayOfMonthRelOffset, Math.Clamp(value, (sbyte)1, maxDay));
            EnsureNonZeroCalendarTriple();
        }
    }

    public sbyte Month
    {
        get => (sbyte)_prefix[WorldStateFormat.MonthRelOffset];
        set
        {
            sbyte clamped = Math.Clamp(value, (sbyte)1, (sbyte)13);
            SetS8(WorldStateFormat.MonthRelOffset, clamped);
            EnsureNonZeroCalendarTriple();
            if (clamped == 13 && DayOfMonth > 5)
                SetS8(WorldStateFormat.DayOfMonthRelOffset, 5);
        }
    }

    public sbyte Year
    {
        get => (sbyte)_prefix[WorldStateFormat.YearRelOffset];
        set
        {
            SetS8(WorldStateFormat.YearRelOffset, Math.Clamp(value, (sbyte)1, (sbyte)100));
            EnsureNonZeroCalendarTriple();
        }
    }

    private void EnsureNonZeroCalendarTriple()
    {
        if (_prefix[WorldStateFormat.DayOfMonthRelOffset] == 0)
            SetS8(WorldStateFormat.DayOfMonthRelOffset, 17);
        if (_prefix[WorldStateFormat.MonthRelOffset] == 0)
            SetS8(WorldStateFormat.MonthRelOffset, 1);
        if (_prefix[WorldStateFormat.YearRelOffset] == 0)
            SetS8(WorldStateFormat.YearRelOffset, 15);
    }

    public string FormattedDate =>
        Month == 0 && DayOfMonth == 0
            ? "Title Screen (No active campaign)"
            : $"{DayOfMonth} {TownBook.GetMonthName(Month)} {Year} Hal ({TownBook.GetWeekdayName(DayOfWeek)}) {GameFacts.FormatClock(TimeOfDay)}";

    public string FormattedLocation =>
        CurrentTown > 0
            ? $"{TownBook.GetTownName(CurrentTown)} (X={X}, Y={Y}, Facing {FormatDirection(Direction)})"
            : DungeonIndex > 0
                ? $"Dungeon #{DungeonIndex} Level {DungeonLevel} (X={X}, Y={Y})"
                : $"Wilderness / Travel (X={X}, Y={Y})";

    public static string FormatDirection(byte dir) => dir switch
    {
        0 => "North",
        1 => "East",
        2 => "South",
        3 => "West",
        _ => $"Dir {dir}"
    };

    private void SetU8(int offset, byte value)
    {
        if (_prefix[offset] == value) return;
        _prefix[offset] = value;
        _dirty[offset] = true;
    }

    private void SetS8(int offset, sbyte value) => SetU8(offset, unchecked((byte)value));

    private void SetU16(int offset, ushort value)
    {
        ushort cur = BinaryPrimitives.ReadUInt16LittleEndian(_prefix.AsSpan(offset, 2));
        if (cur == value) return;
        BinaryPrimitives.WriteUInt16LittleEndian(_prefix.AsSpan(offset, 2), value);
        _dirty[offset] = true;
        _dirty[offset + 1] = true;
    }

    private void SetI32(int offset, int value)
    {
        int cur = BinaryPrimitives.ReadInt32LittleEndian(_prefix.AsSpan(offset, 4));
        if (cur == value) return;
        BinaryPrimitives.WriteInt32LittleEndian(_prefix.AsSpan(offset, 4), value);
        for (int i = 0; i < 4; i++) _dirty[offset + i] = true;
    }
}
