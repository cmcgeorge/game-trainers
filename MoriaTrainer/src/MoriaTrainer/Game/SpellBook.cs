namespace MoriaTrainer.Game;

/// <summary>
/// One mage spell or priest prayer, transcribed from the UMoria 5.5.2 source: the name from
/// <c>player.c</c> <c>spell_names[]</c>, the level / mana / base failure from <c>player.c</c>
/// <c>magic_spell[class][index]</c>, the book from the spell-bit masks on the book items in
/// <c>treasure.c</c>, and the effect and damage from the <c>switch</c> in <c>magic.c</c> /
/// <c>prayer.c</c> (case = index + 1).
/// </summary>
public sealed record SpellInfo(
    int Index,           // 0..30: the slot in magic_spell[][] and the bit in the book's flags
    string Letter,       // in-book letter: 'a' + Index - (first spell index of the book), misc3.c print_spells
    string Name,         // spell_names[Index] (+31 for priest prayers)
    int MinLevel,        // slevel for a Mage (mage spells) or a Priest (prayers)
    int ManaCost,        // smana for that class
    int BaseFail,        // sfail: failure % before the level and INT/WIS adjustments (misc3.c spell_chance)
    string Realm,        // "Mage" or "Priest"
    string Book,         // the book that carries the spell (treasure.c, without the brackets)
    string Effect,
    string Damage = "",  // offensive spells: dice or fixed ball damage (magic.c / prayer.c)
    string OtherClasses = "") // other classes that can learn it, as "Class level/mana" (99 = never, omitted)
{
    public bool IsOffensive => !string.IsNullOrEmpty(Damage);
}

/// <summary>
/// The 31 mage spells and 31 priest prayers of UMoria 5.5.2 (<c>player.c</c> <c>spell_names[62]</c>).
/// Levels and mana are the Mage's and the Priest's; Rogues and Rangers use the mage list and Paladins the
/// prayer list at their own levels (see <see cref="SpellInfo.OtherClasses"/>). A spell's letter is its
/// position inside its book, so every book starts again at <c>a</c>; the letter of a spell does not move
/// when earlier spells in the book are unknown (<c>misc3.c</c> <c>get_spell</c>). There is no Word of
/// Recall spell — recall exists only as a scroll.
/// </summary>
public static class SpellBook
{
    /// <summary>Mage-realm books (<c>treasure.c</c> objects 318..321, sold in the Magic-User store).</summary>
    public static readonly IReadOnlyList<string> MageBooks = new[]
    {
        "Beginners-Magick", "Magick I", "Magick II", "The Mages' Guide to Power",
    };

    /// <summary>Priest-realm books (<c>treasure.c</c> objects 322..325, sold in the Temple).</summary>
    public static readonly IReadOnlyList<string> PriestBooks = new[]
    {
        "Beginners Handbook", "Words of Wisdom", "Chants and Blessings", "Exorcisms and Dispellings",
    };

