namespace MagicPocketsTrainer.ViewModels;

/// <summary>
/// Minimal host contract required by <see cref="PocketsViewModel"/> so the verification harness
/// can drive the view-model without a live process handle.
/// </summary>
public interface IPocketsHost
{
    /// <summary>Writes <paramref name="bytes"/> at <paramref name="dgroupOffset"/> in the located <c>DGROUP</c>.</summary>
    bool WriteBytes(int dgroupOffset, byte[] bytes);

    /// <summary>Publishes a status message to the shell.</summary>
    void ReportStatus(string message);
}
