namespace MagicPocketsTrainer.Game;

/// <summary>A keyboard or joystick command in <c>Magic Pockets</c>.</summary>
/// <param name="Key">The key or button.</param>
/// <param name="Action">What it does in-game.</param>
/// <param name="Source">Where it was confirmed (<c>POCKETS.EXE</c> disassembly or manual).</param>
public readonly record struct ControlInfo(string Key, string Action, string Source);

/// <summary>A collectible or pickup entity in <c>Magic Pockets</c>.</summary>
/// <param name="EntityType">Entity ID checked in the pickup handler (<c>0000:56E0..5910</c>).</param>
/// <param name="Name">Item name.</param>
/// <param name="Effect">Exact effect in the disassembly.</param>
public readonly record struct PickupInfo(byte EntityType, string Name, string Effect);

/// <summary>
/// Static facts and reference tables for <c>Magic Pockets</c> (Renegade Software / The Bitmap Brothers, 1991).
/// </summary>
public static class GameFacts
{
    /// <summary>Game title.</summary>
    public const string GameTitle = "Magic Pockets";

    /// <summary>Developer and publisher.</summary>
    public const string Publisher = "The Bitmap Brothers / Renegade Software, 1991";

    /// <summary>Compression format used on <c>POCKETS.EXE</c> and <c>DATA\*.PIN/*.PAK/*.PAP</c>.</summary>
    public const string CompressionFormat = "Rob Northern Computing ProPack (RNC Method 1)";

    /// <summary>Process-name fragments that mark a likely DOS emulator.</summary>
    public static readonly IReadOnlyList<string> EmulatorHints = new[]
    {
        "dosbox", "dosbox-x", "dosbox-staging", "pcem", "86box", "qemu", "boxer",
    };

    /// <summary>
    /// Controls verified from <c>POCKETS.EXE</c> (<c>0000:08AD..0948</c> and scancode table at <c>DGROUP:0xED6A</c>).
    /// </summary>
    public static readonly IReadOnlyList<ControlInfo> Controls = new[]
    {
        new ControlInfo("Left / Right Arrows (or Joystick)", "Walk left / right; tap in mid-air to steer jumps", "0000:1D84 [Static]"),
        new ControlInfo("Up Arrow (or Joystick Up)", "Jump; hold while walking off a ledge to somersault", "0000:1D84 [Static]"),
        new ControlInfo("Down Arrow (or Joystick Down)", "Duck / reach into Magic Pockets; hold Down + Fire to ground-pound or activate pocket item", "0000:22D0 [Static]"),
        new ControlInfo("Space / Ctrl / Alt (Fire)", "Tap for a small shot; hold to charge up to a full whirlwind (charge 24..31) and release", "0000:22E7 [Static]"),
        new ControlInfo("P", "Toggle Pause on/off (flips DGROUP:0x8BA5 between 0x00 and 0xFF)", "0000:093B [Static]"),
        new ControlInfo("Q / Esc", "Quit current game back to title screen (sets quit flag DGROUP:0x8BA3)", "0000:08B6 [Static]"),
    };

    /// <summary>
    /// Pickup entity IDs and exact mechanics decoded from <c>0000:56E0..5910</c> in <c>POCKETS.EXE</c>.
    /// </summary>
    public static readonly IReadOnlyList<PickupInfo> Pickups = new[]
    {
        new PickupInfo(0x14, "Gold Star", "Increments collected stars (DGROUP:0x8BFE, max 6). Five+ stars at stage end award a bonus."),
        new PickupInfo(0x17, "Health Refill / Heart", "Restores full 4-bar health on HUD entity 0x18 (frame 0x7F) and zeroes damage taken (0x8BB3)."),
        new PickupInfo(0x18, "Fast Charge Rate", "Reduces weapon charge delay (DGROUP:0x8B90) by 2 down to a minimum of 2."),
        new PickupInfo(0x19, "Double/Triple Charge Step", "Increases weapon charge step (DGROUP:0x8B93) by 1 up to a maximum of 3."),
        new PickupInfo(0x1A, "Smart Bomb Pack", "Sets pocket item (0x8C03) to 0x40 and adds +5 Smart Bomb charges (0x8C02)."),
        new PickupInfo(0x1B, "Toy Power-Up", "Advances power-up tier (DGROUP:0x8BB1, max 3); at tier 3 enables Teleport pocket item."),
        new PickupInfo(0x1E, "Laser Gadget", "Equips Laser (0x27) in pocket slot (DGROUP:0x8C03)."),
        new PickupInfo(0x1F, "Teleport Token", "Equips Teleport (0x1B) in pocket slot and increments Teleport charges (0x8C09)."),
        new PickupInfo(0x21, "Bubblegum Pack", "Equips Bubblegum (0x0E) in pocket slot (DGROUP:0x8C03) for floating."),
        new PickupInfo(0x22, "Snowstorm Globe", "Equips Snowstorm (0x1D) in pocket slot (DGROUP:0x8C03)."),
        new PickupInfo(0x23, "Bicycle", "Activates Cave Bicycle vehicle mode (sets DGROUP:0x8B98 = 0x01)."),
        new PickupInfo(0x24, "Space Hopper", "Activates Mountain Space Hopper vehicle mode (sets DGROUP:0x8B98 = 0x15)."),
        new PickupInfo(0x25, "Diving Helmet", "Activates Underwater Diving Helmet mode (sets DGROUP:0x8B98 = 0x1A)."),
        new PickupInfo(0x26, "Super Cape", "Activates Superman flying cape mode (sets DGROUP:0x8B98 = 0x21)."),
        new PickupInfo(0x2E, "Alarm Clock", "Adds +15 seconds to the stage timer (DGROUP:0x8BAD..0x8BAE) and +10 points."),
        new PickupInfo(0x56, "Golden Chalice", "Increments chalice counter (DGROUP:0x8C0D) and awards points."),
        new PickupInfo(0x66, "Extra Life Cap", "Increments remaining lives (DGROUP:0x8C0A) by 1."),
        new PickupInfo(0x67, "1,000-Pt Bonus Token", "Sets bonus trigger flag (DGROUP:0x8BA4 = 1), granting Smart Bombs and fast charge."),
    };

    /// <summary>Survival and scoring tips verified against the game's mechanics.</summary>
    public static readonly IReadOnlyList<string> Tips = new[]
    {
        "Hold Fire until your hand spins rapidly (charge >= 24) to launch a full whirlwind that traps enemies instead of merely stunning them.",
        "Walk into a trapped enemy immediately to pop it into high-calorie sweets/points, or wait a few seconds for the whirlwind to hatch into a helpful toy power-up!",
        "Every 50 points spawns a Gold Star (tracked by DGROUP:0x8B83 and 0x8B85). Collect up to 6 stars before the stage exit for a massive bonus.",
        "Every 1,000 points (DGROUP:0x8B7F) upgrades your weapon charge speed or grants 4 Smart Bombs; reaching 10,000 points awards an Extra Life.",
        "Somersaulting off ledges (hold Up while walking off an edge) damages enemies from above without hurting Bitmap Kid.",
        "The DOS version does not include the Amiga keyboard cheat codes ('SUPER KID', etc.) — the keyboard loop at 0000:08AD only checks 'P' (Pause) and 'Q' (Quit).",
    };
}
