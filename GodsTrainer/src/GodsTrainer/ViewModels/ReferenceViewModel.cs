using GodsTrainer.Game;

namespace GodsTrainer.ViewModels;

/// <summary>
/// Read-only reference tables for the Reference tab (Weapons, Objects &amp; Keys, Levels, Controls, and DOS Engine Notes).
/// </summary>
public sealed class ReferenceViewModel : ObservableObject
{
    public IReadOnlyList<WeaponInfo> Weapons => WeaponBook.All;

    public IReadOnlyList<ObjectInfo> Objects => ObjectBook.All;

    public IReadOnlyList<LevelInfo> Levels => GameFacts.Levels;

    public IReadOnlyList<ControlInfo> Controls => GameFacts.Controls;

    public IReadOnlyList<string> Notes => GameFacts.Notes;
}
