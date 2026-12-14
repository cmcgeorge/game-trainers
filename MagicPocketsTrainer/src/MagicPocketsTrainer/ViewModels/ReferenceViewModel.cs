using MagicPocketsTrainer.Game;

namespace MagicPocketsTrainer.ViewModels;

/// <summary>Exposes the static reference tables for the Reference tab.</summary>
public sealed class ReferenceViewModel : ObservableObject
{
    /// <summary>Pocket gadgets and special items.</summary>
    public IReadOnlyList<PocketItemInfo> PocketItems => PowerUpBook.PocketItems;

    /// <summary>Suit / vehicle transformation modes.</summary>
    public IReadOnlyList<SuitModeInfo> SuitModes => PowerUpBook.SuitModes;

    /// <summary>The four worlds and their weapons.</summary>
    public IReadOnlyList<WorldInfo> Worlds => PowerUpBook.Worlds;

    /// <summary>Pickup entity codes and exact effects.</summary>
    public IReadOnlyList<PickupInfo> Pickups => GameFacts.Pickups;

    /// <summary>Keyboard and joystick controls.</summary>
    public IReadOnlyList<ControlInfo> Controls => GameFacts.Controls;

    /// <summary>Scoring and gameplay survival tips.</summary>
    public IReadOnlyList<string> Tips => GameFacts.Tips;
}
