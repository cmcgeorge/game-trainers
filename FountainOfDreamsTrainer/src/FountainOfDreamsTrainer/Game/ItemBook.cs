namespace FountainOfDreamsTrainer.Game;

/// <summary>
/// A Fountain of Dreams item: its id (the byte stored in an inventory slot), the game's own
/// name for it, a grouping for the reference tab, and the two type bytes the game's item table
/// carries for it.
/// </summary>
/// <param name="Id">Item id: the index into the <c>GLOBALS</c> item table.</param>
/// <param name="Name">The name exactly as <c>GLOBALS</c> spells it.</param>
/// <param name="Category">Reference-tab grouping. Curated by the trainer, not stored by the game.</param>
/// <param name="TypeCode">
/// <c>GLOBALS</c> record byte +20: 0xC1 weapon, 0xC2 body suit, 0xC6 vest, 0xCA headgear,
/// 0xC4 liquor, 0xC8 Healing Water, 0xDC faction token, 0xC0 anything else.
/// </param>
/// <param name="TypeParam">
/// <c>GLOBALS</c> record byte +21: the <c>WEAPONS</c> entry for a weapon (0xC1), the armour
/// class for armour (0xC2/0xC6/0xCA), the faction for a token (0xDC), otherwise 0.
/// </param>
public sealed record ItemInfo(int Id, string Name, string Category, int TypeCode, int TypeParam,
    string Description = "")
{
    public string Label => $"{Id}  {Name}";
}

/// <summary>
/// The Fountain of Dreams item table, in the game's own id order.
///
/// [Static] Transcribed from the shipped <c>GLOBALS</c> file (2,874 bytes): a word at file offset
/// 0x28 gives the count (118), and 118 records of 24 bytes follow from 0x2A — a 20-byte
/// NUL-padded name, the type byte, the type parameter, and two bytes the trainer does not use.
/// <c>KEH.EXE</c> addresses the same table the same way: it multiplies an inventory slot's item
/// byte by 0x18 and adds it to the loaded <c>GLOBALS</c> buffer plus 0x2A (unpacked image
/// 0x0838, 0x145C, 0x1F27 and others). Id 0 is the table's "Null Item" placeholder. The
/// shipped <c>DISK1</c> save decodes through this table to each character's sensible starting
/// kit (a handgun with matching clips, a blade, armour and a canteen). The armour class in
/// <see cref="ItemInfo.TypeParam"/> matches the manual's armour table for every armour the
/// manual lists except the Kevlar Suit (manual AC 4, data AC 5).
/// </summary>
public static class ItemBook
{
    /// <summary>Number of records in <c>GLOBALS</c> (the word at file offset 0x28).</summary>
    public const int Count = 118;

    /// <summary>The empty-slot marker the character-creation program writes into unused slots.</summary>
    public static readonly ItemInfo Empty = new(0xFF, "(empty)", "", 0, 0);

