using FountainOfDreamsTrainer.Memory;

namespace FountainOfDreamsTrainer.ViewModels;

/// <summary>
/// The write channel a <see cref="CharacterViewModel"/> uses to push edits back to the live game.
/// Implemented by <see cref="MainViewModel"/> over the attached process.
/// </summary>
public interface ICharacterHost
{
    bool IsAttached { get; }

    /// <summary>
    /// Writes <paramref name="length"/> bytes of <paramref name="source"/> from
    /// <paramref name="offset"/> into <paramref name="target"/>'s record at the same offset — but
    /// only after re-checking, right before the write, that the located addresses are still valid
    /// and the slot still holds the same person (<see cref="GameLocator.CanWriteMember"/>).
    /// Returns false when the write was refused or failed.
    /// </summary>
    bool WriteBytes(LocatedCharacter target, byte[] source, int offset, int length);
}
