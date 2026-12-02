using RealmsOfArkaniaBladeOfDestiny.Game;

namespace RealmsOfArkaniaBladeOfDestiny.ViewModels;

public sealed class HeroViewModel : ObservableObject
{
    private readonly Action _onDirtyChanged;

    public HeroViewModel(int slotIndex, HeroRecord record, Action onDirtyChanged)
    {
        SlotIndex = slotIndex;
        Record = record;
        _onDirtyChanged = onDirtyChanged;

        Attributes = AttributeBook.All
            .Select(a => new AttributeSlotViewModel(Record, a, NotifyRecordEdited))
            .ToList();

        WeaponAtPa = Enumerable.Range(0, GameFacts.WeaponAtPaCount)
            .Select(w => new WeaponAtPaSlotViewModel(Record, w, NotifyRecordEdited))
            .ToList();

        Skills = SkillBook.All
            .Select(s => new SkillSlotViewModel(Record, s, NotifyRecordEdited))
            .ToList();

        Spells = SpellBook.All
            .Select(sp => new SpellSlotViewModel(Record, sp, NotifyRecordEdited))
            .ToList();

        Diseases = ClassDeityBook.Diseases
            .Select(d => new DiseaseSlotViewModel(Record, d, NotifyRecordEdited))
            .ToList();

        Poisons = ClassDeityBook.Poisons
            .Select(p => new PoisonSlotViewModel(Record, p, NotifyRecordEdited))
            .ToList();

        Inventory = Enumerable.Range(0, GameFacts.InventorySlotCount)
            .Select(idx => new InventorySlotViewModel(Record, idx, NotifyRecordEdited))
            .ToList();
    }

    public int SlotIndex { get; }
    public HeroRecord Record { get; }

    public IReadOnlyList<AttributeSlotViewModel> Attributes { get; }
    public IReadOnlyList<WeaponAtPaSlotViewModel> WeaponAtPa { get; }
    public IReadOnlyList<SkillSlotViewModel> Skills { get; }
    public IReadOnlyList<SpellSlotViewModel> Spells { get; }
    public IReadOnlyList<DiseaseSlotViewModel> Diseases { get; }
    public IReadOnlyList<PoisonSlotViewModel> Poisons { get; }
    public IReadOnlyList<InventorySlotViewModel> Inventory { get; }

    public IReadOnlyList<ArchetypeInfo> Archetypes => ClassDeityBook.Archetypes;
    public IReadOnlyList<DeityInfo> Deities => ClassDeityBook.Deities;
    public IReadOnlyList<ChoiceOption<byte>> SexOptions => MainViewModel.SharedSexOptions;

    public bool IsOccupied => Record.IsOccupied;

    public string SlotHeader =>
        IsOccupied
            ? $"[{SlotIndex + 1}] {Name} — Lv{Level} {ArchetypeName}"
            : $"[{SlotIndex + 1}] (Empty Slot)";

    public string VitalSummary =>
        IsOccupied
            ? $"LE {Le}/{LeMax}  AE {Ae}/{AeMax}  {FormattedMoney}"
            : "Unoccupied";

    public string Name
    {
        get => Record.Name;
        set
        {
            if (Record.Name == value) return;
            Record.Name = value;
            NotifyRecordEdited();
        }
    }

    public string Alias
    {
        get => Record.Alias;
        set
        {
            if (Record.Alias == value) return;
            Record.Alias = value;
            NotifyRecordEdited();
        }
    }

    public byte Archetype
    {
        get => Record.Archetype;
        set
        {
            if (Record.Archetype == value) return;
            Record.Archetype = value;
            NotifyRecordEdited();
        }
    }

    public string ArchetypeName => ClassDeityBook.GetArchetypeName(Archetype);

    public byte Sex
    {
        get => Record.Sex;
        set
        {
            if (Record.Sex == value) return;
            Record.Sex = value;
            NotifyRecordEdited();
        }
    }

    public byte Deity
    {
        get => Record.Deity;
        set
        {
            if (Record.Deity == value) return;
            Record.Deity = value;
            NotifyRecordEdited();
        }
    }

    public sbyte Level
    {
        get => Record.Level;
        set
        {
            if (Record.Level == value) return;
            Record.Level = value;
            NotifyRecordEdited();
        }
    }

    public int Experience
    {
        get => Record.Experience;
        set
        {
            if (Record.Experience == value) return;
            Record.Experience = value;
            NotifyRecordEdited();
        }
    }

    public int Money
    {
        get => Record.Money;
        set
        {
            if (Record.Money == value) return;
            Record.Money = value;
            NotifyRecordEdited();
        }
    }

