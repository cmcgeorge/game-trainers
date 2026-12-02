using System.Buffers.Binary;

namespace RealmsOfArkaniaBladeOfDestiny.Game;

/// <summary>
/// Typed mutable view over a single 1,754-byte (0x06DA) hero record.
/// Supports field-level dirty tracking so live memory commits write only the exact byte ranges
/// modified by the user or quick actions.
/// </summary>
public sealed class HeroRecord
{
    private readonly byte[] _data;
    private readonly bool[] _dirtyBytes = new bool[HeroFormat.RecordSize];

    public HeroRecord(byte[]? initialData = null)
    {
        _data = new byte[HeroFormat.RecordSize];
        if (initialData is not null)
        {
            Array.Copy(initialData, 0, _data, 0, Math.Min(initialData.Length, HeroFormat.RecordSize));
        }
    }

    public ReadOnlySpan<byte> RawBytes => _data;

    public byte[] ToArray()
    {
        var copy = new byte[HeroFormat.RecordSize];
        Array.Copy(_data, copy, HeroFormat.RecordSize);
        return copy;
    }

    public void ReplaceFrom(ReadOnlySpan<byte> source, bool preserveDirty = false)
    {
        int len = Math.Min(source.Length, HeroFormat.RecordSize);
        for (int i = 0; i < len; i++)
        {
            if (preserveDirty && _dirtyBytes[i]) continue;
            _data[i] = source[i];
        }
        if (!preserveDirty)
            ClearDirty();
    }

    public bool HasDirtyBytes => Array.IndexOf(_dirtyBytes, true) >= 0;

    public bool IsByteDirty(int offset) => (uint)offset < (uint)_dirtyBytes.Length && _dirtyBytes[offset];

    public bool IsRangeDirty(int offset, int length)
    {
        int end = Math.Min(HeroFormat.RecordSize, offset + length);
        for (int i = Math.Max(0, offset); i < end; i++)
        {
            if (_dirtyBytes[i])
                return true;
        }
        return false;
    }

    public void ClearDirty() => Array.Clear(_dirtyBytes);

    public void MarkDirtyRange(int offset, int length)
    {
        int end = Math.Min(HeroFormat.RecordSize, offset + length);
        for (int i = Math.Max(0, offset); i < end; i++)
            _dirtyBytes[i] = true;
    }

    public void ClearDirtyRange(int offset, int length)
    {
        int end = Math.Min(HeroFormat.RecordSize, offset + length);
        for (int i = Math.Max(0, offset); i < end; i++)
            _dirtyBytes[i] = false;
    }

    /// <summary>
    /// Enumerates contiguous dirty byte ranges <c>(offset, length)</c> for targeted live writes.
    /// </summary>
    public IReadOnlyList<(int Offset, int Length)> GetDirtyRanges()
    {
        var ranges = new List<(int Offset, int Length)>();
        int i = 0;
        while (i < HeroFormat.RecordSize)
        {
            if (!_dirtyBytes[i])
            {
                i++;
                continue;
            }
            int start = i;
            while (i < HeroFormat.RecordSize && _dirtyBytes[i])
                i++;
            ranges.Add((start, i - start));
        }
        return ranges;
    }

    public bool IsOccupied => !HeroFormat.IsEmptySlot(_data) && Archetype is >= 1 and <= 12;

    public string Name
    {
        get => HeroFormat.ReadAsciiString(_data.AsSpan(HeroFormat.NameOffset, HeroFormat.NameFieldLength));
        set
        {
            string normalized = (value ?? string.Empty).Trim();
            if (normalized.Length > HeroFormat.MaxNameChars)
                normalized = normalized.Substring(0, HeroFormat.MaxNameChars);
            if (normalized.Length == 0 && Archetype >= 1)
                return;
            if (Name == normalized) return;
            HeroFormat.WriteAsciiString(_data.AsSpan(HeroFormat.NameOffset, HeroFormat.NameFieldLength), normalized);
            MarkDirtyRange(HeroFormat.NameOffset, HeroFormat.NameFieldLength);
        }
    }

