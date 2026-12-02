namespace RealmsOfArkaniaBladeOfDestiny.Game;

public sealed record AttributeInfo(
    int Index,
    string Abbreviation,
    string Name,
    string GermanName,
    bool IsNegative,
    string Description);

public static class AttributeBook
{
    public static readonly IReadOnlyList<AttributeInfo> All =
    [
        new(0,  "CR", "Courage",        "Mut",               false, "Initiative, melee attack rolls, and resisting fear or panic."),
        new(1,  "WD", "Wisdom",         "Klugheit",          false, "Lore skills, spellcasting checks, and Astral Energy growth."),
        new(2,  "CH", "Charisma",       "Charisma",          false, "Social skills, bargaining, leadership, and Astral Energy growth."),
        new(3,  "DX", "Dexterity",      "Fingerfertigkeit",  false, "Pick Locks, Pickpocket, Missile Weapons, and fine craft skills."),
        new(4,  "AG", "Agility",        "Gewandtheit",       false, "Base AT/PA, dodging, climbing, stealth, and movement points."),
        new(5,  "IN", "Intuition",      "Intuition",         false, "Perception, Danger Sense, Base AT/PA, and spellcasting."),
        new(6,  "ST", "Strength",       "Körperkraft",       false, "Carrying capacity (ST × 100 oz), melee damage bonus, and Base AT/PA."),
        new(7,  "SN", "Superstition",   "Aberglaube",        true,  "Negative attribute: lowers Magic Resistance and causes panic vs. magic/undead."),
        new(8,  "AC", "Acrophobia",     "Höhenangst",        true,  "Negative attribute: fear of heights on mountain trails, bridges, and ledges."),
        new(9,  "CL", "Claustrophobia", "Raumangst",         true,  "Negative attribute: panic and stat penalties inside narrow dungeons."),
        new(10, "AV", "Avarice",        "Goldgier",          true,  "Negative attribute: greed for loot/chests; may trigger traps."),
        new(11, "NE", "Necrophobia",    "Totenangst",        true,  "Negative attribute: terror and combat penalties when fighting undead."),
        new(12, "CU", "Curiosity",      "Neugier",           true,  "Negative attribute: urges hero to touch dangerous levers or chests."),
        new(13, "VT", "Violent Temper", "Jähzorn",           true,  "Negative attribute: quick to anger or berserk in dialogue and combat.")
    ];

    public static AttributeInfo Get(int index) => All[index];
}