    public int MoneyDucats
    {
        get => Record.Money / GameFacts.HellerPerDucat;
        set
        {
            int rem = Record.Money % GameFacts.HellerPerDucat;
            long total = (long)Math.Clamp(value, 0, 999_999) * GameFacts.HellerPerDucat + rem;
            Money = (int)Math.Clamp(total, 0, GameFacts.MaxMoneyHeller);
        }
    }

    public string FormattedMoney => GameFacts.FormatMoney(Money);

    public short Le
    {
        get => Record.Le;
        set
        {
            if (Record.Le == value) return;
            Record.Le = value;
            NotifyRecordEdited();
        }
    }

    public short LeMax
    {
        get => Record.LeMax;
        set
        {
            if (Record.LeMax == value) return;
            Record.LeMax = value;
            NotifyRecordEdited();
        }
    }

    public short Ae
    {
        get => Record.Ae;
        set
        {
            if (Record.Ae == value) return;
            Record.Ae = value;
            NotifyRecordEdited();
        }
    }

    public short AeMax
    {
        get => Record.AeMax;
        set
        {
            if (Record.AeMax == value) return;
            Record.AeMax = value;
            NotifyRecordEdited();
        }
    }

    public sbyte Mr
    {
        get => Record.Mr;
        set
        {
            if (Record.Mr == value) return;
            Record.Mr = value;
            NotifyRecordEdited();
        }
    }

    public sbyte AtpaBase
    {
        get => Record.AtpaBase;
        set
        {
            if (Record.AtpaBase == value) return;
            Record.AtpaBase = value;
            NotifyRecordEdited();
        }
    }

    public sbyte RsBonus1
    {
        get => Record.RsBonus1;
        set
        {
            if (Record.RsBonus1 == value) return;
            Record.RsBonus1 = value;
            NotifyRecordEdited();
        }
    }

    public sbyte RsBe
    {
        get => Record.RsBe;
        set
        {
            if (Record.RsBe == value) return;
            Record.RsBe = value;
            NotifyRecordEdited();
        }
    }

    public sbyte Hunger
    {
        get => Record.Hunger;
        set
        {
            if (Record.Hunger == value) return;
            Record.Hunger = value;
            NotifyRecordEdited();
        }
    }

    public sbyte Thirst
    {
        get => Record.Thirst;
        set
        {
            if (Record.Thirst == value) return;
            Record.Thirst = value;
            NotifyRecordEdited();
        }
    }

    public sbyte SkillUps
    {
        get => Record.SkillUps;
        set
        {
            if (Record.SkillUps == value) return;
            Record.SkillUps = value;
            NotifyRecordEdited();
        }
    }

    public sbyte SpellUps
    {
        get => Record.SpellUps;
        set
        {
            if (Record.SpellUps == value) return;
            Record.SpellUps = value;
            NotifyRecordEdited();
        }
    }

    public ushort Load => Record.Load;

    public bool IsDead
    {
        get => (Record.Flags1 & HeroFormat.Flag1Dead) != 0;
        set => ToggleFlag1(HeroFormat.Flag1Dead, value);
    }

    public bool IsUnconscious
    {
        get => (Record.Flags1 & HeroFormat.Flag1Unconscious) != 0;
        set => ToggleFlag1(HeroFormat.Flag1Unconscious, value);
    }

    public bool IsPetrified
    {
        get => (Record.Flags1 & HeroFormat.Flag1Petrified) != 0;
        set => ToggleFlag1(HeroFormat.Flag1Petrified, value);
    }

    public bool IsAsleep
    {
        get => (Record.Flags1 & HeroFormat.Flag1Asleep) != 0;
        set => ToggleFlag1(HeroFormat.Flag1Asleep, value);
    }

    public bool IsRenegade
    {
        get => (Record.Flags1 & HeroFormat.Flag1Renegade) != 0;
        set => ToggleFlag1(HeroFormat.Flag1Renegade, value);
    }

    public sbyte Drunk
    {
        get => Record.Drunk;
        set
        {
            if (Record.Drunk == value) return;
            Record.Drunk = value;
            NotifyRecordEdited();
        }
    }

    public bool IsDull
    {
        get => (Record.Flags2 & HeroFormat.Flag2Dull) != 0;
        set => ToggleFlag2(HeroFormat.Flag2Dull, value);
    }

    public bool IsScared
    {
        get => (Record.Flags2 & HeroFormat.Flag2Scared) != 0;
        set => ToggleFlag2(HeroFormat.Flag2Scared, value);
    }

