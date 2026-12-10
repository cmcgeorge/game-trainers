namespace MoriaTrainer.Game;

/// <summary>
/// One of the six UMoria character classes. The numbers are <c>class[MAX_CLASS]</c> and
/// <c>class_level_adj[][]</c> in <c>source/player.c</c> (UMoria 5.5.2); the primary stats are the ones
/// <c>doc/moria1.txt</c> §2.5 names for each class.
/// </summary>
public sealed record ClassInfo(
    int Id,
    string Name,
    string PrimeStat,      // the manual's "primary stats"
    int HitDieBonus,       // adj_hd: added to the race's hit die (create.c), so hit die = race + this
    string ManaBasis,      // spell stat: INT for the mage realm, WIS for prayers, none for Warriors
    int FirstSpellLevel,   // first_spell_lev (0 = no spells)
    int ExpFactor,         // m_exp: percent added to the race's experience factor
    int Str, int Int, int Wis, int Dex, int Con, int Chr, // madj_str..madj_chr
    string Notes,
    int FightGain, int BowGain, int DeviceGain, int DisarmGain, int SaveGain) // class_level_adj[class]
{
    /// <summary>The hit die as the game builds it: the race's hit die plus this class's bonus.</summary>
    public string HitDie => $"race + {HitDieBonus}";

    /// <summary>Per-level skill gains (<c>class_level_adj</c>; FEATURES.NEW: higher is faster).</summary>
    public string SkillRow => $"{FightGain}/{BowGain}/{DeviceGain}/{DisarmGain}/{SaveGain}";
}

/// <summary>The six playable classes, in <c>py.misc.pclass</c> order (<c>source/player.c</c> <c>class[]</c>).</summary>
public static class ClassBook
{
    public const int ClassWarrior = 0;
    public const int ClassMage    = 1;
    public const int ClassPriest  = 2;
    public const int ClassRogue   = 3;
    public const int ClassRanger  = 4;
    public const int ClassPaladin = 5;

    public static readonly IReadOnlyList<ClassInfo> Classes = new[]
    {
        new ClassInfo(ClassWarrior, "Warrior", "STR, CON", 9, "none", 0, 0,  5, -2, -2,  2,  2, -1,
            "Largest hit-die bonus and best base to-hit; no spells.",
            4, 4, 2, 2, 3),
        new ClassInfo(ClassMage,    "Mage",    "INT, DEX", 0, "INT",  1, 30, -5,  3,  0,  1, -2,  1,
            "Chooses mage spells from level 1; no hit-die bonus; best base saving throw.",
            2, 2, 4, 3, 3),
        new ClassInfo(ClassPriest,  "Priest",  "WIS, CHR", 2, "WIS",  1, 20, -3, -3,  3, -1,  0,  2,
            "Prayers from level 1, granted at random rather than chosen. No weapon restriction in the code (the manual only says priests prefer blunt weapons).",
            2, 2, 4, 3, 3),
        new ClassInfo(ClassRogue,   "Rogue",   "INT, DEX", 6, "INT",  5, 0,   2,  1, -2,  3,  1, -1,
            "Best disarming, searching and stealth; a subset of the mage spells from level 5.",
            3, 4, 3, 4, 3),
        new ClassInfo(ClassRanger,  "Ranger",  "INT, DEX", 4, "INT",  3, 40,  2,  2,  0,  1,  1,  1,
            "Best with bows; every mage spell except Genocide, from level 3.",
            3, 4, 3, 3, 3),
        new ClassInfo(ClassPaladin, "Paladin", "STR, CHR", 6, "WIS",  1, 35,  3, -3,  1,  0,  2,  2,
            "Fighter second only to the Warrior; every prayer, at higher levels than a Priest.",
            3, 3, 3, 2, 3),
    };

    public static ClassInfo? ById(int id) => id >= 0 && id < Classes.Count ? Classes[id] : null;
}