    public string Alias
    {
        get => HeroFormat.ReadAsciiString(_data.AsSpan(HeroFormat.AliasOffset, HeroFormat.NameFieldLength));
        set
        {
            string normalized = (value ?? string.Empty).Trim();
            if (normalized.Length > HeroFormat.MaxNameChars)
                normalized = normalized.Substring(0, HeroFormat.MaxNameChars);
            if (Alias == normalized) return;
            HeroFormat.WriteAsciiString(_data.AsSpan(HeroFormat.AliasOffset, HeroFormat.NameFieldLength), normalized);
            MarkDirtyRange(HeroFormat.AliasOffset, HeroFormat.NameFieldLength);
        }
    }

    public byte ItemsNum
    {
        get => _data[HeroFormat.ItemsNumOffset];
        set => SetU8(HeroFormat.ItemsNumOffset, Math.Min(value, (byte)GameFacts.InventorySlotCount));
    }

    public byte Archetype
    {
        get => _data[HeroFormat.ArchetypeOffset];
        set
        {
            byte min = _data[HeroFormat.NameOffset] != 0 ? (byte)1 : (byte)0;
            SetU8(HeroFormat.ArchetypeOffset, Math.Clamp(value, min, (byte)12));
        }
    }

    public byte Sex
    {
        get => _data[HeroFormat.SexOffset];
        set => SetU8(HeroFormat.SexOffset, (byte)(value != 0 ? 1 : 0));
    }

    public byte HeightCm
    {
        get => _data[HeroFormat.HeightOffset];
        set => SetU8(HeroFormat.HeightOffset, value);
    }

    public ushort WeightOz
    {
        get => BinaryPrimitives.ReadUInt16LittleEndian(_data.AsSpan(HeroFormat.WeightOffset, 2));
        set => SetU16(HeroFormat.WeightOffset, value);
    }

    public byte Deity
    {
        get => _data[HeroFormat.DeityOffset];
        set => SetU8(HeroFormat.DeityOffset, Math.Clamp(value, (byte)0, (byte)14));
    }

    public sbyte Level
    {
        get => (sbyte)_data[HeroFormat.LevelOffset];
        set => SetS8(HeroFormat.LevelOffset, Math.Clamp(value, GameFacts.MinLevel, GameFacts.MaxLevel));
    }

    public int Experience
    {
        get => BinaryPrimitives.ReadInt32LittleEndian(_data.AsSpan(HeroFormat.ExperienceOffset, 4));
        set => SetI32(HeroFormat.ExperienceOffset, Math.Clamp(value, 0, GameFacts.MaxExperience));
    }

    public int Money
    {
        get => BinaryPrimitives.ReadInt32LittleEndian(_data.AsSpan(HeroFormat.MoneyOffset, 4));
        set => SetI32(HeroFormat.MoneyOffset, Math.Clamp(value, 0, GameFacts.MaxMoneyHeller));
    }

    public sbyte RsBonus1
    {
        get => (sbyte)_data[HeroFormat.RsBonus1Offset];
        set => SetS8(HeroFormat.RsBonus1Offset, Math.Clamp(value, (sbyte)-20, (sbyte)50));
    }

    public sbyte RsBonus2
    {
        get => (sbyte)_data[HeroFormat.RsBonus2Offset];
        set => SetS8(HeroFormat.RsBonus2Offset, Math.Clamp(value, (sbyte)-20, (sbyte)50));
    }

    public sbyte RsBe
    {
        get => (sbyte)_data[HeroFormat.RsBeOffset];
        set => SetS8(HeroFormat.RsBeOffset, Math.Clamp(value, (sbyte)0, (sbyte)20));
    }

    public byte BpLeft
    {
        get => _data[HeroFormat.BpLeftOffset];
        set => SetU8(HeroFormat.BpLeftOffset, Math.Clamp(value, (byte)0, (byte)30));
    }