    public static readonly IReadOnlyList<SpellInfo> MageSpells = new SpellInfo[]
    {
        new( 0, "a", "Magic Missile",  1,  1, 22, "Mage", "Beginners-Magick", "Bolt of magic missile.", "2d6", "Ranger 3/1"),
        new( 1, "b", "Detect Monsters",  1,  1, 23, "Mage", "Beginners-Magick", "Detects the visible monsters on the current screen panel.", "", "Rogue 5/1, Ranger 3/2"),
        new( 2, "c", "Phase Door",  1,  2, 24, "Mage", "Beginners-Magick", "Teleports you a short distance (range 10).", "", "Rogue 7/2, Ranger 3/2"),
        new( 3, "d", "Light Area",  1,  2, 26, "Mage", "Beginners-Magick", "Lights the room or area around you.", "", "Rogue 9/3, Ranger 5/3"),
        new( 4, "e", "Cure Light Wounds",  3,  3, 25, "Mage", "Beginners-Magick", "Heals 4d4 hit points.", "", "Rogue 11/4, Ranger 5/3"),
        new( 5, "f", "Find Hidden Traps/Doors",  3,  3, 25, "Mage", "Beginners-Magick", "Detects secret doors and traps on the screen panel.", "", "Rogue 13/5, Ranger 5/4"),
        new( 6, "g", "Stinking Cloud",  3,  3, 27, "Mage", "Beginners-Magick", "Ball of poison gas.", "12", "Ranger 7/5"),
        new( 7, "a", "Confusion",  3,  4, 30, "Mage", "Magick I", "Confuses one monster.", "", "Rogue 15/6, Ranger 7/6"),
        new( 8, "b", "Lightning Bolt",  5,  4, 30, "Mage", "Magick I", "Bolt of lightning.", "4d8", "Ranger 9/7"),
        new( 9, "c", "Trap/Door Destruction",  5,  5, 30, "Mage", "Magick I", "Destroys traps and doors adjacent to you.", "", "Rogue 17/7, Ranger 9/8"),
        new(10, "d", "Sleep I",  5,  5, 30, "Mage", "Magick I", "Puts one monster to sleep.", "", "Rogue 19/8, Ranger 11/8"),
        new(11, "e", "Cure Poison",  5,  5, 35, "Mage", "Magick I", "Cures poison.", "", "Rogue 21/9, Ranger 11/9"),
        new(12, "f", "Teleport Self",  7,  6, 35, "Mage", "Magick I", "Teleports you (range 5 x level).", "", "Ranger 13/10"),
        new(13, "g", "Remove Curse",  7,  6, 50, "Mage", "Magick I", "Removes curses from wielded and worn items.", "", "Rogue 23/10, Ranger 13/11"),
        new(14, "h", "Frost Bolt",  7,  6, 40, "Mage", "Magick I", "Bolt of frost.", "6d8", "Ranger 15/12"),
        new(15, "i", "Turn Stone to Mud",  9,  7, 44, "Mage", "Magick I", "Turns one wall to mud (hurts monsters vulnerable to rock remover).", "", "Ranger 15/13"),
        new(16, "a", "Create Food",  9,  7, 45, "Mage", "Magick II", "Creates a food item under you.", "", "Rogue 25/12, Ranger 17/17"),
        new(17, "b", "Recharge Item I",  9,  7, 75, "Mage", "Magick II", "Recharges a wand or staff (weak).", "", "Rogue 27/15, Ranger 17/17"),
        new(18, "c", "Sleep II",  9,  7, 45, "Mage", "Magick II", "Puts all adjacent monsters to sleep.", "", "Ranger 21/17"),
        new(19, "d", "Polymorph Other", 11,  7, 45, "Mage", "Magick II", "Polymorphs one monster.", "", "Ranger 21/19"),
        new(20, "e", "Identify", 11,  7, 99, "Mage", "Magick II", "Identifies one item.", "", "Rogue 29/18, Ranger 23/25"),
        new(21, "f", "Sleep III", 13,  7, 50, "Mage", "Magick II", "Puts all monsters in line of sight to sleep.", "", "Ranger 23/20"),
        new(22, "g", "Fire Bolt", 15,  9, 50, "Mage", "Magick II", "Bolt of fire.", "9d8", "Ranger 25/20"),
        new(23, "h", "Slow Monster", 17,  9, 50, "Mage", "Magick II", "Slows one monster.", "", "Ranger 25/21"),
        new(24, "a", "Frost Ball", 19, 12, 55, "Mage", "The Mages' Guide to Power", "Ball of frost.", "48", "Ranger 27/21"),
        new(25, "b", "Recharge Item II", 21, 12, 90, "Mage", "The Mages' Guide to Power", "Recharges a wand or staff (strong).", "", "Ranger 29/23"),
        new(26, "c", "Teleport Other", 23, 12, 60, "Mage", "The Mages' Guide to Power", "Teleports one monster away.", "", "Ranger 31/25"),
        new(27, "d", "Haste Self", 25, 12, 65, "Mage", "The Mages' Guide to Power", "Hastes you for 1d20 + level turns.", "", "Ranger 33/25"),
        new(28, "e", "Fire Ball", 29, 18, 65, "Mage", "The Mages' Guide to Power", "Ball of fire.", "72", "Ranger 35/25"),
        new(29, "f", "Word of Destruction", 33, 21, 80, "Mage", "The Mages' Guide to Power", "Destroys the dungeon within 15 squares and blinds you; a win creature caught in it is removed from the level, not killed.", "", "Ranger 37/30"),
        new(30, "g", "Genocide", 37, 25, 95, "Mage", "The Mages' Guide to Power", "Removes every monster of one symbol from the level (not win creatures).", "", ""),
    };

