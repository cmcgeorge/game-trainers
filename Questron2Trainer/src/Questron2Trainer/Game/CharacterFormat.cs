namespace Questron2Trainer.Game;

/// <summary>
/// Byte-level layout of a Questron II character record as it lives in the emulated DOS
/// memory of a running game (DOSBox / DOSBox-X).
///
/// Questron II is a single-character RPG (unlike the party-based Dragon Wars or Wasteland),
/// so there is exactly one character record in memory at a time.
///
/// The layout was reverse-engineered from static analysis of the shipped DEMOFILE save
/// (the demo character "The Thing": HP 200, Food 188, Gold 162, all attributes 15, rank Plebe)
/// and cross-checked against the game manual and strings extracted from START.EXE. No live
/// memory dump was available, so every offset carries a confidence marker:
/// - [Static] — confirmed against the DEMOFILE, the game manual and/or START.EXE's
///   EXEPACK-unpacked code (docs §2.2)
/// - [Inferred] — plausible from the DEMOFILE but not independently confirmed
/// See <c>docs\Questron2-Reverse-Engineering.md</c>.
///
/// All multi-byte integers are little-endian. Names are plain ASCII (null-terminated).
/// The game engine is START.EXE, an EXEPACK-compressed Microsoft C 1987 build by
/// Westwood Associates / Quest Software / SSI, version 1.2.
/// </summary>
public static class CharacterFormat
{
    /// <summary>Size of one character record in bytes. [Inferred] — covers all fields identified in the DEMOFILE.</summary>
    public const int RecordSize = 0x100;   // 256

    // --- vitals (uint16 LE) -------------------------------------------------
    /// <summary>Hit Points — damage the character can take before dying. [Static] — DEMOFILE 200, manual "begins at 200".</summary>
    public const int OffHP = 0x00;

    /// <summary>Food — days of food remaining. [Static] — DEMOFILE 188, manual "buy food in towns".</summary>
    public const int OffFood = 0x02;

    /// <summary>Gold — money carried. [Static] — DEMOFILE 162, manual "begins at 200".</summary>
    public const int OffGold = 0x04;

    /// <summary>Flag or item count. [Inferred] — DEMOFILE 03 (three starting items per manual).</summary>
    public const int OffFlag = 0x06;

    // --- attributes (one byte each) -----------------------------------------
    /// <summary>
    /// Five attributes: Charisma, Strength, Agility, Stamina, Intelligence. [Static] — DEMOFILE
    /// all 15; START.EXE's status screen prints record +0x07..+0x0B under the attribute labels.
    /// </summary>
    public const int OffAttributes = 0x07;
    public const int AttributeCount = 5;

    // --- equipment ----------------------------------------------------------
    // The equipment offsets were read from START.EXE's own code (EXEPACK-unpacked; see
    // docs\Questron2-Reverse-Engineering.md §2.2). The game keeps this record at
    // offset GameRecordOffset of its segment, and the code addresses the readied weapon
    // as [0x802C] and the worn armour as [0x802D]: record +0x0C and +0x0D.

    /// <summary>
    /// Where START.EXE keeps the character record inside its data segment. [Static] —
    /// the load routine reads the save's first 255 bytes to <c>seg:0x8020</c>
    /// (<c>mov ax,0xFF / push ax / mov ax,0x8020</c>). Code operands minus this value
    /// give record offsets.
    /// </summary>
    public const int GameRecordOffset = 0x8020;

    /// <summary>
    /// How far the record sits <b>before</b> the copyright anchor in guest memory. [Static] —
    /// the record's segment is the image-relative 0x1E7D (relocated, like every pointer to it), so
    /// it lives at image offset 0x1E7D0 + 0x8020 = 0x267F0. The anchor
    /// <c>"Questron II (C) 1988 S.S.I."</c> is at DGROUP:0x109A, with DGROUP = 0x269C (image
    /// offset 0x27A5A). DOS loads the image contiguously, so record = anchor − 0x126A in every
    /// session. Earlier versions searched forward of the anchor and could not reach it.
    /// </summary>
    public const int RecordBeforeAnchor = 0x27A5A - 0x267F0;   // 0x126A

    /// <summary>
    /// Readied weapon: an index into <see cref="WeaponBook"/> (0 = Dagger … 13 = Crossbow), or
    /// <see cref="NoEquipment"/>. [Static] — START.EXE prints "Hit with"/"Missed with"
    /// <c>weaponNames[[0x802C]]</c> (or "hands" when bit 7 is set), runs the 14-entry
    /// weapon picker on it, and sets it to 0 for a new character. The DEMOFILE holds 00 (Dagger).
    /// </summary>
    public const int OffWeapon = 0x0C;

    /// <summary>
    /// Worn armour: an index into <see cref="ArmorBook"/> (0 = Rawhide … 6 = Ribbed Plate), or
    /// <see cref="NoEquipment"/>. [Static] — START.EXE runs the 7-entry armour picker on
    /// [0x802D], divides by (armour + 2) in the damage-taken formula, sets it to 0xFF when an acid trap eats
    /// the armour, and sets it to 0 for a new character. The DEMOFILE holds 00 (Rawhide).
    /// </summary>
    public const int OffArmor = 0x0D;

    /// <summary>Value of <see cref="OffWeapon"/>/<see cref="OffArmor"/> when nothing is readied or worn. [Static]</summary>
    public const int NoEquipment = 0xFF;

