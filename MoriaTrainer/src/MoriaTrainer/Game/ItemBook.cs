namespace MoriaTrainer.Game;

/// <summary>An item-category entry from UMoria's <c>object_list[420]</c>.</summary>
public sealed record ItemInfo(
    int Tval,
    string Category,
    string DisplayChar,
    string Examples,
    string Notes)
{
    public string TvalHex => $"0x{Tval:X2}";
}

/// <summary>
/// The item categories: the <c>tval</c> byte of every <c>inven_type</c>, with the values of the <c>TV_*</c>
/// constants in <c>source/constant.h</c> (UMoria 5.5.2), the display character and example names from
/// <c>object_list</c> in <c>source/treasure.c</c>. Only carryable categories are listed (doors, stairs,
/// traps, rubble and gold never sit in the inventory). The Items tab's Locate uses these numbers.
/// </summary>
public static class ItemBook
{
    public static readonly IReadOnlyList<ItemInfo> Items = new[]
    {
        new ItemInfo( 1, "Junk",              "~", "skeletons, empty bottle, shards of pottery, broken stick", "Worthless (TV_MISC)."),
        new ItemInfo( 2, "Chest",             "&", "Small/Large Wooden, Iron and Steel Chests", "May be locked or trapped; disarm before opening."),
        new ItemInfo(10, "Sling Ammo",        "{", "Rounded Pebble, Iron Shot", "Fired from a sling."),
        new ItemInfo(11, "Bolts",             "{", "Bolt", "Fired from a crossbow."),
        new ItemInfo(12, "Arrows",            "{", "Arrow", "Fired from a bow."),
        new ItemInfo(13, "Spike",             "~", "Iron Spike", "Jams a door shut."),
        new ItemInfo(15, "Light Source",      "~", "Wooden Torch, Brass Lantern", "Goes in the light slot."),
        new ItemInfo(20, "Missile Launcher",  "}", "Sling, Short Bow, Long Bow, Composite Bow, Light/Heavy Crossbow", "Multiplies the damage of matching ammunition."),
        new ItemInfo(21, "Hafted Weapon",     "\\", "Mace, War Hammer, Morningstar, Flail, Lead-Filled Mace, Ball and Chain", "Blunt weapons. No class is restricted from any weapon in the code."),
        new ItemInfo(22, "Polearm",           "/", "Spear, Awl-Pike, Pike, Lance, Glaive, Halberd, Beaked Axe, Fauchard", ""),
        new ItemInfo(23, "Sword",             "|", "Daggers, Rapier, Cutlass, Broadsword, Longsword, Katana, Two-Handed Swords", "Edged weapons."),
        new ItemInfo(25, "Digger",            "\\", "Shovel, Pick, Gnomish/Dwarven Shovel, Orcish/Dwarven Pick", "Better tunnelling when wielded."),
        new ItemInfo(30, "Boots",             "]", "Soft Leather Shoes, Soft/Hard Leather Boots", "Feet slot."),
        new ItemInfo(31, "Gloves",            "]", "Leather Gloves, Gauntlets", "Hands slot."),
        new ItemInfo(32, "Cloak",             "(", "Cloak", "Outer (cloak) slot."),
        new ItemInfo(33, "Helm / Crown",      "]", "Leather Caps, Metal Cap, Iron/Steel Helm, Silver/Golden/Jewel-Encrusted Crown", "Head slot."),
        new ItemInfo(34, "Shield",            ")", "Leather and Metal Shields (small, medium, large)", "Arm slot."),
        new ItemInfo(35, "Hard Armour",       "[", "Chain Mails, Brigandine, Laminated, Partial/Full/Ribbed Plate", "Body slot."),
        new ItemInfo(36, "Soft Armour",       "(", "Robe, Leather Armours, Woven Cord Armor, Leather Ring/Scale Mail", "Body slot."),
        new ItemInfo(40, "Amulet",            "\"", "Wisdom, Charisma, Searching, Resist Acid, the Magi, DOOM", "Neck slot."),
        new ItemInfo(45, "Ring",              "=", "Strength, Dexterity, Constitution, Intelligence, Speed, Resist Fire/Cold, Slaying", "Two ring slots (left and right hand)."),
        new ItemInfo(55, "Staff",             "_", "Light, Detect Evil, Teleportation, Curing, Speed, Dispel Evil, *Destruction*", "Used, not aimed."),
        new ItemInfo(65, "Wand",              "-", "Magic Missile, Frost/Fire/Lightning Bolts, Stone-to-Mud, Drain Life, Fire/Cold/Acid Balls", "Aimed in a direction."),
        new ItemInfo(70, "Scroll",            "?", "Identify, Enchant Weapon/Armor, Remove Curse, Phase Door, Teleport, Magic Mapping, Genocide", "First scroll table (TV_SCROLL1)."),
        new ItemInfo(71, "Scroll",            "?", "Word-of-Recall, Blessing, Holy Chant, Holy Prayer, *Enchant Weapon*, *Destruction*", "Second scroll table (TV_SCROLL2)."),
        new ItemInfo(75, "Potion",            "!", "Cure Light/Serious/Critical Wounds, Healing, gain/restore stat potions", "First potion table (TV_POTION1)."),
        new ItemInfo(76, "Potion",            "!", "Restore Mana, Invulnerability, Heroism, Restore Life Levels, Resist Heat/Cold", "Second potion table (TV_POTION2)."),
        new ItemInfo(77, "Flask of Oil",      "!", "Flask of Oil", "Refuels a lantern; can be thrown."),
        new ItemInfo(80, "Food",              ",", "Ration of Food, Slime Mold, Elvish Waybread, mushrooms", "Below 0 on the food counter you starve."),
        new ItemInfo(90, "Magic Book",        "?", "Beginners-Magick, Magick I, Magick II, The Mages' Guide to Power", "Mage spells (Mage, Rogue, Ranger)."),
        new ItemInfo(91, "Prayer Book",       "?", "Beginners Handbook, Words of Wisdom, Chants and Blessings, Exorcisms and Dispellings", "Priest prayers (Priest, Paladin)."),
    };

