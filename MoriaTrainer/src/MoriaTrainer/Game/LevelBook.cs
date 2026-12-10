namespace MoriaTrainer.Game;

/// <summary>One milestone depth of the Moria dungeon, or the town.</summary>
public sealed record LevelInfo(
    int Depth,           // 0 = town, 1.. = dungeon level
    int Feet,            // depth x 50
    string Name,
    string NotableMonsters,
    string NotableItems,
    string Notes)
{
    public bool IsTown => Depth == 0;

    /// <summary>
    /// From <c>WIN_MON_APPEAR</c> (50) on, every newly generated level gets Evil Iggy or the Balrog
    /// (<c>generate.c</c>, <c>misc1.c</c> <c>place_win_monster</c>).
    /// </summary>
    public bool IsBalrogLevel => Depth >= MonsterBook.WinCreatureDepth;
}

/// <summary>
/// Milestone depths from the town down to level 50. Dungeon layouts are procedurally generated, so
/// there are no fixed maps; each row names creatures whose <b>native level</b> is that depth
/// (<c>c_list</c> level in <c>source/monsters.c</c>, see <see cref="MonsterBook"/>) and items whose
/// <b>first-found level</b> is that depth (<c>object_list</c> level in <c>source/treasure.c</c>). Both can
/// turn up deeper, and occasionally shallower ("out of depth"). No ordinary creature is native below 40
/// (<c>MAX_MONS_LEVEL</c>).
/// </summary>
public static class LevelBook
{
    public static readonly IReadOnlyList<LevelInfo> Levels = new[]
    {
        new LevelInfo( 0,    0, "Town",     "street urchins, beggars, drunks, mercenaries, veterans (0 XP)",
            "stores: Word-of-Recall scrolls at the Temple and the Alchemy shop; mage books at the Magic-User store, prayer books at the Temple",
            "Fixed town, six stores, day/night cycle. One down staircase."),
        new LevelInfo( 1,   50, "Level 1",  "Kobold, Floating Eye, Giant White Mouse, Grey Mushroom patch",
            "Wooden Torch, Brass Lantern, potion of Haste Self",
            "Floating Eyes paralyse with their gaze; do not melee one without free action."),
        new LevelInfo( 2,  100, "Level 2",  "Novice Warrior/Rogue/Priest/Mage, White Jelly, Yellow Mushroom patch",
            "Wand of Magic Missile, Wand of Wonder",
            "The novice adventurers come in groups."),
        new LevelInfo( 3,  150, "Level 3",  "Poltergeist, Black Naga, Yellow Jelly, Radiation Eye",
            "potion of Cure Serious Wounds, potion of Super Heroism",
            "Poltergeists are fast (+3) but weak."),
        new LevelInfo( 5,  250, "Level 5",  "Green Naga, Disenchanter Eye, Rot Jelly, Copperhead Snake",
            "Word-of-Recall and Magic Mapping scrolls, potion of Cure Critical Wounds",
            "Recall scrolls can now turn up in the dungeon as well as in town."),
        new LevelInfo( 6,  300, "Level 6",  "Orc, Brown Mold, Creeping Silver Coins, Rattlesnake",
            "Mace, Hard Leather Boots",
            "The first Orc."),
        new LevelInfo( 7,  350, "Level 7",  "Zombie Kobold, Lost Soul, Bloodshot Eye, Red Jelly",
            "scroll of Remove Curse, rings of Protection / Teleportation / Slow Digestion",
            "Lost Souls drain wisdom and mana."),
        new LevelInfo(10,  500, "Level 10", "Giant White Tick, Disenchanter Mold, Brigand, Creeping Gold Coins",
            "scroll of Teleport, Long Bow, Small Metal Shield",
            "Brigands steal items."),
        new LevelInfo(12,  600, "Level 12", "Grape Jelly, Priest, Skeleton Human, Human Zombie, Swordsman",
            "potion of Healing, Enchant Weapon / Enchant Armor scrolls, Wand of Stone-to-Mud",
            "Healing potions start to appear."),
        new LevelInfo(14,  700, "Level 14", "Hill Giant, Flesh Golem, White Dragon Bat, Killer Green Beetle",
            "rings of Resist Fire and Resist Cold",
            "Dragon bats breathe; resistance rings start to appear."),
        new LevelInfo(17,  850, "Level 17", "Troll, Earth Spirit, Water Spirit, Giant Brown Scorpion",
            "Fauchard, Broad Axe",
            "The first Troll."),
        new LevelInfo(20, 1000, "Level 20", "Quylthulg, Cloud Giant, Giant Red Bat",
            "scroll of Teleport Level, Wands of Frost Bolts / Teleport Away, amulets of Wisdom and Charisma",
            "Quylthulgs have no physical attacks or walking: they blink and summon monsters."),
        new LevelInfo(25, 1250, "Level 25", "Giant Troll, Giant Brown Tick, Killer Red Beetle",
            "potions of Strength / Intelligence / Wisdom / Dexterity / Constitution / Charisma, potion of Restore Mana, Staff of Curing",
            "Stat-gain potions start to appear."),
        new LevelInfo(27, 1350, "Level 27", "Vampire, Killer Fire Beetle, Giant Red Dragon Fly",
            "(no new notable items)",
            "Vampires drain experience."),
        new LevelInfo(29, 1450, "Level 29", "Young Blue, Young White and Young Green Dragon; Giant Purple Worm",
            "(no new notable items)",
            "The first true dragons: lightning, frost and poison-gas breath."),
        new LevelInfo(30, 1500, "Level 30", "Grave Wight, Skeleton Troll, Giant Lightning Bat",
            "rings of Strength / Dexterity / Constitution / Intelligence, Wand of Fire Bolts",
            "Stat rings start to appear."),
        new LevelInfo(34, 1700, "Level 34", "Lich, Master Vampire, Spirit Troll, Earth Elemental",
            "Bar Chain Mail",
            "Liches drain mana, experience and wand/staff charges."),
        new LevelInfo(35, 1750, "Level 35", "Young Black and Young Red Dragon, Mature White Dragon, Necromancer",
            "scroll of Genocide, Wand of Lightning Balls",
            "Acid and fire breath arrive."),
        new LevelInfo(37, 1850, "Level 37", "King Vampire, King Lich, Mature Red and Mature Black Dragon",
            "(no new notable items)",
            "Mature dragons."),
        new LevelInfo(39, 1950, "Level 39", "Nether Wraith, Sorcerer, Ancient Blue / Green / Black Dragon",
            "(no new notable items)",
            "Ancient dragons."),
        new LevelInfo(40, 2000, "Level 40", "Emperor Lich, Ancient Red Dragon, Ancient Multi-Hued Dragon, Death Quasit",
            "potion of Invulnerability, potion of Restore Life Levels, *Destruction* scroll, Staff of Speed, ring of See Invisible",
            "The deepest native level of any ordinary creature (MAX_MONS_LEVEL = 40)."),
        new LevelInfo(50, 2500, "Level 50", "Evil Iggy or the Balrog: one of the two on every new level from here on",
            "Ring of Speed, Amulet of the Magi, potion of Gain Experience, Mass Genocide and Rune of Protection scrolls, Wand of Drain Life, Staff of *Destruction*",
            "Killing the Balrog wins at once; you may then retire, but the game cannot be saved."),
    };

    public static LevelInfo? ByDepth(int depth) => Levels.FirstOrDefault(l => l.Depth == depth);
    public static LevelInfo Town => Levels[0];
    public static LevelInfo BalrogLevel => Levels[^1];
}
