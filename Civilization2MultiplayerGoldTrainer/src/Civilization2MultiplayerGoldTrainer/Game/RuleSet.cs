using System.IO;
using System.Text;
using Civilization2MultiplayerGoldTrainer.Memory;

namespace Civilization2MultiplayerGoldTrainer.Game;

/// <summary>One advance. Prerequisites are advance ids, or <see cref="Civ2Layout.PrereqNone"/> / <see cref="Civ2Layout.PrereqNever"/>.</summary>
public sealed record TechInfo(int Id, string Name, string Abbreviation, int Prereq1, int Prereq2, int Epoch, int Category)
{
    /// <summary>Whether the slot is a real advance. Spare slots carry "no" as their prerequisite and can never be researched.</summary>
    public bool IsResearchable => Prereq1 != Civ2Layout.PrereqNever && Name.Length > 0;
}

/// <summary>One city improvement or Wonder of the World. Cost is in rows of ten shields.</summary>
public sealed record ImprovementInfo(int Id, string Name, int Cost, int Upkeep, int Prereq)
{
    /// <summary>Whether this entry is a Wonder of the World rather than a city building.</summary>
    public bool IsWonder => Id >= GameFacts.FirstWonderId;

    /// <summary>Position in the header's wonder table, valid when <see cref="IsWonder"/>.</summary>
    public int WonderIndex => Id - GameFacts.FirstWonderId;
}

/// <summary>
/// One unit type. <paramref name="Move"/> is in parts of a square (the road multiplier, three in the
/// stock rules) and <paramref name="HitPoints"/> is the real figure, ten per point in the rules file.
/// </summary>
public sealed record UnitTypeInfo(int Id, string Name, int Domain, int Move, int Attack, int Defense,
                                  int HitPoints, int Firepower, int Cost, int Hold, int Prereq, int Obsolete)
{
    /// <summary>Land, air or sea.</summary>
    public string DomainName => Domain switch { 0 => "Land", 1 => "Air", 2 => "Sea", _ => "?" };
}

/// <summary>
/// The game's string pool: one buffer of NUL-separated strings, indexed by position.
///
/// The game finds string <i>n</i> by walking the buffer — skip to a NUL, skip the NULs, count one —
/// so a run of several NULs separates two strings just as one does, and this tokeniser has to agree
/// with that exactly or every index after the first such run comes out one off.
/// </summary>
public sealed class StringPool
{
    private readonly List<string> _strings;

    private StringPool(List<string> strings) => _strings = strings;

    /// <summary>Number of strings recovered.</summary>
    public int Count => _strings.Count;

    /// <summary>String <paramref name="index"/>, or empty when the pool does not reach that far.</summary>
    public string Get(uint index) => index < (uint)_strings.Count ? _strings[(int)index] : "";

    /// <summary>Tokenises a buffer the way the game's own lookup walks it.</summary>
    public static StringPool Parse(ReadOnlySpan<byte> buffer)
    {
        var strings = new List<string>();
        int i = 0;
        while (i < buffer.Length)
        {
            int end = buffer[i..].IndexOf((byte)0);
            if (end < 0) break;                              // an unterminated tail is not a string yet
            strings.Add(Encoding.Latin1.GetString(buffer.Slice(i, end)));
            i += end;
            while (i < buffer.Length && buffer[i] == 0) i++;
        }
        return new StringPool(strings);
    }