    public bool IsDancing
    {
        get => (Record.Flags2 & HeroFormat.Flag2Dancing) != 0;
        set => ToggleFlag2(HeroFormat.Flag2Dancing, value);
    }

    public bool IsInvisible
    {
        get => (Record.Flags2 & HeroFormat.Flag2Invisible) != 0;
        set => ToggleFlag2(HeroFormat.Flag2Invisible, value);
    }

    public string ConditionSummary
    {
        get
        {
            var tags = new List<string>();
            if (IsDead) tags.Add("DEAD");
            if (IsUnconscious) tags.Add("Unconscious");
            if (IsPetrified) tags.Add("Petrified");
            if (IsAsleep) tags.Add("Asleep");
            if (IsRenegade) tags.Add("Panicked/Renegade");
            if (IsDull) tags.Add("Dull");
            if (IsScared) tags.Add("Scared");
            if (IsDancing) tags.Add("Dancing");
            if (IsInvisible) tags.Add("Invisible");
            if (Record.HasAnyDisease()) tags.Add("Diseased");
            if (Record.HasAnyPoison()) tags.Add("Poisoned");
            if (Record.Drunk > 0) tags.Add($"Drunk ({Record.Drunk})");
            return tags.Count == 0 ? "Healthy" : string.Join(", ", tags);
        }
    }

    public void RefreshAllProperties()
    {
        OnPropertyChanged(nameof(IsOccupied));
        OnPropertyChanged(nameof(SlotHeader));
        OnPropertyChanged(nameof(VitalSummary));
        OnPropertyChanged(nameof(Name));
        OnPropertyChanged(nameof(Alias));
        OnPropertyChanged(nameof(Archetype));
        OnPropertyChanged(nameof(ArchetypeName));
        OnPropertyChanged(nameof(Sex));
        OnPropertyChanged(nameof(Deity));
        OnPropertyChanged(nameof(Level));
        OnPropertyChanged(nameof(Experience));
        OnPropertyChanged(nameof(Money));
        OnPropertyChanged(nameof(MoneyDucats));
        OnPropertyChanged(nameof(FormattedMoney));
        OnPropertyChanged(nameof(Le));
        OnPropertyChanged(nameof(LeMax));
        OnPropertyChanged(nameof(Ae));
        OnPropertyChanged(nameof(AeMax));
        OnPropertyChanged(nameof(Mr));
        OnPropertyChanged(nameof(AtpaBase));
        OnPropertyChanged(nameof(RsBonus1));
        OnPropertyChanged(nameof(RsBe));
        OnPropertyChanged(nameof(Hunger));
        OnPropertyChanged(nameof(Thirst));
        OnPropertyChanged(nameof(Drunk));
        OnPropertyChanged(nameof(SkillUps));
        OnPropertyChanged(nameof(SpellUps));
        OnPropertyChanged(nameof(Load));
        OnPropertyChanged(nameof(IsDead));
        OnPropertyChanged(nameof(IsUnconscious));
        OnPropertyChanged(nameof(IsPetrified));
        OnPropertyChanged(nameof(IsAsleep));
        OnPropertyChanged(nameof(IsRenegade));
        OnPropertyChanged(nameof(IsDull));
        OnPropertyChanged(nameof(IsScared));
        OnPropertyChanged(nameof(IsDancing));
        OnPropertyChanged(nameof(IsInvisible));
        OnPropertyChanged(nameof(ConditionSummary));

        foreach (var a in Attributes) a.RefreshFromRecord();
        foreach (var w in WeaponAtPa) w.RefreshFromRecord();
        foreach (var s in Skills) s.RefreshFromRecord();
        foreach (var sp in Spells) sp.RefreshFromRecord();
        foreach (var d in Diseases) d.RefreshFromRecord();
        foreach (var p in Poisons) p.RefreshFromRecord();
        foreach (var inv in Inventory) inv.RefreshFromRecord();
    }

    private void ToggleFlag1(byte mask, bool set)
    {
        byte cur = Record.Flags1;
        byte next = set ? (byte)(cur | mask) : (byte)(cur & ~mask);
        if (cur == next) return;
        Record.Flags1 = next;
        NotifyRecordEdited();
    }

    private void ToggleFlag2(byte mask, bool set)
    {
        byte cur = Record.Flags2;
        byte next = set ? (byte)(cur | mask) : (byte)(cur & ~mask);
        if (cur == next) return;
        Record.Flags2 = next;
        NotifyRecordEdited();
    }

    private void NotifyRecordEdited()
    {
        RefreshAllProperties();
        _onDirtyChanged();
    }
}
