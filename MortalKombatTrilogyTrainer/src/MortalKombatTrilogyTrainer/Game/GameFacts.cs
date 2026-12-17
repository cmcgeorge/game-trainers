namespace MortalKombatTrilogyTrainer.Game;

/// <summary>A selectable option for a Game Konfigure or Secret Konfigure setting.</summary>
public sealed record OptionChoice(short Value, string Label);

/// <summary>A default control binding entry.</summary>
public sealed record ControlInfo(string Action, string DefaultKeys, string Notes);

/// <summary>
/// Static facts, process hints, Game Konfigure option choices, and controls for
/// <c>Mortal Kombat Trilogy</c> (Midway / Point of View / GT Interactive, 1997, Windows 95/98/GOG).
/// </summary>
public static class GameFacts
{
    /// <summary>Game title.</summary>
    public const string Title = "Mortal Kombat Trilogy";

    /// <summary>Publisher / Developer.</summary>
    public const string Developer = "Midway Games / Point of View / GT Interactive (1997)";

    /// <summary>Main executable name.</summary>
    public const string Executable = "MKTRILW.EXE";

    /// <summary>Substring hints used to rank Mortal Kombat Trilogy processes first in the dropdown.</summary>
    public static readonly string[] ProcessHints =
    {
        "mktrilw",
        "mktril",
        "mortal",
    };

    /// <summary>Arcade difficulty choices (<c>DGROUP:0x24554</c>, <c>0..4</c>).</summary>
    public static readonly IReadOnlyList<OptionChoice> DifficultyChoices = new OptionChoice[]
    {
        new(0, "0 — Very Easy"),
        new(1, "1 — Easy"),
        new(2, "2 — Medium"),
        new(3, "3 — Hard"),
        new(4, "4 — Very Hard"),
    };

    /// <summary>Player combo mode choices (<c>DGROUP:0x2473E</c> / <c>0x24740</c>, <c>0..2</c>).</summary>
    public static readonly IReadOnlyList<OptionChoice> ComboChoices = new OptionChoice[]
    {
        new(0, "0 — Off (Disabled)"),
        new(1, "1 — On (Manual Dial-A-Combo)"),
        new(2, "2 — Auto (2-Hit Auto Combos)"),
    };

    /// <summary>Default keyboard and gamepad actions in <c>MKTRILW.EXE</c>.</summary>
    public static readonly IReadOnlyList<ControlInfo> Controls = new ControlInfo[]
    {
        new("High Punch (HP)",   "P1: W / Numpad 7 (configurable in F3 Setup)", "Upper-body strikes, uppercuts (Down + HP), and 1-Button Fatality trigger."),
        new("Low Punch (LP)",    "P1: S / Numpad 4 (configurable in F3 Setup)", "Jabs, close throws (Forward + LP), and 1-Button Brutality trigger."),
        new("High Kick (HK)",    "P1: E / Numpad 9 (configurable in F3 Setup)", "Roundhouse kicks (Back + HK), jump kicks, and 1-Button Animality trigger."),
        new("Low Kick (LK)",     "P1: D / Numpad 6 (configurable in F3 Setup)", "Foot sweeps (Back + LK), low kicks, and 1-Button Babality trigger."),
        new("Block (BL)",        "P1: Q / Numpad 5 (configurable in F3 Setup)", "Standing/crouching guard; air throw on characters with aerial grabs."),
        new("Run (RN)",          "P1: A / Numpad 8 (configurable in F3 Setup)", "Sprint forward using Turbo meter; 1-Button Friendship trigger."),
        new("F2",                "Pause / Unpause Match",                       "Freezes action during a fight."),
        new("F3",                "Controller & Sound Setup Dialog",             "Opens the native Win32 key/joystick rebinding and audio configuration dialog."),
        new("F5",                "Display Resolution Cycle",                    "Cycles between 320×200, 320×240, and 640×480 display modes."),
        new("F10 / Esc",         "Quit / Return to Main Menu",                  "Exits current match or closes the game."),
    };

    /// <summary>Engine and reverse-engineering highlights surfaced in the Reference tab.</summary>
    public static readonly IReadOnlyList<string> Notes = new[]
    {
        "PSX-to-x86 Static Register File: Point of View converted the PlayStation 1 MIPS r3000a assembly engine into 32-bit x86 by mapping the MIPS register file onto static Dwords at VA 0x00589F90..0x00589FFC (DGROUP:0x59F90..0x59FFC), with a software stack pointer at 0x00589FC0 and current process context pointer at 0x00589FC4.",
        "True Health vs. Animated HUD Bar: Each fighter's authoritative health sits at DGROUP:0x2424E (P1, VA 0x0055424E) and DGROUP:0x243C6 (P2, VA 0x005543C6), ranged 0..166 (0xA6 = 100%). The HUD rendering loop at 0x00483231..0x004834E3 smoothly steps 0x005546EE / 0x005546F0 by ±1 per frame toward the scaled width; writing the authoritative health word updates both gameplay KO logic and the life bar.",
        "Aggressor Meter & Instant Aggressor: Hitting or blocking builds the Aggressor meter at DGROUP:0x2475A (P1) and DGROUP:0x2475C (P2) up to 204 (0xCC), granting a speed and damage burst. Enabling Instant Aggressor (DGROUP:0x24746 = 1) makes the routine at 0x004D974D jump straight to 0xCC on the first connect.",
        "1-Button Finishers (DGROUP:0x24718 = 1): When 1-Button Fatalities is enabled in Secret Konfigure (or via this trainer), pressing a single attack button on 'Finish Him/Her!' executes a finisher from any distance: High Punch = Fatality 1, Low Punch = Brutality, High Kick = Animality, Low Kick = Babality, Run = Friendship, Block = Fatality 2 / Stage Fatality.",
        "Playable Bosses & Classic Fighters: Setting P1 or P2 Character ID (DGROUP:0x24248 / 0x243C0) to 24 (Motaro), 25 (Shao Kahn), 27 (Chameleon), 30 (Kintaro), 32 (Goro), or 33–36 (MK1/MK2 Classic Kung Lao, Jax, Raiden, Kano) lets either player control any boss or hidden fighter.",
    };
}