    public short Le
    {
        get => BinaryPrimitives.ReadInt16LittleEndian(_data.AsSpan(HeroFormat.LeOffset, 2));
        set
        {
            short clamped = Math.Clamp(value, GameFacts.MinLifeEnergy, GameFacts.MaxLifeEnergy);
            SetI16(HeroFormat.LeOffset, clamped);
            if (clamped > LeMax)
                SetI16(HeroFormat.LeMaxOffset, clamped);
        }
    }

    public short LeMax
    {
        get => BinaryPrimitives.ReadInt16LittleEndian(_data.AsSpan(HeroFormat.LeMaxOffset, 2));
        set
        {
            short clamped = Math.Clamp(value, (short)1, GameFacts.MaxLifeEnergy);
            SetI16(HeroFormat.LeMaxOffset, clamped);
        }
    }

    public short Ae
    {
        get => BinaryPrimitives.ReadInt16LittleEndian(_data.AsSpan(HeroFormat.AeOffset, 2));
        set
        {
            short clamped = Math.Clamp(value, (short)0, GameFacts.MaxAstralEnergy);
            SetI16(HeroFormat.AeOffset, clamped);
            if (clamped > AeMax)
                SetI16(HeroFormat.AeMaxOffset, clamped);
        }
    }

    public short AeMax
    {
        get => BinaryPrimitives.ReadInt16LittleEndian(_data.AsSpan(HeroFormat.AeMaxOffset, 2));
        set
        {
            short clamped = Math.Clamp(value, (short)0, GameFacts.MaxAstralEnergy);
            SetI16(HeroFormat.AeMaxOffset, clamped);
        }
    }

    public sbyte Mr
    {
        get => (sbyte)_data[HeroFormat.MrOffset];
        set => SetS8(HeroFormat.MrOffset, Math.Clamp(value, (sbyte)-20, (sbyte)50));
    }

    public sbyte AtpaBase
    {
        get => (sbyte)_data[HeroFormat.AtpaBaseOffset];
        set => SetS8(HeroFormat.AtpaBaseOffset, Math.Clamp(value, (sbyte)0, (sbyte)30));
    }

    public sbyte Hunger
    {
        get => (sbyte)_data[HeroFormat.HungerOffset];
        set => SetS8(HeroFormat.HungerOffset, Math.Clamp(value, (sbyte)0, (sbyte)100));
    }

    public sbyte Thirst
    {
        get => (sbyte)_data[HeroFormat.ThirstOffset];
        set => SetS8(HeroFormat.ThirstOffset, Math.Clamp(value, (sbyte)0, (sbyte)100));
    }

    public sbyte SkillUps
    {
        get => (sbyte)_data[HeroFormat.SkillUpsOffset];
        set => SetS8(HeroFormat.SkillUpsOffset, Math.Clamp(value, (sbyte)0, (sbyte)100));
    }

    public sbyte SpellUps
    {
        get => (sbyte)_data[HeroFormat.SpellUpsOffset];
        set => SetS8(HeroFormat.SpellUpsOffset, Math.Clamp(value, (sbyte)0, (sbyte)100));
    }

    public byte SlotPos
    {
        get => _data[HeroFormat.SlotPosOffset];
        set => SetU8(HeroFormat.SlotPosOffset, Math.Clamp(value, (byte)0, (byte)7));
    }

    public byte GroupNo
    {
        get => _data[HeroFormat.GroupNoOffset];
        set => SetU8(HeroFormat.GroupNoOffset, Math.Clamp(value, (byte)0, (byte)5));
    }

    public sbyte Drunk
    {
        get => (sbyte)_data[HeroFormat.DrunkOffset];
        set => SetS8(HeroFormat.DrunkOffset, Math.Clamp(value, (sbyte)0, (sbyte)100));
    }

    public byte Flags1
    {
        get => _data[HeroFormat.Flags1Offset];
        set => SetU8(HeroFormat.Flags1Offset, value);
    }

