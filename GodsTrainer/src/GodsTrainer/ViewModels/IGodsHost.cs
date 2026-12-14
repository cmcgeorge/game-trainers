namespace GodsTrainer.ViewModels;

/// <summary>
/// Narrow write-and-status channel from <see cref="GodsViewModel"/> back to <see cref="MainViewModel"/>.
/// </summary>
public interface IGodsHost
{
    /// <summary>Writes <paramref name="bytes"/> to <c>DgroupAddress + dgroupOffset</c>.</summary>
    bool WriteBytes(int dgroupOffset, byte[] bytes);

    /// <summary>Publishes a status message to the bottom status bar.</summary>
    void ReportStatus(string message);
}
