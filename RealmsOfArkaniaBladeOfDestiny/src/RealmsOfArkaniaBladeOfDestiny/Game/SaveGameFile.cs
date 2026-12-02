using System.Buffers.Binary;
using System.IO;
using System.Text;

namespace RealmsOfArkaniaBladeOfDestiny.Game;

/// <summary>
/// Offline reader and writer for both <c>.GAM</c> save files (e.g. <c>START___.GAM</c>)
/// and standalone <c>.CHR</c> hero files (e.g. <c>ARBOSH.CHR</c>).
/// Automatically creates a one-shot <c>.bak</c> file before overwriting an existing file
/// and preserves all untouched bytes verbatim.
/// </summary>
public sealed class SaveGameFile
{
    public static readonly byte[] GamMagicBytes = Encoding.ASCII.GetBytes("DSA VERSION\0");
    public static readonly byte[] GamVersionBytes = [0x01, 0x01, 0x03, 0x00];

    public const int GamMagicOffset = 0x0000;
    public const int GamVersionOffset = 0x000C;
    public const int GamChrOffsetField = 0x0010;
    public const int GamStatusBlockOffset = 0x0014;
    public const int MinGamHeaderSize = GamStatusBlockOffset + WorldStateFormat.BlockSize;

    private readonly byte[] _rawFileBytes;

    private SaveGameFile(string filePath, bool isCharacterFile, byte[] rawBytes, int chrSectionOffset, List<HeroRecord> heroes, WorldStateRecord? worldState)
    {
        FilePath = filePath;
        IsCharacterFile = isCharacterFile;
        _rawFileBytes = rawBytes;
        ChrSectionOffset = chrSectionOffset;
        Heroes = heroes;
        WorldState = worldState;
    }

    public string FilePath { get; }
    public bool IsCharacterFile { get; }
    public int ChrSectionOffset { get; }
    public IReadOnlyList<HeroRecord> Heroes { get; }
    public WorldStateRecord? WorldState { get; }

    public static bool IsValidGamBytes(ReadOnlySpan<byte> data, out int chrSectionOffset, out int heroCount)
    {
        chrSectionOffset = 0;
        heroCount = 0;

        if (data.Length < MinGamHeaderSize) return false;
        if (!data.Slice(GamMagicOffset, GamMagicBytes.Length).SequenceEqual(GamMagicBytes))
            return false;
        if (!data.Slice(GamVersionOffset, GamVersionBytes.Length).SequenceEqual(GamVersionBytes))
            return false;

        uint rawChrOff = BinaryPrimitives.ReadUInt32LittleEndian(data.Slice(GamChrOffsetField, 4));
        if (rawChrOff < MinGamHeaderSize || rawChrOff > data.Length)
            return false;

        chrSectionOffset = (int)rawChrOff;
        var statusPrefix = data.Slice(GamStatusBlockOffset, WorldStateFormat.LivePrefixLength);
        if (!WorldStateFormat.LooksLikeStatusPrefix(statusPrefix))
            return false;

        int remaining = data.Length - chrSectionOffset;
        int maxPossibleSlots = remaining / HeroFormat.RecordSize;
        if (maxPossibleSlots < 1) return false;

        byte declaredTotal = statusPrefix[WorldStateFormat.TotalHeroesRelOffset];
        if (declaredTotal < 1 || declaredTotal > GameFacts.TotalHeroSlots || declaredTotal > maxPossibleSlots)
            return false;

        heroCount = declaredTotal;

        for (int i = 0; i < heroCount; i++)
        {
            var slice = data.Slice(chrSectionOffset + i * HeroFormat.RecordSize, HeroFormat.RecordSize);
            if (!HeroFormat.IsEmptySlot(slice) && !HeroFormat.LooksLikeOccupiedHero(slice))
                return false;
        }

        return true;
    }

    public static SaveGameFile Load(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("File path is required.", nameof(filePath));

        byte[] raw = File.ReadAllBytes(filePath);
        return LoadFromBytes(filePath, raw);
    }

    public static SaveGameFile LoadFromBytes(string filePath, byte[] raw)
    {
        ArgumentNullException.ThrowIfNull(raw);

        // Case 1: Standalone 1,754-byte .CHR file
        if (raw.Length == HeroFormat.RecordSize && HeroFormat.LooksLikeOccupiedHero(raw))
        {
            var hero = new HeroRecord(raw);
            return new SaveGameFile(filePath, isCharacterFile: true, (byte[])raw.Clone(), 0, [hero], worldState: null);
        }

        // Case 2: .GAM save file
        if (!IsValidGamBytes(raw, out int chrOffset, out int count))
        {
            throw new InvalidDataException(
                $"'{Path.GetFileName(filePath)}' is neither a valid 1,754-byte .CHR hero file nor a valid 'DSA VERSION' .GAM save file.");
        }

        var heroes = new List<HeroRecord>(count);
        for (int i = 0; i < count; i++)
        {
            byte[] slice = new byte[HeroFormat.RecordSize];
            Array.Copy(raw, chrOffset + i * HeroFormat.RecordSize, slice, 0, HeroFormat.RecordSize);
            heroes.Add(new HeroRecord(slice));
        }

        var worldState = new WorldStateRecord(raw.AsSpan(GamStatusBlockOffset, WorldStateFormat.LivePrefixLength));
        return new SaveGameFile(filePath, isCharacterFile: false, (byte[])raw.Clone(), chrOffset, heroes, worldState);
    }

    /// <summary>
    /// Serializes all modified hero and world-state bytes back into a copy of the original file buffer,
    /// leaving every untouched byte identical.
    /// </summary>
    public byte[] ToBytes()
    {
        byte[] output = (byte[])_rawFileBytes.Clone();

        if (IsCharacterFile)
        {
            Heroes[0].RawBytes.CopyTo(output);
            return output;
        }

        if (WorldState is not null)
        {
            WorldState.RawPrefix.CopyTo(output.AsSpan(GamStatusBlockOffset, WorldStateFormat.LivePrefixLength));
        }

        for (int i = 0; i < Heroes.Count; i++)
        {
            int dstOff = ChrSectionOffset + i * HeroFormat.RecordSize;
            if (dstOff + HeroFormat.RecordSize <= output.Length)
            {
                Heroes[i].RawBytes.CopyTo(output.AsSpan(dstOff, HeroFormat.RecordSize));
            }
        }

        return output;
    }

    /// <summary>
    /// Writes the updated save or character file to <paramref name="targetPath"/> (defaults to <see cref="FilePath"/>).
    /// Creates a one-shot <c>.bak</c> backup if one does not already exist.
    /// </summary>
    public string? Save(string? targetPath = null)
    {
        string path = targetPath ?? FilePath;
        string? backupCreated = null;

        if (File.Exists(path))
        {
            string bakPath = path + ".bak";
            if (!File.Exists(bakPath))
            {
                File.Copy(path, bakPath, overwrite: false);
                backupCreated = bakPath;
            }
        }

        byte[] updated = ToBytes();
        File.WriteAllBytes(path, updated);
        Array.Copy(updated, _rawFileBytes, updated.Length);

        foreach (var h in Heroes) h.ClearDirty();
        WorldState?.ClearDirty();

        return backupCreated;
    }
}