    public byte Flags2
    {
        get => _data[HeroFormat.Flags2Offset];
        set => SetU8(HeroFormat.Flags2Offset, value);
    }

    public ushort Load
    {
        get => BinaryPrimitives.ReadUInt16LittleEndian(_data.AsSpan(HeroFormat.LoadOffset, 2));
        set => SetU16(HeroFormat.LoadOffset, value);
    }

    // Attributes (0..13)
    public sbyte GetAttributeNormal(int index)
    {
        ValidateAttributeIndex(index);
        return (sbyte)_data[HeroFormat.AttributesOffset + index * HeroFormat.AttributeStride + HeroFormat.AttributeNormalSubOffset];
    }

    public void SetAttributeNormal(int index, sbyte value)
    {
        ValidateAttributeIndex(index);
        sbyte min = index < GameFacts.PositiveAttributeCount ? (sbyte)1 : (sbyte)0;
        sbyte clamped = Math.Clamp(value, min, (sbyte)30);
        SetS8(HeroFormat.AttributesOffset + index * HeroFormat.AttributeStride + HeroFormat.AttributeNormalSubOffset, clamped);
    }

    public sbyte GetAttributeCurrent(int index)
    {
        ValidateAttributeIndex(index);
        return (sbyte)_data[HeroFormat.AttributesOffset + index * HeroFormat.AttributeStride + HeroFormat.AttributeCurrentSubOffset];
    }

    public void SetAttributeCurrent(int index, sbyte value)
    {
        ValidateAttributeIndex(index);
        sbyte clamped = Math.Clamp(value, (sbyte)0, (sbyte)30);
        SetS8(HeroFormat.AttributesOffset + index * HeroFormat.AttributeStride + HeroFormat.AttributeCurrentSubOffset, clamped);
    }

    public sbyte GetAttributeMod(int index)
    {
        ValidateAttributeIndex(index);
        return (sbyte)_data[HeroFormat.AttributesOffset + index * HeroFormat.AttributeStride + HeroFormat.AttributeModSubOffset];
    }

    public void SetAttributeMod(int index, sbyte value)
    {
        ValidateAttributeIndex(index);
        sbyte clamped = Math.Clamp(value, (sbyte)-20, (sbyte)20);
        SetS8(HeroFormat.AttributesOffset + index * HeroFormat.AttributeStride + HeroFormat.AttributeModSubOffset, clamped);
    }

    // Weapon AT/PA (0..6)
    public sbyte GetWeaponAt(int weaponType)
    {
        if ((uint)weaponType >= GameFacts.WeaponAtPaCount) throw new ArgumentOutOfRangeException(nameof(weaponType));
        return (sbyte)_data[HeroFormat.AtWeaponOffset + weaponType];
    }

    public void SetWeaponAt(int weaponType, sbyte value)
    {
        if ((uint)weaponType >= GameFacts.WeaponAtPaCount) throw new ArgumentOutOfRangeException(nameof(weaponType));
        SetS8(HeroFormat.AtWeaponOffset + weaponType, Math.Clamp(value, (sbyte)-10, (sbyte)30));
    }

    public sbyte GetWeaponPa(int weaponType)
    {
        if ((uint)weaponType >= GameFacts.WeaponAtPaCount) throw new ArgumentOutOfRangeException(nameof(weaponType));
        return (sbyte)_data[HeroFormat.PaWeaponOffset + weaponType];
    }

    public void SetWeaponPa(int weaponType, sbyte value)
    {
        if ((uint)weaponType >= GameFacts.WeaponAtPaCount) throw new ArgumentOutOfRangeException(nameof(weaponType));
        SetS8(HeroFormat.PaWeaponOffset + weaponType, Math.Clamp(value, (sbyte)-10, (sbyte)30));
    }

    // Skills (0..51)
    public sbyte GetSkill(int skillIndex)
    {
        if ((uint)skillIndex >= GameFacts.SkillCount) throw new ArgumentOutOfRangeException(nameof(skillIndex));
        return (sbyte)_data[HeroFormat.SkillsOffset + skillIndex];
    }

