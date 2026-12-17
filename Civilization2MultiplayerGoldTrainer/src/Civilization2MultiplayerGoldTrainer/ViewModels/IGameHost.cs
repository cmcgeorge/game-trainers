using Civilization2MultiplayerGoldTrainer.Game;

namespace Civilization2MultiplayerGoldTrainer.ViewModels;

/// <summary>
/// The channel a row (civilization, city, unit, advance, building) uses to reach whatever game is open.
///
/// Rows never hold an editor of their own: the game behind the shell changes when the user attaches,
/// detaches or opens a save file, and a row that cached the old one would go on writing to it.
/// </summary>
public interface IGameHost
{
    /// <summary>The editor for the open game, or null when nothing is open.</summary>
    GameEditor? Editor { get; }

    /// <summary>The rules the open game is played under.</summary>
    RuleSet Rules { get; }

    /// <summary>Drop-down lists built from <see cref="Rules"/>, shared by every row.</summary>
    ChoiceLists Choices { get; }

    /// <summary>
    /// False when nothing is open, when a running game has more than one human player, or when the
    /// locate has gone stale. Rows consult it before offering an edit; the image refuses regardless.
    /// </summary>
    bool WritesAllowed { get; }

    /// <summary>Civ slot the human is playing.</summary>
    int HumanCiv { get; }

    /// <summary>Display name of a civ slot.</summary>
    string CivName(int civ);

    /// <summary>Display name of a city slot, or a placeholder when the slot is empty.</summary>
    string CityName(int slot);

    /// <summary>Surfaces a message in the shell's status bar.</summary>
    void Report(string message);

    /// <summary>Called after a successful edit so dependent rows can refresh at once rather than on the next poll.</summary>
    void Edited();
}
