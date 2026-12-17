using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Windows.Input;
using YuGiOhEarlyDaysCollectionTrainer.Game;
using YuGiOhEarlyDaysCollectionTrainer.Memory;

namespace YuGiOhEarlyDaysCollectionTrainer.ViewModels;

/// <summary>A value the user pinned by guest address: watched every poll, optionally frozen.</summary>
public sealed class PinViewModel : ObservableObject
{
    private readonly IGameHost _host;
    private string _label;
    private uint? _current;
    private string _editText = "";
    private bool _freeze;
    private uint _frozen;

    public PinViewModel(IGameHost host, string label, GuestAddress address, int width)
    {
        _host = host;
        _label = label;
        Address = address;
        Width = width;
        ApplyCommand = new RelayCommand(Apply);
    }

    public GuestAddress Address { get; }
    public int Width { get; }
    public string AddressText => Address.ToString();
    public string WidthText => $"{Width * 8}-bit";
    public ICommand ApplyCommand { get; }

    public string Label
    {
        get => _label;
        set => SetField(ref _label, value ?? "");
    }

    public string CurrentText => _current is { } v ? v.ToString("N0", CultureInfo.InvariantCulture) : "—";

    public string EditText
    {
        get => _editText;
        set => SetField(ref _editText, value);
    }

    public bool Freeze
    {
        get => _freeze;
        set
        {
            if (value)
            {
                if (NumberText.TryParse(EditText, out uint typed)) _frozen = Math.Min(typed, GuestBusExtensions.MaxForWidth(Width));
                else if (_current is { } now) _frozen = now;
                else
                {
                    _host.ReportStatus($"{Label} cannot be frozen until it has been read.");
                    return;
                }
            }
            if (SetField(ref _freeze, value) && value) Write(_frozen, quiet: true);
        }
    }

    public void OnPolled()
    {
        var bus = _host.Bus;
        uint? value = bus is not null && bus.TryReadValue(Address, Width, out uint v) ? v : null;
        if (!Equals(_current, value))
        {
            _current = value;
            OnPropertyChanged(nameof(CurrentText));
        }
        if (_freeze && value is { } now && now != _frozen) Write(_frozen, quiet: true);
    }

    private void Apply()
    {
        if (!NumberText.TryParse(EditText, out uint value))
        {
            _host.ReportStatus($"{Label}: \"{EditText}\" is not a number.");
            return;
        }
        value = Math.Min(value, GuestBusExtensions.MaxForWidth(Width));
        if (Write(value, quiet: false) && _freeze) _frozen = value;
    }

    private bool Write(uint value, bool quiet)
    {
        var bus = _host.Bus;
        if (bus is null) return false;
        if (_host.WriteBlockReason is { } blocked)
        {
            if (!quiet) _host.ReportStatus($"{Label} not written: {blocked}");
            return false;
        }
        bool ok = bus.WriteValue(Address, Width, value);
        if (!quiet) _host.ReportStatus(ok ? $"{Label} ({Address}) set to {value:N0}." : $"Write to {Address} failed.");
        if (ok)
        {
            _current = value;
            OnPropertyChanged(nameof(CurrentText));
        }
        return ok;
    }
}

/// <summary>One scan survivor as the results grid shows it.</summary>
public sealed record ScanHitRow(GuestAddress Address, string AddressText, string Previous, string Current);

/// <summary>
/// The Scanner and Pinned tabs: a value search over the emulated machine's RAM, and a per-ROM list of
/// addresses worth keeping. Pins are saved under the ROM id, because guest addresses are stable for a given
/// ROM — a life-point address found once is good for every later session of that same build.
/// </summary>
public sealed class ScannerViewModel : ObservableObject
{
    public const int MaxShown = 500;

    private readonly IGameHost _host;
    private readonly GuestScanner _scanner = new();
    private readonly string? _pinFile;
    private string _valueText = "8000";
    private int _widthIndex = 1;
    private string _resultText = "No scan yet.";
    private ScanHitRow? _selectedHit;
    private string _pinAddressText = "";
    private string _pinLabelText = "";
    private string? _loadedRomId;

