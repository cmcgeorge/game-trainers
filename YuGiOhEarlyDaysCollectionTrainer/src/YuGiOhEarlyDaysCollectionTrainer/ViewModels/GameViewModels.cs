using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using YuGiOhEarlyDaysCollectionTrainer.Game;
using YuGiOhEarlyDaysCollectionTrainer.Memory;

namespace YuGiOhEarlyDaysCollectionTrainer.ViewModels;

/// <summary>
/// What the per-tab view-models need from the shell. Exists so <c>FormatCheck</c> can drive them through a
/// fake host with no process attached.
/// </summary>
public interface IGameHost
{
    /// <summary>The guest bus of the located game, or null when nothing is located.</summary>
    IGuestBus? Bus { get; }

    EmulatorSession? Session { get; }

    GameProfile? Profile { get; }

    /// <summary>Null when writes are allowed; otherwise the reason they are not.</summary>
    string? WriteBlockReason { get; }

    void ReportStatus(string message);
}

public static class NumberText
{
    /// <summary>Parses a decimal number, or a hexadecimal one written with a <c>0x</c> or <c>$</c> prefix.</summary>
    public static bool TryParse(string? text, out uint value)
    {
        value = 0;
        if (string.IsNullOrWhiteSpace(text)) return false;
        text = text.Trim().Replace(",", "").Replace("_", "");
        if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            return uint.TryParse(text[2..], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value);
        if (text.StartsWith('$'))
            return uint.TryParse(text[1..], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value);
        return uint.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out value);
    }
}

/// <summary>
/// One editable number. It keeps two views on purpose: <see cref="CurrentText"/> is the live mirror the poll
/// loop refreshes, <see cref="EditText"/> is what the user is typing — so a background refresh can never
/// fight a half-typed value.
/// </summary>
public sealed class ValueRowViewModel : ObservableObject
{
    private readonly IGameHost _host;
    private uint? _current;
    private string _editText = "";
    private bool _freeze;
    private uint _frozen;

    public ValueRowViewModel(IGameHost host, ValueField field)
    {
        _host = host;
        Field = field;
        ApplyCommand = new RelayCommand(Apply);
        MaxCommand = new RelayCommand(() => WriteValue(Field.Suggested));
    }

    public ValueField Field { get; }

    public string Name => Field.Name;
    public string Group => Field.Group;
    public string AddressText => $"{Field.Address}  ·  {Field.Encoding}";
    public string EvidenceTag => EvidenceText.Tag(Field.Evidence);
    public string Note => Field.Note;
    public string RangeText => $"{Field.Min:N0} – {Field.Max:N0}";
    public string MaxLabel => $"Set {Field.Suggested:N0}";
    public bool IsUnverified => Field.Evidence == Evidence.Reported;

    public ICommand ApplyCommand { get; }
    public ICommand MaxCommand { get; }

    public uint? Current
    {
        get => _current;
        private set
        {
            if (!SetField(ref _current, value)) return;
            OnPropertyChanged(nameof(CurrentText));
            OnPropertyChanged(nameof(RangeWarning));
        }
    }

    /// <summary>Non-empty when the game holds a value the field can never legitimately have.</summary>
    public string RangeWarning => _current is { } v && (v > Field.Max || v < Field.Min)
        ? "outside its range — the game has probably not loaded a save yet"
        : "";

    public string CurrentText => _current is { } v ? v.ToString("N0", CultureInfo.InvariantCulture) : "—";

    public string EditText
    {
        get => _editText;
        set => SetField(ref _editText, value);
    }

    /// <summary>When set, the value is rewritten whenever the game moves it away from the pinned number.</summary>
    public bool Freeze
    {
        get => _freeze;
        set
        {
            if (value)
            {
                // Pin what the user typed if it parses, else what the game holds right now.
                if (NumberText.TryParse(EditText, out uint typed)) _frozen = Math.Clamp(typed, Field.Min, Field.Max);
                else if (_current is { } now) _frozen = now;
                else
                {
                    _host.ReportStatus($"{Name} cannot be frozen until it has been read.");
                    return;
                }
            }
            if (SetField(ref _freeze, value) && value) Reapply();
        }
    }

    /// <summary>Called by the poll loop: refresh the mirror, then re-pin if frozen.</summary>
    public void OnPolled()
    {
        var bus = _host.Bus;
        if (bus is null || !ValueOps.TryRead(bus, Field, out uint value))
        {
            Current = null;
            return;
        }
        Current = value;
        if (_freeze && value != _frozen) Reapply();
    }

