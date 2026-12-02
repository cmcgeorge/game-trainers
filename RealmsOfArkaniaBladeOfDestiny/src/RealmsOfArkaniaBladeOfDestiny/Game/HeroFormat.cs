using System.Buffers.Binary;
using System.Text;

namespace RealmsOfArkaniaBladeOfDestiny.Game;

/// <summary>
/// Byte-level offset table and structural validator for the 1,754-byte (0x06DA)
/// <c>struct_hero</c> record used identically in live RAM (<c>*[DGROUP:0xBC28]</c>),
/// <c>.CHR</c> character files, and <c>.GAM</c> save files.
/// All offsets are [Confirmed] against BLADEM.EXE disassembly, shipped .CHR/.GAM files,
/// and live DOSBox memory.
/// </summary>
public static class HeroFormat
{
    public const int RecordSize = 0x06DA; // 1,754 bytes

    // Identity & header
    public const int NameOffset = 0x0000;      // char[16] null-terminated ASCII (max 15 chars)
    public const int AliasOffset = 0x0010;     // char[16] null-terminated ASCII (max 15 chars)
    public const int NameFieldLength = 16;
    public const int MaxNameChars = 15;

    public const int ItemsNumOffset = 0x0020;  // u8 count of occupied inventory slots (0..23)
    public const int ArchetypeOffset = 0x0021; // u8 class/typus (0=empty, 1..12=Jester..Silvan Elf)
    public const int SexOffset = 0x0022;       // u8 (0=Male, 1=Female)
    public const int HeightOffset = 0x0023;    // u8 height in cm
    public const int WeightOffset = 0x0024;    // u16 weight in oz
    public const int DeityOffset = 0x0026;     // u8 patron deity (1..14)
    public const int LevelOffset = 0x0027;     // s8 level (1..21)
    public const int ExperienceOffset = 0x0028;// s32 Adventure Points (AP)
    public const int MoneyOffset = 0x002C;     // s32 purse in Heller (100 Heller = 1 Ducat)

    // Armor & movement
    public const int RsBonus1Offset = 0x0030;  // s8 armor rating (RS)
    public const int RsBonus2Offset = 0x0031;  // s8 natural/magic RS bonus
    public const int RsBeOffset = 0x0032;      // s8 armor encumbrance (BE)
    public const int BpLeftOffset = 0x0033;    // u8 movement points (BP)

    // 14 attributes: 3 signed bytes each (Normal, Current, Mod) = 42 bytes (0x0034..0x005D)
    public const int AttributesOffset = 0x0034;
    public const int AttributeStride = 3;
    public const int AttributeNormalSubOffset = 0;
    public const int AttributeCurrentSubOffset = 1;
    public const int AttributeModSubOffset = 2;

    // Energies & combat base
    public const int LeOffset = 0x005E;        // s16 current Life Energy
    public const int LeMaxOffset = 0x0060;     // s16 maximum Life Energy
    public const int AeOffset = 0x0062;        // s16 current Astral Energy
    public const int AeMaxOffset = 0x0064;     // s16 maximum Astral Energy
    public const int MrOffset = 0x0066;        // s8 Magic Resistance
    public const int AtpaBaseOffset = 0x0067;  // s8 Base AT/PA ((IN + AG + ST) / 5)
    public const int AtWeaponOffset = 0x0068;  // s8[7] weapon category AT values
    public const int PaWeaponOffset = 0x006F;  // s8[7] weapon category PA values
    public const int WModAtOffset = 0x0076;    // s8 equipped weapon AT modifier
    public const int WModPaOffset = 0x0077;    // s8 equipped weapon PA modifier
    public const int WTypeOffset = 0x0078;     // s8 equipped weapon skill type
    public const int AttackTypeOffset = 0x0079;// s8 combat stance (0=normal, 2=aggressive, -2=cautious)
    public const int LeRegenModOffset = 0x007A;// s8 camp LE regen modifier

    // Needs & progression
    public const int HungerOffset = 0x007B;    // s8 hunger % (0..100)
    public const int ThirstOffset = 0x007C;    // s8 thirst % (0..100)
    public const int FighterIdOffset = 0x007D; // u8 sprite ID
    public const int FreeExpOffset = 0x007E;   // s8 unspent stat points
    public const int SkillUpsOffset = 0x007F;  // s8 remaining skill advancement attempts
    public const int SlotPosOffset = 0x0080;   // u8 party slot position (1..6, 0=none)
    public const int TempleDeityOffset = 0x0081; // u32 miracle cooldown
    public const int GroupNoOffset = 0x0087;   // u8 group number (0..5)
    public const int NpcIdOffset = 0x008B;     // u8 NPC ID (0=hero, 1..6=NPC companion)
    public const int DrunkOffset = 0x009B;     // s8 drunkenness counter

