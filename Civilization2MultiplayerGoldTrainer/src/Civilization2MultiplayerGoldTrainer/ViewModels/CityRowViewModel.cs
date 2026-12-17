using Civilization2MultiplayerGoldTrainer.Game;

namespace Civilization2MultiplayerGoldTrainer.ViewModels;

/// <summary>One city: its name, size, food and shield boxes, and what it is building.</summary>
public sealed class CityRowViewModel : GameRow
{
    /// <summary>Slot in the city array. Wonders and home cities refer to a city by this number.</summary>
    public int Slot { get; }

    public CityRowViewModel(IGameHost host, int slot) : base(host) => Slot = slot;

    public IReadOnlyList<Choice> ProductionChoices => Host.Choices.Production;

    private int _ownerCiv;
    public int OwnerCiv { get => _ownerCiv; private set { if (SetField(ref _ownerCiv, value)) OnPropertyChanged(nameof(IsMine)); } }

    public bool IsMine => _ownerCiv == Host.HumanCiv;

    private string _owner = "";
    public string Owner { get => _owner; private set => SetField(ref _owner, value); }

    private string _position = "";
    public string Position { get => _position; private set => SetField(ref _position, value); }

    private string _name = "";
    public string Name
    {
        get => _name;
        set
        {
            if (value == _name) return;
            if (!Apply(e => e.SetCityName(Slot, value),
                       $"\"{value}\" was refused: a city name is 1 to {Civ2Layout.CityNameLength - 1} plain characters."))
            {
                OnPropertyChanged();
                return;
            }
            _name = value.Trim();
            OnPropertyChanged();
        }
    }

    private int _size;
    public int Size
    {
        get => _size;
        set
        {
            if (value == _size) return;
            if (!Apply(e => e.SetCitySize(Slot, value), $"Size {value} was refused: 1 to {GameFacts.MaxCitySize}."))
            {
                OnPropertyChanged();
                return;
            }
            _size = value;
            OnPropertyChanged();
        }
    }

    private int _food;
    public int Food
    {
        get => _food;
        set
        {
            if (value == _food) return;
            if (!Apply(e => e.SetCityFood(Slot, value), $"{value} food was refused: 0 to {GameFacts.MaxBox:N0}.")) { OnPropertyChanged(); return; }
            _food = value;
            OnPropertyChanged();
        }
    }

    private int _shields;
    public int Shields
    {
        get => _shields;
        set
        {
            if (value == _shields) return;
            if (!Apply(e => e.SetCityShields(Slot, value), $"{value} shields were refused: 0 to {GameFacts.MaxBox:N0}.")) { OnPropertyChanged(); return; }
            _shields = value;
            OnPropertyChanged();
        }
    }

    private int _building;
    /// <summary>What the city is building: a unit type id, or minus an improvement id.</summary>
    public int Building
    {
        get => _building;
        set
        {
            if (value == _building) return;
            if (!Apply(e => e.SetCityBuilding(Slot, value), "That production choice was refused.")) { OnPropertyChanged(); return; }
            _building = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(BuildingCost));
        }
    }

    /// <summary>Shields needed to finish what the city is building.</summary>
    public int BuildingCost => Host.Rules.ProductionCost(_building);

    private int _buildingCount;
    /// <summary>City buildings owned (wonders are counted on the Wonders list, not here).</summary>
    public int BuildingCount { get => _buildingCount; private set => SetField(ref _buildingCount, value); }

    private string _perTurn = "";
    /// <summary>Food and shields the city produced when the game last worked it.</summary>
    public string PerTurn { get => _perTurn; private set => SetField(ref _perTurn, value); }

    /// <summary>
    /// Fills the shield box to the cost of what the city is building, so it completes at the next end
    /// of turn. Returns whether a write was needed — a box already full is left alone.
    /// </summary>
    public bool FillShields(bool quiet = false)
    {
        int cost = BuildingCost;
        if (cost <= 0 || _shields >= cost) return false;
        bool ok = quiet ? ApplyQuietly(e => e.SetCityShields(Slot, cost))
                        : Apply(e => e.SetCityShields(Slot, cost), $"{Name}: the shield box was refused.");
        if (!ok) return false;
        _shields = cost;
        OnPropertyChanged(nameof(Shields));
        return true;
    }

    /// <summary>
    /// Fills the food box, so the city grows at the next end of turn. Under the stock rules the box
    /// holds ten food for each point of size plus one, and that is the amount written; a scenario
    /// whose rules enlarge the box gets a head start rather than a full one.
    /// </summary>
    public bool FillFood()
    {
        int full = (_size + 1) * DefaultRules.ShieldRows;
        if (_food >= full) return false;
        if (!Apply(e => e.SetCityFood(Slot, full), $"{Name}: the food box was refused.")) return false;
        _food = full;
        OnPropertyChanged(nameof(Food));
        return true;
    }

    /// <summary>Takes the game's current values. Never writes.</summary>
    public void Refresh(ReadOnlySpan<byte> record)
    {
        if (record.Length < Civ2Layout.CitySize) return;
        OwnerCiv = record[Civ2Layout.CityOwner];
        Owner = Host.CivName(_ownerCiv);
        Position = $"{Civ2Layout.I16(record, Civ2Layout.CityX)}, {Civ2Layout.I16(record, Civ2Layout.CityY)}";
        Set(ref _name, Civ2Layout.Text(record.Slice(Civ2Layout.CityName, Civ2Layout.CityNameLength)), nameof(Name));
        Set(ref _size, record[Civ2Layout.CityPopulation], nameof(Size));
        Set(ref _food, Civ2Layout.I16(record, Civ2Layout.CityFood), nameof(Food));
        Set(ref _shields, Civ2Layout.I16(record, Civ2Layout.CityShields), nameof(Shields));
        int building = (sbyte)record[Civ2Layout.CityBuilding];
        if (building != _building)
        {
            _building = building;
            OnPropertyChanged(nameof(Building));
            OnPropertyChanged(nameof(BuildingCost));
        }
        BuildingCount = Civ2Layout.CountBits(record.Slice(Civ2Layout.CityImprovements, Civ2Layout.CityImprovementsLength),
                                             GameFacts.FirstWonderId);
        PerTurn = $"{record[Civ2Layout.CityFoodPerTurn]} / {record[Civ2Layout.CityShieldsPerTurn]}";
    }

    private void Set<T>(ref T field, T value, string property)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return;
        field = value;
        OnPropertyChanged(property);
    }
}