    public static readonly IReadOnlyList<SpellInfo> PriestPrayers = new SpellInfo[]
    {
        new( 0, "a", "Detect Evil",  1,  1, 10, "Priest", "Beginners Handbook", "Detects evil monsters on the screen panel.", "", "Paladin 1/1"),
        new( 1, "b", "Cure Light Wounds",  1,  2, 15, "Priest", "Beginners Handbook", "Heals 3d3 hit points.", "", "Paladin 2/2"),
        new( 2, "c", "Bless",  1,  2, 20, "Priest", "Beginners Handbook", "Blesses you for 1d12 + 12 turns.", "", "Paladin 3/3"),
        new( 3, "d", "Remove Fear",  1,  2, 25, "Priest", "Beginners Handbook", "Removes fear.", "", "Paladin 5/3"),
        new( 4, "e", "Call Light",  3,  2, 25, "Priest", "Beginners Handbook", "Lights the room or area around you.", "", "Paladin 5/4"),
        new( 5, "f", "Find Traps",  3,  3, 27, "Priest", "Beginners Handbook", "Detects traps on the screen panel.", "", "Paladin 7/5"),
        new( 6, "g", "Detect Doors/Stairs",  3,  3, 27, "Priest", "Beginners Handbook", "Detects secret doors on the screen panel.", "", "Paladin 7/5"),
        new( 7, "h", "Slow Poison",  3,  3, 28, "Priest", "Beginners Handbook", "Halves the poison counter.", "", "Paladin 9/7"),
        new( 8, "a", "Blind Creature",  5,  4, 29, "Priest", "Words of Wisdom", "Confuses one monster (prayer.c calls confuse_monster).", "", "Paladin 9/7"),
        new( 9, "b", "Portal",  5,  4, 30, "Priest", "Words of Wisdom", "Teleports you (range 3 x level).", "", "Paladin 9/8"),
        new(10, "c", "Cure Medium Wounds",  5,  4, 32, "Priest", "Words of Wisdom", "Heals 4d4 hit points.", "", "Paladin 11/9"),
        new(11, "d", "Chant",  5,  5, 34, "Priest", "Words of Wisdom", "Blesses you for 1d24 + 24 turns.", "", "Paladin 11/10"),
        new(12, "e", "Sanctuary",  7,  5, 36, "Priest", "Words of Wisdom", "Puts all adjacent monsters to sleep.", "", "Paladin 11/10"),
        new(13, "f", "Create Food",  7,  5, 38, "Priest", "Words of Wisdom", "Creates a food item under you.", "", "Paladin 13/10"),
        new(14, "g", "Remove Curse",  7,  6, 38, "Priest", "Words of Wisdom", "Removes curses from wielded and worn items.", "", "Paladin 13/11"),
        new(15, "h", "Resist Heat and Cold",  7,  7, 38, "Priest", "Words of Wisdom", "Resist fire and cold for 1d10 + 10 turns each.", "", "Paladin 15/13"),
        new(16, "a", "Neutralize Poison",  9,  6, 38, "Priest", "Chants and Blessings", "Cures poison.", "", "Paladin 15/15"),
        new(17, "b", "Orb of Draining",  9,  7, 38, "Priest", "Chants and Blessings", "Ball of holy force; double damage to evil monsters.", "3d6+level", "Paladin 17/15"),
        new(18, "c", "Cure Serious Wounds",  9,  7, 40, "Priest", "Chants and Blessings", "Heals 8d4 hit points.", "", "Paladin 17/15"),
        new(19, "d", "Sense Invisible", 11,  8, 42, "Priest", "Chants and Blessings", "See invisible for 1d24 + 24 turns.", "", "Paladin 19/15"),
        new(20, "e", "Protection from Evil", 11,  8, 42, "Priest", "Chants and Blessings", "Protection from evil for 1d25 + 3 x level turns.", "", "Paladin 19/15"),
        new(21, "f", "Earthquake", 11,  9, 55, "Priest", "Chants and Blessings", "Earthquake within 8 squares of you.", "", "Paladin 21/17"),
        new(22, "g", "Sense Surroundings", 13, 10, 45, "Priest", "Chants and Blessings", "Maps the area around the screen panel.", "", "Paladin 23/17"),
        new(23, "h", "Cure Critical Wounds", 13, 11, 45, "Priest", "Chants and Blessings", "Heals 16d4 hit points.", "", "Paladin 25/20"),
        new(24, "i", "Turn Undead", 15, 12, 50, "Priest", "Chants and Blessings", "Undead in line of sight flee (always if below your level + 1, else 1 in 5).", "", "Paladin 27/21"),
        new(25, "a", "Prayer", 15, 14, 50, "Priest", "Exorcisms and Dispellings", "Blesses you for 1d48 + 48 turns.", "", "Paladin 29/22"),
        new(26, "b", "Dispel Undead", 17, 14, 55, "Priest", "Exorcisms and Dispellings", "Each undead in line of sight takes 1..3 x level damage.", "1..3x level", "Paladin 31/24"),
        new(27, "c", "Heal", 21, 16, 60, "Priest", "Exorcisms and Dispellings", "Heals 200 hit points.", "", "Paladin 33/28"),
        new(28, "d", "Dispel Evil", 25, 20, 70, "Priest", "Exorcisms and Dispellings", "Each evil monster in line of sight takes 1..3 x level damage.", "1..3x level", "Paladin 35/32"),
        new(29, "e", "Glyph of Warding", 33, 24, 90, "Priest", "Exorcisms and Dispellings", "Draws a glyph of warding under you.", "", "Paladin 37/36"),
        new(30, "f", "Holy Word", 39, 32, 80, "Priest", "Exorcisms and Dispellings", "Heals 1000 HP, cures fear and poison, restores all stats, dispels evil (1..4 x level), turns undead, and gives 3 turns of invulnerability.", "1..4x level", "Paladin 39/38"),
    };

    public static IEnumerable<SpellInfo> All => MageSpells.Concat(PriestPrayers);
}
