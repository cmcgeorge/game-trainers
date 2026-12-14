namespace MagicPocketsTrainer.Game;

/// <summary>A pocket special item or power-up code in <c>Magic Pockets</c>.</summary>
/// <param name="Code">Value stored at <see cref="PocketsFormat.OffPocketItem"/> (<c>DGROUP:0x8C03</c>).</param>
/// <param name="Name">Display name.</param>
/// <param name="Effect">In-game effect when activated or held.</param>
public readonly record struct PocketItemInfo(byte Code, string Name, string Effect);

/// <summary>A suit / vehicle transformation mode in <c>Magic Pockets</c>.</summary>
/// <param name="Code">Value stored at <see cref="PocketsFormat.OffSuitState"/> (<c>DGROUP:0x8B98</c>).</param>
/// <param name="Name">Display name.</param>
/// <param name="Description">How the mode modifies movement and attacks.</param>
public readonly record struct SuitModeInfo(byte Code, string Name, string Description);

/// <summary>A world and its primary weapon in <c>Magic Pockets</c>.</summary>
/// <param name="WorldId">1-based world number (<c>1..4</c>).</param>
/// <param name="Name">World name.</param>
/// <param name="Weapon">World-specific projectile weapon.</param>
/// <param name="TrapEffect">Effect of a fully charged whirlwind shot on trapped enemies.</param>
/// <param name="Vehicle">World vehicle / suit power-up.</param>
public readonly record struct WorldInfo(int WorldId, string Name, string Weapon, string TrapEffect, string Vehicle);

/// <summary>
/// Reference catalogue of pocket items, suit/vehicle transformations, and worlds decoded from
/// <c>POCKETS.EXE</c> (<c>0000:402E..4076</c> and <c>0000:56E0..5910</c>).
/// </summary>
public static class PowerUpBook
{
    /// <summary>All selectable values for <see cref="PocketsFormat.OffPocketItem"/> (<c>DGROUP:0x8C03</c>). [Static]</summary>
    public static readonly IReadOnlyList<PocketItemInfo> PocketItems = new[]
    {
        new PocketItemInfo(0x00, "Empty", "No pocket gadget currently stored."),
        new PocketItemInfo(0x0E, "Bubblegum", "Inflates a gum bubble so the Kid can float upward across vertical shafts."),
        new PocketItemInfo(0x1B, "Teleport", "Warps the Kid to a secret bonus room or next checkpoint (uses Teleport Charges at 0x8C09)."),
        new PocketItemInfo(0x1D, "Snowstorm", "Unleashes an icy blizzard across the screen to freeze enemies."),
        new PocketItemInfo(0x27, "Laser", "Fires high-speed horizontal laser beams instead of standard projectiles."),
        new PocketItemInfo(0x40, "Smart Bomb", "Screen-clearing blast triggered when firing (uses Smart Bomb charges at 0x8C02)."),
    };

    /// <summary>All selectable values for <see cref="PocketsFormat.OffSuitState"/> (<c>DGROUP:0x8B98</c>). [Static]</summary>
    public static readonly IReadOnlyList<SuitModeInfo> SuitModes = new[]
    {
        new SuitModeInfo(0x00, "Normal (On Foot)", "Standard walking, jumping, and ducking."),
        new SuitModeInfo(0x01, "Bicycle (Cave)", "High-speed riding mode from the Cave world; crushes small enemies on contact."),
        new SuitModeInfo(0x15, "Space Hopper (Mountain)", "Bouncing space-hopper toy that leaps high over hazards and crushes foes."),
        new SuitModeInfo(0x1A, "Diving Helmet (Jungle/River)", "Underwater breathing helmet for submerged Jungle and River caverns."),
        new SuitModeInfo(0x21, "Super Cape (Flight)", "Superman-style flying cape allowing free flight and invulnerable ramming."),
    };

    /// <summary>The four worlds of <c>Magic Pockets</c> (Cave is playable in the DOS demo). [Manual/Static]</summary>
    public static readonly IReadOnlyList<WorldInfo> Worlds = new[]
    {
        new WorldInfo(1, "The Cave", "Mini-Whirlwind", "Spins monsters into sweets/cakes (or toys if left to hatch)", "Bicycle"),
        new WorldInfo(2, "The Jungle", "Cloud Puff", "Engulfs creatures in rain clouds and drops silver coins", "Diving Helmet"),
        new WorldInfo(3, "The River", "Snowball", "Freezes river denizens into ice blocks and gems", "Diving Helmet"),
        new WorldInfo(4, "The Mountain", "Fireball", "Scorches mountain beasts into gold crowns and chalices", "Space Hopper"),
    };

    /// <summary>Returns the human-readable name for a pocket item code at <c>DGROUP:0x8C03</c>.</summary>
    public static string PocketItemName(byte code)
    {
        foreach (var item in PocketItems)
            if (item.Code == code) return item.Name;
        return $"Code 0x{code:X2}";
    }

    /// <summary>Returns the human-readable name for a suit/vehicle state byte at <c>DGROUP:0x8B98</c>.</summary>
    public static string SuitModeName(byte code) => code switch
    {
        0x00 => "Normal (On Foot)",
        0x01 or 0x03 => "Bicycle",
        0x15 => "Space Hopper",
        0x1A => "Diving Helmet",
        0x21 or 0x41 or 0x43 => "Super Cape (Flight)",
        _ => $"State 0x{code:X2}",
    };

    /// <summary>Returns the human-readable name for a world index (<c>0..4</c>) at <c>DGROUP:0x8B89</c>.</summary>
    public static string WorldName(int world) => world switch
    {
        0 => "Attract / Title",
        1 => "World 1: The Cave",
        2 => "World 2: The Jungle",
        3 => "World 3: The River",
        4 => "World 4: The Mountain",
        _ => $"World {world}",
    };
}