    /// <summary>
    /// Reads the pool out of a process, following the pointer stored at <paramref name="pointerAddress"/>
    /// and reading on until at least <paramref name="needIndex"/> strings are in hand or memory runs out.
    /// </summary>
    public static StringPool? Read(IMemorySource mem, nuint pointerAddress, int needIndex)
    {
        byte[] pointer = mem.Read(pointerAddress, 4);
        if (pointer.Length != 4) return null;
        nuint start = BitConverter.ToUInt32(pointer);
        if (start == 0) return null;

        // One page at a time, each read ending on a page boundary. A process read is all-or-nothing, so
        // a larger read that ran off the end of the pool's allocation would fail whole and lose strings
        // that were perfectly readable; page-sized steps lose nothing and stop exactly where memory does.
        const int Page = 0x1000;
        const int Limit = 0x100000;                          // far more than any ruleset's text
        using var buffer = new MemoryStream();
        StringPool? pool = null;
        while (buffer.Length < Limit)
        {
            nuint at = start + (nuint)buffer.Length;
            int count = Page - (int)(at & (Page - 1));
            byte[] chunk = mem.Read(at, count);
            if (chunk.Length != count) break;
            buffer.Write(chunk, 0, chunk.Length);
            pool = Parse(buffer.GetBuffer().AsSpan(0, (int)buffer.Length));
            if (pool.Count > needIndex + 1) break;
        }
        return pool;
    }
}

/// <summary>
/// The rules a game is being played under: the names and numbers of its advances, improvements, unit
/// types, governments and tribes.
///
/// <para>Read out of the running game whenever possible, because Civilization II ships dozens of
/// scenarios and each substitutes its own <c>RULES.TXT</c> — a baked table would name a scenario's
/// units wrongly. For a save file the rules come from a <c>RULES.TXT</c> beside it, and failing that
/// from the stock rules.</para>
/// </summary>
public sealed class RuleSet
{
    public IReadOnlyList<TechInfo> Techs { get; }
    public IReadOnlyList<ImprovementInfo> Improvements { get; }
    public IReadOnlyList<UnitTypeInfo> UnitTypes { get; }
    public IReadOnlyList<string> Governments { get; }
    public IReadOnlyList<string> Tribes { get; }

    /// <summary>Parts of a square a movement point is divided into.</summary>
    public int MoveMultiplier { get; }

    /// <summary>Where these rules came from, for the status line and the Reference tab.</summary>
    public string Source { get; }

    public RuleSet(IReadOnlyList<TechInfo> techs, IReadOnlyList<ImprovementInfo> improvements,
                   IReadOnlyList<UnitTypeInfo> unitTypes, IReadOnlyList<string> governments,
                   IReadOnlyList<string> tribes, int moveMultiplier, string source)
    {
        Techs = techs;
        Improvements = improvements;
        UnitTypes = unitTypes;
        Governments = governments;
        Tribes = tribes;
        MoveMultiplier = moveMultiplier;
        Source = source;
    }

    /// <summary>The stock rules of the unmodified game.</summary>
    public static RuleSet Default { get; } = new(
        DefaultRules.Techs, DefaultRules.Improvements, DefaultRules.UnitTypes, DefaultRules.Governments,
        DefaultRules.Tribes, DefaultRules.MoveMultiplier, "the built-in stock rules");

    public string TechName(int id) => id >= 0 && id < Techs.Count ? Techs[id].Name : $"Advance {id}";
    public string ImprovementName(int id) => id >= 0 && id < Improvements.Count ? Improvements[id].Name : $"Improvement {id}";
    public string UnitTypeName(int id) => id >= 0 && id < UnitTypes.Count ? UnitTypes[id].Name : $"Unit type {id}";
    public string GovernmentName(int id) => id >= 0 && id < Governments.Count ? Governments[id] : $"Government {id}";
    public string TribeName(int leader) => leader >= 0 && leader < Tribes.Count ? Tribes[leader] : $"Tribe {leader}";

    /// <summary>
    /// Name of what a city is building, from the signed production byte: a unit type when zero or
    /// above, an improvement when negative.
    /// </summary>
    public string ProductionName(int building) => building >= 0 ? UnitTypeName(building) : ImprovementName(-building);

    /// <summary>Shields needed to finish what a city is building, or 0 when the byte names nothing known.</summary>
    public int ProductionCost(int building)
    {
        if (building >= 0) return building < UnitTypes.Count ? UnitTypes[building].Cost * DefaultRules.ShieldRows : 0;
        int id = -building;
        return id < Improvements.Count ? Improvements[id].Cost * DefaultRules.ShieldRows : 0;
    }

