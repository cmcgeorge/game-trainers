namespace GodsTrainer.Game;

/// <summary>A keyboard/joystick control entry for the Reference tab.</summary>
public sealed record ControlInfo(string Key, string Action);

/// <summary>A level/world overview entry for the Reference tab.</summary>
public sealed record LevelInfo(int LevelNumber, string Title, string Worlds, string Boss, string Summary);

/// <summary>A selectable jump strength preset for the <c>DGROUP:0xD908</c> upward velocity curve.</summary>
public sealed record JumpStrengthPreset(int Percent, string DisplayLabel, string Description);

/// <summary>
/// Static facts, process hints, controls, and level structure for <c>Gods</c>
/// (Renegade Software / The Bitmap Brothers, 1991, MS-DOS).
/// </summary>
public static class GameFacts
{
    /// <summary>Selectable jump velocity curve presets (<c>50%..400%</c> upward ascent).</summary>
    public static readonly IReadOnlyList<JumpStrengthPreset> JumpStrengthPresets = new JumpStrengthPreset[]
    {
        new( 75, "0.75× Low Gravity (24 px / 1.5 tiles, 48 px Giant)",  "Gentle hop for tight low-ceiling corridors."),
        new(100, "1.0× Normal Jump (32 px / 2 tiles, 64 px Giant)",     "Stock GAME.EXE upward velocity curve at DGROUP:0xD908."),
        new(125, "1.25× Boosted Jump (40 px / 2.5 tiles, 80 px Giant)", "Clears high ledges and spike pits without a potion."),
        new(150, "1.5× High Jump (48 px / 3 tiles, 96 px Giant)",       "Reaches upper catwalks and secret alcoves directly."),
        new(200, "2.0× Super Jump (64 px / 4 tiles, 128 px Giant)",     "Full Giant-Jump height natively; 8 tiles with Giant Jump active."),
        new(250, "2.5× Heroic Jump (80 px / 5 tiles, 160 px Giant)",    "Vaults across multi-tier shaft rooms in a single bound."),
        new(300, "3.0× Olympus Bound (96 px / 6 tiles, 192 px Giant)",  "Extreme vertical leap (pair with Freeze Super Jump / No Fall Damage)."),
        new(400, "4.0× Titan Leap (128 px / 8 tiles, 256 px Giant)",    "Maximum 16-tile vertical ascent when combined with Giant Jump."),
    };
    /// <summary>Game title.</summary>
    public const string Title = "Gods: Into the Wonderful";

    /// <summary>Publisher / Developer.</summary>
    public const string Developer = "The Bitmap Brothers / Renegade Software (1991)";

    /// <summary>Main executable name (<c>GODS.EXE</c> chains <c>GAME.EXE</c>).</summary>
    public const string Executable = "GAME.EXE (launched by GODS.EXE)";

    /// <summary>Substring hints used to rank DOSBox / DOSBox-X processes first in the dropdown.</summary>
    public static readonly string[] EmulatorProcessHints =
    {
        "dosbox-x",
        "dosbox",
        "game",
        "gods",
    };

    /// <summary>Default keyboard and joystick controls in the DOS build.</summary>
    public static readonly IReadOnlyList<ControlInfo> Controls = new ControlInfo[]
    {
        new("Left / Right Arrow", "Walk left or right (tap Down while moving to roll/crouch)"),
        new("Up Arrow",           "Jump / climb ladders up"),
        new("Down Arrow",         "Crouch / climb ladders down"),
        new("Down + Fire",        "Open the 3-slot Carried Pocket / Inventory menu, pull wall levers, or pick up/drop items"),
        new("Fire (Space / Ctrl / Alt)", "Throw equipped weapons (up to 3 simultaneous weapon slots)"),
        new("P",                  "Pause / unpause game"),
        new("Esc",                "Self-destruct / forfeit current life if trapped in a puzzle pit"),
    };

    /// <summary>The four levels of the full game (Level 1 Worlds 1–2 ship in the playable DOS demo).</summary>
    public static readonly IReadOnlyList<LevelInfo> Levels = new LevelInfo[]
    {
        new(1, "Level 1: Into the Citadel",  "Worlds 1–3 (LEV1A, LEV1B, LEV1C)", "Sentinel Guardian Knight",
            "Ramparts, aqueducts, and guard towers of the outer citadel. Hide secret Room Keys and Crystal Pieces to unlock the Guardian portal."),
        new(2, "Level 2: The Temple",        "Worlds 1–3 (LEV2A, LEV2B, LEV2C)", "Giant Stone Gargoyle",
            "Sunken temple halls with moving crushers, spike pits, teleport pads, and multi-lever combination puzzles."),
        new(3, "Level 3: The Labyrinth",     "Worlds 1–3 (LEV3A, LEV3B, LEV3C)", "Minotaur / Fire Demon",
            "Subterranean catacombs requiring careful key management across the 3 carried inventory slots and homing Hunter weapons."),
        new(4, "Level 4: The Underworld",    "Worlds 1–3 (LEV4A, LEV4B, LEV4C)", "Caris (Final Guardian)",
            "Final descent into the underworld caverns; requires maximum firepower (Lightning Bolt + Hunter + Magic Axe + Power Familiar)."),
    };

    /// <summary>Important notes on the DOS password generator and mechanics.</summary>
    public static readonly IReadOnlyList<string> Notes = new[]
    {
        "Score vs. Gold: The HUD shows both an 8-digit Score at top-left (stored as 4-byte packed BCD at DGROUP:0x03A7..0x03AA) and a 6-digit Gold counter below it (stored as a 32-bit integer at DGROUP:0x0176..0x0179, capped at 500,000). The Trader Shop spends Gold, while Score triggers extra-life thresholds.",
        "DOS Random Passwords: Unlike the Amiga/Atari ST releases (which use fixed level passwords such as SORCERY), the DOS build generates three random 3-letter passwords ('A'..'Z') at 0000:60C4..61B7 when you finish a level and saves them to disk (DGROUP:0x041C..0x0424). Amiga passwords will never work on DOS.",
        "Atari ST Big-Endian Assets: WEAPONS.001 and OBJECTS.001 are stored in Motorola 68000 big-endian format inside custom LZ77 ('C'-prefixed) archives. At load time (0000:2D92..2DA7), GAME.EXE byte-swaps the first 16 words of each weapon record to little-endian in DGROUP:0xE29C while leaving the price word at +0x4A big-endian.",
        "Adaptive Difficulty Rewards: Finishing a world section rapidly or arriving with low health spawns extra healing potions or treasure bonuses from the Gods.",
    };
}