    /// <summary>
    /// Weapons carried: one byte per weapon, in <see cref="WeaponBook"/> order (+0x18 = Dagger …
    /// +0x25 = Crossbow); non-zero = carried. [Static] — START.EXE's weapon picker scans
    /// record +0x18 + id for the 14 weapons; a new character gets +0x18 = 1 (one Dagger).
    /// </summary>
    public const int OffWeaponCounts = 0x18;

    /// <summary>
    /// Armour carried: one byte per armour, in <see cref="ArmorBook"/> order (+0x27 = Rawhide …
    /// +0x2D = Ribbed Plate). [Static] — the armour picker scans record +0x27 + id; a new
    /// character gets +0x27 = 1 (one Rawhide), and an acid trap decrements it.
    /// </summary>
    public const int OffArmorCounts = 0x27;

    // +0x10/+0x11 (DEMOFILE 07, 05) are NOT equipment, whatever earlier notes said: the load
    // routine copies them into the game's map-position globals, so they are most likely the
    // saved map position. [Inferred]

    // --- progression --------------------------------------------------------
    /// <summary>
    /// Rank — what the manual calls LEVEL ("how far along you are in the quest. You begin as
    /// a Plebe"): an index into <see cref="RankNames"/>. [Static] — START.EXE's status screen
    /// prints <c>rankNames[[0x806C]]</c> after "Rank:"; Mesron's promotions write 1, 2, 3 and 4
    /// here, and the last one increments 4 to 5 (Baron); loading a save caps it at 4. The
    /// DEMOFILE holds 00 (Plebe).
    /// (Record +0x18, which earlier versions edited as "Level", is the Dagger count.)
    /// </summary>
    public const int OffRank = 0x4C;

    // --- inventory flags ----------------------------------------------------
    /// <summary>
    /// Item ownership flags. [Inferred] — DEMOFILE has sparse 01s at +0x27, +0x2F, +0x3F. The
    /// window overlaps the armour counts (+0x27..+0x2D, so the +0x27 entry is the Rawhide);
    /// the rest is undecoded.
    /// </summary>
    public const int OffItems = 0x20;
    public const int ItemFlagBytes = 48;   // +0x20..+0x4F

    // --- name ---------------------------------------------------------------
    /// <summary>Character name, null-terminated ASCII. [Static] — DEMOFILE "The Thing" at +0x50.</summary>
    public const int OffName = 0x50;
    public const int NameLength = 16;      // +0x50..+0x5F

    // --- combat / spells ----------------------------------------------------
    /// <summary>Combat and inventory data. [Inferred] — includes experience, max HP, etc.</summary>
    public const int OffCombat = 0x60;

    /// <summary>Spell charges, one byte per spell. [Inferred] — DEMOFILE 01 01 01 01 01 01 01 01 (8 bytes).</summary>
    public const int OffSpellCharges = 0x86;
    public const int SpellSlotCount = 8;

    // --- "max" targets used by the trainer's quick actions ------------------
    /// <summary>
    /// The game's attribute ceiling. [Static] — START.EXE's raise-attribute routine clamps the
    /// result to 80 (<c>cmp [bp-2],0x50 / jle / mov [bp-2],0x50</c>), and loading a save clamps
    /// all five attributes to 80 again. Mesron's promotions alone raise Strength from 15 to 35
    /// (+5, +10, +5), so a character in a normal game passes 25.
    /// </summary>
    public const int MaxAttribute = 80;
    public const int MaxHP = 9999;
    public const int MaxFood = 9999;
    public const int MaxGold = 65535;

    /// <summary>Highest rank index: 5 = Baron, given by the final promotion. [Static]</summary>
    public const int MaxRank = 5;

    /// <summary>
    /// Highest rank the trainer will write: 4 = Knight. [Static] — loading a save clamps the
    /// rank to 4, and the game only sets Baron as the quest ends, so a live Baron would not
    /// survive a save and reload.
    /// </summary>
    public const int MaxEditableRank = 4;
    public const int MaxSpellCharges = 99;

    /// <summary>Upper bound for HP when validating a scan candidate (comfortably above MaxHP).</summary>
    public const int PlausibleHP = 99999;

    // --- lookup tables -------------------------------------------------------
    /// <summary>Attribute names in record order (Charisma, Strength, Agility, Stamina, Intelligence).</summary>
    public static readonly string[] AttributeNames =
        { "Charisma", "Strength", "Agility", "Stamina", "Intelligence" };

    /// <summary>Attribute abbreviations.</summary>
    public static readonly string[] AttributeShort =
        { "CHA", "STR", "AGI", "STA", "INT" };

    /// <summary>
    /// The six ranks, in the game's order. [Static] — the first six entries of START.EXE's
    /// far-pointer message table at DGROUP:0x1CAC, which the status screen indexes with
    /// <see cref="OffRank"/> (the strings carry colour codes and a trailing CR, stripped here).
    /// Earlier versions showed four made-up names ("Nothing", Adventurer, Apprentice, Knight).
    /// </summary>
    public static readonly string[] RankNames =
        { "Plebe", "Adventurer", "Scout", "Apprentice", "Knight", "Baron" };

    /// <summary>Returns the rank name for a rank index, or <c>?(n)</c> outside 0..5.</summary>
    public static string RankName(int rank) =>
        rank >= 0 && rank < RankNames.Length ? RankNames[rank] : $"?({rank})";
}
