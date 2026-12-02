using RealmsOfArkaniaBladeOfDestiny.Game;

namespace RealmsOfArkaniaBladeOfDestiny.ViewModels;

public sealed class AttributeSlotViewModel : ObservableObject
{
    private readonly HeroRecord _record;
    private readonly Action _onChanged;

    public AttributeSlotViewModel(HeroRecord record, AttributeInfo info, Action onChanged)
    {
        _record = record;
        Info = info;
        _onChanged = onChanged;
    }

    public AttributeInfo Info { get; }
    public int Index => Info.Index;
    public string Abbreviation => Info.Abbreviation;
    public string Name => Info.Name;
    public bool IsNegative => Info.IsNegative;
    public string PolarityHint => Info.IsNegative ? "Lower is better (0–2)" : "Higher is better (18–20)";

    public sbyte Normal
    {
        get => _record.GetAttributeNormal(Index);
        set
        {
            if (Normal == value) return;
            _record.SetAttributeNormal(Index, value);
            OnPropertyChanged();
            _onChanged();
        }
    }

    public sbyte Current
    {
        get => _record.GetAttributeCurrent(Index);
        set
        {
            if (Current == value) return;
            _record.SetAttributeCurrent(Index, value);
            OnPropertyChanged();
            _onChanged();
        }
    }

    public sbyte Mod
    {
        get => _record.GetAttributeMod(Index);
        set
        {
            if (Mod == value) return;
            _record.SetAttributeMod(Index, value);
            OnPropertyChanged();
            _onChanged();
        }
    }

    public void RefreshFromRecord()
    {
        OnPropertyChanged(nameof(Normal));
        OnPropertyChanged(nameof(Current));
        OnPropertyChanged(nameof(Mod));
    }
}

public sealed class WeaponAtPaSlotViewModel : ObservableObject
{
    private static readonly string[] WeaponNames =
    [
        "Unarmed",
        "Cutting Weapons",
        "Pointed Weapons",
        "Swords",
        "Axes",
        "Pole Arms",
        "Two-Handed Swords"
    ];

    private readonly HeroRecord _record;
    private readonly Action _onChanged;

    public WeaponAtPaSlotViewModel(HeroRecord record, int weaponIndex, Action onChanged)
    {
        _record = record;
        WeaponIndex = weaponIndex;
        _onChanged = onChanged;
    }

    public int WeaponIndex { get; }
    public string CategoryName => WeaponNames[WeaponIndex];

    public sbyte Attack
    {
        get => _record.GetWeaponAt(WeaponIndex);
        set
        {
            if (Attack == value) return;
            _record.SetWeaponAt(WeaponIndex, value);
            OnPropertyChanged();
            _onChanged();
        }
    }

    public sbyte Parry
    {
        get => _record.GetWeaponPa(WeaponIndex);
        set
        {
            if (Parry == value) return;
            _record.SetWeaponPa(WeaponIndex, value);
            OnPropertyChanged();
            _onChanged();
        }
    }

    public void RefreshFromRecord()
    {
        OnPropertyChanged(nameof(Attack));
        OnPropertyChanged(nameof(Parry));
    }
}

public sealed class SkillSlotViewModel : ObservableObject
{
    private readonly HeroRecord _record;
    private readonly Action _onChanged;

    public SkillSlotViewModel(HeroRecord record, SkillInfo info, Action onChanged)
    {
        _record = record;
        Info = info;
        _onChanged = onChanged;
    }

    public SkillInfo Info { get; }
    public int Index => Info.Index;
    public string Name => Info.Name;
    public string Category => Info.Category;

    public sbyte Value
    {
        get => _record.GetSkill(Index);
        set
        {
            if (Value == value) return;
            _record.SetSkill(Index, value);
            OnPropertyChanged();
            _onChanged();
        }
    }

    public void RefreshFromRecord() => OnPropertyChanged(nameof(Value));
}

public sealed class SpellSlotViewModel : ObservableObject
{
    private readonly HeroRecord _record;
    private readonly Action _onChanged;

