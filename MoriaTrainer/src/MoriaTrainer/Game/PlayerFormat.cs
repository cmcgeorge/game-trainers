namespace MoriaTrainer.Game;

/// <summary>
/// The in-process layout of UMoria 5.5.2's single <c>player_type py</c> and the key constants around it.
/// The struct layout is <c>source/types.h</c> laid out under the DJGPP (GCC i386) ABI the shipped build
/// uses: natural alignment, <c>int32</c>/<c>long</c> = 4 bytes on a 4-byte boundary, <c>int16</c> = 2 bytes on a
/// 2-byte boundary, no packing pragma anywhere in the source. Offsets are relative to <c>py</c> (whose first
/// member is <c>misc</c>), not to a fixed address: the DPMI host places the program at a session-specific
/// linear address, so the trainer finds <c>py</c> by value scanning and adds these offsets to it.
/// They were computed from the source, not read off a running game; the auto-locate validates several
/// fields at once before it trusts a candidate.
/// </summary>
public static class PlayerFormat
{
    /// <summary>UMoria 5.5.2 — the version this trainer targets.</summary>
    public const string GameVersion = "5.5.2";

    /// <summary>Maximum character level (Confirmed from <c>constant.h</c>).</summary>
    public const int MaxLevel = 40;

    /// <summary>Number of creatures in <c>c_list</c> / <c>c_recall</c> (Confirmed).</summary>
    public const int MaxCreatures = 279;

    /// <summary>Number of base items in <c>object_list</c> (Confirmed).</summary>
    public const int MaxObjects = 420;

    /// <summary>Dungeon grid rows (<c>MAX_M</c>, Confirmed).</summary>
    public const int CaveRows = 66;

    /// <summary>Dungeon grid columns (<c>MAX_N</c>, Confirmed).</summary>
    public const int CaveCols = 198;

    /// <summary>Number of backpack slots (Confirmed).</summary>
    public const int InvenPack = 22;

    /// <summary>Total <c>inventory[]</c> array size: pack + equipment (Confirmed).</summary>
    public const int InvenArraySize = 34;

    // --- inventory slot indices (Confirmed from constant.h) -----------------
    public const int InvenWield = 22;   // primary weapon
    public const int InvenHead  = 23;   // helmet
    public const int InvenNeck  = 24;   // amulet
    public const int InvenBody  = 25;   // body armor
    public const int InvenArm   = 26;   // shield
    public const int InvenHands = 27;   // gauntlets/gloves
    public const int InvenRight = 28;   // ring (right hand)  INVEN_RIGHT
    public const int InvenLeft  = 29;   // ring (left hand)   INVEN_LEFT
    public const int InvenFeet  = 30;   // boots
    public const int InvenOuter = 31;   // cloak              INVEN_OUTER
    public const int InvenLight = 32;   // light source       INVEN_LIGHT
    public const int InvenAux   = 33;   // spare slot         INVEN_AUX

    // --- stats (types.h struct stats) ---------------------------------------
    /// <summary>
    /// Each stat is <b>one byte</b> (<c>int8u</c>) holding 3..118: 3..18 as themselves and 18/01..18/100 as
    /// 19..118, i.e. 18 + the /xx part (<c>misc3.c</c> <c>cnv_stat</c> prints <c>stat - 18</c> after "18/";
    /// <c>modify_stat</c> steps 18 → 28 → … → 108 → 118). There is no separate /xx byte.
    /// </summary>
    public const int StatMin = 3;

    /// <summary>Highest stat value: 18/100 (<c>misc3.c</c> <c>modify_stat</c> caps at 118).</summary>
    public const int StatMax = 118;

    /// <summary>The value 18 itself; anything above prints as 18/xx.</summary>
    public const int StatBase = 18;

    /// <summary>Renders a stat in the 3..118 range the way <c>cnv_stat</c> does ("18", "18/40", "18/100").</summary>
    public static string FormatStat(int value) =>
        value <= StatBase ? value.ToString() : $"18/{value - StatBase:00}";

    /// <summary>
    /// Parses "16", "18", "18/40" or "18/100" into the stored byte value (16, 18, 58, 118); null when the
    /// text is not a stat. This is the number to type into a Byte scan.
    /// </summary>
    public static int? ParseStat(string text)
    {
        text = text.Trim();
        int slash = text.IndexOf('/');
        if (slash < 0)
            return int.TryParse(text, out int plain) && plain >= StatMin && plain <= StatBase ? plain : null;
        if (text[..slash].Trim() != "18" || !int.TryParse(text[(slash + 1)..], out int sub) || sub < 1 || sub > 100)
            return null;
        return StatBase + sub;
    }

    // --- py.misc (types.h struct misc, offset 0, 340 bytes) ------------------
    public const int MiscNameOff     = 0;    // char[27] (PLAYER_NAME_SIZE)
    public const int MiscMaleOff     = 27;   // int8u
    public const int MiscAuOff       = 28;   // int32  gold
    public const int MiscMaxExpOff   = 32;   // int32
    public const int MiscExpOff      = 36;   // int32
    public const int MiscLevOff      = 48;   // int16u character level (1..40)
    public const int MiscMaxDlvOff   = 50;   // int16u deepest level reached
    public const int MiscManaOff     = 60;   // int16  MAXIMUM mana (source name "mana")
    public const int MiscMhpOff      = 62;   // int16  MAXIMUM hit points (source name "mhp")
    public const int MiscPclassOff   = 88;   // int8u
    public const int MiscPraceOff    = 89;   // int8u
    public const int MiscCmanaOff    = 92;   // int16  current mana
    public const int MiscChpOff      = 96;   // int16  current hit points
    public const int MiscSize        = 340;  // ends with history[4][60] at 100

    // --- py.stats (types.h struct stats, follows misc at 340, 30 bytes) -------
    public const int StatsOff        = MiscSize;      // 340
    public const int StatsMaxOff     = StatsOff;      // int8u max_stat[6]: what a restore brings it back to
    public const int StatsCurOff     = StatsOff + 6;  // int8u cur_stat[6]: the natural value
    public const int StatsModOff     = StatsOff + 12; // int16 mod_stat[6]: equipment modifier
    public const int StatsUseOff     = StatsOff + 24; // int8u use_stat[6]: in use (what the C screen shows)

    // --- py.flags (types.h struct flags, 4-byte aligned after stats) -----------
    public const int FlagsOff        = 372;           // 340 + 30 = 370, rounded up to the int32u status
    public const int FlagsFoodOff    = FlagsOff + 12; // int16 food counter (status, rest, blind, paralysis, confused precede it)

    /// <summary>Stat index order in the arrays (<c>constant.h</c> <c>A_STR</c>..<c>A_CHR</c>).</summary>
    public static readonly IReadOnlyList<string> StatNames = new[] { "STR", "INT", "WIS", "DEX", "CON", "CHR" };

    /// <summary>Food counter ceiling: food beyond this is wasted (<c>constant.h</c> <c>PLAYER_FOOD_MAX</c>).</summary>
    public const int FoodMax = 15000;

    // --- cave grid (types.h cave_type; layout and fval values in CaveFormat) ----
    /// <summary>Bytes per <c>cave_type</c> cell: <c>cptr</c>, <c>tptr</c>, <c>fval</c>, then the lr/fm/pl/tl bits.</summary>
    public const int CaveCellSize = 4;

    /// <summary>Total byte size of the <c>cave[66][198]</c> grid.</summary>
    public const int CaveBytes = CaveRows * CaveCols * CaveCellSize;
}