    public void SetSkill(int skillIndex, sbyte value)
    {
        if ((uint)skillIndex >= GameFacts.SkillCount) throw new ArgumentOutOfRangeException(nameof(skillIndex));
        SetS8(HeroFormat.SkillsOffset + skillIndex, Math.Clamp(value, GameFacts.MinSkillValue, GameFacts.MaxSkillValue));
    }

    // Spells (1..85)
    public sbyte GetSpell(int spellId)
    {
        if (spellId < 1 || spellId > GameFacts.SpellCount) throw new ArgumentOutOfRangeException(nameof(spellId));
        return (sbyte)_data[HeroFormat.SpellsOffset + spellId];
    }

    public void SetSpell(int spellId, sbyte value)
    {
        if (spellId < 1 || spellId > GameFacts.SpellCount) throw new ArgumentOutOfRangeException(nameof(spellId));
        SetS8(HeroFormat.SpellsOffset + spellId, Math.Clamp(value, GameFacts.MinSpellValue, GameFacts.MaxSpellValue));
    }

    // Diseases (1..7) and Poisons (1..9; index 0 is unused padding for both)
    public bool HasAnyDisease()
    {
        for (int d = 1; d <= GameFacts.DiseaseSlotCount; d++)
        {
            if (GetDiseaseStatus(d) < 0)
                return true;
        }
        return false;
    }

    public bool HasAnyPoison()
    {
        for (int p = 1; p <= GameFacts.PoisonSlotCount; p++)
        {
            if (GetPoisonStatus(p) < 0)
                return true;
        }
        return false;
    }

    public sbyte GetDiseaseStatus(int diseaseId)
    {
        if (diseaseId < 1 || diseaseId > GameFacts.DiseaseSlotCount) throw new ArgumentOutOfRangeException(nameof(diseaseId));
        return (sbyte)_data[HeroFormat.DiseaseOffset + diseaseId * HeroFormat.DiseaseEntryStride];
    }

    public void SetDiseaseStatus(int diseaseId, sbyte status)
    {
        if (diseaseId < 1 || diseaseId > GameFacts.DiseaseSlotCount) throw new ArgumentOutOfRangeException(nameof(diseaseId));
        int entryOffset = HeroFormat.DiseaseOffset + diseaseId * HeroFormat.DiseaseEntryStride;
        SetS8(entryOffset, status);
        if (status == 0)
        {
            for (int b = 1; b < HeroFormat.DiseaseEntryStride; b++)
                SetU8(entryOffset + b, 0);
        }
    }

    public sbyte GetPoisonStatus(int poisonId)
    {
        if (poisonId < 1 || poisonId > GameFacts.PoisonSlotCount) throw new ArgumentOutOfRangeException(nameof(poisonId));
        return (sbyte)_data[HeroFormat.PoisonOffset + poisonId * HeroFormat.PoisonEntryStride];
    }

    public void SetPoisonStatus(int poisonId, sbyte status)
    {
        if (poisonId < 1 || poisonId > GameFacts.PoisonSlotCount) throw new ArgumentOutOfRangeException(nameof(poisonId));
        int entryOffset = HeroFormat.PoisonOffset + poisonId * HeroFormat.PoisonEntryStride;
        SetS8(entryOffset, status);
        if (status == 0)
        {
            for (int b = 1; b < HeroFormat.PoisonEntryStride; b++)
                SetU8(entryOffset + b, 0);
        }
    }

    // Inventory slots (0..22)
    public ushort GetInventoryItemId(int slot)
    {
        ValidateInventorySlot(slot);
        int off = HeroFormat.InventoryOffset + slot * HeroFormat.InventorySlotStride + HeroFormat.ItemIdSubOffset;
        return BinaryPrimitives.ReadUInt16LittleEndian(_data.AsSpan(off, 2));
    }

