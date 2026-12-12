namespace FountainOfDreamsTrainer.Game;

/// <summary>A string literal <c>KEH.EXE</c> keeps at a fixed offset in its data group.</summary>
/// <param name="DgroupOffset">Offset of the first byte from <c>DGROUP:0000</c>.</param>
/// <param name="Bytes">The literal's bytes, including its NUL terminator.</param>
/// <param name="Description">What the game uses it for (shown when a locate reports its evidence).</param>
public sealed record DgroupLiteral(int DgroupOffset, byte[] Bytes, string Description)
{
    /// <summary>Builds a literal from ASCII text; the NUL terminator is appended.</summary>
    public static DgroupLiteral Ascii(int dgroupOffset, string text, string description) =>
        new(dgroupOffset, System.Text.Encoding.ASCII.GetBytes(text + "\0"), description);
}

/// <summary>
/// Where <c>KEH.EXE</c> (the game engine) keeps the party in its data group, and the literals the
/// trainer uses to find that data group in the emulator.
///
/// <para><c>KEH.EXE</c> is a Microsoft C 1988 program with one data group. Its startup code names it
/// (unpacked image <c>0xE692</c>: <c>mov di,0x1124</c>, then <c>mov ss,di</c> at <c>0xE6A5</c>), so
/// <c>DGROUP</c> is load segment + <c>0x1124</c> and every global sits at a constant <c>DS:</c>
/// offset. Only the load segment moves between sessions. The initialized data ends at
/// <c>DS:0xBE90</c>; the startup code zeroes the BSS from <c>DS:0xBE8C</c> to <c>DS:0xDDF0</c>
/// (<c>0xE6EE</c>-<c>0xE6F8</c>), and everything below the party lives in that BSS.</para>
///
/// <para>The save file is a verbatim image of one 0xEC0-byte block at <c>DS:0xBEEA</c>: the game
/// reads <c>DISK<i>n</i></c> straight into it (<c>0x01E3</c>-<c>0x01F1</c>) and writes it back
/// from it (<c>0x882D</c>-<c>0x8870</c>). The party money, the party count, the marching order and
/// the five-slot roster are all inside that block, so the offsets below double as offsets into
/// <c>DISK1</c>..<c>DISK4</c> (subtract <see cref="SaveBlockOffset"/>).</para>
///
/// <para>Everything here was established by static analysis of the unpacked <c>KEH.EXE</c> and
/// <c>FOD.EXE</c> and the shipped <c>DISK1</c>. No live game was run.</para>
/// </summary>
public static class PartyLayout
{
    // --- data group ------------------------------------------------------------
    /// <summary>
    /// [Static] <c>DGROUP</c>'s paragraph in the unpacked image (<c>mov di,0x1124</c> at
    /// <c>0xE692</c>); its byte <i>n</i> is unpacked-image offset <c>0x11240 + n</c>.
    /// </summary>
    public const int DgroupParagraph = 0x1124;

    /// <summary>Unpacked-image offset of <c>DGROUP:0000</c>.</summary>
    public const int DgroupImageOffset = DgroupParagraph * 16;

    /// <summary>[Static] First byte of the BSS the startup code zeroes (<c>mov di,0xBE8C</c>, <c>0xE6EE</c>).</summary>
    public const int BssStart = 0xBE8C;

    /// <summary>[Static] End of that BSS (<c>mov cx,0xDDF0</c>, <c>0xE6F1</c>).</summary>
    public const int BssEnd = 0xDDF0;

    // --- the save block ------------------------------------------------------
    /// <summary>
    /// [Static] Start of the block the save file is an image of. Load: <c>mov ax,0xBEEA</c> /
    /// <c>mov ax,0xEC0</c> at <c>0x01E3</c>/<c>0x01E8</c>; save: the same pair at <c>0x882D</c>/<c>0x8867</c>.
    /// </summary>
    public const int SaveBlockOffset = 0xBEEA;

    /// <summary>[Static] Length of that block, and the size of every <c>DISK<i>n</i></c> (3,776 bytes).</summary>
    public const int SaveBlockLength = 0xEC0;

