namespace FountainOfDreamsTrainer.Game;

/// <summary>
/// Byte-level layout of a Fountain of Dreams character record as it lives in the emulated DOS
/// memory of a running game (DOSBox / DOSBox-X), plus the constants used to find the party.
///
/// The party roster is an array of <see cref="RosterSlots"/> fixed-size records
/// (<see cref="RecordSize"/> bytes each) at <c>KEH.EXE</c> <c>DS:0xBF24</c>
/// (<see cref="PartyLayout.RosterOffset"/>). An unused slot has a 0x00 name byte (the rest of it
/// may hold stale data). Occupied slots are <b>not</b> necessarily packed from slot 0: storing a
/// member frees its slot in place, and the marching order (<see cref="PartyLayout.MarchingOrderOffset"/>)
/// says which slots are in the party and in what order.
///
/// The layout was reverse-engineered from static analysis of the shipped DISK1 save file
/// (three starting characters: Ojnab Bob, Junior, Ignatz Krebs), the ARCHTYPE profession
/// template file, and the code of both executables after unpacking them (FOD.EXE's
/// new-character routines and KEH.EXE's character sheet, healing, level-up and inventory code;
/// addresses below are offsets into the unpacked images). No live memory dump was available, so
/// every offset carries a [Static] confidence marker — confirmed against save-file data and the
/// game's own code but not yet verified against a running game's RAM. See
/// <c>docs\FountainOfDreams-Reverse-Engineering.md</c>.
///
/// Names are plain ASCII. All multi-byte integers are little-endian. The game uses Microsoft C
/// 1988 and EXEPACK compression; the main engine is KEH.EXE.
/// </summary>
public static class CharacterFormat
{
    /// <summary>Size of one character record in bytes (confirmed by inter-character spacing in DISK1).</summary>
    public const int RecordSize = 0x14C;   // 332

    /// <summary>
    /// [Static] Slots in the game's own roster: up to 5 members, the 3 created characters plus NPCs
    /// (manual, "The Party &amp; Recruitment"). <c>KEH.EXE</c>'s find-a-free-slot routine (unpacked
    /// image 0x70F2) walks <c>i &lt; 5</c> records of 0x14C bytes testing each name byte, and the
    /// shipped <c>DISK1</c> holds five 332-byte slots from file offset 0x3A (two of them empty).
    /// The trainer reads and edits all five.
    /// </summary>
    public const int RosterSlots = 5;

    /// <summary>Bytes in the whole roster.</summary>
    public const int RosterBytes = RosterSlots * RecordSize;   // 1,660

    // --- record field offsets ------------------------------------------------
    /// <summary>Name field: null-terminated ASCII, followed by variable-length quote text up to +0x13.</summary>
    public const int OffName = 0x00;
    public const int NameFieldLength = 20;      // +0x00..+0x13 (name + quote + padding)

    /// <summary>
    /// [Static] Joining purse, uint32 LE: the dollars a recruited NPC brings. It is <b>not</b> the
    /// money the game shows or spends — that is the party-wide pool at
    /// <see cref="PartyLayout.PartyMoneyOffset"/>. <c>KEH.EXE</c> reads this field in one place: when
    /// an NPC joins (<c>0xD712</c>), it copies the NPC's first 0x54 bytes into a free slot and adds
    /// this word pair to the pool (<c>0xD87A</c>-<c>0xD884</c>). Characters made in <c>FOD.EXE</c>
    /// carry 0. <c>DISK1</c>: 0 (Ojnab Bob), 25 (Junior), 50 (Ignatz Krebs) — and the saved pool is
    /// 175, the new-game $100 plus the two NPCs' 25 and 50. Writing it changes nothing the game
    /// shows, so the trainer only displays it.
    /// </summary>
    public const int OffPurse = 0x14;

    /// <summary>Seven attributes, one byte each, at +0x18..+0x1E (ST, IQ, DX, WP, AP, CH, LK).</summary>
    public const int OffAttributes = 0x18;
    public const int AttributeCount = 7;

    /// <summary>
    /// [Static] Current CON, a <b>signed</b> int16. FOD.EXE sets it equal to MaxCON at creation
    /// (0x0B72); KEH.EXE's character sheet prints it as "Con" (0xC739), its healing loop raises it
    /// one point at a time up to MaxCON (0x11E2-0x11EE), and its condition routine (0x90F6) reads
    /// 1 or more as OK, 0 down to -59 as UNC/SER/CRT/COM in steps of 15, and -60 or less as DED.
    /// DISK1: -60 (Ojnab Bob, dead), 15, 17. (+0x23, which an earlier table took for CON, holds
    /// FOD.EXE's unspent bonus points during creation and, in play, the <see cref="SkillBook"/> id
    /// of the weapon skill in use — KEH.EXE 0x352A-0x3583; DISK1 Junior 21 Blades, Ignatz 22 Handgun.)
    /// </summary>
    public const int OffCon = 0x44;