    /// <summary>Every <c>GLOBALS</c> record; <c>Items[i].Id == i</c>.</summary>
    public static readonly IReadOnlyList<ItemInfo> Items = new ItemInfo[]
    {
        new(0,   "Null Item",            "Placeholder",        0x20, 0),
        new(1,   "Dollars",              "Money",              0xC0, 0),
        new(2,   ".22 Handgun",          "Handgun",            0xC1, 0, "Weapon; WEAPONS entry 0."),
        new(3,   ".45 Colt Pistol",      "Handgun",            0xC1, 1, "Weapon; WEAPONS entry 1."),
        new(4,   "9mm Browning Pistol",  "Handgun",            0xC1, 2, "Weapon; WEAPONS entry 2."),
        new(5,   "Ochoa's Rifle",        "Long gun",           0xC1, 3, "Weapon; WEAPONS entry 3."),
        new(6,   "Elephant Gun",         "Long gun",           0xC1, 4, "Weapon; WEAPONS entry 4."),
        new(7,   "Shotgun",              "Long gun",           0xC1, 5, "Weapon; WEAPONS entry 5."),
        new(8,   "Uzi",                  "Automatic weapon",   0xC1, 6, "Weapon; WEAPONS entry 6."),
        new(9,   "Clown MegaUzi",        "Automatic weapon",   0xC1, 7, "Weapon; WEAPONS entry 7."),
        new(10,  "Clown Mega Uzi",       "Automatic weapon",   0xC1, 8, "Weapon; WEAPONS entry 8."),
        new(11,  "AK-47 Assault Rifle",  "Automatic weapon",   0xC1, 9, "Weapon; WEAPONS entry 9."),
        new(12,  ".22 Clip",             "Ammunition",         0xC0, 0),
        new(13,  ".38 Clip",             "Ammunition",         0xC0, 0),
        new(14,  ".45 Clip (7)",         "Ammunition",         0xC0, 0),
        new(15,  ".45 Clip (30)",        "Ammunition",         0xC0, 0),
        new(16,  ".50 Clip",             "Ammunition",         0xC0, 0),
        new(17,  "5.56mm Clip (20)",     "Ammunition",         0xC0, 0),
        new(18,  "5.56mm Clip (30)",     "Ammunition",         0xC0, 0),
        new(19,  "7.62mm Clip (5)",      "Ammunition",         0xC0, 0),
        new(20,  "7.62mm Clip (18)",     "Ammunition",         0xC0, 0),
        new(21,  "7.62mm Clip (30)",     "Ammunition",         0xC0, 0),
        new(22,  "9mm Clip (13)",        "Ammunition",         0xC0, 0),
        new(23,  "9mm Clip (30)",        "Ammunition",         0xC0, 0),
        new(24,  "9mm Clip (40)",        "Ammunition",         0xC0, 0),
        new(25,  "Shotgun Shells",       "Ammunition",         0xC0, 0),
        new(26,  "Grenade",              "Explosive",          0xC1, 10, "Weapon; WEAPONS entry 10."),
        new(27,  "Plastic Explosives",   "Explosive",          0xC1, 11, "Weapon; WEAPONS entry 11."),
        new(28,  "TNT",                  "Explosive",          0xC1, 12, "Weapon; WEAPONS entry 12."),
        new(29,  "Gas Balloons",         "Gear",               0xC0, 0),
        new(30,  "Flamethrower",         "Special weapon",     0xC1, 13, "Weapon; WEAPONS entry 13."),
        new(31,  "Napalm Cannister",     "Ammunition",         0xC0, 0),
        new(32,  "Machete",              "Melee weapon",       0xC1, 14, "Weapon; WEAPONS entry 14."),
        new(33,  "Meat Cleaver",         "Melee weapon",       0xC1, 15, "Weapon; WEAPONS entry 15."),
        new(34,  "Carving Knife",        "Melee weapon",       0xC1, 16, "Weapon; WEAPONS entry 16."),
        new(35,  "Cane Knife",           "Melee weapon",       0xC1, 17, "Weapon; WEAPONS entry 17."),
        new(36,  "Scalpel",              "Melee weapon",       0xC1, 18, "Weapon; WEAPONS entry 18."),
        new(37,  "Pool Cue",             "Melee weapon",       0xC1, 19, "Weapon; WEAPONS entry 19."),
        new(38,  "Garcia Sunday Vest",   "Armour",             0xC6, 2, "Vest; AC 2."),
        new(39,  "Shagreen Vest",        "Armour",             0xC6, 2, "Vest; AC 2."),
        new(40,  "Shagreen suit",        "Armour",             0xC2, 3, "Body suit; AC 3."),
        new(41,  "Leather Vest",         "Armour",             0xC6, 1, "Vest; AC 1."),
        new(42,  "Leather Suit",         "Armour",             0xC2, 2, "Body suit; AC 2."),
        new(43,  "Flak Vest",            "Armour",             0xC6, 3, "Vest; AC 3."),
        new(44,  "Flak Suit",            "Armour",             0xC2, 4, "Body suit; AC 4."),
        new(45,  "Rad Suit",             "Armour",             0xC2, 5, "Body suit; AC 5."),
        new(46,  "Obeah Necklace",       "Armour",             0xCA, 1, "Headgear; AC 1."),
        new(47,  "Kevlar Vest",          "Armour",             0xC6, 4, "Vest; AC 4."),
        new(48,  "Kevlar Suit",          "Armour",             0xC2, 5, "Body suit; AC 5."),
        new(49,  "Leather Cap",          "Armour",             0xCA, 1, "Headgear; AC 1."),
        new(50,  "Riot Helmet",          "Armour",             0xCA, 2, "Headgear; AC 2."),
        new(51,  "Kevlar Derby",         "Armour",             0xCA, 2, "Headgear; AC 2."),
        new(52,  "Flo's Chapeau",        "Armour",             0xCA, 3, "Headgear; AC 3."),
        new(53,  "Strongbox Key",        "Key",                0xC0, 0),
        new(54,  "Jewelry",              "Valuable",           0xC0, 0),
        new(55,  "Canteen",              "Water & containers", 0xC0, 0),
        new(56,  "Canteen, Sea Water",   "Water & containers", 0xC0, 0),
        new(57,  "Empty Canteen",        "Water & containers", 0xC0, 0),
        new(58,  "Vial of Sea Water",    "Water & containers", 0xC0, 0),
        new(59,  "Empty Vial",           "Water & containers", 0xC0, 0),
        new(60,  "DeSoto Rum",           "Liquor",             0xC4, 0, "Liquor."),
        new(61,  "DeSoto's XXX Finest",  "Liquor",             0xC4, 0, "Liquor."),
        new(62,  "Chateau Pierrot",      "Liquor",             0xC4, 0, "Liquor."),
        new(63,  "Empty Bottle",         "Water & containers", 0xC0, 0),
        new(64,  "Bottle of Sea Water",  "Water & containers", 0xC0, 0),
        new(65,  "Broken Bottle",        "Gear",               0xC0, 0),
        new(66,  "Brewhoe Nostrum",      "Medicine & tonics",  0xC0, 0),
        new(67,  "Voodoo Tonic",         "Medicine & tonics",  0xC0, 0),
        new(68,  "Voodoo Elixir",        "Medicine & tonics",  0xC0, 0),
        new(69,  "Voodoo Cologne",       "Medicine & tonics",  0xC0, 0),
        new(70,  "Guard's Journal",      "Document",           0xC0, 0),
        new(71,  "Imelda's Letters",     "Document",           0xC0, 0),
        new(72,  "Mario's Diary",        "Document",           0xC0, 0),
        new(73,  "DeSoto Vault Key",     "Key",                0xC0, 0),
        new(74,  "Clown Master Key",     "Key",                0xC0, 0),
        new(75,  "Red Key",              "Key",                0xC0, 0),
        new(76,  "Black Key",            "Key",                0xC0, 0),
        new(77,  "Garcia's Key",         "Key",                0xC0, 0),
        new(78,  "Van Gogh painting",    "Valuable",           0xC0, 0),
        new(79,  "Pollack painting",     "Valuable",           0xC0, 0),
        new(80,  "Ojnab painting",       "Valuable",           0xC0, 0),
        new(81,  "Velvet Elvis",         "Valuable",           0xC0, 0),
        new(82,  "Bust of Beethoven",    "Valuable",           0xC0, 0),
        new(83,  "Mutant Badge",         "Faction token",      0xDC, 0, "Faction token 0."),
        new(84,  "Clown Make up",        "Gear",               0xC0, 0),
        new(85,  "Silverware",           "Valuable",           0xC0, 0),
        new(86,  "Spark Plug",           "Gear",               0xC0, 0),
        new(87,  "Bandage",              "Medicine & tonics",  0xC0, 0),
        new(88,  "50' Rope",             "Gear",               0xC0, 0),
        new(89,  ".38 Police Special",   "Handgun",            0xC1, 20, "Weapon; WEAPONS entry 20."),
        new(90,  "Remington 700 Rifle",  "Long gun",           0xC1, 21, "Weapon; WEAPONS entry 21."),
        new(91,  "M16A1 Assault Rifle",  "Automatic weapon",   0xC1, 22, "Weapon; WEAPONS entry 22."),
        new(92,  "MAC10",                "Automatic weapon",   0xC1, 23, "Weapon; WEAPONS entry 23."),
        new(93,  "Shovel",               "Gear",               0xC0, 0),
        new(94,  "Mechanic Toolkit",     "Gear",               0xC0, 0),
        new(95,  "Electronics Tools",    "Gear",               0xC0, 0),
        new(96,  "Obeah Talisman",       "Faction token",      0xDC, 0, "Faction token 0."),
        new(97,  "DeSoto Amulet",        "Faction token",      0xDC, 0, "Faction token 0."),
        new(98,  "Miami PD Badge",       "Faction token",      0xDC, 0, "Faction token 0."),
        new(99,  "Vial, Healing Water",  "Water & containers", 0xC8, 0, "Healing Water."),
        new(100, "Vial, Sea Water",      "Water & containers", 0xC0, 0),
        new(101, "Vial, alcohol",        "Water & containers", 0xC0, 0),
        new(102, "Canteen, Heal Water",  "Water & containers", 0xC8, 0, "Healing Water."),
        new(103, "Canteen, alcohol",     "Water & containers", 0xC0, 0),
        new(104, "Bottle, Heal Water",   "Water & containers", 0xC8, 0, "Healing Water."),
        new(105, "Bottle of alcohol",    "Water & containers", 0xC0, 0),
        new(106, "Bottle, blue tap",     "Water & containers", 0xC0, 0),
        new(107, "Bottle, green tap",    "Water & containers", 0xC0, 0),
        new(108, "Bottle, violet tap",   "Water & containers", 0xC8, 0, "Healing Water."),
        new(109, "Canteen, blue tap",    "Water & containers", 0xC0, 0),
        new(110, "Canteen, green tap",   "Water & containers", 0xC0, 0),
        new(111, "Canteen, violet tap",  "Water & containers", 0xC8, 0, "Healing Water."),
        new(112, "Vial, blue tap",       "Water & containers", 0xC0, 0),
        new(113, "Vial, green tap",      "Water & containers", 0xC0, 0),
        new(114, "Vial, violet tap",     "Water & containers", 0xC8, 0, "Healing Water."),
        new(115, "Imelda's brooch",      "Valuable",           0xC0, 0),
        new(116, "Personal Radio",       "Gear",               0xC0, 0),
        new(117, "Rubber Boots",         "Gear",               0xC0, 0),
    };

    public static string ItemName(int id) =>
        id == CharacterFormat.InventoryEmpty ? Empty.Name
        : id >= 0 && id < Items.Count ? Items[id].Name : $"Item #{id}";

    public static ItemInfo? Find(int id) =>
        id == CharacterFormat.InventoryEmpty ? Empty
        : id >= 0 && id < Items.Count ? Items[id] : null;
}