    /// <summary>
    /// [Static] The party's money, a uint32 shared by the whole party (save block +0x0E). It is
    /// the only money the game shows or spends: the status screen prints "Cash: $%lu" from it
    /// (<c>0xD2A0</c>), a shop prints "%s, you have $%lu" from it (<c>0xB4AB</c>) and checks a
    /// price against it (<c>0xB6DD</c>) before subtracting it (<c>0xB7BF</c>); selling adds to it
    /// (<c>0xB9BD</c>), so do picked-up Dollars (<c>0x80C6</c>), and services subtract from it
    /// (<c>0xBEC5</c>). <c>FOD.EXE</c> starts a new game with $100 (<c>0x0298</c>,
    /// <c>mov word ptr [0x232C],0x64</c>, its own block at <c>DS:0x231E</c>). <c>DISK1</c>: 175.
    /// </summary>
    public const int PartyMoneyOffset = 0xBEF8;

    /// <summary>
    /// [Static] Number of party members, a byte (save block +0x31). The roster code increments it
    /// on recruiting (<c>0xD888</c>) or retrieving (<c>0x7246</c>) and decrements it on storing
    /// (<c>0x10480</c>); "There is no room in the party." when it is already 5 (<c>0xD719</c>).
    /// <c>DISK1</c>: 3.
    /// </summary>
    public const int PartyCountOffset = 0xBF1B;

    /// <summary>
    /// [Static] Marching order: five bytes (save block +0x32), the first <see cref="PartyCountOffset"/>
    /// of which are roster slot numbers, leader first. The game rebuilds its member pointer table
    /// from it after a load (<c>0x0391</c>-<c>0x03A4</c>). <c>DISK1</c>: 0, 1, 2.
    /// </summary>
    public const int MarchingOrderOffset = 0xBF1C;

    /// <summary>
    /// [Static] The roster: <see cref="CharacterFormat.RosterSlots"/> records of
    /// <see cref="CharacterFormat.RecordSize"/> bytes (save block +0x3A, file offset 0x3A).
    /// </summary>
    public const int RosterOffset = 0xBF24;

    /// <summary>
    /// [Static] Per-person flags, one byte per person id (save block +0x6B6, right after the
    /// roster): bit 0 "in the party" (set on joining, <c>0xD895</c>; cleared on storing,
    /// <c>0x10475</c>), bit 1 dead (set, for example, at <c>0x959F</c>). Indexed by record
    /// <see cref="CharacterFormat.OffPersonId"/>. Read for display only.
    /// </summary>
    public const int PersonFlagsOffset = 0xC5A0;

    /// <summary>
    /// [Static] The game's table of five near pointers to the members' records, in marching order:
    /// entry <i>k</i> is <c>0xBF24 + order[k] × 0x14C</c> (<c>0x039F</c>-<c>0x03A4</c>,
    /// <c>0xD792</c>, <c>0x7221</c>). It is outside the save block, so a copy of a save file never
    /// carries it; only the running game does.
    /// </summary>
    public const int MemberPointersOffset = 0xDAE8;

    /// <summary>Bytes from the party money to the end of the roster: what the poll loop re-reads.</summary>
    public static readonly int PartyStateLength =
        RosterOffset + CharacterFormat.RosterSlots * CharacterFormat.RecordSize - PartyMoneyOffset;

    // --- money limits ----------------------------------------------------------
    /// <summary>
    /// [Static] The ceiling the game itself puts on party money: its stat-setting routine
    /// (<c>0x94C2</c>, case 7 at <c>0x9665</c>) clamps a new value to 0..<c>0xF423F</c> before
    /// storing it at <see cref="PartyMoneyOffset"/>.
    /// </summary>
    public const long MaxPartyMoney = 999_999;

    /// <summary>[Static] Money a new game starts with (<c>FOD.EXE</c> <c>0x0298</c>).</summary>
    public const long NewGameMoney = 100;

    // --- locating the data group ---------------------------------------------
    /// <summary>
    /// [Static] The anchor the sweep looks for: <c>KEH.EXE</c>'s disk-error prompt, which occurs
    /// once in the unpacked image (its critical-error handler's message table, <c>DS:0xB91D</c>,
    /// points at it). It sits about 1.4 KB in front of the save block.
    /// </summary>
    public static readonly DgroupLiteral Anchor = DgroupLiteral.Ascii(0xB97F,
        "Please close the door on the disk drive.\r\r<space bar> when ready.",
        "disk-error prompt");

