namespace BeachHead2000Trainer.Game;

/// <summary>
/// The three ammunition pools the level file's <c>Ammo &lt;bullets&gt; &lt;projectiles&gt; &lt;missiles&gt;</c>
/// line sets, named as the level file names them. Descriptions follow the game's own help
/// screens (<c>scn\HELPC.PCX</c> keyboard page, <c>scn\WEAPONS.PCX</c>): the left button / trigger
/// fires the selected main weapon, <b>Space toggles</b> between the AA gun and the AT cannon,
/// and <b>M fires a missile</b>. (The fourth weapon, the .45 hand gun on <c>G</c>, has no ammo
/// line.)
/// </summary>
public sealed record WeaponInfo(int Index, string Name, string Description)
{
    public static readonly IReadOnlyList<WeaponInfo> Weapons = new[]
    {
        new WeaponInfo(0, "Bullets",
            "AA gun rounds — twin-barrel 30 mm \"Artemis\", rapid fire (the main weapon; " +
            "Space toggles to the cannon). Best against aircraft and soft targets such as " +
            "troops; poor against armour."),
        new WeaponInfo(1, "Projectiles",
            "AT cannon shells — 76 mm antitank gun, slow-firing (Space toggles to it). " +
            "Best against tanks, APCs, barges and troop clusters; too slow for fast aircraft, " +
            "but it can hit a hovering helicopter."),
        new WeaponInfo(2, "Missiles",
            "Heat-seeking missiles (M key). Home on the nearest heat source in the direction " +
            "fired — best against jets and bombers; fired at the ground they fly straight and " +
            "work on armour and troops too."),
    };
}

/// <summary>
/// The unit types a level file can field (its <c>Object</c> blocks), with the points printed on
/// the game's own unit data sheets (<c>scn\*DATA.PCX</c>, ten times the help's Scoring-page units).
/// Every entry is an enemy except the <b>C-130</b>, which is a friendly supply aircraft: its data
/// sheet (<c>scn\C130DATA.PCX</c>) gives its purpose as "dropping ammunition and supplies" and its
/// value as "-100 (negative points)".
/// </summary>
public sealed record EnemyInfo(int Index, string Name, string Points, bool Friendly, string Description)
{
    public static readonly IReadOnlyList<EnemyInfo> Enemies = new[]
    {
        new EnemyInfo(0, "Infantry Barge", "20 empty / 100 full", false,
            "Troop landing craft. Its soldiers are protected until the gate opens; the barge " +
            "itself is vulnerable only to cannon and missiles. Sink it loaded for full points."),
        new EnemyInfo(1, "Vehicle Barge", "20 empty / 70 tank / 100 APC", false,
            "Larger landing craft carrying tanks and APCs (loaded with troops) to shore. " +
            "Vulnerable only to cannon and missiles."),
        new EnemyInfo(2, "Tank", "50", false,
            "M48 medium tank (90 mm gun, 5% shield per shell hit). Only cannon and missiles " +
            "hurt it; a hit on the engine or wheels immobilises it but it keeps firing."),
        new EnemyInfo(3, "APC", "20 empty / 80 full", false,
            "M113 armoured personnel carrier with 6 troops, unarmed. Vulnerable only to " +
            "cannon and missiles; destroy it before it unloads."),
        new EnemyInfo(4, "Bomber", "50", false,
            "B-52 heavy bomber — high-altitude carpet bombing (5% per bomb hit). Missiles and " +
            "the AA gun work best."),
        new EnemyInfo(5, "Jet", "100", false,
            "Fighter-bomber with two 500 lb bombs and a 30 mm gun; very hard to hit. Missiles " +
            "and the AA gun work best."),
        new EnemyInfo(6, "Attack Helicopter", "100", false,
            "AH-1 Cobra gunship — 30 mm chain gun and rockets (5% per rocket hit); slow, can " +
            "hover. AA gun and missiles, or the cannon while it hovers."),
        new EnemyInfo(7, "Transport Helicopter", "20 empty / 100 full", false,
            "S-65 (CH-53) assault transport, unarmed, landing troops behind your bunker. " +
            "Shoot it down before it unloads."),
        new EnemyInfo(8, "C-130 (friendly)", "-100", true,
            "Friendly C-130 transport that drops ammunition and supplies for you. Not a " +
            "target — shooting it down costs 100 points."),
    };
}

