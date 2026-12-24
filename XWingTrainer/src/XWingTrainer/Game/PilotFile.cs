namespace XWingTrainer.Game;

/// <summary>
/// Loads and saves 1,706-byte (<c>0x06AA</c>) <c>Star Wars: X-Wing</c> <c>.PLT</c> pilot files
/// with one-shot <c>.PLT.bak</c> backup protection and byte-for-byte preservation of unedited fields.
/// </summary>
public sealed class PilotFile
{
    public string FilePath { get; }
    public string PilotName => Path.GetFileNameWithoutExtension(FilePath);
    public PilotRecord Record { get; }

    private PilotFile(string filePath, PilotRecord record)
    {
        FilePath = filePath;
        Record = record;
    }

    /// <summary>Loads and validates a 1,706-byte <c>.PLT</c> pilot file from disk.</summary>
    public static PilotFile Load(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        string fullPath = Path.GetFullPath(filePath);
        if (!File.Exists(fullPath))
            throw new FileNotFoundException($"Pilot file not found: {fullPath}", fullPath);

        byte[] bytes = File.ReadAllBytes(fullPath);
        if (bytes.Length != XWingFormat.PilotFileSize)
            throw new InvalidDataException($"'{Path.GetFileName(fullPath)}' is {bytes.Length} bytes; expected a {XWingFormat.PilotFileSize}-byte X-Wing .PLT pilot file.");

        if (!XWingFormat.LooksLikePilotRecord(bytes))
            throw new InvalidDataException($"'{Path.GetFileName(fullPath)}' failed X-Wing .PLT structural validation.");

        return new PilotFile(fullPath, new PilotRecord(bytes));
    }

    /// <summary>
    /// Creates a one-shot <c>.PLT.bak</c> backup if none exists yet, then writes the 1,706-byte record to disk.
    /// Returns <see langword="true"/> if a new <c>.bak</c> file was created on this save.
    /// </summary>
    public bool Save(bool createBackup = true)
    {
        bool createdBak = false;
        string bakPath = FilePath + ".bak";
        if (createBackup && File.Exists(FilePath) && !File.Exists(bakPath))
        {
            File.Copy(FilePath, bakPath, overwrite: false);
            createdBak = true;
        }

        File.WriteAllBytes(FilePath, Record.ToByteArray());
        Record.TakeDirtyRanges();
        return createdBak;
    }

    /// <summary>Finds the first installed Star Wars: X-Wing CD game folder on disk, or <see langword="null"/>.</summary>
    public static string? FindInstalledGameDirectory()
    {
        foreach (string candidate in GameFacts.DefaultInstallPaths)
        {
            if (Directory.Exists(candidate) && File.Exists(Path.Combine(candidate, GameFacts.MainExecutable)))
                return candidate;
        }
        return null;
    }

    /// <summary>Returns all valid 1,706-byte <c>*.PLT</c> files in <paramref name="directory"/>.</summary>
    public static IReadOnlyList<string> DiscoverPilotFiles(string directory)
    {
        if (string.IsNullOrWhiteSpace(directory) || !Directory.Exists(directory))
            return Array.Empty<string>();

        return Directory.EnumerateFiles(directory, "*.PLT", SearchOption.TopDirectoryOnly)
            .Where(f =>
            {
                try
                {
                    var info = new FileInfo(f);
                    return info.Length == XWingFormat.PilotFileSize;
                }
                catch
                {
                    return false;
                }
            })
            .OrderBy(f => Path.GetFileName(f), StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }
}
