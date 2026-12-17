using Civilization2MultiplayerGoldTrainer.Game;

namespace Civilization2MultiplayerGoldTrainer.ViewModels;

/// <summary>One advance, as a tick box for the civilization selected on the Civilizations tab.</summary>
public sealed class TechRowViewModel : GameRow
{
    private readonly int _civ;

    public int Id { get; }
    public string Name { get; }

    /// <summary>The advances this one needs, by name — what the Civilopedia would show.</summary>
    public string Requires { get; }

    public TechRowViewModel(IGameHost host, int civ, TechInfo tech) : base(host)
    {
        _civ = civ;
        Id = tech.Id;
        Name = tech.Name;
        var needs = new[] { tech.Prereq1, tech.Prereq2 }.Where(p => p >= 0).Select(host.Rules.TechName).ToArray();
        Requires = needs.Length == 0 ? "" : string.Join(", ", needs);
    }

    private bool _known;
    /// <summary>Whether the civ has this advance. Ticking grants it; unticking takes it away.</summary>
    public bool Known
    {
        get => _known;
        set
        {
            if (value == _known) return;
            bool ok = value
                ? Apply(e => e.GrantTech(_civ, Id), $"{Name} could not be granted.")
                : Apply(e => e.RevokeTech(_civ, Id), $"{Name} could not be removed.");
            if (!ok) { OnPropertyChanged(); return; }
            _known = value;
            OnPropertyChanged();
        }
    }

    /// <summary>Takes the game's current value. Never writes.</summary>
    public void Refresh(ReadOnlySpan<byte> civRecord)
    {
        bool known = GameEditor.HasTech(civRecord, Id);
        if (known == _known) return;
        _known = known;
        OnPropertyChanged(nameof(Known));
    }
}

/// <summary>One city building, as a tick box for the city selected on the Cities tab.</summary>
public sealed class ImprovementRowViewModel : GameRow
{
    private readonly int _city;

    public int Id { get; }
    public string Name { get; }
    public int Upkeep { get; }

    /// <summary>Name plus its gold-per-turn upkeep, because every tick here is a standing cost.</summary>
    public string Label => Upkeep > 0 ? $"{Name}  ({Upkeep} gold/turn)" : Name;

    public ImprovementRowViewModel(IGameHost host, int city, ImprovementInfo improvement) : base(host)
    {
        _city = city;
        Id = improvement.Id;
        Name = improvement.Name;
        Upkeep = improvement.Upkeep;
    }

    private bool _owned;
    public bool Owned
    {
        get => _owned;
        set
        {
            if (value == _owned) return;
            if (!Apply(e => e.SetCityImprovement(_city, Id, value), $"{Name} could not be changed.")) { OnPropertyChanged(); return; }
            _owned = value;
            OnPropertyChanged();
        }
    }

    /// <summary>Takes the game's current value. Never writes.</summary>
    public void Refresh(ReadOnlySpan<byte> cityRecord)
    {
        bool owned = GameEditor.HasImprovement(cityRecord, Id);
        if (owned == _owned) return;
        _owned = owned;
        OnPropertyChanged(nameof(Owned));
    }
}

/// <summary>
/// One Wonder of the World, relative to the city selected on the Cities tab: where it stands now, and a
/// tick box that puts it in the selected city or returns it to "not yet built".
/// </summary>
public sealed class WonderRowViewModel : GameRow
{
    private readonly int _city;

    /// <summary>Position in the header's wonder table, 0–27.</summary>
    public int Index { get; }

    public string Name { get; }

    public WonderRowViewModel(IGameHost host, int city, ImprovementInfo wonder) : base(host)
    {
        _city = city;
        Index = wonder.WonderIndex;
        Name = wonder.Name;
    }

    private int _location = Civ2Layout.WonderUnbuilt;

    /// <summary>Where the wonder stands: a city's name, or a dash while nobody has built it.</summary>
    public string Location => _location == Civ2Layout.WonderUnbuilt ? "—"
                            : _location < 0 ? "(lost)"
                            : Host.CityName(_location);

    /// <summary>
    /// Whether the wonder stands in the selected city. Ticking moves it here — from wherever it was,
    /// including another civilization's city — and unticking returns it to unbuilt.
    /// </summary>
    public bool Here
    {
        get => _location == _city;
        set
        {
            if (value == Here) return;
            int target = value ? _city : Civ2Layout.WonderUnbuilt;
            if (!Apply(e => e.SetWonderCity(Index, target), $"{Name} could not be moved.")) { OnPropertyChanged(); return; }
            _location = target;
            OnPropertyChanged();
            OnPropertyChanged(nameof(Location));
        }
    }

    /// <summary>Takes the game's current value. Never writes.</summary>
    public void Refresh(ReadOnlySpan<byte> header)
    {
        int location = GameEditor.WonderCity(header, Index);
        if (location == _location) { OnPropertyChanged(nameof(Location)); return; }   // a city may have been renamed
        _location = location;
        OnPropertyChanged(nameof(Here));
        OnPropertyChanged(nameof(Location));
    }
}
