namespace GodsTrainer.Game;

/// <summary>
/// A weapon definition decoded from <c>WEAPONS.001</c> (11 × 80-byte records = 880 bytes,
/// loaded into <c>DGROUP:0xE29C</c> at <c>0000:2D92..2DA7</c>).
/// </summary>
public sealed record WeaponInfo(
    short Id,
    string Name,
    string Subtitle,
    int BasePower,
    int Beams,
    int Price,
    string Notes)
{
    public string DisplayLabel => Id < 0 ? "(-1) Empty" : $"[{Id}] {Name} (Power {BasePower}×{Beams}, {Price:N0} Gold)";
}

/// <summary>
/// Catalogue of all 11 weapons in <c>WEAPONS.001</c> (<c>0..10</c>) plus the <c>-1</c> empty sentinel.
///
/// <para>On disk, <c>WEAPONS.001</c> is stored in Atari ST big-endian byte order:
/// <c>+0x06</c> base power (<c>uint16</c>), <c>+0x08</c> current power (<c>uint16</c>),
/// <c>+0x0A</c> beam count (<c>uint16</c>), <c>+0x20..+0x33</c> 20-byte ASCII name,
/// <c>+0x34..+0x47</c> 20-byte ASCII description, and <c>+0x4A</c> shop price (<c>uint16</c> BE).
/// At runtime (<c>0000:2D92..2DA7</c>), <c>GAME.EXE</c> byte-swaps the first 16 words (<c>+0x00..+0x1F</c>)
/// to little-endian while leaving <c>+0x4A</c> big-endian.</para>
/// </summary>
public static class WeaponBook
{
    /// <summary>The 11 weapons (<c>0..10</c>) in exact <c>WEAPONS.001</c> index order.</summary>
    public static readonly IReadOnlyList<WeaponInfo> All = new WeaponInfo[]
    {
        new(0,  "Knife",          "Throwing Knife",          1,  3,  2500, "Starting throwing knife; up to 3 active blades on screen."),
        new(1,  "Time Bomb",      "Goes Bang",              20,  1, 20000, "Bounces along floors and explodes after a short fuse; great for pits and lower ledges."),
        new(2,  "Fireball",       "Magical Projectile",      5,  3, 12500, "High-damage magical fireballs with wide coverage."),
        new(3,  "Flame",          "Refugee from Xenon II",   4,  1,    45, "Short-range searing flame jet (a nod to Xenon 2: Megablast); melts bosses up close."),
        new(4,  "Lightning Bolt", "2 Beams",                25,  1, 30000, "Twin rapid bolts with fast projectile velocity and the highest single-hit power (25)."),
        new(5,  "Throwing Star",  "Used by Japanese",        2,  3, 20000, "Fires a 3-way spread of shurikens; clears swarms of small flyers."),
        new(6,  "Spear",          "Standard Weapon",         6,  3, 17500, "Upgraded linear projectile with 6× base power."),
        new(7,  "Axe",            "Throwing Axe",            4,  1, 10000, "Heavy throwing axe with strong single-hit stopping power."),
        new(8,  "Hunter",         "Homing Missile",          5,  1, 15000, "Seeks out nearby enemies automatically; ideal for vertical shafts and ceiling traps."),
        new(9,  "Magic Axe",      "Through Walls",           3,  1, 10000, "Penetrates solid walls and shields without stopping."),
        new(10, "Mace",           "Standard Weapon",         3,  3,  7500, "Reliable mid-tier bludgeon between the Knife and Spear."),
    };

    /// <summary>Options for weapon-slot combo boxes, starting with <c>-1</c> (Empty).</summary>
    public static readonly IReadOnlyList<WeaponInfo> SlotOptions =
        new[] { new WeaponInfo(-1, "Empty", "No Weapon", 0, 0, 0, "Empty weapon slot.") }
        .Concat(All)
        .ToArray();

    /// <summary>Returns the weapon name for <paramref name="id"/> (<c>-1</c> = Empty).</summary>
    public static string Name(short id)
    {
        if (id < 0) return "Empty";
        return id < All.Count ? All[id].Name : $"Weapon #{id}";
    }
}
