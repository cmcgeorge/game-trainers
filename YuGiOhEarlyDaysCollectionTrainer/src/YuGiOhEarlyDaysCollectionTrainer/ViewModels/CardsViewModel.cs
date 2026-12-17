using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using System.Windows.Input;
using YuGiOhEarlyDaysCollectionTrainer.Game;

namespace YuGiOhEarlyDaysCollectionTrainer.ViewModels;

/// <summary>One card (or die) in the collection grid.</summary>
public sealed class CardRowViewModel : ObservableObject
{
    private int _copies;
    private int _stored;
    private int _inDeck;
    private int _inSideDeck;
    private bool _known = true;

    public CardRowViewModel(int index, int number, string name, int max)
    {
        Index = index;
        Number = number;
        Name = name;
        Max = max;
    }

    /// <summary>Zero-based position in the store.</summary>
    public int Index { get; }

    /// <summary>The number shown for the entry.</summary>
    public int Number { get; }

    public string Name { get; }

    public int Max { get; }

    /// <summary>The count as edited; differs from what the game holds until Apply is pressed.</summary>
    public int Copies
    {
        get => _copies;
        set
        {
            if (SetField(ref _copies, Math.Clamp(value, 0, Max))) OnPropertyChanged(nameof(IsDirty));
        }
    }

    /// <summary>The count last read from the game.</summary>
    public int Stored => _stored;

    /// <summary>False when the game marks the card as never owned.</summary>
    public bool Known => _known;

    public string StoredText => _known ? _stored.ToString() : "never owned";

    public int InDeck
    {
        get => _inDeck;
        private set => SetField(ref _inDeck, value);
    }

    public int InSideDeck
    {
        get => _inSideDeck;
        private set => SetField(ref _inSideDeck, value);
    }

    public bool IsDirty => _copies != _stored;

    /// <summary>Takes a fresh reading. An entry the user is editing keeps its pending value unless told otherwise.</summary>
    public void Load(CardCount count, bool discardEdits)
    {
        bool wasDirty = IsDirty;
        _stored = count.Copies;
        _known = count.Known;
        InDeck = count.InDeck;
        InSideDeck = count.InSideDeck;
        if (discardEdits || !wasDirty)
        {
            _copies = count.Copies;     // shown as stored, even above Max; the setter clamps only what the user types
            OnPropertyChanged(nameof(Copies));
        }
        OnPropertyChanged(nameof(Stored));
        OnPropertyChanged(nameof(StoredText));
        OnPropertyChanged(nameof(IsDirty));
    }
}

/// <summary>The Cards tab: the located game's trunk, one row per card, with per-card and bulk edits.</summary>
public sealed class CardsViewModel : ObservableObject
{
    private readonly IGameHost _host;
    private readonly ICollectionView _view;
    private string _filter = "";
    private bool _ownedOnly;
    private string _bulkCopies = "3";
    private string _summary = "No game located.";
    private string _layoutNote = "";
    private string _numberHeader = "No.";
    private bool _hasStore;
    private bool _hasNames;
    private bool _showsDeckColumns;

    public CardsViewModel(IGameHost host)
    {
        _host = host;
        _view = CollectionViewSource.GetDefaultView(Rows);
        _view.Filter = o => Matches((CardRowViewModel)o);

        RefreshCommand = new RelayCommand(() => Refresh(discardEdits: true), () => HasStore);
        ApplyCommand = new RelayCommand(Apply, () => HasStore);
        SetAllCommand = new RelayCommand(SetAll, () => HasStore);
        SetShownCommand = new RelayCommand(SetShown, () => HasStore);
    }

    public ObservableCollection<CardRowViewModel> Rows { get; } = [];
    public ICollectionView View => _view;

    public ICommand RefreshCommand { get; }
    public ICommand ApplyCommand { get; }
    public ICommand SetAllCommand { get; }
    public ICommand SetShownCommand { get; }

    public string Filter
    {
        get => _filter;
        set
        {
            if (SetField(ref _filter, value ?? "")) _view.Refresh();
        }
    }

    public bool OwnedOnly
    {
        get => _ownedOnly;
        set
        {
            if (SetField(ref _ownedOnly, value)) _view.Refresh();
        }
    }

    public string BulkCopies
    {
        get => _bulkCopies;
        set => SetField(ref _bulkCopies, value);
    }

    public string Summary
    {
        get => _summary;
        private set => SetField(ref _summary, value);
    }

    public string LayoutNote
    {
        get => _layoutNote;
        private set => SetField(ref _layoutNote, value);
    }

    public string NumberHeader
    {
        get => _numberHeader;
        private set => SetField(ref _numberHeader, value);
    }