    /// <summary>Ego-weapon modifiers (Confirmed from <c>faq</c> Q8 and manual §8.2).</summary>
    public static readonly IReadOnlyList<(string Code, string Name, string Effect)> EgoWeapons = new[]
    {
        ("HA", "Holy Avenger",  "+(1-4) STR, +(1-4) AC, slay evil/undead, sustain stat, see invisible. +1 STR sustains STR; +2 INT; +3 WIS; +4 CON."),
        ("DF", "Defender",      "stealth, regenerate, free action, see invisible, feather fall, RF/RC/RL/RA, +(6-10) AC."),
        ("SA", "Slay Animal",   "×2 damage vs. animals."),
        ("SD", "Slay Dragon",   "×4 damage vs. dragons."),
        ("SE", "Slay Evil",     "×2 damage vs. evil."),
        ("SU", "Slay Undead",   "×3 damage vs. undead; see invisible."),
        ("FT", "Flame Tongue",  "×1.5 damage vs. fire-vulnerable creatures."),
        ("FB", "Frost Brand",   "×1.5 damage vs. cold-vulnerable creatures."),
    };

    /// <summary>Crown types (Confirmed from <c>faq</c> Q8 and manual §8.5).</summary>
    public static readonly IReadOnlyList<(string Name, string Effect)> Crowns = new[]
    {
        ("Crown of the Magi",      "+(1-3) INT, RF/RC/RA/RL."),
        ("Crown of Lordliness",    "+(1-3) WIS, CHR."),
        ("Crown of Might",         "+(1-3) STR, DEX, CON; free action."),
        ("Crown of Seeing",        "see invisible; +(10-25) searching."),
        ("Crown of Regeneration",  "1.5× HP/mana regen (uses food faster)."),
        ("Crown of Beauty",        "+(1-3) CHR (otherwise useless)."),
    };

    /// <summary>Item-flag resistances/abilities (Confirmed from <c>constant.h</c> TR_* bits).</summary>
    public static readonly IReadOnlyList<(string Code, string Effect)> WearableFlags = new[]
    {
        ("RA", "Resist Acid (1/3 damage; armor isn't corroded)."),
        ("RC", "Resist Cold (1/3 damage)."),
        ("RF", "Resist Fire (1/3 damage)."),
        ("RL", "Resist Lightning (1/3 damage)."),
        ("R",  "Resistance (RA + RC + RF + RL)."),
        ("FA", "Free Action (immune to slow/paralyze from monsters)."),
        ("SI", "See Invisible."),
        ("PL", "Permanent Light (acts as a light source)."),
        ("TL", "Temporary Light (torch/lamp fuel counter)."),
        ("SR", "Slow Regeneration."),
        ("RG", "Regeneration (1.5× HP/mana regen; uses food faster)."),
        ("FF", "Feather Fall (1/2 trap door fall damage)."),
        ("BB", "Berserk Strength (bonus STR; penalty INT/CHR)."),
        ("HA", "Holy Avenger (see Ego Weapons)."),
        ("DF", "Defender (see Ego Weapons)."),
        ("ST", "Sustain (keeps a drained stat from dropping further until restored)."),
    };

    public static ItemInfo? ByTval(int tval) => Items.FirstOrDefault(i => i.Tval == tval);
}
