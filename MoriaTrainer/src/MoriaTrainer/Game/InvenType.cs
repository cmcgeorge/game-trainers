namespace MoriaTrainer.Game;

/// <summary>
/// One live inventory slot read from the <c>inventory[34]</c> global array. The struct layout is
/// <see cref="InvenTypeFormat"/>: <c>source/types.h</c> <c>inven_type</c> laid out for the DJGPP build.
/// </summary>
public sealed class InvenSlot
{
    /// <summary>Slot index in <c>inventory[0..33]</c> (0..21 = pack, 22..33 = equipment).</summary>
    public int Index { get; }

    /// <summary>Item type (the TV_* constant). 0 = empty slot.</summary>
    public byte Tval { get; set; }

    /// <summary>Item subtype (sval). Together with tval uniquely identifies the base item kind.</summary>
    public byte SubVal { get; set; }

    /// <summary>Number of items in this stack (1 for most unique items, > 1 for arrows etc.).</summary>
    public byte Number { get; set; }

    /// <summary>
    /// Charges for wands and staves; bonus P1 for weapons/armor/rings/amulets. Stored as int16.
    /// </summary>
    public short P1 { get; set; }

    /// <summary>Item weight (in tenths of a pound).</summary>
    public ushort Weight { get; set; }

    /// <summary>Whether the slot is occupied (tval != 0).</summary>
    public bool IsOccupied => Tval != 0;

    /// <summary>Human-readable category name from <see cref="ItemBook"/>.</summary>
    public string CategoryName => ItemBook.ByTval(Tval)?.Category ?? (Tval == 0 ? "(empty)" : $"tval 0x{Tval:X2}");

    public InvenSlot(int index) => Index = index;

    /// <summary>Slot label: pack slots show "a"–"v", equipment slots show their name.</summary>
    public string SlotLabel => Index < PlayerFormat.InvenPack
        ? ((char)('a' + Index)).ToString()
        : Index switch
        {
            PlayerFormat.InvenWield => "Wielded",
            PlayerFormat.InvenHead  => "Head",
            PlayerFormat.InvenNeck  => "Neck",
            PlayerFormat.InvenBody  => "Body",
            PlayerFormat.InvenArm   => "Shield",
            PlayerFormat.InvenHands => "Hands",
            PlayerFormat.InvenRight => "Ring R",
            PlayerFormat.InvenLeft  => "Ring L",
            PlayerFormat.InvenFeet  => "Feet",
            PlayerFormat.InvenOuter => "Cloak",
            PlayerFormat.InvenLight => "Light",
            PlayerFormat.InvenAux   => "Aux",
            _ => $"slot {Index}",
        };
}

/// <summary>
/// <c>source/types.h</c> <c>inven_type</c> under the DJGPP (GCC i386) ABI — natural alignment, no packing.
/// The source notes that <c>INSCRIP_SIZE</c> (13) "must be 4*x + 1" so that <c>index</c> (2) + <c>name2</c> (1)
/// + <c>inscrip</c> (13) end on the 4-byte boundary where <c>flags</c> starts:
/// <code>
/// int16u index      0   object_list index (OBJ_NOTHING = 417 in an empty slot)
/// int8u  name2      2   ego name
/// char   inscrip[13] 3
/// int32u flags     16
/// int8u  tval      20   category (constant.h TV_*; 0 = empty)
/// int8u  tchar     21
/// int16  p1        22   charges / bonus
/// int32  cost      24
/// int8u  subval    28
/// int8u  number    29   stack count
/// int16u weight    30
/// int16  tohit 32, todam 34, ac 36, toac 38
/// int8u  damage[2] 40, level 42, ident 43    -> 44 bytes
/// </code>
/// Offsets are computed from the source, not yet read off a running game; the locate therefore demands
/// that all 34 slots look like real slots before it trusts a candidate.
/// </summary>
public static class InvenTypeFormat
{
    public const int IndexOff   = 0;   // int16u
    public const int Name2Off   = 2;   // int8u
    public const int InscripOff = 3;   // char[13]
    public const int FlagsOff   = 16;  // int32u
    public const int TvalOff    = 20;  // int8u
    public const int TcharOff   = 21;  // int8u
    public const int P1Off      = 22;  // int16
    public const int CostOff    = 24;  // int32
    public const int SubValOff  = 28;  // int8u
    public const int NumberOff  = 29;  // int8u
    public const int WeightOff  = 30;  // int16u
    public const int ToHitOff   = 32;  // int16
    public const int ToDamOff   = 34;  // int16
    public const int AcOff      = 36;  // int16
    public const int ToAcOff    = 38;  // int16
    public const int DamageOff  = 40;  // int8u[2]
    public const int LevelOff   = 42;  // int8u
    public const int IdentOff   = 43;  // int8u

    /// <summary>Size of one <c>inven_type</c>.</summary>
    public const int StructSize = 44;

    /// <summary>Bytes of the whole <c>inventory[INVEN_ARRAY_SIZE]</c> array.</summary>
    public const int ArrayBytes = StructSize * PlayerFormat.InvenArraySize;

    /// <summary><c>object_list</c> size (<c>constant.h</c> <c>MAX_OBJECTS</c>).</summary>
    public const int MaxObjects = PlayerFormat.MaxObjects;

    /// <summary>The "nothing" object an empty slot is copied from (<c>constant.h</c> <c>OBJ_NOTHING</c>).</summary>
    public const int ObjNothing = 417;

    /// <summary>
    /// True when <paramref name="slot"/> (one 44-byte record) is a plausible slot: an empty slot is the
    /// <c>OBJ_NOTHING</c> copy (tval 0, index 417, <c>desc.c</c> <c>invcopy</c>); an occupied one has a
    /// carryable tval known to <see cref="ItemBook"/>, an <c>object_list</c> index below 420 other than 417,
    /// and a stack of at least one.
    /// </summary>
    public static bool IsValidSlot(ReadOnlySpan<byte> slot)
    {
        if (slot.Length < StructSize) return false;
        int index = slot[IndexOff] | (slot[IndexOff + 1] << 8);
        byte tval = slot[TvalOff];
        if (tval == 0) return index == ObjNothing;
        return ItemBook.ByTval(tval) is not null && index < MaxObjects && index != ObjNothing && slot[NumberOff] >= 1;
    }

    /// <summary>
    /// True when <paramref name="array"/> (<see cref="ArrayBytes"/> bytes) is the inventory array: every slot
    /// passes <see cref="IsValidSlot"/>, the pack (slots 0..21) is packed with no item after an empty slot
    /// (<c>misc3.c</c> <c>inven_destroy</c> shifts items down), and slot <paramref name="anchorSlot"/> holds
    /// <paramref name="anchorTval"/>.
    /// </summary>
    public static bool LooksLikeInventory(ReadOnlySpan<byte> array, int anchorSlot, byte anchorTval)
    {
        if (array.Length < ArrayBytes || anchorSlot < 0 || anchorSlot >= PlayerFormat.InvenArraySize) return false;
        if (array[anchorSlot * StructSize + TvalOff] != anchorTval) return false;
        bool seenEmpty = false;
        for (int i = 0; i < PlayerFormat.InvenArraySize; i++)
        {
            var slot = array.Slice(i * StructSize, StructSize);
            if (!IsValidSlot(slot)) return false;
            if (i < PlayerFormat.InvenPack)
            {
                bool empty = slot[TvalOff] == 0;
                if (!empty && seenEmpty) return false;
                seenEmpty |= empty;
            }
        }
        return true;
    }
}
