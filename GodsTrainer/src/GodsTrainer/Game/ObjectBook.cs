namespace GodsTrainer.Game;

/// <summary>
/// An object / item definition decoded from <c>OBJECTS.001</c> (131 × 48-byte records = 6,288 bytes,
/// copied at <c>0000:2CF7</c> into 132 × 10-byte runtime entries at <c>DGROUP:0x2A38</c>).
/// </summary>
public sealed record ObjectInfo(
    short Id,
    string Name,
    string Category,
    int Price,
    string Notes)
{
    public string DisplayLabel => Id < 0
        ? "(-1) Empty"
        : Price > 0
            ? $"[0x{Id:X2} / {Id}] {Name} ({Category}, {Price:N0} Gold)"
            : $"[0x{Id:X2} / {Id}] {Name} ({Category})";
}

/// <summary>
/// Catalogue of all named items, keys, potions, weapons, familiars, and treasures from <c>OBJECTS.001</c>
/// (<c>0..130</c>, 48 bytes per record: <c>+0x00</c> sprite ID, <c>+0x04</c> type, <c>+0x06</c> value/price,
/// <c>+0x08</c> primary name, <c>+0x18</c> secondary description), plus the <c>-1</c> empty sentinel for carried inventory slots.
/// </summary>
public static class ObjectBook
{
    /// <summary>All named objects from <c>OBJECTS.001</c> with their exact 0-based record IDs and Atari ST BE values/prices.</summary>
    public static readonly IReadOnlyList<ObjectInfo> All = new ObjectInfo[]
    {
        new(0x00, "Health Potion (Small)",             "Potion / Heal",      4000, "Restores energy (1 heart bar)."),
        new(0x01, "Ceramic Pot (Blue Stripe)",         "Quest Item",            0, "Puzzle vessel with blue stripe."),
        new(0x02, "Power Potion (Standard)",           "Upgrade",            6000, "Increases equipped weapon power tier."),
        new(0x03, "Power Potion (Large)",              "Upgrade",           12000, "Significantly increases equipped weapon power tier."),
        new(0x04, "Flask",                             "Quest Item",            0, "Alchemical puzzle flask."),
        new(0x05, "Bag of Gold (Large)",               "Treasure",            720, "Awards 720 Gold (also spawned by Speed Bonuses)."),
        new(0x06, "Water Chrystal",                    "Treasure / Gem",     1800, "High-value crystal worth 1,800 Gold."),
        new(0x07, "Fire Chrystal",                     "Treasure / Gem",     2250, "High-value crystal worth 2,250 Gold."),
        new(0x08, "Pile of Coins",                     "Treasure",              4, "Small coin pile."),
        new(0x09, "Bag of Gold (Small)",               "Treasure",            360, "Awards 360 Gold."),
        new(0x0A, "Diamond",                           "Treasure / Gem",     1250, "Gem worth 1,250 Gold."),
        new(0x0B, "Chrystal",                          "Treasure / Gem",      135, "Small crystal worth 135 Gold."),
        new(0x0C, "Treasure Chest (Gold #1)",          "Chest",              1800, "Gold treasure chest (unlocked by gold chest key or lever)."),
        new(0x0D, "Treasure Chest (Gold #2)",          "Chest",              1800, "Gold treasure chest."),
        new(0x0E, "Treasure Chest (Steel #1)",         "Chest",               800, "Steel treasure chest."),
        new(0x0F, "Treasure Chest (Steel #2)",         "Chest",               800, "Steel treasure chest."),
        new(0x10, "Treasure Chest (Iron #1)",          "Chest",              1200, "Iron treasure chest."),
        new(0x11, "Treasure Chest (Iron #2)",          "Chest",              1200, "Iron treasure chest."),
        new(0x12, "Door Key",                          "Key",                   0, "Opens locked doors (e.g. Level 1 rampart passage at 8,26)."),
        new(0x13, "Treasure Room Key",                 "Key",                   0, "Unlocks the Treasure Room door at (6,32) and wall at (36,52)."),
        new(0x14, "Crypt / World Key",                 "Quest Key",             0, "Unlocks the Crypt / World exit door."),
        new(0x15, "Chest Key (Gold)",                  "Key",                   0, "Unlocks a Gold Treasure Chest."),
        new(0x16, "Chest Key (Steel)",                 "Key",                   0, "Unlocks a Steel Treasure Chest."),
        new(0x17, "Chest Key (Iron)",                  "Key",                   0, "Unlocks an Iron Treasure Chest."),
        new(0x18, "Lever (Off)",                       "Switch",                0, "Wall lever in OFF position."),
        new(0x19, "Lever (On)",                        "Switch",                0, "Wall lever in ON position."),
        new(0x1A, "Switch (Off)",                      "Switch",                0, "Wall switch in OFF position."),
        new(0x1B, "Switch (On)",                       "Switch",                0, "Wall switch in ON position."),
        new(0x1C, "Gold Chalice",                      "Quest / Relic",         0, "Golden ritual chalice."),
        new(0x1D, "Iron Chalice",                      "Quest / Relic",         0, "Iron ritual chalice."),
        new(0x1E, "Steel Chalice",                     "Quest / Relic",         0, "Steel ritual chalice."),
        new(0x1F, "Gold Bowl",                         "Quest / Relic",         0, "Golden ritual bowl."),
        new(0x20, "Iron Bowl",                         "Quest / Relic",         0, "Iron ritual bowl."),
        new(0x21, "Steel Bowl",                        "Quest / Relic",         0, "Steel ritual bowl."),
        new(0x22, "Jewel",                             "Treasure / Gem",      240, "Gemstone worth 240 Gold."),
        new(0x23, "Health Potion (Full)",              "Potion / Heal",      8000, "Restores full energy (all 3 hearts / 24 HP)."),
        new(0x24, "Starburst",                         "Special Weapon",    10000, "Fires a ring of projectiles in all directions."),
        new(0x25, "Shield (Damage Reduction)",         "Defensive",         20000, "Halves incoming enemy and hazard damage."),
        new(0x26, "Shield (Invulnerability)",          "Defensive",          5000, "Grants temporary flashing invulnerability (DGROUP:0x014A)."),
        new(0x27, "Familiar",                          "Companion",         30000, "Summons the automated flying Familiar companion."),
        new(0x28, "Magic Wings",                       "Companion Upgrade",  5000, "Upgrades the Familiar's movement speed and agility."),
        new(0x29, "Power Claws",                       "Companion Upgrade", 10000, "Upgrades the Familiar's attack power."),
        new(0x2A, "Extra Life",                        "Special",           10000, "Adds +1 Life (DGROUP:0x0206)."),
        new(0x2B, "Magic Potion (Slows Monsters)",     "Potion",                0, "Temporarily slows down enemies in the area."),
        new(0x2C, "Magic Potion (Freezes Aliens)",     "Potion",                0, "Temporarily freezes monsters in place."),
        new(0x2D, "Potion (Attracts Monsters)",        "Quest / Potion",        0, "Lures monsters (and unlocks Trapdoor at 88,56 + Clever Bonus at 90,53)."),
        new(0x2E, "Potion (Distracts Monsters)",       "Quest / Potion",        0, "Repels or distracts nearby enemies."),
        new(0x2F, "Magic Potion (Giant Jump)",         "Potion",                0, "Temporarily boosts Hercules' jump height for high secret ledges."),
        new(0x30, "Piece of Urn",                      "Quest Item",            0, "Fragment of a composite puzzle urn."),
        new(0x32, "Spike",                             "Hazard",                0, "Floor or wall spike trap."),
        new(0x33, "Weapon Arc (Standard)",             "Weapon Firing",      1000, "Sets projectile spread to balanced normal arc."),
        new(0x34, "Weapon Arc (Intense)",              "Weapon Firing",      1000, "Narrows projectile spread for concentrated boss damage."),
        new(0x35, "Weapon Arc (Wide)",                 "Weapon Firing",      1000, "Widens projectile spread for crowd control."),
        new(0x36, "Teleport Stone",                    "Quest Item",            0, "Activates a dormant teleporter."),
        new(0x45, "Tablet (Reveals Clues)",            "Hint / Scroll",       500, "Displays a riddle or puzzle hint on the bottom message bar."),
        new(0x46, "Food (Chicken Leg)",                "Food / Heal",         650, "Restores energy."),
        new(0x47, "Food (Loaf of Bread)",              "Food / Heal",        1300, "Restores energy."),
        new(0x48, "Food (Fruit / Apple)",              "Food / Heal",        1000, "Restores energy."),
        new(0x4A, "Funeral Urn (Contains Ashes)",      "Quest Relic",           0, "One of the three Crypt relics; also unlocks Trapdoor at (76,55)."),
        new(0x4B, "Wine Jug",                          "Quest Item",            0, "Vessel used in temple weight/alchemical puzzles."),
        new(0x4C, "Ceramic Pot (3 Lives Bonus)",       "Secret Relic",      30000, "Carrying to (26..28, 16..17) spawns three Extra Lives!"),
        new(0x4D, "Ceramic Pot (Crypt Key Trigger)",   "Quest Relic",           0, "Carrying to Zone #96 spawns the Crypt Key at (123,57)."),
        new(0x4E, "Gold Mask",                         "Treasure",           1440, "Ancient golden mask worth 1,440 Gold."),
        new(0x4F, "Necklace",                          "Treasure",            900, "Jeweled necklace worth 900 Gold."),
        new(0x50, "Gold Plate",                        "Treasure",            720, "Golden platter worth 720 Gold."),
        new(0x53, "Shop Potion",                       "Special",               0, "Summons the Trader / Shopkeeper immediately."),
        new(0x54, "Piece of Globe",                    "Quest Item",            0, "Fragment of the temple globe."),
        new(0x55, "Jar of Herbs",                      "Quest Item",            0, "Alchemical ingredient."),
        new(0x56, "The King's Skull",                  "Quest Relic",           0, "Second of the three Crypt relics required for Teleport Key #129."),
        new(0x57, "Piece of Mosaic (#1)",              "Quest Item",            0, "First quadrant of the temple mosaic."),
        new(0x58, "Piece of Mosaic (#2)",              "Quest Item",            0, "Second quadrant of the temple mosaic."),
        new(0x59, "Piece of Mosaic (#3)",              "Quest Item",            0, "Third quadrant of the temple mosaic."),
        new(0x5A, "Piece of Mosaic (#4)",              "Quest Item",            0, "Fourth quadrant of the temple mosaic."),
        new(0x5B, "Gold Cross",                        "Quest Relic",           0, "Third of the three Crypt relics required for Teleport Key #129."),
        new(0x5C, "Candle",                            "Quest Item",            0, "Sanctuary candle."),
        new(0x5D, "Gold Bowl (#2)",                    "Quest Item",            0, "Golden offering bowl."),
        new(0x5E, "Oil Lamp",                          "Quest Item",            0, "Temple oil lamp."),
        new(0x62, "Pestle + Mortar",                   "Quest Item",            0, "Apothecary grinding tool."),
        new(0x63, "Jug",                               "Quest Item",            0, "Earthenware jug."),
        new(0x64, "Lamp",                              "Quest Item",            0, "Sanctuary lamp."),
        new(0x65, "Gold Bowl (#3)",                    "Quest Item",            0, "Golden ritual bowl."),
        new(0x6D, "Magical Gem",                       "Quest Relic",           0, "World guardian / pedestal gem."),
        new(0x6E, "Treasure Chest (Quest)",            "Quest Item",            0, "Portable chest container."),
        new(0x7C, "Fire Gem",                          "Quest Gem",             0, "Elemental Fire Gem."),
        new(0x7D, "Water Gem",                         "Quest Gem",             0, "Elemental Water Gem."),
        new(0x7E, "Ice Gem",                           "Quest Gem",             0, "Elemental Ice Gem."),
        new(0x7F, "Teleport Key (Trap Door)",          "Key",                   0, "With Lever #7 at (27,21), opens Teleport Portal at (26,22) -> (89,58)."),
        new(0x80, "Armoury Key (General)",             "Key",                   0, "With Lever #5 at (15,50), opens Teleport Portal at (14,51) -> (120,58)."),
        new(0x81, "Teleport Key (Crypt)",              "Key",                   0, "With Lever #6 at (17,16), opens Teleport Portal at (16,17) -> (111,58)."),
    };