    /// <summary>
    /// [Static] Maximum CON, uint16 LE. FOD.EXE rolls it from the profession's CON range
    /// (ARCHTYPE +0x70/+0x72, 0x0B67); each rank-up adds the profession's per-rank roll, capped at
    /// ARCHTYPE +0x74 (999 for every profession; KEH.EXE 0x7D1B-0x7D40). DISK1: 25, 15, 17.
    /// </summary>
    public const int OffMaxCon = 0x46;

    /// <summary>
    /// [Static] Profession (archetype) index, 0..6 into ARCHTYPE: FOD.EXE stores the chosen
    /// profession here (0x0C37), and KEH.EXE multiplies it by 128 to reach the profession's
    /// ARCHTYPE record for base AC (0x7DEA) and rank-up CON (0x7CC1). DISK1: 4 Mechanic, 5 Yuppie,
    /// 3 Hood — and each record's +0x51 equals that profession's ARCHTYPE +0x7B (45, 35, 50).
    /// </summary>
    public const int OffProfession = 0x48;

    /// <summary>
    /// [Static] Person id: the index of this person's byte in the per-person flags
    /// (<see cref="PartyLayout.PersonFlagsOffset"/>; joining sets bit 0 at <c>0xD88F</c>-<c>0xD895</c>,
    /// storing clears it at <c>0x10470</c>-<c>0x10475</c>). A recruited NPC brings its own id; the
    /// characters <c>FOD.EXE</c> creates get <c>0xFA</c> + their creation index
    /// (<c>sub al,6</c> / <c>mov [bx+0x23A1],al</c> at <c>FOD 0x0401</c>-<c>0x0406</c>). <c>DISK1</c>:
    /// 250 (Ojnab Bob), 41 (Junior), 40 (Ignatz Krebs). The trainer uses it to label NPCs and,
    /// before every write, to check that a slot still holds the same person.
    /// </summary>
    public const int OffPersonId = 0x49;

    /// <summary>[Static] The lowest person id <c>FOD.EXE</c> gives a created character (0xFA = 250).</summary>
    public const int FirstCreatedPersonId = 0xFA;

    /// <summary>
    /// [Static] Inventory slot index of the readied weapon, 0xFF = none (<c>KEH.EXE</c>'s set-item
    /// routine, unpacked image 0x1060D, keeps it pointing at the same item when slots shift).
    /// </summary>
    public const int OffReadiedSlot = 0x4A;

    /// <summary>
    /// [Static] Three inventory slot indices of worn armour (one helmet, one vest, one suit), 0xFF =
    /// none; maintained by the same routine as <see cref="OffReadiedSlot"/>.
    /// </summary>
    public const int OffWornSlots = 0x4B;
    public const int WornSlotCount = 3;

    /// <summary>Marker the game uses in <see cref="OffReadiedSlot"/>/<see cref="OffWornSlots"/> for "nothing".</summary>
    public const int NoSlot = 0xFF;

    /// <summary>
    /// [Static] Rank — the character's level, uint8 1..<see cref="MaxRank"/>. The character sheet
    /// prints "Rank: %u" from this byte (KEH.EXE 0xC6C3), the rank-up code increments it while it
    /// is below 0x63 (0x7CFA-0x7D00) and indexes the next-rank threshold table with it, and FOD.EXE
    /// sets it to 1 for a new character (0x0211). DISK1: 1, 2, 3.
    /// </summary>
    public const int OffRank = 0x4E;

    /// <summary>
    /// [Static] Sex: 0 other, 1 male, 2 female. KEH.EXE indexes its pronoun tables
    /// ("it"/"him"/"her", "its"/"his"/"her") with <c>byte &amp; 3</c> (0x3D12, 0x7A44); FOD.EXE
    /// defaults it to 1 (0x0C49). DISK1: 1, 1, 1. (An earlier table read this byte as the level.)
    /// </summary>
    public const int OffSex = 0x50;

    /// <summary>
    /// [Static] Number of items carried, uint8, 0..<see cref="InventorySlots"/>. The inventory is
    /// packed: <c>KEH.EXE</c> refuses a new item when this byte is already 0x20, appends at slot
    /// [count] and increments it (unpacked image 0x1F19-0x1F63), and on removal decrements it and
    /// shifts the later slots down (0x1069E-0x106DF). The shipped <c>DISK1</c> characters carry 6,
    /// 7 and 8 items and this byte reads 6, 7 and 8. (An earlier reading took it for a "rank".)
    /// </summary>
    public const int OffItemCount = 0x52;

    /// <summary>
    /// [Static] Experience toward the next rank, uint32 LE. Awards add to it ("%s gains %ld
    /// experience points.", KEH.EXE 0x6811-0x684B); when it
    /// reaches <see cref="OffNextLevelXp"/> the rank-up code subtracts the threshold and repeats
    /// (0x7CE2-0x7D5B). FOD.EXE zeroes it at creation (0x0246). DISK1: 0, 0, 0. (+0x54..+0x57,
    /// which an earlier table read as experience, hold the mutation state: +0x54 is a bitmask of
    /// mutated body parts, set at 0x7A0C — writing there mutates the character.)
    /// </summary>
    public const int OffExperience = 0x5A;