    // Status flags, diseases & poisons
    public const int Flags1Offset = 0x00AA;    // u8 bit0=Dead, bit1=Asleep, bit2=Petrified, bit5=Renegade, bit6=Unconscious
    public const int Flags2Offset = 0x00AB;    // u8 bit0=Dull, bit2=Scared, bit3=Dancing
    public const int DiseaseOffset = 0x00AE;   // 8 * 5 bytes (0x00AE..0x00D5; index 0 unused padding, 1..7 active)
    public const int DiseaseEntryCount = 8;
    public const int DiseaseEntryStride = 5;
    public const int PoisonOffset = 0x00D6;    // 10 * 5 bytes (0x00D6..0x0107; index 0 unused padding, 1..9 active)
    public const int PoisonEntryCount = 10;
    public const int PoisonEntryStride = 5;

    // Skills & spells
    public const int SkillsOffset = 0x0108;    // s8[52] skill values (0..51)
    public const int SpellUpsOffset = 0x013C;  // s8 remaining spell advancement attempts
    public const int SpellSchoolOffset = 0x013D;// s8 mage school (0..11)
    public const int SpellsOffset = 0x013E;    // s8[86] spell values (index 0 unused; 1..85 active at 0x013F..0x0193)
    public const int SpellArrayLength = 86;

    // Weight & inventory
    public const int LoadOffset = 0x0194;      // u16 carried weight in oz
    public const int InventoryOffset = 0x0196; // 23 * 14 bytes = 322 bytes (0x0196..0x02D7)
    public const int InventorySlotStride = 14;
    public const int PortraitOffset = 0x02D8;  // u8[1024] 32x32 8-bit VGA portrait

    // Inventory slot sub-offsets (relative to InventoryOffset + slot * 14)
    public const int ItemIdSubOffset = 0x00;        // u16 item ID (0..253)
    public const int ItemQuantitySubOffset = 0x02;  // s16 stack count or charges
    public const int ItemFlagsSubOffset = 0x04;     // u8 bit0=Broken, bit1=HalfEmpty, bit2=Empty, bit3=Magic, bit7=MagicRevealed
    public const int ItemBfSubOffset = 0x05;        // s8 breakage factor
    public const int ItemRsLostSubOffset = 0x06;    // s8 armor degradation
    public const int ItemLightTimerSubOffset = 0x07;// u8 torch/lantern timer
    public const int ItemPoisonTypeSubOffset = 0x08;// u8 weapon poison type
    public const int ItemPoisonChargesSubOffset = 0x09; // s8 weapon poison charges

    // Flags1 bit masks
    public const byte Flag1Dead = 0x01;
    public const byte Flag1Asleep = 0x02;
    public const byte Flag1Petrified = 0x04;
    public const byte Flag1Breach = 0x08;
    public const byte Flag1Chamaelioni = 0x10;
    public const byte Flag1Renegade = 0x20;
    public const byte Flag1Unconscious = 0x40;
    public const byte Flag1Tame = 0x80;

    // Flags2 bit masks
    public const byte Flag2Dull = 0x01;
    public const byte Flag2Scared = 0x04;
    public const byte Flag2Dancing = 0x08;
    public const byte Flag2Duplicate = 0x10;
    public const byte Flag2Invisible = 0x40;

    // Item flags bit masks
    public const byte ItemFlagBroken = 0x01;
    public const byte ItemFlagHalfEmpty = 0x02;
    public const byte ItemFlagEmpty = 0x04;
    public const byte ItemFlagMagic = 0x08;
    public const byte ItemFlagPoisonExp = 0x20;
    public const byte ItemFlagPoisonVomic = 0x40;
    public const byte ItemFlagMagicRevealed = 0x80;

    /// <summary>
    /// Returns true if the 1,754-byte slice represents an empty/unoccupied hero slot.
    /// </summary>
    public static bool IsEmptySlot(ReadOnlySpan<byte> record)
    {
        if (record.Length < RecordSize) return false;
        return record[ArchetypeOffset] == 0 && record[NameOffset] == 0;
    }