    /// <summary>
    /// [Static] Further literals that must sit at their own offsets. Each occurs once in the
    /// unpacked image. They come from three different stretches of the data group on purpose: in
    /// the EXEPACK-packed <c>KEH.EXE</c> on disk the zero runs between them are compressed, so a
    /// copy of the packed file lines up the anchor with none of them.
    /// </summary>
    public static readonly DgroupLiteral[] Validators =
    {
        DgroupLiteral.Ascii(0xA834,
            "\rYou see miles of impassable ocean and you decide to turn back.\r",
            "first entry of the message table scanned at 0xE382"),
        DgroupLiteral.Ascii(0x0C69,
            "What do you wish?\r\r\r1. Retrieve a member\r2. Store a member\r\rL)eave",
            "storage menu (0x7181)"),
        DgroupLiteral.Ascii(0x1200, "%s, you have $%lu", "shop balance (0xB4B6)"),
        DgroupLiteral.Ascii(0x1788, "Cash: $%lu", "party-money line (0xD2A8)"),
    };

    /// <summary>How many of <see cref="Validators"/> must line up before a data group is believed.</summary>
    public const int MinValidators = 2;

    // --- reading the party state ----------------------------------------------
    /// <summary>
    /// The roster slots that hold a character, by the game's own test: a slot is free when its
    /// name byte is 0 (<c>0x7110</c> <c>cmp byte ptr [bx+0xBF24],0</c>; storing a member writes that
    /// 0, <c>0x1047D</c>). The rest of a free slot keeps stale data. Slots are <b>not</b> packed:
    /// storing a member frees its slot in place and the next recruit takes the first free one.
    /// </summary>
    public static List<int> OccupiedSlots(ReadOnlySpan<byte> roster)
    {
        var slots = new List<int>();
        for (int s = 0; s < CharacterFormat.RosterSlots; s++)
        {
            int off = s * CharacterFormat.RecordSize;
            if (off < roster.Length && roster[off] != 0) slots.Add(s);
        }
        return slots;
    }

    /// <summary>
    /// The marching order as the game records it, or null when the count and order bytes do not
    /// describe the occupied slots exactly (count 1..5, distinct slots below 5, each occupied, and
    /// as many as there are occupied slots). The game passes through such states briefly — its
    /// reorder command zeroes the count while the player picks the new order (<c>0xD33D</c>).
    /// </summary>
    public static int[]? MarchingOrder(int count, ReadOnlySpan<byte> order, IReadOnlyList<int> occupied)
    {
        if (count < 1 || count > CharacterFormat.RosterSlots || count != occupied.Count || order.Length < count)
            return null;
        var result = new int[count];
        for (int k = 0; k < count; k++)
        {
            int slot = order[k];
            if (slot >= CharacterFormat.RosterSlots || !occupied.Contains(slot)) return null;
            for (int j = 0; j < k; j++) if (result[j] == slot) return null;
            result[k] = slot;
        }
        return result;
    }

    /// <summary>
    /// True when the game's member pointer table agrees with <paramref name="order"/>: entry
    /// <i>k</i> is the near address of slot <c>order[k]</c>. Only the running game fills this table.
    /// </summary>
    public static bool PointersMatch(IReadOnlyList<int> order, ReadOnlySpan<byte> pointers)
    {
        if (order.Count == 0 || pointers.Length < order.Count * 2) return false;
        for (int k = 0; k < order.Count; k++)
        {
            int want = RosterOffset + order[k] * CharacterFormat.RecordSize;
            int got = pointers[k * 2] | (pointers[k * 2 + 1] << 8);
            if (got != want) return false;
        }
        return true;
    }

    /// <summary>Reads the uint32 party money at the start of a party-state buffer.</summary>
    public static long ReadMoney(ReadOnlySpan<byte> state) =>
        state.Length < 4 ? 0 : (long)(state[0] | ((uint)state[1] << 8) | ((uint)state[2] << 16) | ((uint)state[3] << 24));

    /// <summary>Encodes a party-money value (clamped to 0..<see cref="MaxPartyMoney"/>) as four little-endian bytes.</summary>
    public static byte[] EncodeMoney(long value)
    {
        uint v = (uint)Math.Clamp(value, 0, MaxPartyMoney);
        return new[] { (byte)v, (byte)(v >> 8), (byte)(v >> 16), (byte)(v >> 24) };
    }
}