    // --- from the running game ---------------------------------------------------------------

    /// <summary>
    /// Reads the rules out of a located game. Any table that does not validate, or whose names cannot
    /// be resolved, falls back to the stock table for that kind alone — a missing string pool costs the
    /// scenario's names, not the trainer.
    /// </summary>
    public static RuleSet FromMemory(IMemorySource mem, Civ2Location loc)
    {
        byte[] unitTable = mem.Read(loc.UnitTypes, GameFacts.UnitTypeCount * Civ2Layout.UnitTypeSize);
        byte[] impTable = mem.Read(loc.Improvements, GameFacts.ImprovementCount * Civ2Layout.ImprovementSize);
        byte[] techTable = loc.Techs != 0
            ? mem.Read(loc.Techs, GameFacts.TechCount * Civ2Layout.TechSize)
            : Array.Empty<byte>();
        byte[] govTable = mem.Read(loc.GovernmentNames, GameFacts.GovernmentCount * 4);
        byte[] leaderTable = mem.Read(loc.Leaders, GameFacts.LeaderCount * Civ2Layout.LeaderSize);

        bool unitsOk = Civ2Layout.ValidateUnitTypeTable(unitTable);
        bool impsOk = Civ2Layout.ValidateImprovementTable(impTable);
        bool techsOk = Civ2Layout.ValidateTechTable(techTable);

        // The unit names are the last of the rule strings the trainer needs, so their final index
        // bounds how much of the pool has to be read.
        int need = unitsOk
            ? (int)Civ2Layout.U32(unitTable, (GameFacts.UnitTypeCount - 1) * Civ2Layout.UnitTypeSize) + 256
            : 0x800;
        StringPool? pool = loc.StringPool != 0 ? StringPool.Read(mem, loc.StringPool, need) : null;
        if (pool == null) return WithSource(Default, "the built-in stock rules (the game's string pool could not be read)");

        var techs = techsOk ? ReadTechs(techTable, pool) : null;
        var imps = impsOk ? ReadImprovements(impTable, pool) : null;
        var units = unitsOk ? ReadUnitTypes(unitTable, pool) : null;
        var govs = ReadGovernments(govTable, pool);
        var tribes = ReadTribes(leaderTable, pool);

        bool complete = techs != null && imps != null && units != null && govs != null && tribes != null;
        return new RuleSet(
            techs ?? DefaultRules.Techs,
            imps ?? DefaultRules.Improvements,
            units ?? DefaultRules.UnitTypes,
            govs ?? DefaultRules.Governments,
            tribes ?? DefaultRules.Tribes,
            DefaultRules.MoveMultiplier,
            complete ? "the running game's own rule tables" : "the running game, with the stock rules filling the tables that could not be read");
    }

    private static RuleSet WithSource(RuleSet rules, string source) =>
        new(rules.Techs, rules.Improvements, rules.UnitTypes, rules.Governments, rules.Tribes, rules.MoveMultiplier, source);

    private static int Prereq(byte value) => value switch { 0xFF => Civ2Layout.PrereqNone, 0xFE => Civ2Layout.PrereqNever, _ => value };

    private static TechInfo[]? ReadTechs(byte[] table, StringPool pool)
    {
        var result = new TechInfo[GameFacts.TechCount];
        for (int i = 0; i < result.Length; i++)
        {
            var rec = table.AsSpan(i * Civ2Layout.TechSize, Civ2Layout.TechSize);
            string name = pool.Get(Civ2Layout.U32(rec, Civ2Layout.TechName));
            if (name.Length == 0) return null;
            result[i] = new TechInfo(i, name, Civ2Layout.Text(rec.Slice(Civ2Layout.TechAbbr, 4)),
                                     Prereq(rec[Civ2Layout.TechPrereq1]), Prereq(rec[Civ2Layout.TechPrereq2]),
                                     rec[Civ2Layout.TechEpoch], rec[Civ2Layout.TechCategory]);
        }
        return result;
    }