    public SpellSlotViewModel(HeroRecord record, SpellInfo info, Action onChanged)
    {
        _record = record;
        Info = info;
        _onChanged = onChanged;
    }

    public SpellInfo Info { get; }
    public int Id => Info.Id;
    public string Name => Info.Name;
    public string SchoolName => Info.SchoolName;

    public sbyte Value
    {
        get => _record.GetSpell(Id);
        set
        {
            if (Value == value) return;
            _record.SetSpell(Id, value);
            OnPropertyChanged();
            _onChanged();
        }
    }

    public void RefreshFromRecord() => OnPropertyChanged(nameof(Value));
}

public sealed class DiseaseSlotViewModel : ObservableObject
{
    private readonly HeroRecord _record;
    private readonly Action _onChanged;

    public DiseaseSlotViewModel(HeroRecord record, DiseaseInfo info, Action onChanged)
    {
        _record = record;
        Info = info;
        _onChanged = onChanged;
        CureCommand = new RelayCommand(() =>
        {
            _record.SetDiseaseStatus(Id, 0);
            RefreshFromRecord();
            _onChanged();
        });
    }

    public DiseaseInfo Info { get; }
    public int Id => Info.Id;
    public string Name => Info.Name;
    public string Effect => Info.Effect;
    public RelayCommand CureCommand { get; }

    public sbyte Status
    {
        get => _record.GetDiseaseStatus(Id);
        set
        {
            if (Status == value) return;
            _record.SetDiseaseStatus(Id, value);
            RefreshFromRecord();
            _onChanged();
        }
    }

    public bool IsInfected
    {
        get => Status < 0;
        set
        {
            sbyte next = value ? (sbyte)-1 : (sbyte)0;
            if (Status == next) return;
            _record.SetDiseaseStatus(Id, next);
            RefreshFromRecord();
            _onChanged();
        }
    }

    public string StatusLabel => Status switch
    {
        < 0 => "Infected (-1)",
        > 0 => $"Recovering ({Status})",
        _ => "Healthy"
    };

    public void RefreshFromRecord()
    {
        OnPropertyChanged(nameof(Status));
        OnPropertyChanged(nameof(IsInfected));
        OnPropertyChanged(nameof(StatusLabel));
    }
}

public sealed class PoisonSlotViewModel : ObservableObject
{
    private readonly HeroRecord _record;
    private readonly Action _onChanged;

    public PoisonSlotViewModel(HeroRecord record, PoisonInfo info, Action onChanged)
    {
        _record = record;
        Info = info;
        _onChanged = onChanged;
        CureCommand = new RelayCommand(() =>
        {
            _record.SetPoisonStatus(Id, 0);
            RefreshFromRecord();
            _onChanged();
        });
    }

    public PoisonInfo Info { get; }
    public int Id => Info.Id;
    public string Name => Info.Name;
    public string Effect => Info.Effect;
    public RelayCommand CureCommand { get; }

    public sbyte Status
    {
        get => _record.GetPoisonStatus(Id);
        set
        {
            if (Status == value) return;
            _record.SetPoisonStatus(Id, value);
            RefreshFromRecord();
            _onChanged();
        }
    }

    public bool IsPoisoned
    {
        get => Status < 0;
        set
        {
            sbyte next = value ? (sbyte)-1 : (sbyte)0;
            if (Status == next) return;
            _record.SetPoisonStatus(Id, next);
            RefreshFromRecord();
            _onChanged();
        }
    }

    public string StatusLabel => Status switch
    {
        < 0 => "Poisoned (-1)",
        > 0 => $"Recovering ({Status})",
        _ => "Clear"
    };

    public void RefreshFromRecord()
    {
        OnPropertyChanged(nameof(Status));
        OnPropertyChanged(nameof(IsPoisoned));
        OnPropertyChanged(nameof(StatusLabel));
    }
}

