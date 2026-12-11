using System.Collections.ObjectModel;
using FountainOfDreamsTrainer.Game;
using FountainOfDreamsTrainer.Memory;

namespace FountainOfDreamsTrainer.ViewModels;

/// <summary>
/// Editable view over a single located Fountain of Dreams character record. Every setter mutates
/// the backing <see cref="Record"/> buffer and, when attached, writes just the changed field back
/// to the game's live memory (read-validate-write) so edits take effect immediately. The host
/// re-validates the location and the slot's occupant before every write.
///
/// <para>There is no money editor here: the game's money is one party-wide pool
/// (<see cref="PartyLayout.PartyMoneyOffset"/>, edited on <see cref="MainViewModel"/>). The record's
/// +0x14 is only the purse an NPC brought when it joined, which the game never reads again.</para>
/// </summary>
public sealed class CharacterViewModel : ObservableObject
{
    private readonly ICharacterHost _host;

    public LocatedCharacter Located { get; }
    public nuint Address => Located.Address;
    public int Slot => Located.Slot;
    public CharacterRecord Record { get; }

    /// <summary>Place in the marching order (0 = leader), or -1 when the game's order bytes do not list it.</summary>
    public int Position => Located.Position;

    /// <summary>The person id the slot held when located (record +0x49).</summary>
    public int PersonId => Located.PersonId;

    /// <summary>True for a recruited NPC (person id below 0xFA), false for a character made at creation.</summary>
    public bool IsNpc => Located.PersonId < CharacterFormat.FirstCreatedPersonId;

    public ObservableCollection<NamedValueViewModel> Attributes { get; } = new();
    public ObservableCollection<ItemRowViewModel> Items { get; } = new();

    private bool _freezeHealth;
    /// <summary>Re-pins current constitution to its max every poll tick while set.</summary>
    public bool FreezeHealth { get => _freezeHealth; set => SetField(ref _freezeHealth, value); }

    public CharacterViewModel(ICharacterHost host, LocatedCharacter located)
    {
        _host = host;
        Located = located;
        Record = located.Record;

        for (int i = 0; i < CharacterFormat.AttributeCount; i++)
        {
            int idx = i;
            Attributes.Add(new NamedValueViewModel(CharacterFormat.AttributeNames[i],
                () => Record.GetAttribute(idx),
                v => { Record.SetAttribute(idx, v); Poke(CharacterFormat.OffAttributes + idx, 1); },
                AttributeBook.DescriptionOf(idx)));
        }

        for (int i = 0; i < CharacterFormat.InventorySlots; i++)
            Items.Add(new ItemRowViewModel(i, Record, RewriteInventory));
    }

    public int ItemCount => Record.ItemCount;

    /// <summary>
    /// Writes back everything an inventory removal touches — the readied/worn slot indices, the
    /// item count and the slot block — as three separate pokes, leaving the fields between them
    /// (level, experience, ...) alone.
    /// </summary>
    private void RewriteInventory()
    {
        Poke(CharacterFormat.OffReadiedSlot, 1 + CharacterFormat.WornSlotCount);
        Poke(CharacterFormat.OffItemCount, 1);
        Poke(CharacterFormat.OffInventory, CharacterFormat.InventoryBytes);
        foreach (var it in Items) it.Refresh();
        OnPropertyChanged(nameof(ItemCount));
        RaiseDerived();
    }

    // --- identity / summary --------------------------------------------------
    public string Name
    {
        get => Record.Name;
        set
        {
            string s = value ?? "";
            int storeLen = Math.Min(s.Length, CharacterFormat.NameFieldLength - 1);
            bool valid = storeLen >= 1;
            for (int i = 0; valid && i < storeLen; i++)
            {
                char ch = s[i];
                valid = i == 0
                    ? (ch >= 'A' && ch <= 'Z') || (ch >= 'a' && ch <= 'z')
                    : ch is >= (char)0x20 and <= (char)0x7E;
            }
            if (!valid) { OnPropertyChanged(); return; }
            Record.Name = s; Poke(CharacterFormat.OffName, CharacterFormat.NameFieldLength);
            OnPropertyChanged(); RaiseDerived();
        }
    }

    public string Title =>
        $"{Record.Name}  —  Rank {Record.Rank} {Record.ProfessionName}";

    /// <summary>Where the character sits: roster slot, marching-order place, and whether it is an NPC.</summary>
    public string RoleLabel =>
        (IsNpc ? $"Recruited NPC (person #{PersonId})" : "Created character") +
        $"  ·  roster slot {Slot + 1} of {CharacterFormat.RosterSlots}" +
        (Position >= 0 ? $"  ·  marching position {Position + 1}" : "");

    public string Summary =>
        $"CON {Record.Con}/{Record.MaxCon} ({Record.ConditionName})   XP {Record.Experience}/{Record.NextLevelXp}" +
        $"   AC {Record.ArmorClass}   Items {Record.ItemCount}";

    public string ListLabel =>
        $"{(Position >= 0 ? $"{Position + 1}. " : "")}{Record.Name}  (Rank {Record.Rank}){(IsNpc ? "  NPC" : "")}";

    /// <summary>Rank — the game's level — at +0x4E.</summary>
    public int Rank
    {
        get => Record.Rank;
        set { Record.Rank = value; Poke(CharacterFormat.OffRank, 1); OnPropertyChanged(); RaiseDerived(); }
    }