    /// <summary>
    /// Full 132-option list (<c>-1</c> Empty plus IDs <c>0..130</c>) for carried inventory slot combo boxes.
    /// Any ID not explicitly named in <see cref="All"/> is still selectable by its exact numeric ID so
    /// level-specific keys/levers never get lost.
    /// </summary>
    public static readonly IReadOnlyList<ObjectInfo> SlotOptions = BuildSlotOptions();

    private static IReadOnlyList<ObjectInfo> BuildSlotOptions()
    {
        var byId = All.ToDictionary(o => o.Id);
        var list = new List<ObjectInfo>(132)
        {
            new(-1, "Empty", "None", 0, "Empty carried inventory slot.")
        };

        for (short id = 0; id <= 130; id++)
        {
            if (byId.TryGetValue(id, out var known))
                list.Add(known);
            else
                list.Add(new ObjectInfo(id, $"Stage Object #{id}", "Stage / Trigger Item", 0, $"OBJECTS.001 record #{id} (0x{id:X2})."));
        }

        return list;
    }

    /// <summary>Returns a human-readable name for an inventory object ID (<c>-1</c> = Empty).</summary>
    public static string Name(short id)
    {
        if (id < 0) return "Empty";
        var hit = All.FirstOrDefault(o => o.Id == id);
        return hit != null ? hit.Name : $"Object #{id} (0x{id:X2})";
    }
}
