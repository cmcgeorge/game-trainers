using Civilization2MultiplayerGoldTrainer.Game;

namespace Civilization2MultiplayerGoldTrainer.ViewModels;

/// <summary>One entry of a drop-down: the value the game stores and the name the rules give it.</summary>
public sealed record Choice(int Id, string Name)
{
    public override string ToString() => Name;
}

/// <summary>The drop-down lists rows share. Rebuilt whenever the rules change, never per row.</summary>
public sealed class ChoiceLists
{
    public IReadOnlyList<Choice> Governments { get; }
    public IReadOnlyList<Choice> UnitTypes { get; }

    /// <summary>Advances a civ can be set to research, led by "nothing chosen".</summary>
    public IReadOnlyList<Choice> Research { get; }

    /// <summary>Everything a city can be set to build: unit types by id, improvements and wonders by minus their id.</summary>
    public IReadOnlyList<Choice> Production { get; }

    public ChoiceLists(RuleSet rules)
    {
        Governments = rules.Governments.Select((name, id) => new Choice(id, name)).ToArray();
        UnitTypes = rules.UnitTypes.Select(u => new Choice(u.Id, u.Name)).ToArray();

        var research = new List<Choice> { new(-1, "(nothing chosen)") };
        research.AddRange(rules.Techs.Where(t => t.IsResearchable).OrderBy(t => t.Name, StringComparer.CurrentCultureIgnoreCase)
                                     .Select(t => new Choice(t.Id, t.Name)));
        Research = research;

        var production = new List<Choice>();
        production.AddRange(rules.UnitTypes.Select(u => new Choice(u.Id, u.Name)));
        production.AddRange(rules.Improvements.Where(i => i.Id > 0).Select(i => new Choice(-i.Id, i.Name)));
        Production = production;
    }
}

/// <summary>
/// Shared plumbing for rows: route an edit through the host, and report why when it does not happen.
/// A row never raises PropertyChanged for a value the game did not accept — it re-raises the old one,
/// which is what snaps a text box back.
/// </summary>
public abstract class GameRow : ObservableObject
{
    protected IGameHost Host { get; }

    protected GameRow(IGameHost host) => Host = host;

    /// <summary>Runs an edit. False — with a status message — when writes are blocked or the game refused it.</summary>
    protected bool Apply(Func<GameEditor, bool> edit, string refused)
    {
        if (Host.Editor is not { } editor || !Host.WritesAllowed)
        {
            Host.Report("Writes are not available right now — attach to a single-player game or open a save file first.");
            return false;
        }
        if (!edit(editor))
        {
            Host.Report(refused);
            return false;
        }
        Host.Edited();
        return true;
    }

    /// <summary>Runs an edit from the poll loop: no status chatter, no refresh request, just the write.</summary>
    protected bool ApplyQuietly(Func<GameEditor, bool> edit) =>
        Host.Editor is { } editor && Host.WritesAllowed && edit(editor);
}