    private void Apply()
    {
        if (!NumberText.TryParse(EditText, out uint value))
        {
            _host.ReportStatus($"{Name}: \"{EditText}\" is not a number.");
            return;
        }
        if (WriteValue(value) && _freeze) _frozen = Math.Clamp(value, Field.Min, Field.Max);
    }

    private bool WriteValue(uint value)
    {
        var bus = _host.Bus;
        var profile = _host.Profile;
        if (bus is null || profile is null)
        {
            _host.ReportStatus("No game is located.");
            return false;
        }
        if (_host.WriteBlockReason is { } blocked)
        {
            _host.ReportStatus($"{Name} not written: {blocked}");
            return false;
        }

        var result = ValueOps.Write(bus, profile, Field, value);
        _host.ReportStatus(result.Message);
        if (result.Ok && ValueOps.TryRead(bus, Field, out uint now)) Current = now;
        return result.Ok;
    }

    private void Reapply()
    {
        var bus = _host.Bus;
        var profile = _host.Profile;
        if (bus is null || profile is null || _host.WriteBlockReason is not null) return;
        var result = ValueOps.Write(bus, profile, Field, _frozen);
        if (result.Ok) Current = _frozen;
    }
}

/// <summary>A run of unlock flags with a single "unlock all" action.</summary>
public sealed class FlagRowViewModel : ObservableObject
{
    private readonly IGameHost _host;
    private string _stateText = "—";

    public FlagRowViewModel(IGameHost host, FlagArray flags)
    {
        _host = host;
        Flags = flags;
        UnlockCommand = new RelayCommand(Unlock);
    }

    public FlagArray Flags { get; }
    public string Name => Flags.Name;
    public string AddressText => $"{Flags.Address}  ·  {Flags.Count} bytes";
    public string EvidenceTag => EvidenceText.Tag(Flags.Evidence);
    public string Note => Flags.Note;
    public ICommand UnlockCommand { get; }

    public string StateText
    {
        get => _stateText;
        private set => SetField(ref _stateText, value);
    }

    public void OnPolled()
    {
        var bus = _host.Bus;
        int? set = bus is null ? null : ValueOps.CountSet(bus, Flags);
        StateText = set is { } n ? $"{n} of {Flags.Count} unlocked" : "—";
    }

    private void Unlock()
    {
        var bus = _host.Bus;
        if (bus is null)
        {
            _host.ReportStatus("No game is located.");
            return;
        }
        if (_host.WriteBlockReason is { } blocked)
        {
            _host.ReportStatus($"{Name} not written: {blocked}");
            return;
        }
        _host.ReportStatus(ValueOps.SetAll(bus, Flags).Message);
        OnPolled();
    }
}

/// <summary>The Game tab: the located title's single values and unlock flags.</summary>
public sealed class GameViewModel : ObservableObject
{
    private readonly IGameHost _host;
    private string _summary = "No game located.";
    private string _notes = "";

    public GameViewModel(IGameHost host) => _host = host;

    public ObservableCollection<ValueRowViewModel> Values { get; } = [];
    public ObservableCollection<FlagRowViewModel> Flags { get; } = [];

    public string Summary
    {
        get => _summary;
        private set => SetField(ref _summary, value);
    }

    public string Notes
    {
        get => _notes;
        private set => SetField(ref _notes, value);
    }

    public bool HasValues => Values.Count > 0;
    public bool HasFlags => Flags.Count > 0;
    public bool HasNothing => Values.Count == 0 && Flags.Count == 0;

    /// <summary>Rebuilds the rows for a newly located game (or clears them).</summary>
    public void OnSessionChanged()
    {
        Values.Clear();
        Flags.Clear();

        var session = _host.Session;
        var profile = _host.Profile;
        if (session is null)
        {
            Summary = "No game located.";
            Notes = "";
        }
        else if (profile is null)
        {
            Summary = session.Rom is null
                ? $"ROM id \"{session.RomId}\" is not one this trainer knows. The Scanner and Pinned tabs still work."
                : $"{session.Rom.Display}: no layout is known for this build. The Scanner and Pinned tabs still work.";
            Notes = "";
        }
        else
        {
            foreach (var field in profile.Values) Values.Add(new ValueRowViewModel(_host, field));
            foreach (var flags in profile.Flags) Flags.Add(new FlagRowViewModel(_host, flags));
            Summary = $"{session.Rom!.Display} — layout for {profile.RegionSummary}.";
            Notes = profile.Notes;
        }

        OnPropertyChanged(nameof(HasValues));
        OnPropertyChanged(nameof(HasFlags));
        OnPropertyChanged(nameof(HasNothing));
        OnPolled();
    }

    public void OnPolled()
    {
        foreach (var v in Values) v.OnPolled();
        foreach (var f in Flags) f.OnPolled();
    }
}