    public long Experience
    {
        get => Record.Experience;
        set { Record.Experience = value; Poke(CharacterFormat.OffExperience, 4); OnPropertyChanged(); RaiseDerived(); }
    }

    /// <summary>
    /// The purse an NPC brought when it joined (record +0x14). Read-only: the game added it to the
    /// party money at that moment and never reads it again.
    /// </summary>
    public long Purse => Record.Purse;

    /// <summary>
    /// Armour class as the game computes it from the worn armour (not stored, so not editable).
    /// </summary>
    public int ArmorClass => Record.ArmorClass;

    // --- vitals (constitution) ----------------------------------------------
    public int Con
    {
        get => Record.Con;
        set { Record.Con = value; Poke(CharacterFormat.OffCon, 2); OnPropertyChanged(); RaiseDerived(); }
    }

    public int MaxCon
    {
        get => Record.MaxCon;
        set { Record.MaxCon = value; Poke(CharacterFormat.OffMaxCon, 2); OnPropertyChanged(); RaiseDerived(); }
    }

    public long NextLevelXp
    {
        get => Record.NextLevelXp;
        set { Record.NextLevelXp = value; Poke(CharacterFormat.OffNextLevelXp, 4); OnPropertyChanged(); RaiseDerived(); }
    }

    // --- quick actions -------------------------------------------------------
    /// <summary>Sets current CON (+0x44) to MaxCON — what the game's own healing converges on.</summary>
    public void FullHeal()
    {
        Record.Con = Record.MaxCon; Poke(CharacterFormat.OffCon, 2);
        OnPropertyChanged(nameof(Con)); RaiseDerived();
    }

    public void MaxAttributes()
    {
        for (int i = 0; i < CharacterFormat.AttributeCount; i++)
            Record.SetAttribute(i, CharacterFormat.MaxAttribute);
        Poke(CharacterFormat.OffAttributes, CharacterFormat.AttributeCount);
        foreach (var a in Attributes) a.Refresh();
    }

    /// <summary>
    /// Max attributes and raise MaxCON to at least <see cref="CharacterFormat.MaxCon"/> (never lowers
    /// it) with CON full. Money is party-wide, so it is maxed by the party action, not here.
    /// Deliberately leaves experience alone: the game spends any excess over the threshold in a
    /// loop of rank-ups, each granting attribute points that must be placed before play continues,
    /// and attributes stop at 35.
    /// </summary>
    public void MaxEverything()
    {
        MaxAttributes();
        Record.MaxCon = Math.Max(Record.MaxCon, CharacterFormat.MaxCon); Poke(CharacterFormat.OffMaxCon, 2);
        Record.Con = Record.MaxCon; Poke(CharacterFormat.OffCon, 2);
        RefreshEditors();
        RaiseDerived();
    }

    // --- freeze / live refresh ----------------------------------------------
    public void ApplyFreeze()
    {
        if (!_host.IsAttached) return;
        if (FreezeHealth && Record.Con != Record.MaxCon)
        {
            Record.Con = Record.MaxCon;
            Poke(CharacterFormat.OffCon, 2);
            OnPropertyChanged(nameof(Con));
            RaiseDerived();
        }
    }

    /// <summary>
    /// Poll-tick refresh: copy the latest game bytes into the record and raise only the read-only
    /// summary properties, so watching CON tick never clobbers a value being typed.
    /// </summary>
    public void RefreshLiveSummary(byte[] fresh)
    {
        bool inventoryChanged =
            !fresh.AsSpan(CharacterFormat.OffInventory, CharacterFormat.InventoryBytes)
                .SequenceEqual(Record.Bytes.AsSpan(CharacterFormat.OffInventory, CharacterFormat.InventoryBytes))
            || fresh[CharacterFormat.OffItemCount] != Record.Bytes[CharacterFormat.OffItemCount];
        Array.Copy(fresh, 0, Record.Bytes, 0, CharacterFormat.RecordSize);
        if (inventoryChanged)
        {
            foreach (var it in Items) it.Refresh();
            OnPropertyChanged(nameof(ItemCount));
        }
        RaiseDerived();
    }

    // --- write plumbing ------------------------------------------------------
    private void Poke(int offset, int length)
    {
        if (_host.IsAttached) _host.WriteBytes(Located, Record.Bytes, offset, length);
    }

    private void RaiseDerived()
    {
        OnPropertyChanged(nameof(Title));
        OnPropertyChanged(nameof(Summary));
        OnPropertyChanged(nameof(ListLabel));
        OnPropertyChanged(nameof(RoleLabel));
        OnPropertyChanged(nameof(Purse));
    }

    private void RefreshEditors()
    {
        foreach (var a in Attributes) a.Refresh();
        foreach (var it in Items) it.Refresh();
        OnPropertyChanged(nameof(Name));
        OnPropertyChanged(nameof(Rank)); OnPropertyChanged(nameof(Experience));
        OnPropertyChanged(nameof(Purse)); OnPropertyChanged(nameof(ArmorClass));
        OnPropertyChanged(nameof(Con)); OnPropertyChanged(nameof(MaxCon));
        OnPropertyChanged(nameof(NextLevelXp));
        OnPropertyChanged(nameof(ItemCount));
    }
}