public sealed class InventorySlotViewModel : ObservableObject
{
    private static readonly string[] SlotLabels =
    [
        "00 — Head",
        "01 — Arms",
        "02 — Torso",
        "03 — Right Hand (Weapon)",
        "04 — Left Hand (Shield)",
        "05 — Legs",
        "06 — Feet",
        "07 — Knapsack #1",
        "08 — Knapsack #2",
        "09 — Knapsack #3",
        "10 — Knapsack #4",
        "11 — Knapsack #5",
        "12 — Knapsack #6",
        "13 — Knapsack #7",
        "14 — Knapsack #8",
        "15 — Knapsack #9",
        "16 — Knapsack #10",
        "17 — Knapsack #11",
        "18 — Knapsack #12",
        "19 — Knapsack #13",
        "20 — Knapsack #14",
        "21 — Knapsack #15",
        "22 — Knapsack #16"
    ];

    private readonly HeroRecord _record;
    private readonly Action _onChanged;

    public InventorySlotViewModel(HeroRecord record, int slotIndex, Action onChanged)
    {
        _record = record;
        SlotIndex = slotIndex;
        _onChanged = onChanged;
        RepairSlotCommand = new RelayCommand(() =>
        {
            _record.RepairInventorySlot(SlotIndex);
            RefreshFromRecord();
            _onChanged();
        });
        ClearSlotCommand = new RelayCommand(() =>
        {
            _record.SetInventoryItemId(SlotIndex, 0);
            RefreshFromRecord();
            _onChanged();
        });
    }

    public int SlotIndex { get; }
    public string SlotLabel => SlotLabels[SlotIndex];
    public IReadOnlyList<ItemInfo> AvailableItems => ItemBook.All;

    public RelayCommand RepairSlotCommand { get; }
    public RelayCommand ClearSlotCommand { get; }

    public ushort ItemId
    {
        get => _record.GetInventoryItemId(SlotIndex);
        set
        {
            if (ItemId == value) return;
            _record.SetInventoryItemId(SlotIndex, value);
            RefreshFromRecord();
            _onChanged();
        }
    }

    public ItemInfo? SelectedItem
    {
        get => ItemBook.FindById(ItemId) ?? ItemBook.All[0];
        set
        {
            if (value is null) return;
            ItemId = value.Id;
        }
    }

    public short Quantity
    {
        get => _record.GetInventoryQuantity(SlotIndex);
        set
        {
            if (Quantity == value) return;
            _record.SetInventoryQuantity(SlotIndex, value);
            OnPropertyChanged();
            _onChanged();
        }
    }

    public bool IsBroken
    {
        get => (_record.GetInventoryFlags(SlotIndex) & HeroFormat.ItemFlagBroken) != 0;
        set
        {
            byte flags = _record.GetInventoryFlags(SlotIndex);
            byte updated = value ? (byte)(flags | HeroFormat.ItemFlagBroken) : (byte)(flags & ~HeroFormat.ItemFlagBroken);
            if (flags == updated) return;
            _record.SetInventoryFlags(SlotIndex, updated);
            OnPropertyChanged();
            _onChanged();
        }
    }

    public bool IsMagicRevealed
    {
        get => (_record.GetInventoryFlags(SlotIndex) & HeroFormat.ItemFlagMagicRevealed) != 0;
        set
        {
            byte flags = _record.GetInventoryFlags(SlotIndex);
            byte updated = value ? (byte)(flags | HeroFormat.ItemFlagMagicRevealed) : (byte)(flags & ~HeroFormat.ItemFlagMagicRevealed);
            if (flags == updated) return;
            _record.SetInventoryFlags(SlotIndex, updated);
            OnPropertyChanged();
            _onChanged();
        }
    }

    public string ItemSummary
    {
        get
        {
            var info = ItemBook.FindById(ItemId);
            if (info is null || info.Id == 0) return "Empty";
            return $"{info.Category} ({info.WeightOz} oz)";
        }
    }

    public void RefreshFromRecord()
    {
        OnPropertyChanged(nameof(ItemId));
        OnPropertyChanged(nameof(SelectedItem));
        OnPropertyChanged(nameof(Quantity));
        OnPropertyChanged(nameof(IsBroken));
        OnPropertyChanged(nameof(IsMagicRevealed));
        OnPropertyChanged(nameof(ItemSummary));
    }
}