    public void SetInventoryItemId(int slot, ushort itemId)
    {
        ValidateInventorySlot(slot);
        int off = HeroFormat.InventoryOffset + slot * HeroFormat.InventorySlotStride + HeroFormat.ItemIdSubOffset;
        ushort clamped = Math.Min(itemId, (ushort)253);
        ushort previous = GetInventoryItemId(slot);
        SetU16(off, clamped);
        if (clamped == 0)
        {
            for (int b = 2; b < HeroFormat.InventorySlotStride; b++)
                SetU8(off + b, 0);
        }
        else if (previous != clamped)
        {
            SetInventoryQuantity(slot, 1);
            for (int b = 4; b < HeroFormat.InventorySlotStride; b++)
                SetU8(off + b, 0);
            var info = ItemBook.FindById(clamped);
            if (info is { IsMagic: true })
                SetInventoryFlags(slot, (byte)(HeroFormat.ItemFlagMagic | HeroFormat.ItemFlagMagicRevealed));
        }
        else if (GetInventoryQuantity(slot) <= 0)
        {
            SetInventoryQuantity(slot, 1);
        }
        RecountInventoryAndWeight();
    }

    public short GetInventoryQuantity(int slot)
    {
        ValidateInventorySlot(slot);
        int off = HeroFormat.InventoryOffset + slot * HeroFormat.InventorySlotStride + HeroFormat.ItemQuantitySubOffset;
        return BinaryPrimitives.ReadInt16LittleEndian(_data.AsSpan(off, 2));
    }

    public void SetInventoryQuantity(int slot, short quantity)
    {
        ValidateInventorySlot(slot);
        if (GetInventoryItemId(slot) == 0) return;
        int off = HeroFormat.InventoryOffset + slot * HeroFormat.InventorySlotStride + HeroFormat.ItemQuantitySubOffset;
        SetI16(off, Math.Clamp(quantity, (short)0, (short)999));
        RecountInventoryAndWeight();
    }

    public byte GetInventoryFlags(int slot)
    {
        ValidateInventorySlot(slot);
        int off = HeroFormat.InventoryOffset + slot * HeroFormat.InventorySlotStride + HeroFormat.ItemFlagsSubOffset;
        return _data[off];
    }

    public void SetInventoryFlags(int slot, byte flags)
    {
        ValidateInventorySlot(slot);
        if (GetInventoryItemId(slot) == 0) return;
        int off = HeroFormat.InventoryOffset + slot * HeroFormat.InventorySlotStride + HeroFormat.ItemFlagsSubOffset;
        SetU8(off, flags);
    }

    public sbyte GetInventoryBf(int slot)
    {
        ValidateInventorySlot(slot);
        int off = HeroFormat.InventoryOffset + slot * HeroFormat.InventorySlotStride + HeroFormat.ItemBfSubOffset;
        return (sbyte)_data[off];
    }

    public void SetInventoryBf(int slot, sbyte bf)
    {
        ValidateInventorySlot(slot);
        if (GetInventoryItemId(slot) == 0) return;
        int off = HeroFormat.InventoryOffset + slot * HeroFormat.InventorySlotStride + HeroFormat.ItemBfSubOffset;
        SetS8(off, bf);
    }

    public sbyte GetInventoryRsLost(int slot)
    {
        ValidateInventorySlot(slot);
        int off = HeroFormat.InventoryOffset + slot * HeroFormat.InventorySlotStride + HeroFormat.ItemRsLostSubOffset;
        return (sbyte)_data[off];
    }

    public void SetInventoryRsLost(int slot, sbyte rsLost)
    {
        ValidateInventorySlot(slot);
        if (GetInventoryItemId(slot) == 0) return;
        int off = HeroFormat.InventoryOffset + slot * HeroFormat.InventorySlotStride + HeroFormat.ItemRsLostSubOffset;
        SetS8(off, rsLost);
    }