    private static ImprovementInfo[]? ReadImprovements(byte[] table, StringPool pool)
    {
        var result = new ImprovementInfo[GameFacts.ImprovementCount];
        for (int i = 0; i < result.Length; i++)
        {
            var rec = table.AsSpan(i * Civ2Layout.ImprovementSize, Civ2Layout.ImprovementSize);
            string name = pool.Get(Civ2Layout.U32(rec, Civ2Layout.ImpName));
            if (name.Length == 0) return null;
            result[i] = new ImprovementInfo(i, name, rec[Civ2Layout.ImpCost], rec[Civ2Layout.ImpUpkeep],
                                            Prereq(rec[Civ2Layout.ImpPrereq]));
        }
        return result;
    }

    private static UnitTypeInfo[]? ReadUnitTypes(byte[] table, StringPool pool)
    {
        var result = new UnitTypeInfo[GameFacts.UnitTypeCount];
        for (int i = 0; i < result.Length; i++)
        {
            var rec = table.AsSpan(i * Civ2Layout.UnitTypeSize, Civ2Layout.UnitTypeSize);
            string name = pool.Get(Civ2Layout.U32(rec, Civ2Layout.UtName));
            if (name.Length == 0) return null;
            result[i] = new UnitTypeInfo(i, name, rec[Civ2Layout.UtDomain], rec[Civ2Layout.UtMove],
                                         rec[Civ2Layout.UtAttack], rec[Civ2Layout.UtDefense],
                                         rec[Civ2Layout.UtHitPoints], rec[Civ2Layout.UtFirepower],
                                         rec[Civ2Layout.UtCost], rec[Civ2Layout.UtHold],
                                         Prereq(rec[Civ2Layout.UtPrereq]), Prereq(rec[Civ2Layout.UtObsolete]));
        }
        return result;
    }

    private static string[]? ReadGovernments(byte[] table, StringPool pool)
    {
        if (table.Length < GameFacts.GovernmentCount * 4) return null;
        var result = new string[GameFacts.GovernmentCount];
        for (int i = 0; i < result.Length; i++)
        {
            result[i] = pool.Get(Civ2Layout.U32(table, i * 4));
            if (result[i].Length == 0) return null;
        }
        return result;
    }

    private static string[]? ReadTribes(byte[] table, StringPool pool)
    {
        if (table.Length < GameFacts.LeaderCount * Civ2Layout.LeaderSize) return null;
        var result = new string[GameFacts.LeaderCount];
        for (int i = 0; i < result.Length; i++)
        {
            result[i] = pool.Get(Civ2Layout.U16(table, i * Civ2Layout.LeaderSize + Civ2Layout.LeaderTribe));
            if (result[i].Length == 0) return null;
        }
        return result;
    }

    // --- from RULES.TXT ----------------------------------------------------------------------

