namespace FountainOfDreamsTrainer.Game;

/// <summary>A single inventory slot entry (item ID and 5 bytes of item-specific data).</summary>
public readonly record struct InventoryEntry(int Slot, int ItemId, ReadOnlyMemory<byte> Data);

/// <summary>
/// A typed, mutable view over a <see cref="CharacterFormat.RecordSize"/>-byte Fountain of Dreams
/// character record. The backing <see cref="Bytes"/> array can come from a file, a memory dump,
/// or live process memory; edits mutate the buffer in place so the caller can write it back with
/// a read-validate-write poke.
/// </summary>
public sealed class CharacterRecord
{
    public byte[] Bytes { get; }

    public CharacterRecord(byte[] buffer, int offset = 0)
    {
        Bytes = new byte[CharacterFormat.RecordSize];
        int n = Math.Min(CharacterFormat.RecordSize, buffer.Length - offset);
        if (n > 0) Array.Copy(buffer, offset, Bytes, 0, n);
    }

    // --- primitive accessors -------------------------------------------------
    private byte U8(int o) => Bytes[o];
    private void U8(int o, int v) => Bytes[o] = (byte)Math.Clamp(v, 0, 255);

    private int U16(int o) => Bytes[o] | (Bytes[o + 1] << 8);
    private int S16(int o) => (short)U16(o);
    private void S16(int o, int v)
    {
        short s = (short)Math.Clamp(v, short.MinValue, short.MaxValue);
        Bytes[o] = (byte)(s & 0xFF);
        Bytes[o + 1] = (byte)((s >> 8) & 0xFF);
    }
    private void U16(int o, int v)
    {
        v = Math.Clamp(v, 0, 0xFFFF);
        Bytes[o] = (byte)(v & 0xFF);
        Bytes[o + 1] = (byte)((v >> 8) & 0xFF);
    }

    private long U32(int o) =>
        (long)((uint)Bytes[o] | ((uint)Bytes[o + 1] << 8) | ((uint)Bytes[o + 2] << 16) | ((uint)Bytes[o + 3] << 24));
    private void U32(int o, long v)
    {
        uint u = (uint)Math.Clamp(v, 0, 0xFFFFFFFF);
        Bytes[o] = (byte)(u & 0xFF);
        Bytes[o + 1] = (byte)((u >> 8) & 0xFF);
        Bytes[o + 2] = (byte)((u >> 16) & 0xFF);
        Bytes[o + 3] = (byte)((u >> 24) & 0xFF);
    }

    // --- name ---------------------------------------------------------------
    /// <summary>The character's name, as null-terminated ASCII from the first 20-byte name field.</summary>
    public string Name
    {
        get
        {
            int len = 0;
            while (len < CharacterFormat.NameFieldLength && Bytes[CharacterFormat.OffName + len] != 0)
                len++;
            return System.Text.Encoding.ASCII.GetString(Bytes, CharacterFormat.OffName, len);
        }
        set
        {
            Array.Clear(Bytes, CharacterFormat.OffName, CharacterFormat.NameFieldLength);
            if (string.IsNullOrEmpty(value)) return;
            var enc = System.Text.Encoding.ASCII.GetBytes(value);
            int n = Math.Min(enc.Length, CharacterFormat.NameFieldLength - 1);
            Array.Copy(enc, 0, Bytes, CharacterFormat.OffName, n);
        }
    }

    // --- attributes ----------------------------------------------------------
    public int GetAttribute(int index) => U8(CharacterFormat.OffAttributes + index);

    /// <summary>Sets an attribute, clamped to <c>1..<see cref="CharacterFormat.MaxAttribute"/></c>.</summary>
    public void SetAttribute(int index, int value) =>
        U8(CharacterFormat.OffAttributes + index, Math.Clamp(value, 1, CharacterFormat.MaxAttribute));

    // --- vitals / progression -----------------------------------------------
    /// <summary>
    /// The joining purse at +0x14 (uint32): what a recruited NPC brought, already added to the
    /// party money when it joined. Read-only here: the game never reads it again, so editing it
    /// would change nothing. The money the game uses is <see cref="PartyLayout.PartyMoneyOffset"/>.
    /// </summary>
    public long Purse => U32(CharacterFormat.OffPurse);

    /// <summary>Person id at +0x49 (see <see cref="CharacterFormat.OffPersonId"/>).</summary>
    public int PersonId => U8(CharacterFormat.OffPersonId);

    /// <summary>
    /// True for a recruited NPC, false for a character made in <c>FOD.EXE</c> (person id 0xFA or
    /// above).
    /// </summary>
    public bool IsNpc => PersonId < CharacterFormat.FirstCreatedPersonId;

    /// <summary>Profession (ARCHTYPE index) at +0x48, clamped to 0..6.</summary>
    public int Profession { get => U8(CharacterFormat.OffProfession); set => U8(CharacterFormat.OffProfession, Math.Clamp(value, 0, 6)); }