    public void RepairInventorySlot(int slot)
    {
        ValidateInventorySlot(slot);
        ushort id = GetInventoryItemId(slot);
        if (id == 0) return;
        byte flags = GetInventoryFlags(slot);
        flags = (byte)(flags & ~(HeroFormat.ItemFlagBroken | HeroFormat.ItemFlagHalfEmpty | HeroFormat.ItemFlagEmpty));
        var info = ItemBook.FindById(id);
        if (info is { IsMagic: true } || (flags & HeroFormat.ItemFlagMagic) != 0)
            flags |= HeroFormat.ItemFlagMagicRevealed;
        SetInventoryFlags(slot, flags);
        if (GetInventoryQuantity(slot) <= 0)
            SetInventoryQuantity(slot, 1);
        SetInventoryBf(slot, 0);
        SetInventoryRsLost(slot, 0);
    }

    /// <summary>
    /// Places <paramref name="itemId"/> into the first empty knapsack slot (7..22) without touching
    /// equipped body slots (0..6). Returns the assigned slot index, or -1 if the knapsack is full.
    /// </summary>
    public int GiveItemToKnapsack(ushort itemId, short quantity = 1)
    {
        if (itemId == 0 || itemId > 253) return -1;
        for (int s = GameFacts.EquippedSlotCount; s < GameFacts.InventorySlotCount; s++)
        {
            if (GetInventoryItemId(s) == 0)
            {
                SetInventoryItemId(s, itemId);
                if (quantity > 1)
                    SetInventoryQuantity(s, quantity);
                return s;
            }
        }
        return -1;
    }

    public void RecountInventoryAndWeight()
    {
        byte occupied = 0;
        uint totalOz = 0;
        for (int s = 0; s < GameFacts.InventorySlotCount; s++)
        {
            ushort id = GetInventoryItemId(s);
            if (id != 0)
            {
                occupied++;
                var info = ItemBook.FindById(id);
                if (info is not null)
                {
                    int qty = info.IsStackable ? Math.Max(1, (int)GetInventoryQuantity(s)) : 1;
                    totalOz += (uint)(info.WeightOz * qty);
                }
            }
        }
        ItemsNum = occupied;
        Load = (ushort)Math.Min(totalOz, ushort.MaxValue);
    }

    // Quick actions
    public void FullHealAndRestore()
    {
        if (LeMax < 1) LeMax = 40;
        Le = LeMax;
        if (AeMax > 0) Ae = AeMax;
        Hunger = 0;
        Thirst = 0;
        Drunk = 0;
        CureAllConditions();
    }

    public void CureAllConditions()
    {
        bool wasDeadOrDown = (Flags1 & (HeroFormat.Flag1Dead | HeroFormat.Flag1Unconscious)) != 0 || Le <= 0;
        Flags1 = (byte)(Flags1 & ~(HeroFormat.Flag1Dead | HeroFormat.Flag1Asleep | HeroFormat.Flag1Petrified | HeroFormat.Flag1Renegade | HeroFormat.Flag1Unconscious));
        Flags2 = (byte)(Flags2 & ~(HeroFormat.Flag2Dull | HeroFormat.Flag2Scared | HeroFormat.Flag2Dancing));
        if (wasDeadOrDown && Le <= 0)
        {
            if (LeMax < 1) LeMax = 30;
            Le = 1;
        }
        for (int d = 1; d <= GameFacts.DiseaseSlotCount; d++)
            SetDiseaseStatus(d, 0);
        for (int p = 1; p <= GameFacts.PoisonSlotCount; p++)
            SetPoisonStatus(p, 0);
        Hunger = 0;
        Thirst = 0;
        Drunk = 0;
    }

