namespace MortalKombatTrilogyTrainer.ViewModels;

/// <summary>
/// Narrow write-and-status interface between <see cref="MktViewModel"/> and the root shell
/// so <c>FormatCheck</c> can test all view-model commands and freezes without a live process.
/// </summary>
public interface IMktHost
{
    /// <summary>Writes <paramref name="bytes"/> to <c>dgroupAddress + dgroupOffset</c> after verifying the anchor.</summary>
    bool WriteBytes(int dgroupOffset, byte[] bytes);

    /// <summary>Publishes a status message to the window footer.</summary>
    void ReportStatus(string message);
}