    /// <summary>
    /// [Static] Experience needed for the next rank, uint32 LE. After each rank-up KEH.EXE stores
    /// the threshold for the new rank from a table in its data segment (ranks 1..13) or 200,000
    /// beyond that (0x7BCC-0x7BE7, 0x7D6A); FOD.EXE sets 1,500 for a new character (0x0218).
    /// DISK1: 1500, 1000, 1500 — that table's entries for ranks 1, 2 and 3.
    /// </summary>
    public const int OffNextLevelXp = 0x5E;

    // --- skills --------------------------------------------------------------
    /// <summary>
    /// [Static] Skill levels, one byte per <see cref="SkillBook"/> id: the 16 Active entries at
    /// +0x24..+0x33, then the 16 Passive entries at +0x34..+0x43, both in <c>HDSPCT</c> order.
    /// </summary>
    public const int OffSkills = 0x24;
    public const int SkillCount = 32;

    // --- inventory -----------------------------------------------------------
    /// <summary>
    /// [Static] Inventory: 32 slots × 6 bytes at +0x62..+0x121, the first
    /// <see cref="OffItemCount"/> of them in use. Byte 0 of a slot is the item id, an index into
    /// <see cref="ItemBook"/> (<c>KEH.EXE</c> multiplies <c>[record + slot*6 + 0x62]</c> by 0x18 to
    /// reach its <c>GLOBALS</c> record); the other 5 bytes are item-specific. Every shipped
    /// <c>DISK1</c> character's handgun and its clips sit in the first slots, before +0x80.
    /// </summary>
    public const int OffInventory = 0x62;
    public const int InventorySlots = 32;
    public const int InventorySlotSize = 6;
    /// <summary>The id the character-creation program writes into unused slots.</summary>
    public const int InventoryEmpty = 0xFF;
    public static readonly int InventoryBytes = InventorySlots * InventorySlotSize;  // 192

    // --- "max" targets used by the trainer's quick actions -------------------
    /// <summary>
    /// [Static] The game's attribute ceiling: spending rank-up points stops at ARCHTYPE +0x2C, which
    /// is 35 for all seven professions (KEH.EXE 0x7C5E-0x7C6D, "You have attained the highest level
    /// for that attribute"). 20 is only the creation-time cap (ARCHTYPE +0x20).
    /// </summary>
    public const int MaxAttribute = 35;
    public const int MaxSkillLevel = 10;
    public const int MaxCon = 99;
    public const long MaxExperience = 9_999_999;

    /// <summary>Highest rank: KEH.EXE stops incrementing <see cref="OffRank"/> at 0x63.</summary>
    public const int MaxRank = 99;

    /// <summary>
    /// CON at or below which the game reports a character DED (KEH.EXE 0x910A). The trainer's
    /// CON editor clamps here at the bottom.
    /// </summary>
    public const int DeadCon = -60;

    /// <summary>
    /// Upper bound a MaxCON may take and still be treated as a real record when validating a
    /// scan candidate. Kept comfortably above <see cref="MaxCon"/> so an edited character
    /// still validates and never vanishes from the next re-scan.
    /// </summary>
    public const int MaxPlausibleCon = 999;

    // --- lookup tables -------------------------------------------------------
    /// <summary>Attribute abbreviations in record order (ST, IQ, DX, WP, AP, CH, LK).</summary>
    public static readonly string[] AttributeNames = { "ST", "IQ", "DX", "WP", "AP", "CH", "LK" };

    /// <summary>Full attribute names in record order, as the game's <c>HDSPCT</c> table spells them.</summary>
    public static readonly string[] AttributeFullNames =
    {
        "Strength", "IQ", "Dexterity", "Will Power",
        "Aptitude", "Charisma", "Luck"
    };

    /// <summary>Values of <see cref="OffSex"/>, as FOD.EXE's creation screen names them.</summary>
    public static readonly string[] Genders = { "Other", "Male", "Female" };
    public static string GenderName(int v) => v >= 0 && v < Genders.Length ? Genders[v] : $"?({v})";

    /// <summary>
    /// Condition names by the index KEH.EXE's condition routine (0x90F6) derives from current CON;
    /// the strings are the game's own (data segment 0x00CE onward).
    /// </summary>
    public static readonly string[] Conditions = { "OK", "UNC", "SER", "CRT", "COM", "DED" };

    /// <summary>
    /// The condition index KEH.EXE derives from current CON (0x90F6): 0 when CON is 1 or more,
    /// 5 (DED) at <see cref="DeadCon"/> or below, otherwise |CON| / 15 + 1.
    /// </summary>
    public static int ConditionIndex(int con) =>
        con >= 1 ? 0 : con <= DeadCon ? 5 : Math.Abs(con) / 15 + 1;

    /// <summary>Profession names (playable: 0-4; NPC: 5-6).</summary>
    public static readonly string[] Professions =
    {
        "Survivalist", "Vigilante", "Medic", "Hood", "Mechanic", "Yuppie", "Clown"
    };

    public static string ProfessionName(int v) =>
        v >= 0 && v < Professions.Length ? Professions[v] : $"?({v})";
}