    /// <summary>
    /// Parses the text of a <c>RULES.TXT</c>. Returns null when a section the trainer needs is missing
    /// or has the wrong number of rows, so a foreign or damaged file is ignored rather than half-used.
    /// </summary>
    public static RuleSet? FromRulesText(string text, string source)
    {
        string[] lines = text.Split('\n');
        var techRows = Section(lines, "CIVILIZE");
        var impRows = Section(lines, "IMPROVE");
        var unitRows = Section(lines, "UNITS");
        var govRows = Section(lines, "GOVERNMENTS");
        var leaderRows = Section(lines, "LEADERS");
        var cosmic = Section(lines, "COSMIC");
        if (techRows.Count != GameFacts.TechCount || impRows.Count != GameFacts.ImprovementCount ||
            unitRows.Count != GameFacts.UnitTypeCount || govRows.Count != GameFacts.GovernmentCount ||
            leaderRows.Count != GameFacts.LeaderCount)
            return null;

        int multiplier = DefaultRules.MoveMultiplier;
        if (cosmic.Count > 0 && int.TryParse(Fields(cosmic[0])[0], out int m) && m is > 0 and < 16) multiplier = m;

        // Advances are cross-referenced by the abbreviation in each row's trailing comment.
        var abbreviations = new Dictionary<string, int>(StringComparer.Ordinal);
        for (int i = 0; i < techRows.Count; i++)
        {
            string abbr = Comment(techRows[i]);
            if (abbr.Length > 0) abbreviations[abbr] = i;
        }
        int Tech(string token) => token switch
        {
            "nil" => Civ2Layout.PrereqNone,
            "no" => Civ2Layout.PrereqNever,
            _ => abbreviations.TryGetValue(token, out int id) ? id : Civ2Layout.PrereqNone,
        };

        try
        {
            var techs = new TechInfo[techRows.Count];
            for (int i = 0; i < techs.Length; i++)
            {
                string[] f = Fields(techRows[i]);
                techs[i] = new TechInfo(i, f[0], Comment(techRows[i]), Tech(f[3]), Tech(f[4]), int.Parse(f[5]), int.Parse(f[6]));
            }

            var imps = new ImprovementInfo[impRows.Count];
            for (int i = 0; i < imps.Length; i++)
            {
                string[] f = Fields(impRows[i]);
                imps[i] = new ImprovementInfo(i, f[0], int.Parse(f[1]), int.Parse(f[2]), Tech(f[3]));
            }

            var units = new UnitTypeInfo[unitRows.Count];
            for (int i = 0; i < units.Length; i++)
            {
                string[] f = Fields(unitRows[i]);
                units[i] = new UnitTypeInfo(i, f[0], int.Parse(f[2]), Number(f[3]) * multiplier, Number(f[5]), Number(f[6]),
                                            Number(f[7]) * 10, Number(f[8]), int.Parse(f[9]), int.Parse(f[10]),
                                            Tech(f[12]), Tech(f[1]));
            }

            var govs = govRows.Select(r => Fields(r)[0]).ToArray();
            var tribes = leaderRows.Select(r => Fields(r)[5]).ToArray();
            return new RuleSet(techs, imps, units, govs, tribes, multiplier, source);
        }
        catch (Exception ex) when (ex is FormatException or IndexOutOfRangeException or OverflowException)
        {
            return null;
        }
    }

    /// <summary>Leading digits of a column such as "1.", "2h" or "10a".</summary>
    private static int Number(string token)
    {
        int end = 0;
        while (end < token.Length && char.IsDigit(token[end])) end++;
        return int.Parse(token[..end]);
    }

    private static string[] Fields(string row)
    {
        int semi = row.IndexOf(';');
        string body = semi >= 0 ? row[..semi] : row;
        return body.Split(',').Select(f => f.Trim()).ToArray();
    }

    /// <summary>
    /// The first word of a row's trailing comment — an advance's abbreviation. Only the first word: the
    /// stock file annotates one row further ("Plu  (Cst &amp; Pot)").
    /// </summary>
    private static string Comment(string row)
    {
        int semi = row.IndexOf(';');
        if (semi < 0) return "";
        string[] words = row[(semi + 1)..].Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        return words.Length > 0 ? words[0] : "";
    }

    /// <summary>The data rows of one <c>@SECTION</c>: everything up to the first blank line after the rows begin.</summary>
    private static List<string> Section(string[] lines, string name)
    {
        var rows = new List<string>();
        int i = Array.FindIndex(lines, l => l.Trim() == "@" + name);
        if (i < 0) return rows;
        for (i++; i < lines.Length; i++)
        {
            string line = lines[i].TrimEnd('\r');
            string trimmed = line.Trim();
            if (trimmed.StartsWith('@')) break;
            if (trimmed.Length == 0)
            {
                if (rows.Count > 0) break;
                continue;
            }
            if (trimmed.StartsWith(';')) continue;
            rows.Add(line);
        }
        return rows;
    }
}
