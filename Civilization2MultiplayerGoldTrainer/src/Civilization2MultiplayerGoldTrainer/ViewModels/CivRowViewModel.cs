using Civilization2MultiplayerGoldTrainer.Game;

namespace Civilization2MultiplayerGoldTrainer.ViewModels;

/// <summary>
/// One civilization: its treasury, rates, government and research. Each property writes its own field
/// through <see cref="GameEditor"/> and nothing else, so an edit to the treasury cannot disturb research
/// the game has banked since the row was drawn.
/// </summary>
public sealed class CivRowViewModel : GameRow
{
    /// <summary>Civ slot, 1–7.</summary>
    public int Civ { get; }

    public CivRowViewModel(IGameHost host, int civ) : base(host) => Civ = civ;

    private string _name = "";
    public string Name { get => _name; private set { if (SetField(ref _name, value)) OnPropertyChanged(nameof(RowLabel)); } }

    private bool _isHuman;
    public bool IsHuman { get => _isHuman; private set { if (SetField(ref _isHuman, value)) OnPropertyChanged(nameof(RowLabel)); } }

    public string RowLabel => IsHuman ? $"{Name}  (you)" : Name;

    public IReadOnlyList<Choice> GovernmentChoices => Host.Choices.Governments;
    public IReadOnlyList<Choice> ResearchChoices => Host.Choices.Research;

    // --- treasury --------------------------------------------------------------------------------

    private int _treasury;
    public int Treasury
    {
        get => _treasury;
        set
        {
            if (value == _treasury) return;
            if (!Apply(e => e.SetGold(Civ, value),
                       $"{value:N0} gold was refused: the game keeps a treasury between 0 and {GameFacts.MaxTreasury:N0}."))
            {
                OnPropertyChanged();
                return;
            }
            _treasury = value;
            _frozenTreasury = value;
            OnPropertyChanged();
        }
    }

    private int _frozenTreasury;
    private bool _freezeTreasury;

    /// <summary>
    /// Holds the treasury at whatever it reads when ticked (or is edited to afterwards), re-writing it
    /// every poll. Live games only: a save file has no turn to hold it against.
    /// </summary>
    public bool FreezeTreasury
    {
        get => _freezeTreasury;
        set
        {
            if (value && (!Host.WritesAllowed || Host.Editor?.Image.IsLive != true))
            {
                Host.Report("Freezing needs a running single-player game — a save file has nothing to hold a value against.");
                OnPropertyChanged();
                return;
            }
            if (!SetField(ref _freezeTreasury, value)) return;
            _frozenTreasury = _treasury;
            Host.Report(value
                ? $"{Name}: treasury held at {_treasury:N0}. Edit the Treasury cell to hold a different amount."
                : $"{Name}: treasury released.");
        }
    }

    /// <summary>Re-writes a frozen treasury. Write-free while the game already holds the frozen amount.</summary>
    public void ApplyFreeze()
    {
        if (!_freezeTreasury || _treasury == _frozenTreasury) return;
        if (ApplyQuietly(e => e.SetGold(Civ, _frozenTreasury))) { _treasury = _frozenTreasury; OnPropertyChanged(nameof(Treasury)); }
    }

    /// <summary>Drops the freeze without a status message — used when the shell detaches.</summary>
    public void Release() { if (_freezeTreasury) { _freezeTreasury = false; OnPropertyChanged(nameof(FreezeTreasury)); } }

    /// <summary>Sets the treasury to <paramref name="amount"/>.</summary>
    public bool MaxTreasury(int amount)
    {
        if (!Apply(e => e.SetGold(Civ, amount), $"{amount:N0} gold was refused.")) return false;
        _treasury = amount;
        _frozenTreasury = amount;
        OnPropertyChanged(nameof(Treasury));
        return true;
    }

    // --- rates -----------------------------------------------------------------------------------

    private int _tax;
    /// <summary>Tax rate in tenths. Raising it past what science leaves room for lowers science to fit.</summary>
    public int TaxRate
    {
        get => _tax;
        set => SetRates(value, Math.Min(_science, GameFacts.RateTotal - value), nameof(TaxRate));
    }

    private int _science;
    /// <summary>Science rate in tenths. Raising it past what tax leaves room for lowers tax to fit.</summary>
    public int ScienceRate
    {
        get => _science;
        set => SetRates(Math.Min(_tax, GameFacts.RateTotal - value), value, nameof(ScienceRate));
    }