    /// <param name="pinFile">Where pins are persisted; null keeps them in memory only (tests).</param>
    public ScannerViewModel(IGameHost host, string? pinFile)
    {
        _host = host;
        _pinFile = pinFile;

        NewScanCommand = new RelayCommand(() => NewScan(exact: true));
        UnknownScanCommand = new RelayCommand(() => NewScan(exact: false));
        ExactCommand = new RelayCommand(() => Narrow(ScanFilter.Exact));
        ChangedCommand = new RelayCommand(() => Narrow(ScanFilter.Changed));
        UnchangedCommand = new RelayCommand(() => Narrow(ScanFilter.Unchanged));
        IncreasedCommand = new RelayCommand(() => Narrow(ScanFilter.Increased));
        DecreasedCommand = new RelayCommand(() => Narrow(ScanFilter.Decreased));
        ResetCommand = new RelayCommand(ResetScan);
        PinSelectedCommand = new RelayCommand(PinSelected);
        AddPinCommand = new RelayCommand(AddTypedPin);
        RemovePinCommand = new RelayCommand(p => { if (p is PinViewModel pin) RemovePin(pin); });
    }

    public static readonly string[] WidthNames = ["8-bit (1 byte)", "16-bit (2 bytes)", "32-bit (4 bytes)"];
    public string[] Widths => WidthNames;

    public ObservableCollection<ScanHitRow> Hits { get; } = [];
    public ObservableCollection<PinViewModel> Pins { get; } = [];

    public ICommand NewScanCommand { get; }
    public ICommand UnknownScanCommand { get; }
    public ICommand ExactCommand { get; }
    public ICommand ChangedCommand { get; }
    public ICommand UnchangedCommand { get; }
    public ICommand IncreasedCommand { get; }
    public ICommand DecreasedCommand { get; }
    public ICommand ResetCommand { get; }
    public ICommand PinSelectedCommand { get; }
    public ICommand AddPinCommand { get; }
    public ICommand RemovePinCommand { get; }

    public string ValueText
    {
        get => _valueText;
        set => SetField(ref _valueText, value);
    }

    public int WidthIndex
    {
        get => _widthIndex;
        set => SetField(ref _widthIndex, Math.Clamp(value, 0, 2));
    }

    public int Width => 1 << _widthIndex;

    public string ResultText
    {
        get => _resultText;
        private set => SetField(ref _resultText, value);
    }

    public ScanHitRow? SelectedHit
    {
        get => _selectedHit;
        set => SetField(ref _selectedHit, value);
    }

    public string PinAddressText
    {
        get => _pinAddressText;
        set => SetField(ref _pinAddressText, value);
    }

    public string PinLabelText
    {
        get => _pinLabelText;
        set => SetField(ref _pinLabelText, value);
    }

    public int CandidateCount => _scanner.Count;

    public void OnSessionChanged()
    {
        ResetScan();
        SavePins();
        Pins.Clear();
        _loadedRomId = _host.Session?.RomId;
        LoadPins();
    }

    public void OnPolled()
    {
        foreach (var pin in Pins) pin.OnPolled();
    }

    private void ResetScan()
    {
        _scanner.Reset();
        Hits.Clear();
        ResultText = "No scan yet.";
        OnPropertyChanged(nameof(CandidateCount));
    }

    private void NewScan(bool exact)
    {
        var bus = _host.Bus;
        var session = _host.Session;
        if (bus is null || session is null)
        {
            _host.ReportStatus("No game is located.");
            return;
        }

        uint? wanted = null;
        if (exact)
        {
            if (!NumberText.TryParse(ValueText, out uint value))
            {
                _host.ReportStatus($"\"{ValueText}\" is not a number.");
                return;
            }
            if (value > GuestBusExtensions.MaxForWidth(Width))
            {
                _host.ReportStatus($"{value:N0} does not fit in {Width * 8} bits.");
                return;
            }
            wanted = value;
        }

        _scanner.First(bus, LiveGuestBus.RamRegions(session), Width, wanted);
        ShowHits(exact ? $"equal to {wanted:N0}" : "snapshot taken");
    }

    private void Narrow(ScanFilter filter)
    {
        var bus = _host.Bus;
        if (bus is null || !_scanner.HasBaseline)
        {
            _host.ReportStatus("Start a scan first.");
            return;
        }

        uint value = 0;
        if (filter == ScanFilter.Exact && !NumberText.TryParse(ValueText, out value))
        {
            _host.ReportStatus($"\"{ValueText}\" is not a number.");
            return;
        }

        _scanner.Next(bus, filter, value);
        ShowHits(filter == ScanFilter.Exact ? $"equal to {value:N0}" : filter.ToString().ToLowerInvariant());
    }