/// <summary>
/// Controls for BeachHead 2000, from the game's own help screens (<c>scn\HELPA.PCX</c> mouse,
/// <c>HELPB.PCX</c> joystick, <c>HELPC.PCX</c> keyboard) and the shipped <c>readme.txt</c>
/// (sensitivity levels and the programmer's benchmark keys).
/// </summary>
public sealed record ControlInfo(string Key, string Action)
{
    public static readonly IReadOnlyList<ControlInfo> Controls = new[]
    {
        new ControlInfo("Mouse move", "Aim (forward = up, back = down; joystick: pull back = up)"),
        new ControlInfo("Left button / trigger", "Fire the selected weapon (hold for continuous fire)"),
        new ControlInfo("Spacebar", "Toggle weapons (AA gun ⇄ AT cannon)"),
        new ControlInfo("M", "Shoot a missile"),
        new ControlInfo("G", "Hand gun (single-shot auto)"),
        new ControlInfo("A", "Artillery barrage (when artillery support is shown)"),
        new ControlInfo("P", "Pause / resume"),
        new ControlInfo("Esc", "Back to the game interface (quit the game)"),
        new ControlInfo("Tab", "Toggle screen resolution"),
        new ControlInfo("1 / 2 / 3", "Screen resolution: large / medium / small"),
        new ControlInfo("4", "Sky map on/off"),
        new ControlInfo("S", "Sound on/off"),
        new ControlInfo("R or I", "Reverse the up/down aiming direction"),
        new ControlInfo("+ / -", "Faster / slower left-right (X-axis) speed; five levels"),
        new ControlInfo("F", "Toggle the score display to an FPS counter"),
        new ControlInfo(". / >", "Dial in processor clock rate for FPS calibration"),
        new ControlInfo("L", "Toggle frame limiter (caps at 30-35 fps)"),
    };
}

/// <summary>
/// Confirmed facts about BeachHead 2000 (Digital Fusion / WizardWorks, 2000).
/// All values are derived from the shipped level files, the game's readme, and
/// live observation of the running game.
/// </summary>
public static class GameFacts
{
    /// <summary>The process name of the actual game executable (not the launcher).</summary>
    public const string ProcessName = "Bh";

    /// <summary>Image base of the 32-bit x86 exe (no ASLR — a 2000-era build).</summary>
    public const uint ImageBase = 0x00400000;

    /// <summary>Total number of shipped level files (Level_00 through Level_60).</summary>
    public const int LevelCount = 61;

    /// <summary>First level index.</summary>
    public const int FirstLevel = 0;

    /// <summary>Last level index.</summary>
    public const int LastLevel = 60;

    /// <summary>Aggression range (1 = easiest, 9 = hardest), from level file comments.</summary>
    public const int AggressionMin = 1;
    public const int AggressionMax = 9;

    /// <summary>Default starting health (the player's bunker condition, shown as a bar).</summary>
    public const int DefaultHealth = 100;

    /// <summary>
    /// The level files live in the <c>beachhead\</c> subdirectory of the game install.
    /// The Steam Gold Edition installs to folder <c>509610</c>.
    /// </summary>
    public const string LevelFilePattern = "Level_{0:00}";

    /// <summary>The Steam "BeachHead Gold Edition" app folder under <c>steamapps\common</c>.</summary>
    public const string SteamAppFolder = "509610";

    /// <summary>
    /// The Steam Gold Edition install directory under <c>steamapps\common</c>; the game ships
    /// at <c>steamapps\common\BeachHead Gold Edition\509610</c> (the Gold Edition bundles several
    /// BeachHead titles, each in its own numbered subfolder).
    /// </summary>
    public const string SteamInstallFolder = "BeachHead Gold Edition";

    /// <summary>The subdirectory of the game install that holds the <c>Level_00</c>…<c>Level_60</c> files.</summary>
    public const string LevelSubdirectory = "beachhead";

    /// <summary>
    /// Unit types that appear in the level file's Object sections, in the order
    /// the game expects them. <c>ObjectInc</c> entries after each <c>Object</c>
    /// declaration add more units of the same type. All are enemies except <c>C130</c>,
    /// the friendly supply plane (see <see cref="EnemyInfo"/>).
    /// </summary>
    public static readonly IReadOnlyList<string> ObjectTypes = new[]
    {
        "Barge",       // infantry barges
        "Tank",
        "APC",
        "Bomber",
        "Jet",
        "Helicopter1", // attack helicopters
        "Helicopter2", // transport helicopters
        "C130",        // friendly supply plane — not an enemy
    };

    /// <summary>The four aggression axes named in the level file comment.</summary>
    public static readonly IReadOnlyList<string> AggressionAxes = new[]
    {
        "Tank", "Jet", "Heli-Gun", "Heli-Rocket",
    };

    /// <summary>
    /// Suggested starting values for a new level — used by the level editor
    /// when the user clicks "Max Ammo" or similar convenience buttons.
    /// </summary>
    public const int MaxBullets = 999;
    public const int MaxProjectiles = 99;
    public const int MaxMissiles = 99;
}