    /// <summary>Luxury rate in tenths: whatever tax and science leave. The game does not store it.</summary>
    public int LuxuryRate => GameFacts.RateTotal - _tax - _science;

    private void SetRates(int tax, int science, string edited)
    {
        if (tax == _tax && science == _science) return;
        if (tax < 0 || science < 0 || tax > GameFacts.RateTotal || science > GameFacts.RateTotal)
        {
            Host.Report("Rates are in tenths: 0 to 10, and tax, luxury and science together make exactly 10.");
            OnPropertyChanged(edited);
            return;
        }
        if (!Apply(e => e.SetRates(Civ, tax, science), "The rates were refused."))
        {
            OnPropertyChanged(edited);
            return;
        }
        _tax = tax;
        _science = science;
        OnPropertyChanged(nameof(TaxRate));
        OnPropertyChanged(nameof(ScienceRate));
        OnPropertyChanged(nameof(LuxuryRate));
    }

    // --- government and research -----------------------------------------------------------------

    private int _government;
    public int Government
    {
        get => _government;
        set
        {
            if (value == _government) return;
            if (!Apply(e => e.SetGovernment(Civ, value), "That government was refused.")) { OnPropertyChanged(); return; }
            _government = value;
            OnPropertyChanged();
            Host.Report($"{Name}: government set to {Host.Rules.GovernmentName(value)}. This writes the government " +
                        "itself rather than starting a revolution, so there is no period of Anarchy.");
        }
    }

    private int _researching;
    public int Researching
    {
        get => _researching;
        set
        {
            if (value == _researching) return;
            if (!Apply(e => e.SetResearching(Civ, value), "That research goal was refused.")) { OnPropertyChanged(); return; }
            _researching = value;
            OnPropertyChanged();
        }
    }

    private int _beakers;
    public int Beakers
    {
        get => _beakers;
        set
        {
            if (value == _beakers) return;
            if (!Apply(e => e.SetBeakers(Civ, value), $"{value:N0} research points were refused: the field holds 0 to {short.MaxValue:N0}."))
            {
                OnPropertyChanged();
                return;
            }
            _beakers = value;
            OnPropertyChanged();
        }
    }

    /// <summary>Banks enough research to finish the current advance at the next end of turn.</summary>
    public bool FinishResearch()
    {
        if (!Apply(e => e.SetBeakers(Civ, GameFacts.ResearchBank), "Research points were refused.")) return false;
        _beakers = GameFacts.ResearchBank;
        OnPropertyChanged(nameof(Beakers));
        return true;
    }

    // --- read-only -------------------------------------------------------------------------------

    private int _techsKnown;
    public int TechsKnown { get => _techsKnown; private set => SetField(ref _techsKnown, value); }

    private int _cityCount;
    public int CityCount { get => _cityCount; private set => SetField(ref _cityCount, value); }

    private int _unitCount;
    public int UnitCount { get => _unitCount; private set => SetField(ref _unitCount, value); }

    /// <summary>Takes the game's current values. Never writes.</summary>
    public void Refresh(ReadOnlySpan<byte> record, string name, bool isHuman, int cities, int units)
    {
        Name = name;
        IsHuman = isHuman;
        if (record.Length < Civ2Layout.CivLiveLength) return;

        Set(ref _treasury, Civ2Layout.I32(record, Civ2Layout.CivGold), nameof(Treasury));
        int tax = record[Civ2Layout.CivTaxRate], science = record[Civ2Layout.CivScienceRate];
        if (tax != _tax || science != _science)
        {
            _tax = tax;
            _science = science;
            OnPropertyChanged(nameof(TaxRate));
            OnPropertyChanged(nameof(ScienceRate));
            OnPropertyChanged(nameof(LuxuryRate));
        }
        Set(ref _government, record[Civ2Layout.CivGovernment], nameof(Government));
        Set(ref _researching, Civ2Layout.I16(record, Civ2Layout.CivResearching), nameof(Researching));
        Set(ref _beakers, Civ2Layout.I16(record, Civ2Layout.CivBeakers), nameof(Beakers));
        TechsKnown = Civ2Layout.CountBits(record.Slice(Civ2Layout.CivTechBits, Civ2Layout.CivTechBitsLength), GameFacts.TechCount);
        CityCount = cities;
        UnitCount = units;
    }

    private void Set(ref int field, int value, string property)
    {
        if (field == value) return;
        field = value;
        OnPropertyChanged(property);
    }
}
