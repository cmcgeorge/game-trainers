namespace MoriaTrainer.Game;

/// <summary>
/// One of the eight UMoria character races. The numbers are <c>race[MAX_RACES]</c> in
/// <c>source/player.c</c> (UMoria 5.5.2); the notes paraphrase the race descriptions in <c>doc/moria1.txt</c> §2.4.
/// </summary>
public sealed record RaceInfo(
    int Id,
    string Name,
    int Str, int Int, int Wis, int Dex, int Con, int Chr, // str_adj..chr_adj
    int HitDie,      // bhitdie: the class's adj_hd is added to this (create.c)
    int ExpFactor,   // b_exp, percent of the base experience table; the class's m_exp is added (create.c)
    int InfraRange,  // infra: see_infra radius in squares (creature.c compares it with cdis)
    int ClassMask,   // rtclass: bit n set = class n allowed (create.c tests race[i].rtclass & mask)
    string Notes)
{
    /// <summary>True when the race starts with infravision.</summary>
    public bool Infravision => InfraRange > 0;

    /// <summary>True when class <paramref name="classId"/> may be chosen for this race at creation.</summary>
    public bool CanBe(int classId) => classId >= 0 && classId < ClassBook.Classes.Count && (ClassMask & (1 << classId)) != 0;

    /// <summary>The allowed classes by name ("any" when all six are allowed).</summary>
    public string AllowedClasses => ClassMask == 0x3F
        ? "any"
        : string.Join(", ", ClassBook.Classes.Where(c => CanBe(c.Id)).Select(c => c.Name));

    /// <summary>The stat adjustments, hit die and experience factor as one line.</summary>
    public string KeyAdjustments
    {
        get
        {
            var stats = new (string Name, int Adj)[] { ("STR", Str), ("INT", Int), ("WIS", Wis), ("DEX", Dex), ("CON", Con), ("CHR", Chr) };
            var nonZero = stats.Where(s => s.Adj != 0).Select(s => $"{s.Name} {s.Adj:+0;-0}");
            string adj = nonZero.Any() ? string.Join(", ", nonZero) : "no stat adjustments";
            return $"{adj}; hit die {HitDie}; experience {ExpFactor}%";
        }
    }
}

/// <summary>The eight playable races, in <c>py.misc.prace</c> order (<c>source/player.c</c> <c>race[]</c>).</summary>
public static class RaceBook
{
    public const int RaceHuman      = 0;
    public const int RaceHalfElf    = 1;
    public const int RaceElf        = 2;
    public const int RaceHalfling   = 3;
    public const int RaceGnome      = 4;
    public const int RaceDwarf      = 5;
    public const int RaceHalfOrc    = 6;
    public const int RaceHalfTroll  = 7;

    public static readonly IReadOnlyList<RaceInfo> Races = new[]
    {
        new RaceInfo(RaceHuman,     "Human",       0,  0,  0,  0,  0,  0, 10, 100, 0, 0x3F,
            "Average at everything; the lowest experience factor, so levels fastest."),
        new RaceInfo(RaceHalfElf,   "Half-Elf",   -1,  1,  0,  1, -1,  1,  9, 110, 2, 0x3F,
            "Slightly better than a human at searching, disarming, stealth and magic; worse with hand weapons."),
        new RaceInfo(RaceElf,       "Elf",        -1,  2,  1,  1, -2,  1,  8, 120, 3, 0x1F,
            "Better magicians than humans, worse fighters. Cannot be a Paladin."),
        new RaceInfo(RaceHalfling,  "Halfling",   -2,  2,  1,  3,  1,  1,  6, 110, 4, 0x0B,
            "Best saving throw, searching, stealth and bows of any race; very poor fighters."),
        new RaceInfo(RaceGnome,     "Gnome",      -1,  2,  0,  2,  1, -2,  7, 125, 4, 0x0F,
            "Good saving throw and disarming; poor with hand weapons."),
        new RaceInfo(RaceDwarf,     "Dwarf",       2, -3,  1, -2,  2, -3,  9, 120, 5, 0x05,
            "Strong fighters with a fair saving throw; poor stealth."),
        new RaceInfo(RaceHalfOrc,   "Half-Orc",    2, -1,  0,  0,  1, -4, 10, 110, 3, 0x0D,
            "Excellent fighters; poor at stealth, searching and disarming; pay more in shops."),
        new RaceInfo(RaceHalfTroll, "Half-Troll",  4, -4, -2, -4,  3, -6, 12, 120, 3, 0x05,
            "The largest hit die of any race; the worst searching, disarming, stealth and saving throw."),
    };

    public static RaceInfo? ById(int id) => id >= 0 && id < Races.Count ? Races[id] : null;
}