    public void MaxAttributes()
    {
        for (int i = 0; i < GameFacts.PositiveAttributeCount; i++)
        {
            SetAttributeNormal(i, GameFacts.MaxPositiveAttribute);
            SetAttributeCurrent(i, GameFacts.MaxPositiveAttribute);
            SetAttributeMod(i, 0);
        }
        for (int i = GameFacts.PositiveAttributeCount; i < GameFacts.AttributeCount; i++)
        {
            SetAttributeNormal(i, GameFacts.MinNegativeAttribute);
            SetAttributeCurrent(i, GameFacts.MinNegativeAttribute);
            SetAttributeMod(i, 0);
        }
        AtpaBase = 12; // (20 + 20 + 20) / 5
        for (int w = 0; w < GameFacts.WeaponAtPaCount; w++)
        {
            if (GetWeaponAt(w) < 12) SetWeaponAt(w, 12);
            if (GetWeaponPa(w) < 10) SetWeaponPa(w, 10);
        }
        if (Mr < 15) Mr = 15;
    }

    public void MaxSkills()
    {
        for (int s = 0; s < GameFacts.SkillCount; s++)
            SetSkill(s, GameFacts.MaxSkillValue);
        for (int w = 0; w < GameFacts.WeaponAtPaCount; w++)
        {
            SetWeaponAt(w, 18);
            SetWeaponPa(w, 17);
        }
    }

    public void MaxSpells()
    {
        for (int sp = 1; sp <= GameFacts.SpellCount; sp++)
            SetSpell(sp, GameFacts.MaxSpellValue);
        if ((ClassDeityBook.IsSpellcaster(Archetype) || AeMax > 0) && AeMax < 250)
        {
            AeMax = 250;
            Ae = 250;
        }
    }

    public void RepairAllEquipment()
    {
        for (int s = 0; s < GameFacts.InventorySlotCount; s++)
        {
            if (GetInventoryItemId(s) != 0)
                RepairInventorySlot(s);
        }
    }

    public void MaxEverything()
    {
        MaxAttributes();
        MaxSkills();
        if (ClassDeityBook.IsSpellcaster(Archetype) || AeMax > 0)
            MaxSpells();
        LeMax = Math.Max(LeMax, (short)250);
        Le = LeMax;
        if (ClassDeityBook.IsSpellcaster(Archetype) || AeMax > 0)
        {
            AeMax = Math.Max(AeMax, (short)250);
            Ae = AeMax;
        }
        Money = Math.Max(Money, 50_000_000); // 500,000 Ducats
        CureAllConditions();
        RepairAllEquipment();
    }

    private static void ValidateAttributeIndex(int index)
    {
        if ((uint)index >= GameFacts.AttributeCount)
            throw new ArgumentOutOfRangeException(nameof(index));
    }

    private static void ValidateInventorySlot(int slot)
    {
        if ((uint)slot >= GameFacts.InventorySlotCount)
            throw new ArgumentOutOfRangeException(nameof(slot));
    }

    private void SetU8(int offset, byte value)
    {
        if (_data[offset] == value) return;
        _data[offset] = value;
        _dirtyBytes[offset] = true;
    }

    private void SetS8(int offset, sbyte value) => SetU8(offset, unchecked((byte)value));

    private void SetU16(int offset, ushort value)
    {
        ushort cur = BinaryPrimitives.ReadUInt16LittleEndian(_data.AsSpan(offset, 2));
        if (cur == value) return;
        BinaryPrimitives.WriteUInt16LittleEndian(_data.AsSpan(offset, 2), value);
        MarkDirtyRange(offset, 2);
    }

    private void SetI16(int offset, short value)
    {
        short cur = BinaryPrimitives.ReadInt16LittleEndian(_data.AsSpan(offset, 2));
        if (cur == value) return;
        BinaryPrimitives.WriteInt16LittleEndian(_data.AsSpan(offset, 2), value);
        MarkDirtyRange(offset, 2);
    }

    private void SetI32(int offset, int value)
    {
        int cur = BinaryPrimitives.ReadInt32LittleEndian(_data.AsSpan(offset, 4));
        if (cur == value) return;
        BinaryPrimitives.WriteInt32LittleEndian(_data.AsSpan(offset, 4), value);
        MarkDirtyRange(offset, 4);
    }
}