    /// <summary>
    /// Current CON: the signed word at +0x44, clamped to
    /// <see cref="CharacterFormat.DeadCon"/>..<see cref="CharacterFormat.MaxPlausibleCon"/>.
    /// </summary>
    public int Con { get => S16(CharacterFormat.OffCon); set => S16(CharacterFormat.OffCon, Math.Clamp(value, CharacterFormat.DeadCon, CharacterFormat.MaxPlausibleCon)); }

    public int MaxCon { get => U16(CharacterFormat.OffMaxCon); set => U16(CharacterFormat.OffMaxCon, Math.Clamp(value, 1, CharacterFormat.MaxPlausibleCon)); }

    /// <summary>Rank (the level) at +0x4E, clamped to 1..<see cref="CharacterFormat.MaxRank"/>.</summary>
    public int Rank { get => U8(CharacterFormat.OffRank); set => U8(CharacterFormat.OffRank, Math.Clamp(value, 1, CharacterFormat.MaxRank)); }

    /// <summary>Sex byte at +0x50 (0 other, 1 male, 2 female). Read-only in the trainer.</summary>
    public int Sex => U8(CharacterFormat.OffSex);

    /// <summary>Experience toward the next rank (uint32 at +0x5A).</summary>
    public long Experience { get => U32(CharacterFormat.OffExperience); set => U32(CharacterFormat.OffExperience, value); }

    /// <summary>Experience needed for the next rank (uint32 at +0x5E).</summary>
    public long NextLevelXp { get => U32(CharacterFormat.OffNextLevelXp); set => U32(CharacterFormat.OffNextLevelXp, value); }

    /// <summary>The condition KEH.EXE derives from current CON (an index into <see cref="CharacterFormat.Conditions"/>).</summary>
    public int Condition => CharacterFormat.ConditionIndex(Con);

    public string ConditionName => CharacterFormat.Conditions[Condition];

    /// <summary>
    /// Armour class as KEH.EXE computes it for the character sheet (0x7D9B) — it is not stored.
    /// The sum of the AC bytes (<see cref="ItemInfo.TypeParam"/>) of the up to three worn items
    /// (<see cref="CharacterFormat.OffWornSlots"/>), or, when that sum is 0, the profession's base
    /// AC (ARCHTYPE +0x7A). Read-only: change it by changing what is worn.
    /// </summary>
    public int ArmorClass
    {
        get
        {
            int sum = 0;
            for (int k = 0; k < CharacterFormat.WornSlotCount; k++)
            {
                int slot = Bytes[CharacterFormat.OffWornSlots + k];
                if (slot == CharacterFormat.NoSlot || slot >= CharacterFormat.InventorySlots) continue;
                sum += ItemBook.Find(GetItemId(slot))?.TypeParam ?? 0;
            }
            return sum != 0 ? sum : ProfessionBook.Find(Profession)?.BaseAc ?? 0;
        }
    }

    // --- skills (one level byte per SkillBook id) ---------------------------
    /// <summary>The character's level in skill <paramref name="id"/> (a <see cref="SkillBook"/> id, 0..31).</summary>
    public int GetSkill(int id) => U8(CharacterFormat.OffSkills + id);

    // --- inventory (32 × 6-byte slots, packed, count at +0x52) ---------------
    public int GetItemId(int slot) =>
        U8(CharacterFormat.OffInventory + slot * CharacterFormat.InventorySlotSize);

    public byte[] GetItemData(int slot)
    {
        int o = CharacterFormat.OffInventory + slot * CharacterFormat.InventorySlotSize;
        return new byte[] { Bytes[o], Bytes[o + 1], Bytes[o + 2], Bytes[o + 3], Bytes[o + 4], Bytes[o + 5] };
    }

    /// <summary>
    /// Raw write of one slot's id and data bytes. Does not change the item count; the game only
    /// reads slots below <see cref="ItemCount"/>.
    /// </summary>
    public void SetItem(int slot, int itemId, ReadOnlySpan<byte> data)
    {
        int o = CharacterFormat.OffInventory + slot * CharacterFormat.InventorySlotSize;
        U8(o, itemId);
        for (int i = 0; i < 5 && i < data.Length; i++)
            Bytes[o + 1 + i] = data[i];
    }