    private void ShowHits(string what)
    {
        Hits.Clear();
        foreach (var hit in _scanner.Hits(MaxShown))
            Hits.Add(new ScanHitRow(hit.Address, hit.Address.ToString(), hit.Previous.ToString("N0"), hit.Current.ToString("N0")));

        int count = _scanner.Count;
        ResultText = count == 0
            ? $"No candidates {what}."
            : count > MaxShown
                ? $"{count:N0} candidates {what}; showing the first {MaxShown}. Change the value in-game and narrow again."
                : $"{count:N0} candidate{(count == 1 ? "" : "s")} {what}.";
        OnPropertyChanged(nameof(CandidateCount));
    }

    private void PinSelected()
    {
        if (SelectedHit is null)
        {
            _host.ReportStatus("Select a scan result to pin.");
            return;
        }
        AddPin(string.IsNullOrWhiteSpace(PinLabelText) ? $"Pinned {SelectedHit.AddressText}" : PinLabelText.Trim(), SelectedHit.Address, _scanner.Width);
    }

    private void AddTypedPin()
    {
        if (!GuestAddress.TryParse(PinAddressText, out var address))
        {
            _host.ReportStatus($"\"{PinAddressText}\" is not a guest address. Use 0x02011C2C, $CAE4 or 2:D000.");
            return;
        }
        AddPin(string.IsNullOrWhiteSpace(PinLabelText) ? $"Pinned {address}" : PinLabelText.Trim(), address, Width);
    }

    /// <summary>Adds a pin unless the same address and width is already pinned.</summary>
    public PinViewModel? AddPin(string label, GuestAddress address, int width)
    {
        if (_host.Session is null)
        {
            _host.ReportStatus("Locate a game before pinning an address.");
            return null;
        }
        if (Pins.Any(p => p.Address == address && p.Width == width))
        {
            _host.ReportStatus($"{address} is already pinned.");
            return null;
        }
        var pin = new PinViewModel(_host, label, address, width);
        Pins.Add(pin);
        pin.OnPolled();
        SavePins();
        _host.ReportStatus($"Pinned {address} as \"{label}\" for {_host.Session.RomId}.");
        return pin;
    }

    private void RemovePin(PinViewModel pin)
    {
        pin.Freeze = false;
        Pins.Remove(pin);
        SavePins();
    }

    // ---- Persistence: { "rom_id": [ { label, address, bank, width } ] } -------------------------

    private sealed record SavedPin(string Label, uint Address, int Bank, int Width);

    private Dictionary<string, List<SavedPin>> ReadAll()
    {
        try
        {
            if (_pinFile is not null && File.Exists(_pinFile))
                return JsonSerializer.Deserialize<Dictionary<string, List<SavedPin>>>(File.ReadAllText(_pinFile)) ?? [];
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            // A damaged pin file costs the pins, never the session.
        }
        return [];
    }

    private void LoadPins()
    {
        if (_loadedRomId is null) return;
        if (!ReadAll().TryGetValue(_loadedRomId, out var saved)) return;
        foreach (var s in saved)
        {
            if (s.Width is not (1 or 2 or 4)) continue;
            Pins.Add(new PinViewModel(_host, s.Label, new GuestAddress(s.Address, s.Bank), s.Width));
        }
    }

    /// <summary>Writes the pins of the ROM they were loaded for. Called on every change and on session change.</summary>
    public void SavePins()
    {
        if (_pinFile is null || _loadedRomId is null) return;
        try
        {
            var all = ReadAll();
            if (Pins.Count == 0) all.Remove(_loadedRomId);
            else all[_loadedRomId] = [.. Pins.Select(p => new SavedPin(p.Label, p.Address.Address, p.Address.Bank, p.Width))];
            Directory.CreateDirectory(Path.GetDirectoryName(_pinFile)!);
            File.WriteAllText(_pinFile, JsonSerializer.Serialize(all, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _host.ReportStatus($"Pins could not be saved: {ex.Message}");
        }
    }
}
