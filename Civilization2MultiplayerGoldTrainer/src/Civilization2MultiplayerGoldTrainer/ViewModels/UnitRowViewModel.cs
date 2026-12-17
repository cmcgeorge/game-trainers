using Civilization2MultiplayerGoldTrainer.Game;

namespace Civilization2MultiplayerGoldTrainer.ViewModels;

/// <summary>
/// One unit. Two of its fields read backwards from what a player expects and the grid says so:
/// <b>Damage</b> is hit points <i>lost</i> and <b>Moves spent</b> is movement <i>used</i>, so zero in
/// either is a fresh unit.
/// </summary>
public sealed class UnitRowViewModel : GameRow
{
    /// <summary>Slot in the unit array.</summary>
    public int Slot { get; }

    public UnitRowViewModel(IGameHost host, int slot) : base(host) => Slot = slot;

    public IReadOnlyList<Choice> TypeChoices => Host.Choices.UnitTypes;

    private int _ownerCiv;
    public int OwnerCiv { get => _ownerCiv; private set { if (SetField(ref _ownerCiv, value)) OnPropertyChanged(nameof(IsMine)); } }

    public bool IsMine => _ownerCiv == Host.HumanCiv;

    private string _owner = "";
    public string Owner { get => _owner; private set => SetField(ref _owner, value); }

    private string _position = "";
    public string Position { get => _position; private set => SetField(ref _position, value); }

    private int _typeId;
    /// <summary>Unit type. Changing it rewrites what the unit is; damage is cleared with it.</summary>
    public int TypeId
    {
        get => _typeId;
        set
        {
            if (value == _typeId) return;
            if (!Apply(e => e.SetUnitType(Slot, value), "That unit type was refused.")) { OnPropertyChanged(); return; }
            _typeId = value;
            _hpLost = 0;
            OnPropertyChanged();
            OnPropertyChanged(nameof(HpLost));
            RaiseDerived();
        }
    }

