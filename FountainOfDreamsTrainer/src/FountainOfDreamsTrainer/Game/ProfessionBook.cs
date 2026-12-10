namespace FountainOfDreamsTrainer.Game;

/// <summary>
/// One Fountain of Dreams profession: its index, name, CON range, starting attribute template,
/// and base armour class. All decoded from the ARCHTYPE file (128-byte records at file offset
/// 0x08, seven professions). <see cref="Index"/> is the value a character record stores at
/// <see cref="CharacterFormat.OffProfession"/>.
/// </summary>
/// <param name="BaseAc">
/// ARCHTYPE +0x7A: the AC KEH.EXE shows when the character wears no armour (0x7DEA).
/// </param>
public sealed record ProfessionInfo(
    int Index, string Name, int ConMin, int ConMax,
    int St, int Iq, int Dx, int Wp, int Ap, int Ch, int Lk, string Description, int BaseAc = 0)
{
    public int[] StartingAttributes => new[] { St, Iq, Dx, Wp, Ap, Ch, Lk };
}

/// <summary>
/// The five playable professions plus two NPC types. CON ranges and starting attributes
/// come from ARCHTYPE: CON min/max at +0x70 (two uint16 LE), attributes at +0x14 (seven bytes),
/// base AC at +0x7A (0 for all but the Clown's 1). Survivalist and Vigilante roll CON 20-25,
/// Medic 15-20, Hood and Mechanic 15-25. Yuppie and Clown are NPC-only and cannot be selected
/// at character creation.
/// </summary>
public static class ProfessionBook
{
    public static readonly IReadOnlyList<ProfessionInfo> Professions = new ProfessionInfo[]
    {
        new(0, "Survivalist", 20, 25,
            11, 16, 11, 11, 16, 11, 11,
            "Starts with IQ and Aptitude 16 and 21 bonus points. Skills: Pharmacy, Mechanics (Active); Stealth, Handgun, Gunsmith (Passive)."),
        new(1, "Vigilante", 20, 25,
            11, 16, 11, 11, 11, 11, 11,
            "Starts with IQ 16 and 28 bonus points, the most of any profession. Skills: Demolitions, Brawling, Handgun, Gunsmith (all Passive)."),
        new(2, "Medic", 15, 20,
            11, 16, 11, 11, 17, 11, 11,
            "Starts with IQ 16, Aptitude 17 and 20 bonus points. Skills: Medic at level 2 (Active); Perception, Blades (Passive)."),
        new(3, "Hood", 15, 25,
            11, 16, 11, 11, 17, 11, 11,
            "Starts with IQ 16, Aptitude 17 (the manual prints 16) and 20 bonus points. Skills: Lockpick at level 2 (Active); Stealth, Handgun (Passive)."),
        new(4, "Mechanic", 15, 25,
            11, 16, 11, 11, 16, 11, 11,
            "Starts with IQ and Aptitude 16 and 21 bonus points. Skills: Bomb/Alarm Disarm, Mechanics (Active); Demolitions, Brawling (Passive)."),
        new(5, "Yuppie", 10, 20,
            0, 0, 0, 0, 0, 0, 0,
            "NPC-only profession; not selectable at character creation."),
        new(6, "Clown", 1, 20,
            0, 0, 0, 0, 0, 0, 0,
            "NPC-only profession; not selectable at character creation.", BaseAc: 1),
    };

    /// <summary>Playable professions (indices 0..4).</summary>
    public static IReadOnlyList<ProfessionInfo> Playable =>
        Professions.Take(5).ToList();

    public static ProfessionInfo? Find(int index) =>
        index >= 0 && index < Professions.Count ? Professions[index] : null;

    public static string Name(int index) => Find(index)?.Name ?? $"?({index})";
}