    /// <summary>
    /// Removes the item in <paramref name="slot"/> the way the game's own set-item routine does
    /// (<c>KEH.EXE</c>, unpacked image 0x1060D): un-ready/un-wear it if it was in use, renumber the
    /// readied and worn slot indices above it, shift the later slots down one and decrement the
    /// count at <see cref="CharacterFormat.OffItemCount"/>. The vacated last slot is reset to the
    /// creation program's empty pattern (the game itself leaves it stale; it never reads past the
    /// count). Does nothing for a slot that is not in use. Touches only bytes inside
    /// <see cref="CharacterFormat.OffReadiedSlot"/>..+3, the count and the inventory block.
    /// </summary>
    /// <returns>True when an item was removed.</returns>
    public bool RemoveItem(int slot)
    {
        int count = ItemCount;
        if (slot < 0 || slot >= count) return false;

        for (int k = 0; k <= CharacterFormat.WornSlotCount; k++)
        {
            int o = CharacterFormat.OffReadiedSlot + k;   // +0x4A readied, then +0x4B..+0x4D worn
            int used = Bytes[o];
            if (used == CharacterFormat.NoSlot) continue;
            if (used == slot) Bytes[o] = CharacterFormat.NoSlot;
            else if (used > slot) Bytes[o] = (byte)(used - 1);
        }

        int size = CharacterFormat.InventorySlotSize;
        int start = CharacterFormat.OffInventory + slot * size;
        int end = CharacterFormat.OffInventory + count * size;
        Array.Copy(Bytes, start + size, Bytes, start, end - start - size);
        Bytes[end - size] = (byte)CharacterFormat.InventoryEmpty;
        Array.Clear(Bytes, end - size + 1, size - 1);

        Bytes[CharacterFormat.OffItemCount] = (byte)(count - 1);
        return true;
    }

    /// <summary>
    /// Number of items carried: the game's own count byte at
    /// <see cref="CharacterFormat.OffItemCount"/>, clamped to <see cref="CharacterFormat.InventorySlots"/>.
    /// Slots at or past this index are unused whatever they contain.
    /// </summary>
    public int ItemCount => Math.Min((int)U8(CharacterFormat.OffItemCount), CharacterFormat.InventorySlots);

    /// <summary>The items in use (the first <see cref="ItemCount"/> slots).</summary>
    public IReadOnlyList<InventoryEntry> GetInventory()
    {
        var list = new List<InventoryEntry>();
        for (int i = 0; i < ItemCount; i++)
            list.Add(new InventoryEntry(i, GetItemId(i), GetItemData(i)));
        return list;
    }

    // --- derived -------------------------------------------------------------
    public string ProfessionName => CharacterFormat.ProfessionName(Profession);

    /// <summary>
    /// True when this slot holds a real character — a thin wrapper over <see cref="IsValidRecord"/>,
    /// the single record test shared with both locators (<c>GameLocator</c> and its structural
    /// fallback <c>PartyLocator</c>).
    /// </summary>
    public bool IsOccupied => IsValidRecord(Bytes, 0);

    /// <summary>
    /// The one raw-buffer occupancy test used by both the instance <see cref="IsOccupied"/> and the
    /// locators, so the editor's clamps, the locators' gate and the
    /// re-scan validity check can never drift apart. True when the
    /// <see cref="CharacterFormat.RecordSize"/>-byte record at <paramref name="offset"/> in
    /// <paramref name="buffer"/> has a well-formed name (1..18 printable-ASCII bytes,
    /// NUL-terminated, starting with a letter), seven attribute bytes each in 1..35, a plausible
    /// MaxCON (1..999), a rank of at most 99, and a profession (ARCHTYPE index) in 0..6. Current
    /// CON is not checked (it is legitimately negative for the unconscious and the dead), nor is
    /// the sex byte (0 is a legal value).
    /// </summary>
    public static bool IsValidRecord(byte[] buffer, int offset)
    {
        if (offset < 0 || buffer.Length - offset < CharacterFormat.RecordSize) return false;

        // Name: first byte must be a letter
        int nameOff = offset + CharacterFormat.OffName;
        byte first = buffer[nameOff];
        if (!((first >= 'A' && first <= 'Z') || (first >= 'a' && first <= 'z'))) return false;

        int len = 0;
        bool terminated = false;
        for (int i = 0; i < CharacterFormat.NameFieldLength; i++)
        {
            byte b = buffer[nameOff + i];
            if (b == 0) { terminated = true; break; }
            if (b < 0x20 || b > 0x7E) return false;
            len++;
        }
        if (!terminated || len < 1) return false;

        // Seven attributes in 1..35 (the game's ceiling; 20 is only the creation cap)
        for (int k = 0; k < CharacterFormat.AttributeCount; k++)
        {
            int a = buffer[offset + CharacterFormat.OffAttributes + k];
            if (a < 1 || a > CharacterFormat.MaxAttribute) return false;
        }

        // MaxCON plausible
        int maxCon = buffer[offset + CharacterFormat.OffMaxCon]
                   | (buffer[offset + CharacterFormat.OffMaxCon + 1] << 8);
        if (maxCon <= 0 || maxCon > CharacterFormat.MaxPlausibleCon) return false;

        // Rank: the game never raises it past 99
        int rank = buffer[offset + CharacterFormat.OffRank];
        if (rank > CharacterFormat.MaxRank) return false;

        // Profession (ARCHTYPE index) 0..6
        int prof = buffer[offset + CharacterFormat.OffProfession];
        if (prof > 6) return false;

        return true;
    }

    public CharacterRecord Clone() => new(Bytes);

    public override string ToString() => $"{Name} (Rank {Rank})";
}