    private int _hpLost;
    /// <summary>Hit points lost. Zero is undamaged.</summary>
    public int HpLost
    {
        get => _hpLost;
        set
        {
            if (value == _hpLost) return;
            int max = Host.Rules.UnitTypes.ElementAtOrDefault(_typeId)?.HitPoints ?? byte.MaxValue;
            if (value < 0 || value >= max)
            {
                Host.Report($"Damage {value} was refused: this unit has {max} hit points, so it can have lost 0 to {max - 1}.");
                OnPropertyChanged();
                return;
            }
            if (!Apply(e => e.SetUnitHpLost(Slot, value), "That damage value was refused.")) { OnPropertyChanged(); return; }
            _hpLost = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(Health));
        }
    }

    /// <summary>Hit points left out of the type's total, as the game would draw the bar.</summary>
    public string Health
    {
        get
        {
            int max = Host.Rules.UnitTypes.ElementAtOrDefault(_typeId)?.HitPoints ?? 0;
            return max > 0 ? $"{Math.Max(0, max - _hpLost)} / {max}" : "?";
        }
    }

    private int _movesSpent;
    /// <summary>Movement used this turn, in parts of a square. Zero is a unit that has not moved.</summary>
    public int MovesSpent
    {
        get => _movesSpent;
        set
        {
            if (value == _movesSpent) return;
            if (!Apply(e => e.SetUnitMovesSpent(Slot, value), $"{value} was refused: 0 to 255.")) { OnPropertyChanged(); return; }
            _movesSpent = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(MovesLeft));
        }
    }

    /// <summary>Movement left this turn, in whole squares and parts, as the status panel would show it.</summary>
    public string MovesLeft
    {
        get
        {
            var type = Host.Rules.UnitTypes.ElementAtOrDefault(_typeId);
            int multiplier = Math.Max(1, Host.Rules.MoveMultiplier);
            if (type == null) return "?";
            int left = Math.Max(0, type.Move - _movesSpent);
            int whole = left / multiplier, parts = left % multiplier;
            return parts == 0 ? whole.ToString() : whole == 0 ? $"{parts}/{multiplier}" : $"{whole} {parts}/{multiplier}";
        }
    }

    private bool _veteran;
    public bool Veteran
    {
        get => _veteran;
        set
        {
            if (value == _veteran) return;
            if (!Apply(e => e.SetUnitVeteran(Slot, value), "Veteran status was refused.")) { OnPropertyChanged(); return; }
            _veteran = value;
            OnPropertyChanged();
        }
    }

    private string _orders = "";
    public string Orders { get => _orders; private set => SetField(ref _orders, value); }

    private string _home = "";
    public string Home { get => _home; private set => SetField(ref _home, value); }

    // --- actions (each returns whether a write was needed, so the poll loop stays write-free at rest)

    /// <summary>Restores full hit points.</summary>
    public bool Heal(bool quiet = false)
    {
        if (_hpLost == 0) return false;
        bool ok = quiet ? ApplyQuietly(e => e.SetUnitHpLost(Slot, 0)) : Apply(e => e.SetUnitHpLost(Slot, 0), "The heal was refused.");
        if (!ok) return false;
        _hpLost = 0;
        OnPropertyChanged(nameof(HpLost));
        OnPropertyChanged(nameof(Health));
        return true;
    }

    /// <summary>Gives the unit its whole move back.</summary>
    public bool RestoreMoves(bool quiet = false)
    {
        if (_movesSpent == 0) return false;
        bool ok = quiet ? ApplyQuietly(e => e.SetUnitMovesSpent(Slot, 0)) : Apply(e => e.SetUnitMovesSpent(Slot, 0), "The movement write was refused.");
        if (!ok) return false;
        _movesSpent = 0;
        OnPropertyChanged(nameof(MovesSpent));
        OnPropertyChanged(nameof(MovesLeft));
        return true;
    }

    /// <summary>Makes the unit a veteran.</summary>
    public bool MakeVeteran()
    {
        if (_veteran) return false;
        if (!Apply(e => e.SetUnitVeteran(Slot, true), "Veteran status was refused.")) return false;
        _veteran = true;
        OnPropertyChanged(nameof(Veteran));
        return true;
    }

    /// <summary>Takes the game's current values. Never writes.</summary>
    public void Refresh(ReadOnlySpan<byte> record)
    {
        if (record.Length < Civ2Layout.UnitSize) return;
        OwnerCiv = record[Civ2Layout.UnitOwner];
        Owner = Host.CivName(_ownerCiv);
        Position = $"{Civ2Layout.I16(record, Civ2Layout.UnitX)}, {Civ2Layout.I16(record, Civ2Layout.UnitY)}";

        bool derived = false;
        if (record[Civ2Layout.UnitType] != _typeId) { _typeId = record[Civ2Layout.UnitType]; OnPropertyChanged(nameof(TypeId)); derived = true; }
        if (record[Civ2Layout.UnitHpLost] != _hpLost) { _hpLost = record[Civ2Layout.UnitHpLost]; OnPropertyChanged(nameof(HpLost)); derived = true; }
        if (record[Civ2Layout.UnitMovesSpent] != _movesSpent) { _movesSpent = record[Civ2Layout.UnitMovesSpent]; OnPropertyChanged(nameof(MovesSpent)); derived = true; }
        if (derived) RaiseDerived();

        bool veteran = (Civ2Layout.U16(record, Civ2Layout.UnitAttributes) & Civ2Layout.UnitVeteranBit) != 0;
        if (veteran != _veteran) { _veteran = veteran; OnPropertyChanged(nameof(Veteran)); }

        Orders = OrderName((sbyte)record[Civ2Layout.UnitOrders]);
        int home = record[Civ2Layout.UnitHomeCity];
        Home = home == 0xFF ? "—" : Host.CityName(home);
    }

    /// <summary>Re-raises the values computed from the rules, after the rules themselves have changed.</summary>
    public void RaiseDerived()
    {
        OnPropertyChanged(nameof(Health));
        OnPropertyChanged(nameof(MovesLeft));
    }

    /// <summary>The orders the game's own unit panel distinguishes; anything else is shown by number.</summary>
    internal static string OrderName(int orders) => orders switch
    {
        -1 => "No orders",
        1 => "Fortifying",
        2 => "Fortified",
        3 => "Sleeping",
        _ => $"Order {orders}",
    };
}