    public bool HasStore
    {
        get => _hasStore;
        private set
        {
            if (!SetField(ref _hasStore, value)) return;
            OnPropertyChanged(nameof(HasNoStore));
            (RefreshCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (ApplyCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (SetAllCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (SetShownCommand as RelayCommand)?.RaiseCanExecuteChanged();
        }
    }

    public bool HasNoStore => !_hasStore;

    public bool HasNames
    {
        get => _hasNames;
        private set => SetField(ref _hasNames, value);
    }

    public bool ShowsDeckColumns
    {
        get => _showsDeckColumns;
        private set => SetField(ref _showsDeckColumns, value);
    }

    private bool Matches(CardRowViewModel row)
    {
        bool marked = _host.Profile?.Cards?.EmptyMarker is >= 0;
        if (_ownedOnly && (marked ? !row.Known : row.Stored == 0 && row.InDeck == 0 && row.InSideDeck == 0)) return false;
        if (_filter.Length == 0) return true;
        return row.Name.Contains(_filter, StringComparison.OrdinalIgnoreCase)
            || row.Number.ToString().Contains(_filter, StringComparison.Ordinal);
    }

    /// <summary>Rebuilds the grid for a newly located game.</summary>
    public void OnSessionChanged()
    {
        Rows.Clear();
        if (_filter.Length > 0)
        {
            _filter = "";                       // a filter typed for the last game would hide this one's rows
            OnPropertyChanged(nameof(Filter));
        }
        var bus = _host.Bus;
        var layout = _host.Profile?.Cards;
        if (bus is null || layout is null)
        {
            HasStore = false;
            HasNames = false;
            ShowsDeckColumns = false;
            LayoutNote = "";
            Summary = _host.Session is null
                ? "No game located."
                : "This game keeps no card collection the trainer knows how to edit.";
            return;
        }

        string[]? names = _host.Profile!.Names is { } table ? CardNames.Load(bus, table) : null;
        if (names is not null && names.Length != layout.Count) names = null;

        string noun = char.ToUpperInvariant(layout.Noun[0]) + layout.Noun[1..];
        for (int i = 0; i < layout.Count; i++)
        {
            int number = layout.FirstNumber + i;
            string name = names is not null && names[i].Length > 0 ? names[i] : $"{noun} {number}";
            Rows.Add(new CardRowViewModel(i, number, name, layout.MaxCopies));
        }

        HasStore = true;
        HasNames = names is not null;
        ShowsDeckColumns = layout.DeckShift >= 0;
        NumberHeader = layout.NumberIsGameNumber ? "No." : "Index";
        LayoutNote = $"{EvidenceText.Tag(layout.Evidence)} {layout.Note}"
            + (layout.NumberIsGameNumber ? "" : " The index is the entry's position in the game's internal table, not a number the game shows.")
            + (names is null ? "" : " Names are read from the cartridge image in memory.");
        Refresh(discardEdits: true);
    }

    /// <summary>Re-reads the store. Returns false when it could not be read.</summary>
    public bool Refresh(bool discardEdits)
    {
        var bus = _host.Bus;
        var profile = _host.Profile;
        if (bus is null || profile?.Cards is null) return false;

        var counts = CardStore.Read(bus, profile.Cards);
        if (counts is null || counts.Length != Rows.Count)
        {
            Summary = "The collection could not be read.";
            return false;
        }

        for (int i = 0; i < counts.Length; i++) Rows[i].Load(counts[i], discardEdits);

        bool ready = CardStore.LooksInitialised(bus, profile, out string reason);
        int owned = counts.Count(c => c.Copies > 0);
        int known = counts.Count(c => c.Known);
        int total = counts.Sum(c => c.Copies);
        string nouns = CardStore.Plural(profile.Cards.Noun, 2);
        Summary = ready
            ? $"{owned} of {counts.Length} {nouns} in the trunk, {total:N0} copies in all."
              + (profile.Cards.EmptyMarker >= 0 ? $" {known} ever owned." : "")
              + (profile.Checksums.Length > 0 ? " Save checksum verifies." : "")
            : $"Not editable yet: {reason}";
        if (_ownedOnly) _view.Refresh();
        return true;
    }

    private bool TryBulkCopies(out int copies)
    {
        copies = 0;
        var layout = _host.Profile?.Cards;
        if (layout is null) return false;
        if (!NumberText.TryParse(BulkCopies, out uint parsed))
        {
            _host.ReportStatus($"\"{BulkCopies}\" is not a number of copies.");
            return false;
        }
        copies = (int)Math.Min(parsed, (uint)layout.MaxCopies);
        return true;
    }

    private void Apply()
    {
        var edits = Rows.Where(r => r.IsDirty).Select(r => (r.Index, r.Copies)).ToList();
        if (edits.Count == 0)
        {
            _host.ReportStatus("No pending card edits.");
            return;
        }
        Write(edits);
    }

    private void SetAll()
    {
        if (!TryBulkCopies(out int copies)) return;
        Write(Rows.Select(r => (r.Index, copies)).ToList());
    }

    private void SetShown()
    {
        if (!TryBulkCopies(out int copies)) return;
        var shown = _view.Cast<CardRowViewModel>().Select(r => (r.Index, copies)).ToList();
        if (shown.Count == 0)
        {
            _host.ReportStatus("The filter shows no entries.");
            return;
        }
        Write(shown);
    }

    private void Write(List<(int Index, int Copies)> edits)
    {
        var bus = _host.Bus;
        var profile = _host.Profile;
        if (bus is null || profile is null)
        {
            _host.ReportStatus("No game is located.");
            return;
        }
        if (_host.WriteBlockReason is { } blocked)
        {
            _host.ReportStatus($"Cards not written: {blocked}");
            return;
        }

        var result = CardStore.SetCopies(bus, profile, edits);
        _host.ReportStatus(result.Message);
        Refresh(discardEdits: result.Ok);
    }
}
