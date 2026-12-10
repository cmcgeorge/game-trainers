namespace FountainOfDreamsTrainer.Game;

/// <summary>One attribute's name, abbreviation, and in-game description.</summary>
public sealed record AttributeInfo(int Index, string Name, string Abbr, string Description);

/// <summary>
/// The seven Fountain of Dreams attributes, in record order (ST, IQ, DX, WP, AP, CH, LK).
/// The order and abbreviations are <c>FOD.EXE</c>'s character-creation strings
/// ("ST:|IQ:|DX:|WP:|AP:|CH:|LK:"); the full names are the game's own, from the attribute
/// table in the shipped <c>HDSPCT</c> file (24-byte records from file offset 0x06: "Strength",
/// "IQ", "Dexterity", "Will Power", "Aptitude", "Charisma", "Luck"). AP is Aptitude, which the
/// manual defines as "mental flexibility". Descriptions paraphrase the manual. The manual
/// contradicts itself on which of IQ and AP caps which skill list (its attribute chapter says
/// IQ caps Passive skills and AP caps Active ones; its skills chapter says the reverse), so both
/// descriptions say so.
/// </summary>
public static class AttributeBook
{
    public static readonly IReadOnlyList<AttributeInfo> Attributes = new AttributeInfo[]
    {
        new(0, "Strength",   "ST", "Raw physical power; more damage with hand-held weapons other than firearms."),
        new(1, "IQ",         "IQ", "Mental capacity; each point above 15 allows one more skill level (Passive skills by the manual's attribute chapter, Active by its skills chapter)."),
        new(2, "Dexterity",  "DX", "Quickness and agility; harder to hit, more likely to act first, better aim with missile weapons."),
        new(3, "Will Power", "WP", "Mental toughness; can keep a character fighting after being knocked unconscious."),
        new(4, "Aptitude",   "AP", "Mental flexibility; each point above 15 allows one more skill level (Active skills by the manual's attribute chapter, Passive by its skills chapter)."),
        new(5, "Charisma",   "CH", "Personal appeal; strangers react better and NPCs are easier to recruit."),
        new(6, "Luck",       "LK", "Whether you beat the odds: hitting, and not being hit."),
    };

    public static AttributeInfo? Find(int index) =>
        index >= 0 && index < Attributes.Count ? Attributes[index] : null;

    public static string DescriptionOf(int index) => Find(index)?.Description ?? "";
}
