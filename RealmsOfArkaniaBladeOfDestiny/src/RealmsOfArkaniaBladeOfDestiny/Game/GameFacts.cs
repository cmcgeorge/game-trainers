namespace RealmsOfArkaniaBladeOfDestiny.Game;

/// <summary>
/// Game-wide constants, limits, and currency/clock helpers for
/// Realms of Arkania: Blade of Destiny (English DOS v3.09, BLADEM.EXE).
/// </summary>
public static class GameFacts
{
    public const string GameTitle = "Realms of Arkania: Blade of Destiny";
    public const string GermanTitle = "Das Schwarze Auge: Die Schicksalsklinge";
    public const string ExeName = "BLADEM.EXE";
    public const string ArchiveName = "BLADE.DAT";
    public const string DefaultSaveName = "START___.GAM";
    public const string VersionString = "3.09";

    /// <summary>Total hero slots in the heap party buffer (0..5 active party + 6 NPC guest).</summary>
    public const int TotalHeroSlots = 7;

    /// <summary>Active player party slots (0..5).</summary>
    public const int PartyHeroSlots = 6;

    /// <summary>Number of sub-groups the party can split into (0..5).</summary>
    public const int GroupCount = 6;

    /// <summary>Size of a single hero record (.CHR file and live heap slot) in bytes.</summary>
    public const int HeroRecordSize = 0x06DA; // 1,754 bytes

    /// <summary>Total size of the 7-slot hero buffer allocated at *[DGROUP:0xBC28].</summary>
    public const int PartyBufferSize = TotalHeroSlots * HeroRecordSize; // 0x2FF6 = 12,278 bytes

    /// <summary>Size of the global game status block in DGROUP:0x2B5C..0x429B and .GAM +0x14.</summary>
    public const int StatusBlockSize = 0x1740; // 5,952 bytes

    public const int AttributeCount = 14;
    public const int PositiveAttributeCount = 7;
    public const int WeaponAtPaCount = 7;
    public const int SkillCount = 52;
    public const int SpellCount = 85; // indices 1..85 (slot 0 unused)
    public const int InventorySlotCount = 23;
    public const int EquippedSlotCount = 7; // slots 0..6
    public const int DiseaseSlotCount = 7;  // indices 1..7 (slot 0 unused padding)
    public const int PoisonSlotCount = 9;   // indices 1..9 (slot 0 unused padding)

    public const sbyte MinLevel = 1;
    public const sbyte MaxLevel = 21;
    public const sbyte MaxPositiveAttribute = 20;
    public const sbyte MinNegativeAttribute = 0;
    public const sbyte MaxSkillValue = 18;
    public const sbyte MinSkillValue = -20;
    public const sbyte MaxSpellValue = 18;
    public const sbyte MinSpellValue = -20;
    public const short MinLifeEnergy = -100;
    public const short MaxLifeEnergy = 999;
    public const short MaxAstralEnergy = 999;
    public const int MaxMoneyHeller = 99_999_900; // 999,999 Ducats
    public const int MaxExperience = 999_999;

    /// <summary>Item ID of Grimring ("THE SWORD GRIMRING" / "GRIMRING") in ITEMNAME / ITEMS.DAT.</summary>
    public const ushort GrimringItemId = 175;
    public const ushort FirstTreasureMapPieceId = 182;
    public const ushort LastTreasureMapPieceId = 190;

    public const int HellerPerSilver = 10;
    public const int HellerPerDucat = 100;

    /// <summary>Ticks per in-game hour (5,400 ticks = 1 hour, 90 ticks = 1 minute, 129,600 ticks = 24 hours).</summary>
    public const int TicksPerHour = 5400;
    public const int TicksPerMinute = 90;
    public const int TicksPerDay = 24 * TicksPerHour; // 129,600

    public static string FormatMoney(int heller)
    {
        if (heller < 0) heller = 0;
        int ducats = heller / HellerPerDucat;
        int rem = heller % HellerPerDucat;
        int silver = rem / HellerPerSilver;
        int coppers = rem % HellerPerSilver;
        return $"{ducats:N0} D  {silver} S  {coppers} H";
    }

    public static string FormatClock(int ticks)
    {
        ticks = Math.Clamp(ticks, 0, TicksPerDay - 1);
        int hours = ticks / TicksPerHour;
        int minutes = (ticks % TicksPerHour) / TicksPerMinute;
        int seconds = ((ticks % TicksPerMinute) * 60) / TicksPerMinute;
        return $"{hours:D2}:{minutes:D2}:{seconds:D2}";
    }

    public static int ClockToTicks(int hour, int minute)
    {
        hour = Math.Clamp(hour, 0, 23);
        minute = Math.Clamp(minute, 0, 59);
        return hour * TicksPerHour + minute * TicksPerMinute;
    }
}
