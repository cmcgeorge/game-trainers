namespace RealmsOfArkaniaBladeOfDestiny.Game;

public sealed record SkillInfo(int Index, string Name, string Category);

/// <summary>
/// All 52 skills (indices 0..51) extracted directly from TEXT.LTX (indices 48..99) in BLADE.DAT.
/// </summary>
public static class SkillBook
{
    public static readonly IReadOnlyList<SkillInfo> All =
    [
        new(0,  "UNARMED", "Combat"),
        new(1,  "CUTTING WEAP.", "Combat"),
        new(2,  "POINTED WEAP.", "Combat"),
        new(3,  "SWORDS", "Combat"),
        new(4,  "AXES", "Combat"),
        new(5,  "POLE ARMS", "Combat"),
        new(6,  "2-HND. SWORDS", "Combat"),
        new(7,  "MISSILE WEAP.", "Combat"),
        new(8,  "THROWN WEAP.", "Combat"),
        new(9,  "ACROBATICS", "Body"),
        new(10, "CLIMB", "Body"),
        new(11, "PHYS. CONTROL", "Body"),
        new(12, "RIDE", "Body"),
        new(13, "STEALTH", "Body"),
        new(14, "SWIM", "Body"),
        new(15, "SELF CONTROL", "Body"),
        new(16, "DANCE", "Body"),
        new(17, "HIDE", "Body"),
        new(18, "CAROUSE", "Body"),
        new(19, "CONVERT", "Social"),
        new(20, "SEDUCE", "Social"),
        new(21, "HAGGLE", "Social"),
        new(22, "STREETWISE", "Social"),
        new(23, "LIE", "Social"),
        new(24, "HUMAN NATURE", "Social"),
        new(25, "EVALUATE", "Social"),
        new(26, "TRACK", "Nature"),
        new(27, "BIND", "Nature"),
        new(28, "ORIENTATION", "Nature"),
        new(29, "HERB LORE", "Nature"),
        new(30, "ANIMAL LORE", "Nature"),
        new(31, "SURVIVAL", "Nature"),
        new(32, "ALCHEMY", "Lore"),
        new(33, "ANC. TONGUES", "Lore"),
        new(34, "GEOGRAPHY", "Lore"),
        new(35, "HISTORY", "Lore"),
        new(36, "RITUAL", "Lore"),
        new(37, "TACTICS", "Lore"),
        new(38, "READ/WRITE", "Lore"),
        new(39, "ARCANE LORE", "Lore"),
        new(40, "TONGUES", "Lore"),
        new(41, "TRAIN ANIMALS", "Craftsmanship"),
        new(42, "DRIVE", "Craftsmanship"),
        new(43, "CHEAT", "Craftsmanship"),
        new(44, "TREAT POISON", "Craftsmanship"),
        new(45, "TREAT DISEASE", "Craftsmanship"),
        new(46, "TREAT WOUNDS", "Craftsmanship"),
        new(47, "INSTRUMENT", "Craftsmanship"),
        new(48, "LOCKS", "Craftsmanship"),
        new(49, "PICKPOCKET", "Craftsmanship"),
        new(50, "DANGER SENSE", "Intuition"),
        new(51, "PERCEPTION", "Intuition")
    ];

    public static SkillInfo Get(int index) => All[index];
}