    /// <summary>
    /// Validates whether a 1,754-byte slice looks like a valid occupied hero record.
    /// Designed to accept maxed, injured, drained, or dead heroes while rejecting random memory.
    /// </summary>
    public static bool LooksLikeOccupiedHero(ReadOnlySpan<byte> record)
    {
        if (record.Length < RecordSize) return false;

        byte archetype = record[ArchetypeOffset];
        if (archetype < 1 || archetype > 12) return false;

        byte sex = record[SexOffset];
        if (sex > 1) return false;

        byte deity = record[DeityOffset];
        if (deity > 14) return false;

        sbyte level = (sbyte)record[LevelOffset];
        if (level < 0 || level > 50) return false;

        byte itemsNum = record[ItemsNumOffset];
        if (itemsNum > GameFacts.InventorySlotCount) return false;

        if (!HasValidNullTerminatedAsciiName(record.Slice(NameOffset, NameFieldLength), requireNonEmpty: true))
            return false;

        if (!HasValidNullTerminatedAsciiName(record.Slice(AliasOffset, NameFieldLength), requireNonEmpty: false))
            return false;

        short leMax = BinaryPrimitives.ReadInt16LittleEndian(record.Slice(LeMaxOffset, 2));
        short le = BinaryPrimitives.ReadInt16LittleEndian(record.Slice(LeOffset, 2));
        if (leMax <= 0 || leMax > 5000 || le < -100 || le > leMax + 500)
            return false;

        short aeMax = BinaryPrimitives.ReadInt16LittleEndian(record.Slice(AeMaxOffset, 2));
        short ae = BinaryPrimitives.ReadInt16LittleEndian(record.Slice(AeOffset, 2));
        if (aeMax < 0 || aeMax > 5000 || ae < -100 || ae > aeMax + 500)
            return false;

        int money = BinaryPrimitives.ReadInt32LittleEndian(record.Slice(MoneyOffset, 4));
        if (money < 0) return false;

        for (int i = 0; i < GameFacts.PositiveAttributeCount; i++)
        {
            sbyte norm = (sbyte)record[AttributesOffset + i * AttributeStride];
            if (norm < 1 || norm > 100) return false;
        }

        return true;
    }

    /// <summary>
    /// Validates a 7-slot party buffer (12,278 bytes): every slot must be either a valid occupied hero
    /// or a clean empty slot, and when <paramref name="requireOccupied"/> is true at least one slot
    /// in 0..5 must be occupied.
    /// </summary>
    public static bool LooksLikePartyBuffer(ReadOnlySpan<byte> buffer, bool requireOccupied = true)
    {
        if (buffer.Length < GameFacts.PartyBufferSize) return false;

        int occupiedCount = 0;
        for (int slot = 0; slot < GameFacts.TotalHeroSlots; slot++)
        {
            var slice = buffer.Slice(slot * RecordSize, RecordSize);
            if (IsEmptySlot(slice))
                continue;
            if (!LooksLikeOccupiedHero(slice))
                return false;
            if (slot < GameFacts.PartyHeroSlots)
                occupiedCount++;
        }

        return !requireOccupied || occupiedCount >= 1;
    }

    public static bool HasValidNullTerminatedAsciiName(ReadOnlySpan<byte> field, bool requireNonEmpty)
    {
        int nulIndex = field.IndexOf((byte)0);
        if (nulIndex < 0) return false;
        if (requireNonEmpty && nulIndex == 0) return false;

        for (int i = 0; i < nulIndex; i++)
        {
            byte b = field[i];
            if (b < 0x20 || b > 0x7E) return false;
        }
        return true;
    }

    public static string ReadAsciiString(ReadOnlySpan<byte> span)
    {
        int len = span.IndexOf((byte)0);
        if (len < 0) len = span.Length;
        return Encoding.ASCII.GetString(span.Slice(0, len));
    }

    public static void WriteAsciiString(Span<byte> span, string? value)
    {
        span.Clear();
        if (string.IsNullOrEmpty(value)) return;
        int maxLen = Math.Min(span.Length - 1, value.Length);
        for (int i = 0; i < maxLen; i++)
        {
            char c = value[i];
            span[i] = (c >= 0x20 && c <= 0x7E) ? (byte)c : (byte)'?';
        }
    }
}
