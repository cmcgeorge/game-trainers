using System.IO;
using FountainOfDreamsTrainer.Game;
using FountainOfDreamsTrainer.Memory;

namespace FormatCheck;

internal sealed class Program
{
    private static int _pass, _fail;

    /// <summary>Where the shipped game files are looked for when no folder is passed on the command line.</summary>
    private const string DefaultGameDirectory = @"C:\Temp\Scratch\Win31DOSBox\C-DRIVE\GAMES\FOUNTAIN";

    private static void Main(string[] args)
    {
        string gameDirectory = args.Length > 0 ? args[0]
            : Environment.GetEnvironmentVariable("FOD_GAME_DIR") ?? DefaultGameDirectory;

        TestFormatConstants();
        TestAttributeBook();
        TestProfessionBook();
        TestSkillBook();
        TestItemBook();
        TestCharacterRecordRoundTrip();
        TestIsValidRecord();
        TestPartyLayout();
        TestGameLocator();
        TestStructuralFallback();
        TestWriteGuardsAndRefresh();
        TestLocatorEmptyMemory();
        TestLocatorCancellation();
        TestInventoryRemoval();
        TestDerivedFields();
        TestShippedFiles(gameDirectory);

        Console.WriteLine($"\n{_pass + _fail} checks: {_pass} passed, {_fail} FAILED");
        Environment.Exit(_fail == 0 ? 0 : 1);
    }

    // --- helpers -------------------------------------------------------------
    private static void Check(bool condition, string label)
    {
        if (condition) { _pass++; }
        else { _fail++; Console.WriteLine($"  FAIL: {label}"); }
    }

    private static byte[] MakeRecord(string name, int[] attrs, int con, int maxCon,
        int rank = 1, int profession = 0, int cash = 0, int itemCount = 0,
        long xp = 0, long nextLvlXp = 1500, int sex = 1, int personId = CharacterFormat.FirstCreatedPersonId)
    {
        var buf = new byte[CharacterFormat.RecordSize];
        var nameBytes = System.Text.Encoding.ASCII.GetBytes(name);
        Array.Copy(nameBytes, 0, buf, CharacterFormat.OffName, Math.Min(nameBytes.Length, CharacterFormat.NameFieldLength - 1));
        WriteU32(buf, CharacterFormat.OffPurse, (uint)cash);
        buf[CharacterFormat.OffPersonId] = (byte)personId;
        for (int i = 0; i < 7 && i < attrs.Length; i++)
            buf[CharacterFormat.OffAttributes + i] = (byte)attrs[i];
        buf[CharacterFormat.OffProfession] = (byte)profession;
        WriteU16(buf, CharacterFormat.OffCon, unchecked((ushort)(short)con));
        WriteU16(buf, CharacterFormat.OffMaxCon, (ushort)maxCon);
        for (int i = 0; i <= CharacterFormat.WornSlotCount; i++)
            buf[CharacterFormat.OffReadiedSlot + i] = CharacterFormat.NoSlot;
        buf[CharacterFormat.OffRank] = (byte)rank;
        buf[CharacterFormat.OffSex] = (byte)sex;
        buf[CharacterFormat.OffItemCount] = (byte)itemCount;
        WriteU32(buf, CharacterFormat.OffExperience, (uint)xp);
        WriteU32(buf, CharacterFormat.OffNextLevelXp, (uint)nextLvlXp);
        for (int i = 0; i < CharacterFormat.InventorySlots; i++)
            buf[CharacterFormat.OffInventory + i * CharacterFormat.InventorySlotSize] = (byte)CharacterFormat.InventoryEmpty;
        return buf;
    }

    private static void WriteU16(byte[] buf, int off, ushort v)
    {
        buf[off] = (byte)(v & 0xFF);
        buf[off + 1] = (byte)((v >> 8) & 0xFF);
    }

    private static void WriteU32(byte[] buf, int off, uint v)
    {
        buf[off] = (byte)(v & 0xFF);
        buf[off + 1] = (byte)((v >> 8) & 0xFF);
        buf[off + 2] = (byte)((v >> 16) & 0xFF);
        buf[off + 3] = (byte)((v >> 24) & 0xFF);
    }

    // --- tests ---------------------------------------------------------------
    private static void TestFormatConstants()
    {
        Console.WriteLine("Format constants");
        Check(CharacterFormat.RecordSize == 332, "RecordSize == 332");
        Check(CharacterFormat.OffName == 0x00, "OffName == 0x00");
        // +0x14 is the purse an NPC brings (KEH 0xD87A adds it to the party pool), not spendable cash.
        Check(CharacterFormat.OffPurse == 0x14, "OffPurse == 0x14 (NPC joining purse, KEH 0xD87A)");
        Check(CharacterFormat.OffPersonId == 0x49, "OffPersonId == 0x49 (KEH flags index 0xD88F, 0x10470)");
        Check(CharacterFormat.FirstCreatedPersonId == 0xFA, "Created characters get person id 0xFA + i (FOD 0x0404)");
        Check(CharacterFormat.OffAttributes == 0x18, "OffAttributes == 0x18");
        Check(CharacterFormat.AttributeCount == 7, "AttributeCount == 7");
        // Pinned to the code (unpacked images). An earlier table had CON at +0x23, AC at +0x44,
        // profession at +0x1F, level at +0x50 and experience at +0x54; all five were wrong.
        Check(CharacterFormat.OffCon == 0x44, "OffCon == 0x44 (FOD 0x0B72, KEH sheet 0xC739, heal 0x11E2)");
        Check(CharacterFormat.OffMaxCon == 0x46, "OffMaxCon == 0x46 (FOD 0x0B67, KEH rank-up 0x7D40)");
        Check(CharacterFormat.OffProfession == 0x48, "OffProfession == 0x48 (FOD 0x0C37, KEH 0x7DEA)");
        Check(CharacterFormat.OffRank == 0x4E, "OffRank == 0x4E (KEH sheet 0xC6C3, rank-up 0x7D00)");
        Check(CharacterFormat.OffSex == 0x50, "OffSex == 0x50 (KEH pronoun tables, 0x3D12)");
        Check(CharacterFormat.OffExperience == 0x5A, "OffExperience == 0x5A (KEH 0x6848, 0x7D58)");
        Check(CharacterFormat.OffNextLevelXp == 0x5E, "OffNextLevelXp == 0x5E (uint32, KEH 0x7BE4)");
        Check(CharacterFormat.OffExperience + 4 == CharacterFormat.OffNextLevelXp, "Experience and threshold are adjacent dwords");
        Check(CharacterFormat.MaxRank == 99, "MaxRank == 99 (KEH cmp 0x63)");
        Check(CharacterFormat.DeadCon == -60, "DeadCon == -60 (KEH 0x910A)");
        Check(CharacterFormat.MaxAttribute == 35, "MaxAttribute == 35 (ARCHTYPE +0x2C ceiling)");
        Check(CharacterFormat.AttributeNames.Length == 7, "AttributeNames.Length == 7");
        Check(CharacterFormat.AttributeNames[0] == "ST", "AttributeNames[0] == ST");
        Check(CharacterFormat.AttributeNames[6] == "LK", "AttributeNames[6] == LK");
        Check(CharacterFormat.Professions.Length == 7, "Professions.Length == 7");

        // Pinned to KEH.EXE (unpacked image): the item byte is [record + slot*6 + 0x62] (0x0838,
        // 0x145C, 0x1F27), the count is the byte at +0x52 capped at 0x20 (0x1F19, 0x1F63), and the
        // set-item routine at 0x1060D maintains +0x4A (readied) and +0x4B..+0x4D (worn). An earlier
        // table put 27 slots at +0x80 and read +0x52 as a uint16 "rank"; both were wrong.
        Check(CharacterFormat.OffItemCount == 0x52, "OffItemCount == 0x52 (item count, not rank)");
        Check(CharacterFormat.OffInventory == 0x62, "OffInventory == 0x62");
        Check(CharacterFormat.InventorySlots == 32, "InventorySlots == 32 (KEH caps the count at 0x20)");
        Check(CharacterFormat.InventorySlotSize == 6, "InventorySlotSize == 6");
        Check(CharacterFormat.InventoryBytes == 192, "InventoryBytes == 192");
        Check(CharacterFormat.OffInventory + CharacterFormat.InventoryBytes == 0x122, "Inventory ends at +0x122");
        Check(CharacterFormat.OffInventory + CharacterFormat.InventoryBytes <= CharacterFormat.RecordSize, "Inventory fits in record");
        Check(CharacterFormat.OffReadiedSlot == 0x4A, "OffReadiedSlot == 0x4A");
        Check(CharacterFormat.OffWornSlots == 0x4B, "OffWornSlots == 0x4B");
        Check(CharacterFormat.WornSlotCount == 3, "WornSlotCount == 3");

        // Skill bytes: KEH.EXE reads [record + i + 0x24] and [record + i + 0x34] (0x14A4, 0x14FF).
        Check(CharacterFormat.OffSkills == 0x24, "OffSkills == 0x24");
        Check(CharacterFormat.SkillCount == 32, "SkillCount == 32");
        Check(CharacterFormat.OffSkills + CharacterFormat.SkillCount == 0x44, "Skills end at +0x44");

        // The game's roster is 5 slots (KEH.EXE 0x70F2: cmp i,5) and the trainer now reads all five.
        // (Two checks here used to pin a 3-slot locator window, MaxSlots == 3; that window was the
        // bug that hid a fourth and fifth member, and the constant is gone.)
        Check(CharacterFormat.RosterSlots == 5, "RosterSlots == 5 (party of up to 5)");
        Check(CharacterFormat.RosterBytes == 5 * 332, "RosterBytes == 1,660");
        Check(CharacterFormat.AttributeFullNames[4] == "Aptitude", "AttributeFullNames[4] == Aptitude");

        Check(GameFacts.MainExeSize == 78_403, "KEH.EXE is 78,403 bytes");
        Check(GameFacts.CreationExeSize == 19_515, "FOD.EXE is 19,515 bytes");
    }

    private static void TestAttributeBook()
    {
        Console.WriteLine("AttributeBook");
        Check(AttributeBook.Attributes.Count == 7, "Attributes.Count == 7");
        Check(AttributeBook.Attributes[0].Abbr == "ST", "Attributes[0].Abbr == ST");
        Check(AttributeBook.Attributes[1].Abbr == "IQ", "Attributes[1].Abbr == IQ");
        Check(AttributeBook.Attributes[6].Abbr == "LK", "Attributes[6].Abbr == LK");
        // HDSPCT's attribute table spells the names; AP is Aptitude (manual: "mental flexibility").
        Check(AttributeBook.Attributes[4].Abbr == "AP", "Attributes[4].Abbr == AP");
        Check(AttributeBook.Attributes[4].Name == "Aptitude", "Attributes[4].Name == Aptitude");
        Check(AttributeBook.Attributes.Select(a => a.Name).SequenceEqual(CharacterFormat.AttributeFullNames),
            "AttributeBook names == CharacterFormat.AttributeFullNames");
        Check(AttributeBook.Attributes.All(a => !a.Description.Contains("Appeal")), "No attribute described as Appeal");
        Check(!string.IsNullOrEmpty(AttributeBook.DescriptionOf(0)), "DescriptionOf(0) not empty");
        Check(AttributeBook.DescriptionOf(99) == "", "DescriptionOf(99) empty");
    }

    private static void TestProfessionBook()
    {
        Console.WriteLine("ProfessionBook");
        Check(ProfessionBook.Professions.Count == 7, "Professions.Count == 7");
        Check(ProfessionBook.Professions[0].Name == "Survivalist", "Professions[0].Name == Survivalist");
        Check(ProfessionBook.Professions[1].Name == "Vigilante", "Professions[1].Name == Vigilante");
        Check(ProfessionBook.Professions[4].Name == "Mechanic", "Professions[4].Name == Mechanic");
        Check(ProfessionBook.Playable.Count == 5, "Playable.Count == 5");
        Check(ProfessionBook.Name(0) == "Survivalist", "Name(0) == Survivalist");
        Check(ProfessionBook.Find(0)!.ConMin == 20, "Survivalist ConMin == 20");
        Check(ProfessionBook.Find(0)!.ConMax == 25, "Survivalist ConMax == 25");
        Check(ProfessionBook.Find(2)!.ConMin == 15, "Medic ConMin == 15");
    }

    private static void TestSkillBook()
    {
        Console.WriteLine("SkillBook");
        // HDSPCT order: 16 Active entries (ids 0..15) then 16 Passive (ids 16..31).
        Check(SkillBook.Skills.Count == CharacterFormat.SkillCount, "Skills.Count == 32");
        Check(SkillBook.Skills.Select((s, i) => s.Id == i).All(b => b), "Skills[i].Id == i");
        Check(SkillBook.Skills.Take(SkillBook.ListLength).All(s => s.Kind is SkillKind.Active or SkillKind.ActiveMutation),
            "Ids 0..15 are the Active list");
        Check(SkillBook.Skills.Skip(SkillBook.ListLength).All(s => s.Kind is SkillKind.Passive or SkillKind.PassiveMutation),
            "Ids 16..31 are the Passive list");
        Check(SkillBook.Find(0)!.Name == "Medic", "Skill 0 == Medic");
        Check(SkillBook.Find(1)!.Name == "Lockpick", "Skill 1 == Lockpick");
        Check(SkillBook.Find(5)!.Name == "Bomb/Alarm Disarm", "Skill 5 == Bomb/Alarm Disarm");
        Check(SkillBook.Find(6)!.Name == "Mechanics", "Skill 6 == Mechanics");
        Check(SkillBook.Find(11)!.Name == "Doctor", "Skill 11 == Doctor");
        Check(SkillBook.Find(16)!.Name == "Perception", "Skill 16 == Perception");
        Check(SkillBook.Find(19)!.Name == "Demolitions", "Skill 19 == Demolitions");
        Check(SkillBook.Find(20)!.Name == "Brawling" && SkillBook.Find(20)!.Kind == SkillKind.Passive, "Skill 20 == Brawling, Passive");
        Check(SkillBook.Find(22)!.Name == "Handgun" && SkillBook.Find(22)!.Kind == SkillKind.Passive, "Skill 22 == Handgun, Passive");
        Check(SkillBook.Find(26)!.Name == "Gunsmith", "Skill 26 == Gunsmith");
        Check(SkillBook.Find(28)!.Name == "Evasion", "Skill 28 == Evasion");
        Check(SkillBook.Find(31)!.Name == "Camouflage" && SkillBook.Find(31)!.Kind == SkillKind.PassiveMutation, "Skill 31 == Camouflage");
        Check(SkillBook.Find(20)!.RecordOffset == 0x38, "Brawling level byte at +0x38");
        // The manual's 8 Active and 12 Passive skills.
        Check(SkillBook.Skills.Count(s => s.Kind == SkillKind.Active && s.InManual) == 8, "8 Active skills in the manual");
        Check(SkillBook.Skills.Count(s => s.Kind == SkillKind.Passive && s.InManual) == 12, "12 Passive skills in the manual");
        Check(SkillBook.SkillName(20) == "Brawling", "SkillName(20) == Brawling");
        Check(SkillBook.Find(32) == null, "Find(32) == null");
        Check(SkillBook.Find(999) == null, "Find(999) == null");
    }

    private static void TestItemBook()
    {
        Console.WriteLine("ItemBook");
        // GLOBALS: count word 118 at 0x28, 24-byte records from 0x2A, in id order.
        Check(ItemBook.Items.Count == ItemBook.Count && ItemBook.Count == 118, "Items.Count == 118");
        Check(ItemBook.Items.Select((it, i) => it.Id == i).All(b => b), "Items[i].Id == i");
        Check(ItemBook.Find(CharacterFormat.InventoryEmpty)!.Name == "(empty)", "Empty item name");
        Check(ItemBook.Find(0)!.Name == "Null Item", "Item 0 == Null Item");
        Check(ItemBook.Find(1)!.Name == "Dollars", "Item 1 == Dollars");
        Check(ItemBook.Find(2)!.Name == ".22 Handgun" && ItemBook.Find(2)!.TypeCode == 0xC1, "Item 2 == .22 Handgun (weapon)");
        Check(ItemBook.Find(4)!.Name == "9mm Browning Pistol", "Item 4 == 9mm Browning Pistol");
        Check(ItemBook.Find(12)!.Name == ".22 Clip", "Item 12 == .22 Clip");
        Check(ItemBook.Find(22)!.Name == "9mm Clip (13)", "Item 22 == 9mm Clip (13)");
        Check(ItemBook.Find(32)!.Name == "Machete", "Item 32 == Machete");
        Check(ItemBook.Find(33)!.Name == "Meat Cleaver", "Item 33 == Meat Cleaver");
        Check(ItemBook.Find(35)!.Name == "Cane Knife", "Item 35 == Cane Knife");
        Check(ItemBook.Find(41)!.Name == "Leather Vest" && ItemBook.Find(41)!.TypeCode == 0xC6 && ItemBook.Find(41)!.TypeParam == 1,
            "Item 41 == Leather Vest, vest AC 1");
        Check(ItemBook.Find(48)!.Name == "Kevlar Suit" && ItemBook.Find(48)!.TypeParam == 5, "Item 48 == Kevlar Suit, AC 5 in data");
        Check(ItemBook.Find(49)!.Name == "Leather Cap" && ItemBook.Find(49)!.TypeCode == 0xCA, "Item 49 == Leather Cap, headgear");
        Check(ItemBook.Find(55)!.Name == "Canteen", "Item 55 == Canteen");
        Check(ItemBook.Find(92)!.Name == "MAC10" && ItemBook.Find(92)!.TypeParam == 0x17, "Item 92 == MAC10, WEAPONS entry 23");
        Check(ItemBook.Find(117)!.Name == "Rubber Boots", "Item 117 == Rubber Boots");
        Check(ItemBook.Items.Where(i => i.TypeCode == 0xC1).Select(i => i.TypeParam).OrderBy(p => p)
            .SequenceEqual(Enumerable.Range(0, 24)), "Weapons use WEAPONS entries 0..23 once each");
        Check(ItemBook.Items.Count(i => i.TypeCode == 0xDC) == 4, "Four faction tokens");
        Check(ItemBook.Items.All(i => !string.IsNullOrEmpty(i.Category)), "Every item has a category");
        Check(ItemBook.Find(118) == null, "Find(118) == null");
        Check(ItemBook.ItemName(118) == "Item #118", "Item past the table is unnamed");
        Check(ItemBook.ItemName(999) == "Item #999", "Unknown item name");
    }

    private static void TestCharacterRecordRoundTrip()
    {
        Console.WriteLine("CharacterRecord round-trip");
        var buf = MakeRecord("TestChar", new[] { 15, 16, 14, 12, 13, 11, 17 }, 20, 25,
            rank: 5, profession: 1, cash: 1234, itemCount: 0, xp: 5000, nextLvlXp: 200_000, personId: 41);
        buf[CharacterFormat.OffSkills + 20] = 3;   // Brawling
        var rec = new CharacterRecord(buf);

        Check(rec.Name == "TestChar", "Name round-trip");
        Check(rec.GetAttribute(0) == 15, "ST round-trip");
        Check(rec.GetAttribute(6) == 17, "LK round-trip");
        Check(rec.Purse == 1234, "Joining purse (+0x14) reads back");
        Check(rec.PersonId == 41 && rec.IsNpc, "Person id 41 is an NPC");
        Check(rec.Con == 20, "Con round-trip");
        Check(rec.MaxCon == 25, "MaxCon round-trip");
        Check(rec.Rank == 5, "Rank round-trip");
        Check(rec.Sex == 1, "Sex round-trip");
        Check(rec.Profession == 1, "Profession round-trip");
        Check(rec.ItemCount == 0, "ItemCount round-trip");
        Check(rec.GetSkill(20) == 3, "Skill byte round-trip (Brawling)");
        Check(rec.Experience == 5000, "Experience round-trip");
        Check(rec.NextLevelXp == 200_000, "NextLevelXp round-trip (uint32, past 65535)");

        // Write back (the purse has no setter: the game never reads it after the NPC joins)
        rec.SetAttribute(0, 20);
        Check(rec.GetAttribute(0) == 20, "ST write");
        rec.Con = 25;
        Check(rec.Con == 25, "Con write");
        var mutationBytes = rec.Bytes.Skip(0x53).Take(5).ToArray();
        rec.Con = -30;
        Check(rec.Con == -30 && rec.ConditionName == "CRT", "Negative CON round-trips (CRT)");
        Check(rec.Bytes[CharacterFormat.OffCon] == 0xE2 && rec.Bytes[CharacterFormat.OffCon + 1] == 0xFF, "CON stored as int16 LE");
        rec.Con = -500;
        Check(rec.Con == CharacterFormat.DeadCon, "CON clamps at -60 (DED)");
        rec.Rank = 99;
        Check(rec.Rank == 99, "Rank write");
        rec.Rank = 150;
        Check(rec.Rank == 99, "Rank clamps to 99");
        rec.Experience = 9_999_999;
        Check(rec.Experience == 9_999_999, "Experience write");
        Check(rec.Bytes.Skip(0x53).Take(5).SequenceEqual(mutationBytes), "Experience write leaves the mutation bytes +0x53..+0x57 alone");
        rec.SetAttribute(1, 35);
        Check(rec.GetAttribute(1) == 35, "Attribute write up to 35");
        rec.SetAttribute(1, 36);
        Check(rec.GetAttribute(1) == 35, "Attribute clamps to 35");
        Check(CharacterRecord.IsValidRecord(rec.Bytes, 0), "Edited record (CON -60, rank 99, attribute 35) still validates");

        // Name change
        rec.Name = "Bob";
        Check(rec.Name == "Bob", "Name change round-trip");

        // Inventory: SetItem is a raw slot write; the game's count byte decides what is in use.
        rec.SetItem(0, 10, new byte[] { 10, 5, 0, 0, 0, 30 });
        Check(rec.GetItemId(0) == 10, "SetItem id");
        Check(rec.ItemCount == 0, "SetItem leaves the count alone");
        Check(rec.GetInventory().Count == 0, "No items in use while count == 0");
        Check(!rec.RemoveItem(0), "RemoveItem past the count is a no-op");
        rec.Bytes[CharacterFormat.OffItemCount] = 200;
        Check(rec.ItemCount == CharacterFormat.InventorySlots, "ItemCount clamps to 32");
    }

    private static void TestIsValidRecord()
    {
        Console.WriteLine("IsValidRecord");

        // Valid record
        var good = MakeRecord("Alice", new[] { 11, 16, 11, 11, 16, 11, 11 }, 21, 25);
        Check(CharacterRecord.IsValidRecord(good, 0), "Valid record accepted");

        // Empty buffer
        var empty = new byte[CharacterFormat.RecordSize];
        Check(!CharacterRecord.IsValidRecord(empty, 0), "Empty buffer rejected");

        // Name not starting with a letter
        var badName = MakeRecord("1abc", new[] { 11, 16, 11, 11, 16, 11, 11 }, 21, 25);
        Check(!CharacterRecord.IsValidRecord(badName, 0), "Name starting with digit rejected");

        // Attributes out of range
        var badAttr = MakeRecord("Bob", new[] { 0, 16, 11, 11, 16, 11, 11 }, 21, 25);
        Check(!CharacterRecord.IsValidRecord(badAttr, 0), "Attribute 0 rejected");
        var attr35 = MakeRecord("Bob", new[] { 35, 16, 11, 11, 16, 11, 11 }, 21, 25);
        Check(CharacterRecord.IsValidRecord(attr35, 0), "Attribute 35 (the game's ceiling) accepted");
        var badAttr2 = MakeRecord("Bob", new[] { 36, 16, 11, 11, 16, 11, 11 }, 21, 25);
        Check(!CharacterRecord.IsValidRecord(badAttr2, 0), "Attribute > 35 rejected");

        // MaxCON out of range
        var badCon = MakeRecord("Bob", new[] { 11, 16, 11, 11, 16, 11, 11 }, 21, 25);
        WriteU16(badCon, CharacterFormat.OffMaxCon, 0);
        Check(!CharacterRecord.IsValidRecord(badCon, 0), "MaxCON 0 rejected");
        WriteU16(badCon, CharacterFormat.OffMaxCon, 1000);
        Check(!CharacterRecord.IsValidRecord(badCon, 0), "MaxCON > 999 rejected");

        // Rank out of range; CON and sex are not validated
        var badLvl2 = MakeRecord("Bob", new[] { 11, 16, 11, 11, 16, 11, 11 }, 21, 25, rank: 100);
        Check(!CharacterRecord.IsValidRecord(badLvl2, 0), "Rank > 99 rejected");
        var dead = MakeRecord("Bob", new[] { 11, 16, 11, 11, 16, 11, 11 }, -60, 25);
        Check(CharacterRecord.IsValidRecord(dead, 0), "Dead character (CON -60) accepted");
        var other = MakeRecord("Bob", new[] { 11, 16, 11, 11, 16, 11, 11 }, 21, 25, sex: 0);
        Check(CharacterRecord.IsValidRecord(other, 0), "Sex 0 (other) accepted");

        // Profession out of range
        var badProf = MakeRecord("Bob", new[] { 11, 16, 11, 11, 16, 11, 11 }, 21, 25, profession: 7);
        Check(!CharacterRecord.IsValidRecord(badProf, 0), "Profession > 6 rejected");

        // Buffer too small
        Check(!CharacterRecord.IsValidRecord(new byte[10], 0), "Small buffer rejected");
    }

    /// <summary>
    /// RemoveItem mirrors KEH.EXE's set-item routine (unpacked 0x1060D): un-ready/un-wear the
    /// removed slot, renumber indices above it, shift later slots down, decrement the count.
    /// </summary>
    private static void TestInventoryRemoval()
    {
        Console.WriteLine("Inventory removal");
        var buf = MakeRecord("Packer", new[] { 11, 16, 11, 11, 16, 11, 11 }, 21, 25, itemCount: 4);
        int[] ids = { 49, 41, 2, 12 };   // Leather Cap, Leather Vest, .22 Handgun, .22 Clip
        for (int i = 0; i < ids.Length; i++)
        {
            int o = CharacterFormat.OffInventory + i * CharacterFormat.InventorySlotSize;
            buf[o] = (byte)ids[i];
            buf[o + 2] = (byte)(i + 1);
        }
        buf[CharacterFormat.OffReadiedSlot] = 2;       // the handgun
        buf[CharacterFormat.OffWornSlots] = 0;         // the cap
        buf[CharacterFormat.OffWornSlots + 1] = 1;     // the vest
        var before = (byte[])buf.Clone();
        var rec = new CharacterRecord(buf);

        Check(rec.GetInventory().Select(e => e.ItemId).SequenceEqual(ids), "Inventory reads the first ItemCount slots");
        Check(rec.RemoveItem(1), "Remove the vest");
        Check(rec.ItemCount == 3, "Count decremented");
        Check(rec.GetInventory().Select(e => e.ItemId).SequenceEqual(new[] { 49, 2, 12 }), "Later items moved up one slot");
        Check(rec.GetItemData(1)[2] == 3, "Moved slot keeps its data bytes");
        Check(rec.Bytes[CharacterFormat.OffReadiedSlot] == 1, "Readied index follows the handgun");
        Check(rec.Bytes[CharacterFormat.OffWornSlots] == 0, "Worn index below the removed slot unchanged");
        Check(rec.Bytes[CharacterFormat.OffWornSlots + 1] == CharacterFormat.NoSlot, "Removed worn item un-worn");
        Check(rec.Bytes[CharacterFormat.OffWornSlots + 2] == CharacterFormat.NoSlot, "Unused worn index untouched");
        int last = CharacterFormat.OffInventory + 3 * CharacterFormat.InventorySlotSize;
        Check(rec.Bytes[last] == CharacterFormat.InventoryEmpty && rec.Bytes.Skip(last + 1).Take(5).All(b => b == 0),
            "Vacated slot reset to FF 00 00 00 00 00");
        bool othersUntouched = true;
        for (int i = 0; i < CharacterFormat.RecordSize; i++)
        {
            bool owned = (i >= CharacterFormat.OffReadiedSlot && i <= CharacterFormat.OffReadiedSlot + CharacterFormat.WornSlotCount)
                || i == CharacterFormat.OffItemCount
                || (i >= CharacterFormat.OffInventory && i < CharacterFormat.OffInventory + CharacterFormat.InventoryBytes);
            if (!owned && rec.Bytes[i] != before[i]) othersUntouched = false;
        }
        Check(othersUntouched, "Removal touches only the equip indices, count and slots");

        Check(rec.RemoveItem(1), "Remove the readied handgun");
        Check(rec.Bytes[CharacterFormat.OffReadiedSlot] == CharacterFormat.NoSlot, "Removed weapon un-readied");
        Check(rec.GetInventory().Select(e => e.ItemId).SequenceEqual(new[] { 49, 12 }), "Two items left");
        Check(!rec.RemoveItem(2), "Slot at the count is not removable");
        Check(!rec.RemoveItem(-1), "Negative slot rejected");
    }

    /// <summary>
    /// Pins the tables to the shipped data files when a game folder is present (GLOBALS, HDSPCT,
    /// DISK1, the two executables). Skipped with a note, not failed, when it is absent.
    /// </summary>
    private static void TestShippedFiles(string directory)
    {
        Console.WriteLine("Shipped game files");
        string P(string name) => Path.Combine(directory, name);
        if (!File.Exists(P("GLOBALS")) || !File.Exists(P("HDSPCT")) || !File.Exists(P("DISK1")))
        {
            Console.WriteLine($"  (skipped: GLOBALS/HDSPCT/DISK1 not found in {directory}; pass a game folder or set FOD_GAME_DIR)");
            return;
        }

        static string Z(byte[] b, int o, int n)
        {
            int len = 0;
            while (len < n && b[o + len] != 0) len++;
            return System.Text.Encoding.ASCII.GetString(b, o, len);
        }

        // GLOBALS: every record name and type byte, in id order.
        var g = File.ReadAllBytes(P("GLOBALS"));
        Check(g.Length == 0x2A + ItemBook.Count * 24, "GLOBALS is 0x2A + 118 * 24 bytes");
        Check((g[0x28] | (g[0x29] << 8)) == ItemBook.Count, "GLOBALS count word == 118");
        int itemMismatches = 0;
        for (int i = 0; i < ItemBook.Count && 0x2A + i * 24 + 24 <= g.Length; i++)
        {
            int o = 0x2A + i * 24;
            var it = ItemBook.Items[i];
            if (Z(g, o, 20) != it.Name || g[o + 20] != it.TypeCode || g[o + 21] != it.TypeParam)
            {
                itemMismatches++;
                Console.WriteLine($"  item {i}: GLOBALS '{Z(g, o, 20)}' {g[o + 20]:X2} {g[o + 21]:X2} vs '{it.Name}' {it.TypeCode:X2} {it.TypeParam:X2}");
            }
        }
        Check(itemMismatches == 0, "ItemBook matches GLOBALS record for record");

        // HDSPCT: 7 attributes then 16 + 16 skill entries.
        var h = File.ReadAllBytes(P("HDSPCT"));
        Check(h[0] == 7 && h[2] == SkillBook.ListLength && h[4] == SkillBook.ListLength, "HDSPCT header 7 / 16 / 16");
        Check(Enumerable.Range(0, 7).Select(i => Z(h, 6 + i * 24, 20)).SequenceEqual(CharacterFormat.AttributeFullNames),
            "Attribute names match HDSPCT");
        int skillMismatches = 0;
        for (int i = 0; i < CharacterFormat.SkillCount; i++)
        {
            string raw = Z(h, 0x126 + i * 22, 20);
            bool mutation = raw.StartsWith('*');
            string name = raw.TrimStart('*');
            if (name.EndsWith("!!")) name = name[..^2];
            var s = SkillBook.Skills[i];
            bool kindOk = mutation == (s.Kind is SkillKind.ActiveMutation or SkillKind.PassiveMutation);
            if (name != s.Name || !kindOk)
            {
                skillMismatches++;
                Console.WriteLine($"  skill {i}: HDSPCT '{raw}' vs '{s.Name}' {s.Kind}");
            }
        }
        Check(skillMismatches == 0, "SkillBook matches HDSPCT entry for entry");

        // DISK1: five 332-byte roster slots from file offset 0x3A.
        var d = File.ReadAllBytes(P("DISK1"));
        const int first = 0x3A;
        Check(d.Length >= first + CharacterFormat.RosterSlots * CharacterFormat.RecordSize, "DISK1 holds five roster slots");
        var ojnab = new CharacterRecord(d, first);
        var junior = new CharacterRecord(d, first + CharacterFormat.RecordSize);
        var ignatz = new CharacterRecord(d, first + 2 * CharacterFormat.RecordSize);
        Check(ojnab.IsOccupied && junior.IsOccupied && ignatz.IsOccupied, "DISK1 slots 0..2 are characters");
        Check(d[first + 3 * CharacterFormat.RecordSize] == 0 && d[first + 4 * CharacterFormat.RecordSize] == 0,
            "DISK1 slots 3 and 4 are empty (name byte 0)");
        Check(ojnab.Name == "Ojnab Bo" && junior.Name == "Junior" && ignatz.Name == "Ignatz Krebs", "DISK1 names");

        string Kit(CharacterRecord r) => string.Join(", ", r.GetInventory().Select(e => ItemBook.ItemName(e.ItemId)));
        Check(ojnab.ItemCount == 6 && Kit(ojnab) == ".22 Handgun, .22 Clip, .22 Clip, Machete, Leather Vest, Canteen",
            "Ojnab Bob's six items decode through GLOBALS");
        Check(junior.ItemCount == 7 && Kit(junior) == ".22 Handgun, .22 Clip, .22 Clip, .22 Clip, Meat Cleaver, Leather Cap, Canteen",
            "Junior's seven items decode through GLOBALS");
        Check(ignatz.ItemCount == 8 && Kit(ignatz) == "9mm Browning Pistol, 9mm Clip (13), 9mm Clip (13), 9mm Clip (13), 9mm Clip (13), Cane Knife, Leather Vest, Canteen",
            "Ignatz Krebs's eight items decode through GLOBALS");
        Check(new[] { ojnab, junior, ignatz }.All(r =>
                Enumerable.Range(r.ItemCount, CharacterFormat.InventorySlots - r.ItemCount)
                    .All(s => r.GetItemId(s) == CharacterFormat.InventoryEmpty)),
            "Every slot past the count is empty");
        Check(junior.Bytes[CharacterFormat.OffReadiedSlot] == 4 && ItemBook.Find(junior.GetItemId(4))!.TypeCode == 0xC1,
            "Junior's readied slot holds a weapon (Meat Cleaver)");
        Check(junior.Bytes[CharacterFormat.OffWornSlots] == 5 && ItemBook.Find(junior.GetItemId(5))!.TypeCode == 0xCA,
            "Junior's worn slot holds headgear (Leather Cap)");
        Check(ignatz.Bytes[CharacterFormat.OffReadiedSlot] == 0 && ignatz.GetItemId(0) == 4,
            "Ignatz's readied slot holds the 9mm Browning Pistol");
        Check(ignatz.Bytes[CharacterFormat.OffWornSlots] == 6 && ItemBook.Find(ignatz.GetItemId(6))!.TypeCode == 0xC6,
            "Ignatz's worn slot holds a vest");

        // The default character (FOD.EXE's "Ojnab Bob") carries the manual's Mechanic skills.
        int[] ojnabSkills = Enumerable.Range(0, CharacterFormat.SkillCount).Where(i => ojnab.GetSkill(i) != 0).ToArray();
        Check(ojnabSkills.Select(SkillBook.SkillName).SequenceEqual(new[] { "Bomb/Alarm Disarm", "Mechanics", "Demolitions", "Brawling" }),
            "Ojnab Bob has the Mechanic's skills");
        int[] ignatzSkills = Enumerable.Range(0, CharacterFormat.SkillCount).Where(i => ignatz.GetSkill(i) != 0).ToArray();
        Check(ignatzSkills.Select(SkillBook.SkillName).SequenceEqual(new[] { "Lockpick", "Bomb/Alarm Disarm", "Blades", "Handgun", "Gunsmith" }),
            "Ignatz Krebs's skills decode through HDSPCT");

        // CON, MaxCON, rank, profession, sex, experience and threshold, from the code-derived offsets.
        Check(ojnab.Con == -60 && junior.Con == 15 && ignatz.Con == 17, "DISK1 current CON (+0x44): -60, 15, 17");
        Check(ojnab.MaxCon == 25 && junior.MaxCon == 15 && ignatz.MaxCon == 17, "DISK1 MaxCON (+0x46): 25, 15, 17");
        Check(ojnab.ConditionName == "DED" && junior.ConditionName == "OK" && ignatz.ConditionName == "OK",
            "DISK1 conditions: Ojnab Bob is dead");
        Check(ojnab.Rank == 1 && junior.Rank == 2 && ignatz.Rank == 3, "DISK1 rank (+0x4E): 1, 2, 3");
        Check(ojnab.NextLevelXp == 1500 && junior.NextLevelXp == 1000 && ignatz.NextLevelXp == 1500,
            "DISK1 next-rank threshold (+0x5E): 1500, 1000, 1500 (KEH's table at ranks 1, 2, 3)");
        Check(ojnab.Experience == 0 && junior.Experience == 0 && ignatz.Experience == 0, "DISK1 experience (+0x5A): 0");
        Check(ojnab.Sex == 1 && junior.Sex == 1 && ignatz.Sex == 1, "DISK1 sex (+0x50): male");
        Check(ojnab.ProfessionName == "Mechanic" && junior.ProfessionName == "Yuppie" && ignatz.ProfessionName == "Hood",
            "DISK1 profession (+0x48): Mechanic, Yuppie, Hood");
        Check(ojnab.ArmorClass == 0 && junior.ArmorClass == 1 && ignatz.ArmorClass == 1,
            "DISK1 computed AC: 0 (nothing worn), 1 (Leather Cap), 1 (Leather Vest)");

        if (File.Exists(P("ARCHTYPE")))
        {
            var a = File.ReadAllBytes(P("ARCHTYPE"));
            int Arch(int prof, int off) => a[8 + prof * 128 + off];
            int ArchW(int prof, int off) => a[8 + prof * 128 + off] | (a[8 + prof * 128 + off + 1] << 8);
            // Each record's +0x51 is its profession's ARCHTYPE +0x7B (FOD.EXE 0x0C43): pins +0x48.
            Check(new[] { ojnab, junior, ignatz }.All(r => r.Bytes[0x51] == Arch(r.Profession, 0x7B)),
                "DISK1 +0x51 equals ARCHTYPE[+0x48] +0x7B for all three");
            // +0x23 is not CON: in play KEH.EXE stores there the id of the weapon skill in use
            // (0x10 + Passive index, 0x14 Brawling; 0x352A-0x3583).
            Check(SkillBook.SkillName(junior.Bytes[0x23]) == "Blades" && SkillBook.SkillName(ignatz.Bytes[0x23]) == "Handgun",
                "+0x23 holds the readied weapon's skill (Junior Blades, Ignatz Handgun), not CON");
            Check(ProfessionBook.Professions.All(p => p.ConMin == ArchW(p.Index, 0x70) && p.ConMax == ArchW(p.Index, 0x72)
                    && p.BaseAc == Arch(p.Index, 0x7A)),
                "ProfessionBook CON ranges and base AC match ARCHTYPE");
            Check(Enumerable.Range(0, 7).All(p => Enumerable.Range(0, 7).All(i => Arch(p, 0x2C + i) == CharacterFormat.MaxAttribute)),
                "ARCHTYPE attribute ceiling is 35 for every profession");
            string Skills(int p) => string.Join(", ", Enumerable.Range(0, 16).Where(i => Arch(p, 0x38 + i) != 0).Select(SkillBook.SkillName)
                .Concat(Enumerable.Range(0, 16).Where(i => Arch(p, 0x48 + i) != 0).Select(i => SkillBook.SkillName(16 + i))));
            Check(Skills(0) == "Pharmacy, Mechanics, Stealth, Handgun, Gunsmith"
                    && Skills(1) == "Demolitions, Brawling, Handgun, Gunsmith"
                    && Skills(2) == "Medic, Perception, Blades"
                    && Skills(3) == "Lockpick, Stealth, Handgun"
                    && Skills(4) == "Bomb/Alarm Disarm, Mechanics, Demolitions, Brawling",
                "ARCHTYPE skills (+0x38 Active, +0x48 Passive) are the manual's starting skills");
        }
        else Console.WriteLine("  (skipped: ARCHTYPE not found)");

        // The save header: DISK1 is a verbatim image of KEH's DS:0xBEEA block.
        int Hdr(int dsOffset) => dsOffset - PartyLayout.SaveBlockOffset;
        long money = PartyLayout.ReadMoney(d.AsSpan(Hdr(PartyLayout.PartyMoneyOffset)));
        Check(d.Length == PartyLayout.SaveBlockLength, "DISK1 is exactly one save block (0xEC0 bytes)");
        Check(money == 175, "DISK1 party money (block +0x0E) is $175");
        Check(money == PartyLayout.NewGameMoney + ojnab.Purse + junior.Purse + ignatz.Purse,
            "$175 = the new-game $100 + the purses Junior (25) and Ignatz (50) brought when they joined (KEH 0xD87A)");
        Check(d[Hdr(PartyLayout.PartyCountOffset)] == 3 && d.Skip(Hdr(PartyLayout.MarchingOrderOffset)).Take(3).SequenceEqual(new byte[] { 0, 1, 2 }),
            "DISK1 party count 3, marching order 0, 1, 2");
        Check(ojnab.PersonId == 250 && junior.PersonId == 41 && ignatz.PersonId == 40, "DISK1 person ids (+0x49): 250, 41, 40");
        Check(!ojnab.IsNpc && junior.IsNpc && ignatz.IsNpc, "Ojnab Bob was created; Junior and Ignatz are recruited NPCs");
        int flags = Hdr(PartyLayout.PersonFlagsOffset);
        Check((d[flags + 250] & 1) != 0 && (d[flags + 41] & 1) != 0 && (d[flags + 40] & 1) != 0 && (d[flags + 250] & 2) != 0,
            "Person flags: all three in the party (bit 0); Ojnab Bob dead (bit 1)");
        foreach (var other in GameFacts.SaveFiles.Skip(1))
        {
            if (!File.Exists(P(other))) continue;
            var o = File.ReadAllBytes(P(other));
            Check(PartyLayout.ReadMoney(o.AsSpan(0x0E)) == PartyLayout.NewGameMoney && o[0x31] == 1,
                $"{other} (a fresh game: Ojnab Bob alone) has the new-game $100");
        }

        // A copy of the save file is found by the structural fallback only, and labelled as a copy.
        var party = GameLocator.Locate(new FakeMemorySource(d)).Party;
        Check(party != null && party.Method == LocateMethod.StructuralSaveImage && party.Members.Count == 3
              && party.Members[2].Record.Name == "Ignatz Krebs" && party.PartyMoney == 175,
            "DISK1's bytes alone: found by the fallback as a save-file copy (3 members, $175), not as the game");

        // Executables (sizes the RE notes quote; both EXEPACK: no relocations, "RB" at CS:0x10).
        foreach (var (name, size) in new[] { (GameFacts.MainExe, GameFacts.MainExeSize), (GameFacts.CreationExe, GameFacts.CreationExeSize) })
        {
            if (!File.Exists(P(name))) { Console.WriteLine($"  (skipped: {name} not found)"); continue; }
            var x = File.ReadAllBytes(P(name));
            int header = (x[8] | (x[9] << 8)) * 16;
            int cs = x[0x16] | (x[0x17] << 8);
            int sig = header + cs * 16 + 0x10;
            Check(x.Length == size, $"{name} is {size:N0} bytes");
            Check((x[6] | (x[7] << 8)) == 0 && sig + 1 < x.Length && x[sig] == (byte)'R' && x[sig + 1] == (byte)'B',
                $"{name} is EXEPACK-compressed");
        }

        TestKehImage(P(GameFacts.MainExe), d);
        TestFodImage(P(GameFacts.CreationExe));
    }

    // --- the executables' own instructions ----------------------------------------
    /// <summary>
    /// Unpacks an EXEPACK executable (backward B0 fill / B2 copy commands, low bit = last). The
    /// packed data is copied first, because EXEPACK expands in place and leaves the prefix it never
    /// reaches where it already is. Returns the image and the real entry point, or null.
    /// </summary>
    private static (byte[] Image, int Entry)? UnpackExepack(byte[] exe)
    {
        int U16(byte[] b, int o) => b[o] | (b[o + 1] << 8);
        int header = U16(exe, 8) * 16;
        int cs = U16(exe, 0x16);
        var img = exe.AsSpan(header).ToArray();
        int o = cs * 16;
        if (o + 16 > img.Length) return null;
        int ip = U16(img, o), realCs = U16(img, o + 2), destLen = U16(img, o + 12) * 16;
        var output = new byte[destLen];
        Array.Copy(img, output, Math.Min(o, destLen));
        int src = o - 1, dst = destLen - 1;
        while (src > 0 && img[src] == 0xFF) src--;
        while (true)
        {
            if (src < 2) return null;
            int cmd = img[src--];
            int length = (img[src] << 8) | img[src - 1];
            src -= 2;
            if ((cmd & 0xFE) == 0xB0)
            {
                byte v = img[src--];
                for (int k = 0; k < length; k++) output[dst--] = v;
            }
            else if ((cmd & 0xFE) == 0xB2)
            {
                for (int k = 0; k < length; k++) output[dst--] = img[src--];
            }
            else return null;
            if ((cmd & 1) != 0) break;
        }
        return (output, realCs * 16 + ip);
    }

    private static bool BytesAt(byte[] image, int address, string hex)
    {
        var want = Convert.FromHexString(hex.Replace(" ", ""));
        return address + want.Length <= image.Length && image.AsSpan(address, want.Length).SequenceEqual(want);
    }

    /// <summary>The little-endian word at <paramref name="address"/> — an instruction's immediate or displacement.</summary>
    private static int W(byte[] image, int address) => image[address] | (image[address + 1] << 8);

    private static int Occurrences(byte[] haystack, byte[] needle)
    {
        int n = 0;
        for (int i = haystack.AsSpan().IndexOf(needle); i >= 0;)
        {
            n++;
            int next = haystack.AsSpan(i + 1).IndexOf(needle);
            i = next < 0 ? -1 : i + 1 + next;
        }
        return n;
    }

    /// <summary>Pins PartyLayout to KEH.EXE's own instructions and literals, and runs the locator over its real image.</summary>
    private static void TestKehImage(string path, byte[] disk1)
    {
        if (!File.Exists(path)) { Console.WriteLine("  (skipped: KEH.EXE not found)"); return; }
        var packed = File.ReadAllBytes(path);
        var unpacked = UnpackExepack(packed);
        Check(unpacked != null && unpacked.Value.Image.Length == 118_992, "KEH.EXE unpacks to 118,992 bytes");
        if (unpacked == null) return;
        var (k, entry) = unpacked.Value;
        int dg = PartyLayout.DgroupImageOffset;

        // The data group, and the BSS the party lives in.
        Check(entry == 0xE688 && BytesAt(k, entry, "B4 30 CD 21"), "Entry 0000:E688 (MSC startup: DOS version check)");
        Check(BytesAt(k, 0xE692, "BF 24 11") && BytesAt(k, 0xE6A5, "8E D7"), "0xE692 mov di,0x1124 / mov ss,di: DGROUP = paragraph 0x1124");
        Check(BytesAt(k, 0xE6EE, "BF 8C BE") && BytesAt(k, 0xE6F1, "B9 F0 DD"), "0xE6EE zeroes the BSS DS:0xBE8C..0xDDF0");
        Check(k.Length - dg == 0xBE90, "Initialized data ends at DS:0xBE90 (the party is BSS)");

        // The constants themselves, read out of the instructions that use them.
        Check(W(k, 0xE693) == PartyLayout.DgroupParagraph, "PartyLayout.DgroupParagraph == the immediate at 0xE693");
        Check(W(k, 0xE6EF) == PartyLayout.BssStart && W(k, 0xE6F2) == PartyLayout.BssEnd, "PartyLayout.BssStart/BssEnd == the immediates at 0xE6EF/0xE6F2");
        Check(W(k, 0x01E4) == PartyLayout.SaveBlockOffset && W(k, 0x01E9) == PartyLayout.SaveBlockLength
              && W(k, 0x882E) == PartyLayout.SaveBlockOffset && W(k, 0x8868) == PartyLayout.SaveBlockLength,
            "PartyLayout.SaveBlockOffset/Length == the load and save immediates");
        Check(W(k, 0xD2A6) == PartyLayout.PartyMoneyOffset && W(k, 0xD882) == PartyLayout.PartyMoneyOffset
              && W(k, 0x9682) == PartyLayout.PartyMoneyOffset, "PartyLayout.PartyMoneyOffset == the address the game prints, credits and sets");
        Check((W(k, 0x9666) | (W(k, 0x9669) << 16)) == PartyLayout.MaxPartyMoney, "PartyLayout.MaxPartyMoney == the game's clamp at 0x9665");
        Check(W(k, 0xD88A) == PartyLayout.PartyCountOffset && W(k, 0x10482) == PartyLayout.PartyCountOffset,
            "PartyLayout.PartyCountOffset == the byte recruiting increments and storing decrements");
        Check(W(k, 0x7208) == PartyLayout.MarchingOrderOffset && W(k, 0xD781) == PartyLayout.MarchingOrderOffset,
            "PartyLayout.MarchingOrderOffset == where retrieving and recruiting record the new member's slot");
        Check(W(k, 0x7112) == PartyLayout.RosterOffset && k[0x7105] == CharacterFormat.RosterSlots && W(k, 0x7109) == CharacterFormat.RecordSize,
            "PartyLayout.RosterOffset, RosterSlots and RecordSize == the free-slot search at 0x7102");
        Check(W(k, 0x03A6) == PartyLayout.MemberPointersOffset && W(k, 0x03A0) == PartyLayout.RosterOffset,
            "PartyLayout.MemberPointersOffset == the table built at 0x039F");
        Check(k[0xD892] == CharacterFormat.OffPersonId && W(k, 0xD897) == PartyLayout.PersonFlagsOffset,
            "CharacterFormat.OffPersonId and PartyLayout.PersonFlagsOffset == the join's flag update at 0xD88F");
        Check(k[0xD87C] == CharacterFormat.OffPurse, "CharacterFormat.OffPurse == the field a joining NPC's money comes from (0xD87A)");

        // The save block is the save file (load and save).
        Check(BytesAt(k, 0x01E3, "B8 EA BE") && BytesAt(k, 0x01E8, "B8 C0 0E"), "Load reads 0xEC0 bytes into DS:0xBEEA (0x01E3)");
        Check(BytesAt(k, 0x882D, "B8 EA BE") && BytesAt(k, 0x8867, "B8 C0 0E"), "Save writes 0xEC0 bytes from DS:0xBEEA (0x882D)");

        // Party money: shown, checked, spent, earned, and where an NPC's purse goes.
        Check(BytesAt(k, 0xD2A0, "FF 36 FA BE FF 36 F8 BE B8 88 17"), "'Cash: $%lu' prints the uint32 at DS:0xBEF8 (0xD2A0)");
        Check(BytesAt(k, 0xB4AB, "FF 36 FA BE FF 36 F8 BE") && BytesAt(k, 0xB4B6, "B8 00 12"), "Shop '%s, you have $%lu' prints DS:0xBEF8 (0xB4AB)");
        Check(BytesAt(k, 0xB6DD, "A1 F8 BE 8B 16 FA BE") && BytesAt(k, 0xB7BF, "29 06 F8 BE 19 16 FA BE"), "Buying checks then subtracts DS:0xBEF8");
        Check(BytesAt(k, 0xB9BD, "01 06 F8 BE 11 16 FA BE") && BytesAt(k, 0x80C6, "01 06 F8 BE 11 16 FA BE"), "Selling and picked-up Dollars add to DS:0xBEF8");
        Check(BytesAt(k, 0xBEC5, "29 06 F8 BE 19 16 FA BE"), "Services subtract from DS:0xBEF8");
        Check(BytesAt(k, 0xD87A, "8B 47 14 8B 57 16 01 06 F8 BE 11 16 FA BE FE 06 1B BF"),
            "A joining NPC's +0x14 is added to DS:0xBEF8 and the count DS:0xBF1B goes up (0xD87A)");
        Check(BytesAt(k, 0x9665, "B8 3F 42 BA 0F 00") && BytesAt(k, 0x9681, "A3 F8 BE 89 16 FA BE"), "The game caps party money at 0xF423F = 999,999 (0x9665)");

        // The roster: five slots, empty = name byte 0, not packed, and the member pointers.
        Check(BytesAt(k, 0x7102, "83 7E FE 05") && BytesAt(k, 0x7110, "80 BF 24 BF 00"), "Free-slot search: i < 5, name byte at DS:0xBF24 + i*0x14C == 0");
        Check(BytesAt(k, 0x1047D, "C6 07 00 FE 0E 1B BF"), "Storing a member zeroes its name byte in place and decrements the count");
        Check(BytesAt(k, 0x039F, "05 24 BF D1 E3 89 87 E8 DA"), "Member pointers DS:0xDAE8[k] = 0xBF24 + order[k]*0x14C (0x039F)");
        Check(BytesAt(k, 0xD719, "80 3E 1B BF 05"), "Recruiting refuses at a party count of 5 (0xD719)");
        Check(BytesAt(k, 0xD88F, "26 8A 5F 49 2A FF 80 8F A0 C5 01") && BytesAt(k, 0x10470, "8A 5F 49 2A FF 80 A7 A0 C5 FE"),
            "Person id +0x49 indexes the flags at DS:0xC5A0 (join sets bit 0, storing clears it)");
        Check(BytesAt(k, 0x71B2, "26 83 7F 1E 00") && BytesAt(k, 0x72CD, "26 83 7F 1E 03") && BytesAt(k, 0x7358, "B9 A6 00 F2 A5"),
            "The store list (far buffer +0x1E count, max 3, 0x14C-byte copies) is a second, header-less copy of records");

        // The locator's literals: at their offsets, used where PartyLayout says, and unique.
        foreach (var lit in PartyLayout.Validators.Prepend(PartyLayout.Anchor))
        {
            Check(k.AsSpan(dg + lit.DgroupOffset, lit.Bytes.Length).SequenceEqual(lit.Bytes), $"Literal at DS:0x{lit.DgroupOffset:X4} ({lit.Description})");
            Check(Occurrences(k, lit.Bytes) == 1, $"Literal at DS:0x{lit.DgroupOffset:X4} occurs once in the unpacked image");
        }
        Check(BytesAt(k, 0x7181, "B8 69 0C") && BytesAt(k, 0xB4B6, "B8 00 12") && BytesAt(k, 0xD2A8, "B8 88 17") && BytesAt(k, 0xE382, "BF 34 A8"),
            "Each validator is referenced by the code");

        // The packed file on disk carries the strings, but with the zero runs between them
        // compressed: anchoring there lines up no validator.
        var r = GameLocator.Locate(new FakeMemorySource(packed, 0x40_0000));
        Check(Occurrences(packed, PartyLayout.Anchor.Bytes) == 1 && r.Party == null && r.DgroupWithoutParty == 0,
            "A copy of the packed KEH.EXE is not taken for the data group");

        // The real image loaded into a guest: before a save is loaded the BSS is zero...
        const int load = 0x10_0000;
        var guest = new byte[3 << 20];
        Array.Copy(k, 0, guest, load, k.Length);
        var src = new FakeMemorySource(guest, (nuint)GuestBase);
        nuint dgroup = (nuint)(GuestBase + load + (ulong)dg);
        r = GameLocator.Locate(src);
        Check(r.Party == null && r.DgroupWithoutParty == dgroup, "Real image, BSS still zero: data group found (4/4), no party yet");

        // ...then the game reads DISK1 into DS:0xBEEA and builds its member pointers (0x0391).
        Array.Copy(disk1, 0, guest, load + dg + PartyLayout.SaveBlockOffset, PartyLayout.SaveBlockLength);
        for (int i = 0; i < disk1[0x31]; i++)
            WriteU16(guest, load + dg + PartyLayout.MemberPointersOffset + 2 * i,
                (ushort)(PartyLayout.RosterOffset + disk1[0x32 + i] * CharacterFormat.RecordSize));
        r = GameLocator.Locate(src);
        var p = r.Party;
        Check(p != null && p.Method == LocateMethod.DataGroup && p.Dgroup == dgroup && p.ValidatorsMatched == 4,
            "Real image with DISK1 loaded: found through the data group, 4/4 validators");
        Check(p != null && Names(p) == "Ojnab Bo,Junior,Ignatz Krebs" && p.PartyMoney == 175 && p.PointersConsistent,
            "Real image with DISK1 loaded: the three members, $175, pointers agree");
    }

    /// <summary>Pins the creation program's half: the new-game money and the created characters' person ids.</summary>
    private static void TestFodImage(string path)
    {
        if (!File.Exists(path)) { Console.WriteLine("  (skipped: FOD.EXE not found)"); return; }
        var unpacked = UnpackExepack(File.ReadAllBytes(path));
        Check(unpacked != null && unpacked.Value.Image.Length == 28_432, "FOD.EXE unpacks to 28,432 bytes");
        if (unpacked == null) return;
        var f = unpacked.Value.Image;
        // FOD's own copy of the save block is DS:0x231E (written to DISK1 at 0x0430), roster +0x3A = 0x2358.
        Check(BytesAt(f, 0x1AF6, "BF C3 04"), "FOD.EXE DGROUP = paragraph 0x04C3");
        Check(BytesAt(f, 0x0430, "B8 1E 23 1E 50 B8 C0 0E"), "FOD writes 0xEC0 bytes from its block at DS:0x231E");
        Check(BytesAt(f, 0x0298, "C7 06 2C 23 64 00"), "New game: block +0x0E (DS:0x232C) = 100 (0x0298)");
        Check(W(f, 0x029A) - 0x231E == PartyLayout.PartyMoneyOffset - PartyLayout.SaveBlockOffset && W(f, 0x029C) == PartyLayout.NewGameMoney,
            "PartyLayout.NewGameMoney == FOD's immediate, at the same block offset as KEH's money");
        Check(BytesAt(f, 0x0404, "2C 06 88 87 A1 23"), "Created character i gets person id i - 6 = 0xFA + i at +0x49 (0x0404)");
        Check(W(f, 0x0408) - 0x2358 == CharacterFormat.OffPersonId && 0x100 - f[0x0405] == CharacterFormat.FirstCreatedPersonId,
            "CharacterFormat.OffPersonId and FirstCreatedPersonId == FOD's store at 0x0406");
    }

    /// <summary>Condition and armour class, which the game derives rather than stores.</summary>
    private static void TestDerivedFields()
    {
        Console.WriteLine("Derived fields (condition, AC)");
        // KEH.EXE 0x90F6: CON >= 1 OK; <= -60 DED; otherwise |CON| / 15 + 1.
        Check(CharacterFormat.ConditionIndex(25) == 0 && CharacterFormat.ConditionIndex(1) == 0, "CON >= 1 is OK");
        Check(CharacterFormat.ConditionIndex(0) == 1 && CharacterFormat.ConditionIndex(-14) == 1, "CON 0..-14 is UNC");
        Check(CharacterFormat.ConditionIndex(-15) == 2, "CON -15 is SER");
        Check(CharacterFormat.ConditionIndex(-59) == 4, "CON -59 is COM");
        Check(CharacterFormat.ConditionIndex(-60) == 5 && CharacterFormat.ConditionIndex(-200) == 5, "CON <= -60 is DED");
        Check(CharacterFormat.Conditions.SequenceEqual(new[] { "OK", "UNC", "SER", "CRT", "COM", "DED" }), "Condition names");

        // KEH.EXE 0x7D9B: sum of worn armour AC, else the profession's ARCHTYPE base AC.
        var buf = MakeRecord("Armour", new[] { 11, 16, 11, 11, 16, 11, 11 }, 21, 25, profession: 6, itemCount: 3);
        int[] ids = { 49, 41, 48 };   // Leather Cap (AC 1), Leather Vest (AC 1), Kevlar Suit (AC 5)
        for (int i = 0; i < ids.Length; i++) buf[CharacterFormat.OffInventory + i * CharacterFormat.InventorySlotSize] = (byte)ids[i];
        var rec = new CharacterRecord(buf);
        Check(rec.ArmorClass == 1, "Nothing worn: the Clown's base AC 1");
        rec.Profession = 4;
        Check(rec.ArmorClass == 0, "Nothing worn: the Mechanic's base AC 0");
        rec.Bytes[CharacterFormat.OffWornSlots] = 0;
        rec.Bytes[CharacterFormat.OffWornSlots + 1] = 1;
        rec.Bytes[CharacterFormat.OffWornSlots + 2] = 2;
        Check(rec.ArmorClass == 7, "Cap + vest + Kevlar Suit = AC 7");
        Check(ProfessionBook.Professions.Select(p => p.BaseAc).SequenceEqual(new[] { 0, 0, 0, 0, 0, 0, 1 }), "Base AC by profession");
    }

    // --- fake memory source: a synthetic guest ----------------------------------
    /// <summary>
    /// A synthetic address space. Reads are all-or-nothing, like <c>ReadProcessMemory</c>; they may
    /// span regions that touch, and fail on a gap or on a page marked unreadable.
    /// </summary>
    private sealed class FakeMemorySource : IMemorySource
    {
        private readonly List<(nuint Base, byte[] Data)> _regions = new();
        private readonly HashSet<ulong> _badPages = new();

        public FakeMemorySource() { }

        public FakeMemorySource(byte[] data, nuint baseAddr = 0x10000) => Add(baseAddr, data);

        public FakeMemorySource Add(nuint baseAddr, byte[] data)
        {
            _regions.Add((baseAddr, data));
            _regions.Sort((a, b) => a.Base.CompareTo(b.Base));
            return this;
        }

        public FakeMemorySource Poison(nuint address)
        {
            _badPages.Add((ulong)address & ~0xFFFUL);
            return this;
        }

        public IEnumerable<MemoryRegion> EnumerateRegions()
        {
            foreach (var (b, d) in _regions) yield return new MemoryRegion(b, (nuint)d.Length);
        }

        public int Read(nuint address, byte[] buffer, int count)
        {
            if (count <= 0) return 0;
            ulong a = address, end = a + (ulong)count;
            for (ulong pg = a & ~0xFFFUL; pg < end; pg += 0x1000)
                if (_badPages.Contains(pg)) return 0;
            int done = 0;
            while (a < end)
            {
                int r = _regions.FindIndex(x => a >= x.Base && a < (ulong)x.Base + (ulong)x.Data.Length);
                if (r < 0) return 0;
                var (b, d) = _regions[r];
                int off = (int)(a - b);
                int n = (int)Math.Min((ulong)(d.Length - off), end - a);
                Array.Copy(d, off, buffer, done, n);
                done += n;
                a += (ulong)n;
            }
            return count;
        }

        public byte[] Read(nuint address, int count)
        {
            var b = new byte[count];
            return Read(address, b, count) == count ? b : Array.Empty<byte>();
        }
    }

    private static readonly int[] Attrs = { 11, 16, 11, 11, 16, 11, 11 };

    private static void Put(byte[] buf, int off, byte[] bytes) => Array.Copy(bytes, 0, buf, off, bytes.Length);

    /// <summary>
    /// Writes a party state into <paramref name="buf"/> whose roster slot 0 is at
    /// <paramref name="roster"/>: money, count, marching order, five slots (an empty slot keeps stale
    /// bytes behind a 0 name byte, as the game leaves it) and, optionally, the member pointer table.
    /// </summary>
    private static void PutParty(byte[] buf, int roster, string?[] slots, int[]? order = null, long money = 175,
        bool pointers = true, int[]? personIds = null, int? count = null)
    {
        int occupied = 0;
        for (int s = 0; s < CharacterFormat.RosterSlots; s++)
        {
            int off = roster + s * CharacterFormat.RecordSize;
            string? name = s < slots.Length ? slots[s] : null;
            var rec = MakeRecord(name ?? "Stale Bob", Attrs, 21, 25,
                personId: personIds?[s] ?? CharacterFormat.FirstCreatedPersonId + s);
            Put(buf, off, rec);
            if (name == null) buf[off] = 0; else occupied++;
        }
        order ??= Enumerable.Range(0, CharacterFormat.RosterSlots).Where(s => s < slots.Length && slots[s] != null).ToArray();
        int head = roster - PartyLayout.RosterOffset;   // the data group's base, relative to buf
        buf[head + PartyLayout.PartyCountOffset] = (byte)(count ?? order.Length);
        for (int k = 0; k < CharacterFormat.RosterSlots; k++)
            buf[head + PartyLayout.MarchingOrderOffset + k] = (byte)(k < order.Length ? order[k] : k);
        Put(buf, head + PartyLayout.PartyMoneyOffset, PartyLayout.EncodeMoney(money));
        if (pointers)
            for (int k = 0; k < order.Length; k++)
                WriteU16(buf, head + PartyLayout.MemberPointersOffset + 2 * k,
                    (ushort)(PartyLayout.RosterOffset + order[k] * CharacterFormat.RecordSize));
    }

    /// <summary>A 64 KB data group: the anchor, the first <paramref name="validators"/> validators, and a party.</summary>
    private static byte[] MakeDgroup(string?[] slots, int[]? order = null, long money = 175, int validators = 4,
        bool anchor = true, bool pointers = true, int[]? personIds = null, int? count = null)
    {
        var dg = new byte[0x10000];
        if (anchor) Put(dg, PartyLayout.Anchor.DgroupOffset, PartyLayout.Anchor.Bytes);
        for (int v = 0; v < validators; v++) Put(dg, PartyLayout.Validators[v].DgroupOffset, PartyLayout.Validators[v].Bytes);
        PutParty(dg, PartyLayout.RosterOffset, slots, order, money, pointers, personIds, count);
        return dg;
    }

    /// <summary>A 3 MiB guest region at <see cref="GuestBase"/> with <paramref name="dgroup"/> copied in at <paramref name="at"/>.</summary>
    private static byte[] MakeGuest(byte[] dgroup, int at)
    {
        var guest = new byte[3 << 20];
        Put(guest, at, dgroup);
        return guest;
    }

    private const ulong GuestBase = 0x2000_0000;
    private const int LiveAt = 0x18_0000;   // where the live data group sits in the synthetic guest

    /// <summary>A save-file image (0x3A-byte header + roster), as a copy of DISK1 in some buffer would look.</summary>
    private static byte[] MakeSaveImage(string?[] slots, long money = 90)
    {
        var block = new byte[PartyLayout.SaveBlockLength];
        // PutParty addresses the header relative to the data group; shift so the block starts at 0.
        var dg = new byte[0x10000];
        PutParty(dg, PartyLayout.RosterOffset, slots, money: money, pointers: false);
        Array.Copy(dg, PartyLayout.SaveBlockOffset, block, 0, block.Length);
        return block;
    }

    /// <summary>The "Store a member" list: a count word, then up to three packed records, no save header.</summary>
    private static byte[] MakeStoreList(params string[] names)
    {
        var buf = new byte[0x20 + 3 * CharacterFormat.RecordSize];
        WriteU16(buf, 0x1E, (ushort)names.Length);
        for (int i = 0; i < names.Length; i++)
            Put(buf, 0x20 + i * CharacterFormat.RecordSize, MakeRecord(names[i], Attrs, 21, 25, personId: 60 + i));
        return buf;
    }

    private static string Names(LocatedParty? p) => p == null ? "(none)" : string.Join(",", p.Members.Select(m => m.Record.Name));

    // --- tests: the data-group layout ------------------------------------------
    private static void TestPartyLayout()
    {
        Console.WriteLine("PartyLayout (KEH.EXE data group)");
        // The save file is a verbatim image of DS:0xBEEA..+0xEC0 (load 0x01E3, save 0x882D).
        Check(PartyLayout.DgroupParagraph == 0x1124 && PartyLayout.DgroupImageOffset == 0x11240, "DGROUP = image paragraph 0x1124 (KEH 0xE692)");
        Check(PartyLayout.SaveBlockOffset == 0xBEEA && PartyLayout.SaveBlockLength == 0xEC0, "Save block DS:0xBEEA, 0xEC0 bytes");
        Check(PartyLayout.SaveBlockLength == 3776, "Save block is DISK1's 3,776 bytes");
        Check(PartyLayout.PartyMoneyOffset == 0xBEF8 && PartyLayout.PartyMoneyOffset - PartyLayout.SaveBlockOffset == 0x0E,
            "Party money DS:0xBEF8 = save block +0x0E");
        Check(PartyLayout.PartyCountOffset == 0xBF1B && PartyLayout.PartyCountOffset - PartyLayout.SaveBlockOffset == 0x31,
            "Party count DS:0xBF1B = save block +0x31");
        Check(PartyLayout.MarchingOrderOffset == 0xBF1C && PartyLayout.MarchingOrderOffset - PartyLayout.SaveBlockOffset == 0x32,
            "Marching order DS:0xBF1C = save block +0x32");
        Check(PartyLayout.RosterOffset == 0xBF24 && PartyLayout.RosterOffset - PartyLayout.SaveBlockOffset == 0x3A,
            "Roster DS:0xBF24 = save block +0x3A (DISK1 file offset 0x3A)");
        Check(PartyLayout.RosterOffset + CharacterFormat.RosterBytes == PartyLayout.PersonFlagsOffset
              && PartyLayout.PersonFlagsOffset == 0xC5A0, "Person flags follow the roster at DS:0xC5A0");
        Check(PartyLayout.BssStart <= PartyLayout.SaveBlockOffset
              && PartyLayout.SaveBlockOffset + PartyLayout.SaveBlockLength <= PartyLayout.BssEnd, "Save block lies in the BSS");
        Check(PartyLayout.MemberPointersOffset == 0xDAE8 && PartyLayout.MemberPointersOffset >= PartyLayout.SaveBlockOffset + PartyLayout.SaveBlockLength
              && PartyLayout.MemberPointersOffset + 10 <= PartyLayout.BssEnd, "Member pointers DS:0xDAE8: BSS, outside the save block");
        Check(PartyLayout.PartyStateLength == 0x6A8, "Party state re-read is money..end of roster (0x6A8 bytes)");
        Check(PartyLayout.MaxPartyMoney == 0xF423F, "Money ceiling 999,999 (KEH 0x9665 clamps to 0xF423F)");
        Check(PartyLayout.NewGameMoney == 100, "A new game starts with $100 (FOD 0x0298)");

        var all = PartyLayout.Validators.Prepend(PartyLayout.Anchor).ToArray();
        Check(PartyLayout.Anchor.DgroupOffset == 0xB97F && PartyLayout.Validators.Length == 4 && PartyLayout.MinValidators == 2,
            "Anchor at DS:0xB97F, four validators, two required");
        Check(all.All(l => l.DgroupOffset + l.Bytes.Length <= PartyLayout.BssStart), "Every literal lies in the initialized data");
        Check(all.All(l => l.Bytes[^1] == 0 && l.Bytes.Length >= 11), "Every literal is NUL-terminated and at least 11 bytes");
        bool overlap = false;
        for (int i = 0; i < all.Length; i++)
            for (int j = i + 1; j < all.Length; j++)
                if (all[i].DgroupOffset < all[j].DgroupOffset + all[j].Bytes.Length && all[j].DgroupOffset < all[i].DgroupOffset + all[i].Bytes.Length)
                    overlap = true;
        Check(!overlap, "Literals do not overlap");

        // Empty slots: name byte 0, the rest stale (KEH 0x7110; storing writes the 0 at 0x1047D).
        var roster = new byte[CharacterFormat.RosterBytes];
        for (int s = 0; s < 5; s++) Put(roster, s * 332, MakeRecord("Somebody", Attrs, 21, 25));
        roster[1 * 332] = 0; roster[3 * 332] = 0;
        Check(PartyLayout.OccupiedSlots(roster).SequenceEqual(new[] { 0, 2, 4 }), "OccupiedSlots: name byte 0 is empty, stale bytes ignored, gaps allowed");
        var occ = PartyLayout.OccupiedSlots(roster);
        Check(PartyLayout.MarchingOrder(3, new byte[] { 4, 0, 2, 9, 9 }, occ)?.SequenceEqual(new[] { 4, 0, 2 }) == true, "MarchingOrder: a valid order");
        Check(PartyLayout.MarchingOrder(2, new byte[] { 4, 0, 2, 9, 9 }, occ) == null, "MarchingOrder: count disagrees with occupancy");
        Check(PartyLayout.MarchingOrder(3, new byte[] { 4, 4, 2, 0, 0 }, occ) == null, "MarchingOrder: duplicate slot");
        Check(PartyLayout.MarchingOrder(3, new byte[] { 4, 1, 2, 0, 0 }, occ) == null, "MarchingOrder: lists an empty slot");
        Check(PartyLayout.MarchingOrder(0, new byte[5], new List<int>()) == null, "MarchingOrder: count 0 (mid-reorder, KEH 0xD33D)");
        var ptrs = new byte[10];
        WriteU16(ptrs, 0, 0xBF24 + 4 * 332); WriteU16(ptrs, 2, 0xBF24); WriteU16(ptrs, 4, 0xBF24 + 2 * 332);
        Check(PartyLayout.PointersMatch(new[] { 4, 0, 2 }, ptrs), "PointersMatch: 0xBF24 + order[k] * 0x14C");
        Check(!PartyLayout.PointersMatch(new[] { 0, 4, 2 }, ptrs), "PointersMatch: a different order fails");
        Check(PartyLayout.EncodeMoney(-5).All(b => b == 0) && PartyLayout.ReadMoney(PartyLayout.EncodeMoney(2_000_000)) == 999_999,
            "Money clamps to 0..999,999");
        Check(PartyLayout.ReadMoney(PartyLayout.EncodeMoney(123_456)) == 123_456, "Money round-trips as uint32 LE");
    }

    // --- tests: the anchored locator --------------------------------------------
    private static void TestGameLocator()
    {
        Console.WriteLine("GameLocator (data group)");
        nuint live = (nuint)(GuestBase + LiveAt);

        // 1. Three members, as DISK1 has them.
        var src = new FakeMemorySource(MakeGuest(MakeDgroup(new[] { "Ojnab Bo", "Junior", "Ignatz Krebs", null, null },
            personIds: new[] { 250, 41, 40, 0, 0 }), LiveAt), (nuint)GuestBase);
        var r = GameLocator.Locate(src);
        var p = r.Party;
        Check(p != null && p.Method == LocateMethod.DataGroup, "3 members: found through the data group");
        Check(p!.Dgroup == live && p.RosterBase == live + 0xBF24 && p.PartyMoneyAddress == live + 0xBEF8, "DGROUP, roster and money addresses");
        Check(p.ValidatorsMatched == 4 && p.OrderConsistent && p.PointersConsistent && p.IsConfirmedLive, "4/4 validators; order and pointers agree");
        Check(Names(p) == "Ojnab Bo,Junior,Ignatz Krebs" && p.PartyMoney == 175, "Members in marching order; money 175");
        Check(!p.Members[0].Record.IsNpc && p.Members[1].Record.IsNpc && p.Members[2].Record.IsNpc, "Created vs NPC by person id");

        // 2. Five members: the fourth and fifth are found too.
        src = new FakeMemorySource(MakeGuest(MakeDgroup(new[] { "Ojnab Bob", "Junior", "Ignatz Krebs", "Gramps", "Doc Brewhoe" },
            personIds: new[] { 250, 41, 40, 17, 23 }), LiveAt), (nuint)GuestBase);
        p = GameLocator.Locate(src).Party;
        Check(p != null && p.Members.Count == 5, "5 members found (was capped at 3)");
        Check(p!.Members[3].Record.Name == "Gramps" && p.Members[4].Record.Name == "Doc Brewhoe"
              && p.Members[3].Slot == 3 && p.Members[4].Address == live + 0xBF24 + 4 * 332, "4th and 5th members: names, slots, addresses");
        Check(p.Members.Select(m => m.Position).SequenceEqual(new[] { 0, 1, 2, 3, 4 }), "Positions 1..5");

        // 3. A roster with gaps (members stored from slots 1 and 3) and a non-trivial marching order.
        src = new FakeMemorySource(MakeGuest(MakeDgroup(new[] { "Alpha", null, "Gamma", null, "Epsilon" }, order: new[] { 2, 0, 4 }), LiveAt), (nuint)GuestBase);
        p = GameLocator.Locate(src).Party;
        Check(p != null && Names(p) == "Gamma,Alpha,Epsilon", "Gapped roster: members in marching order");
        Check(p!.Members.Select(m => m.Slot).SequenceEqual(new[] { 2, 0, 4 }), "Gapped roster: slots kept");

        // 4. Data group present but no party (BSS still zero / title): reported, and no fallback.
        var guest = MakeGuest(MakeDgroup(new string?[] { null, null, null, null, null }, count: 0), LiveAt);
        Put(guest, 0x4_0000, MakeSaveImage(new[] { "Decoy One", "Decoy Two" }));
        r = GameLocator.Locate(new FakeMemorySource(guest, (nuint)GuestBase));
        Check(r.Party == null && r.DgroupWithoutParty == live, "Empty roster: 'data group found, no party'");
        Check(r.Message.Contains("no party"), "Empty roster: message says so");

        // 5. An implausible occupied slot (attribute 0): the data group is found but not believed.
        guest = MakeGuest(MakeDgroup(new[] { "Alpha", "Beta", null, null, null }), LiveAt);
        guest[LiveAt + 0xBF24 + 332 + CharacterFormat.OffAttributes] = 0;
        r = GameLocator.Locate(new FakeMemorySource(guest, (nuint)GuestBase));
        Check(r.Party == null && r.DgroupWithoutParty == live, "Implausible record: rejected, reported as found-but-not-plausible");

        // 6. Decoys at lower addresses: a save-file copy and the store list. The data group wins.
        guest = MakeGuest(MakeDgroup(new[] { "Live One", "Live Two", null, "Live Four", null }), LiveAt);
        Put(guest, 0x1000, MakeSaveImage(new[] { "Saved A", "Saved B", "Saved C", "Saved D", "Saved E" }));
        Put(guest, 0x8000, MakeStoreList("Stored 1", "Stored 2", "Stored 3"));
        p = GameLocator.Locate(new FakeMemorySource(guest, (nuint)GuestBase)).Party;
        Check(p != null && p.Method == LocateMethod.DataGroup && Names(p) == "Live One,Live Two,Live Four",
            "Save-file copy and store list ignored; the live roster is read");

        // 7. A lone anchor with no validators, lower in memory, is skipped.
        guest = MakeGuest(MakeDgroup(new[] { "Real" }), LiveAt);
        var lone = MakeDgroup(new[] { "Fake" }, validators: 0, pointers: false);
        Put(guest, 0x2_0000, lone);
        p = GameLocator.Locate(new FakeMemorySource(guest, (nuint)GuestBase)).Party;
        Check(p != null && p.Dgroup == live && Names(p) == "Real", "Lone anchor without validators skipped");
        var onlyLone = new byte[0x40000];
        Put(onlyLone, 0x1000, PartyLayout.Anchor.Bytes);
        r = GameLocator.Locate(new FakeMemorySource(onlyLone, (nuint)GuestBase));
        Check(r.Party == null && r.DgroupWithoutParty == 0 && r.Message.Contains("validators"), "Only a lone anchor: not found, and says why");

        // 8. Exactly MinValidators accepted; one fewer is not a data group (the fallback labels it).
        p = GameLocator.Locate(new FakeMemorySource(MakeGuest(MakeDgroup(new[] { "Two" }, validators: 2), LiveAt), (nuint)GuestBase)).Party;
        Check(p != null && p.Method == LocateMethod.DataGroup && p.ValidatorsMatched == 2, "Exactly 2 validators: accepted");
        p = GameLocator.Locate(new FakeMemorySource(MakeGuest(MakeDgroup(new[] { "One" }, validators: 1), LiveAt), (nuint)GuestBase)).Party;
        Check(p != null && p.Method == LocateMethod.StructuralLive && p.Dgroup == 0, "1 validator: not a data group; structural fallback, labelled");

        // 9. A stronger candidate beats a weaker one found first.
        guest = MakeGuest(MakeDgroup(new[] { "Strong" }), LiveAt);
        Put(guest, 0x2_0000, MakeDgroup(new[] { "Weak" }, validators: 2));
        p = GameLocator.Locate(new FakeMemorySource(guest, (nuint)GuestBase)).Party;
        Check(p != null && Names(p) == "Strong" && p.ValidatorsMatched == 4, "4/4 candidate preferred over an earlier 2/4");
        guest = MakeGuest(MakeDgroup(new string?[] { null, null, null, null, null }, count: 0), LiveAt);
        Put(guest, 0x2_0000, MakeDgroup(new[] { "Stale" }, validators: 2));
        r = GameLocator.Locate(new FakeMemorySource(guest, (nuint)GuestBase));
        Check(r.Party == null && r.DgroupWithoutParty == live, "A 4/4 data group with no party outranks a 2/4 copy that has one");

        // 10. The anchor straddling the 1 MiB chunk seam, at several split points.
        int seamOk = 0;
        int[] splits = { 1, 2, 17, 33, PartyLayout.Anchor.Bytes.Length - 1 };
        foreach (int split in splits)
        {
            int at = (1 << 20) - PartyLayout.Anchor.DgroupOffset - split;
            var sg = MakeGuest(MakeDgroup(new[] { "Seam" }), at);
            p = GameLocator.Locate(new FakeMemorySource(sg, (nuint)GuestBase)).Party;
            if (p != null && p.Method == LocateMethod.DataGroup && p.Dgroup == (nuint)(GuestBase + (ulong)at)) seamOk++;
        }
        Check(seamOk == splits.Length, "Anchor split across a 1 MiB chunk seam is found at every split");

        // 11. Two regions that touch, with the anchor across their boundary.
        var whole = MakeGuest(MakeDgroup(new[] { "Joined" }), 0x10_0000 - 0xB97F - 20);
        var lo = whole.AsSpan(0, 0x10_0000).ToArray();
        var hi = whole.AsSpan(0x10_0000).ToArray();
        p = GameLocator.Locate(new FakeMemorySource().Add((nuint)GuestBase, lo).Add((nuint)(GuestBase + 0x10_0000), hi)).Party;
        Check(p != null && Names(p) == "Joined", "Anchor across two touching regions is found");

        // 12. An unreadable page elsewhere in the region does not hide the data group.
        var pg = MakeGuest(MakeDgroup(new[] { "Salvaged" }), LiveAt);
        p = GameLocator.Locate(new FakeMemorySource(pg, (nuint)GuestBase).Poison((nuint)(GuestBase + 0x8_0000))).Party;
        Check(p != null && Names(p) == "Salvaged", "Unreadable page salvaged around");

        // 13. No underflow near address zero.
        var low = new byte[0x2000];
        Put(low, 0x10, PartyLayout.Anchor.Bytes);
        r = GameLocator.Locate(new FakeMemorySource(low, 0));
        Check(r.Party == null, "Anchor too near address 0 for its offset: skipped, no underflow");
    }

    // --- tests: the structural fallback ------------------------------------------
    private static void TestStructuralFallback()
    {
        Console.WriteLine("PartyLocator (structural fallback)");
        // No anchors anywhere: a live party state (header + member pointers) higher up, a save-file
        // copy and the store list lower down.
        var guest = MakeGuest(MakeDgroup(new[] { "Live One", null, "Live Three" }, anchor: false, validators: 0), LiveAt);
        Put(guest, 0x1000, MakeSaveImage(new[] { "Saved A", "Saved B", "Saved C", "Saved D" }));
        Put(guest, 0x8000, MakeStoreList("Stored 1", "Stored 2", "Stored 3"));
        var r = GameLocator.Locate(new FakeMemorySource(guest, (nuint)GuestBase));
        var p = r.Party;
        Check(p != null && p.Method == LocateMethod.StructuralLive && Names(p) == "Live One,Live Three",
            "Fallback prefers the live roster (pointer table agrees) over a larger save-file copy");
        Check(r.Message.StartsWith("Structural fallback") && p!.Dgroup == 0 && p.RosterBase == (nuint)(GuestBase + LiveAt + 0xBF24),
            "Fallback is labelled and has the live roster address");

        guest = new byte[0x40000];
        Put(guest, 0x1000, MakeSaveImage(new[] { "Saved A", "Saved B", "Saved C", "Saved D" }));
        Put(guest, 0x8000, MakeStoreList("Stored 1", "Stored 2", "Stored 3"));
        p = PartyLocator.Find(new FakeMemorySource(guest, (nuint)GuestBase));
        Check(p != null && p.Method == LocateMethod.StructuralSaveImage && p.Members.Count == 4 && !p.IsConfirmedLive,
            "Only a save-file copy: found, labelled as a possible copy");
        Check(p!.Evidence.Contains("copy of a save file"), "Save-image evidence warns that edits may change nothing");

        guest = new byte[0x40000];
        Put(guest, 0x8000, MakeStoreList("Stored 1", "Stored 2", "Stored 3"));
        Check(PartyLocator.Find(new FakeMemorySource(guest, (nuint)GuestBase)) == null, "The store list alone (no save header) is not a party");

        // Slot 0 empty: the scan must still anchor on a later slot.
        guest = MakeGuest(MakeDgroup(new[] { null, "Beta", null, "Delta", null }, order: new[] { 3, 1 }, anchor: false, validators: 0), LiveAt);
        p = PartyLocator.Find(new FakeMemorySource(guest, (nuint)GuestBase));
        Check(p != null && Names(p) == "Delta,Beta" && p.Members[0].Slot == 3, "Fallback finds a roster whose slot 0 is empty");

        guest = MakeGuest(MakeDgroup(new[] { "A1", "B2", "C3", "D4", "E5" }, anchor: false, validators: 0), LiveAt);
        p = PartyLocator.Find(new FakeMemorySource(guest, (nuint)GuestBase));
        Check(p != null && p.Members.Count == 5 && p.Method == LocateMethod.StructuralLive, "Fallback finds all five members");

        // A header that disagrees with the roster (count 2 for 3 occupied slots) is rejected.
        guest = new byte[0x40000];
        var img = MakeSaveImage(new[] { "X1", "X2", "X3" });
        img[0x31] = 2;
        Put(guest, 0x1000, img);
        Check(PartyLocator.Find(new FakeMemorySource(guest, (nuint)GuestBase)) == null, "Header count disagreeing with the roster: rejected");
    }

    private static void TestLocatorEmptyMemory()
    {
        Console.WriteLine("Locators on empty memory");
        var src = new FakeMemorySource(new byte[1024]);
        Check(PartyLocator.Find(src) == null, "Fallback: nothing in empty memory");
        var r = GameLocator.Locate(src);
        Check(r.Party == null && r.DgroupWithoutParty == 0 && r.Message.Contains("not found"), "GameLocator: nothing found, says so");
    }

    private static void TestLocatorCancellation()
    {
        Console.WriteLine("Locator cancellation");
        var src = new FakeMemorySource(MakeGuest(MakeDgroup(new[] { "Alice", "Bob", "Carol" }), LiveAt), (nuint)GuestBase);
        var cts = new CancellationTokenSource();
        cts.Cancel();
        bool threw = false;
        try { _ = GameLocator.Locate(src, cts.Token); } catch (OperationCanceledException) { threw = true; }
        Check(threw, "GameLocator honours cancellation");
        threw = false;
        try { _ = PartyLocator.Find(src, cts.Token); } catch (OperationCanceledException) { threw = true; }
        Check(threw, "PartyLocator honours cancellation");
    }

    // --- tests: re-validation before writes, and membership refresh -------------
    private static void TestWriteGuardsAndRefresh()
    {
        Console.WriteLine("Write guards and refresh");
        int dg = LiveAt;
        int roster = dg + PartyLayout.RosterOffset;
        var guest = MakeGuest(MakeDgroup(new[] { "Ojnab Bob", "Junior", "Ignatz Krebs", null, null },
            personIds: new[] { 250, 41, 40, 0, 0 }), dg);
        var src = new FakeMemorySource(guest, (nuint)GuestBase);
        var party = GameLocator.Locate(src).Party!;
        var junior = party.Members[1];

        Check(GameLocator.StillValid(src, party) && GameLocator.CanWriteMember(src, party, junior), "Fresh locate: writes allowed");
        guest[roster + 332] = 0;
        Check(!GameLocator.CanWriteMember(src, party, junior), "Member stored (name byte 0): write refused");
        guest[roster + 332] = (byte)'J';
        guest[roster + 332 + CharacterFormat.OffPersonId] = 77;
        Check(!GameLocator.CanWriteMember(src, party, junior), "Different person now in the slot: write refused");
        guest[roster + 332 + CharacterFormat.OffPersonId] = 41;
        Check(GameLocator.CanWriteMember(src, party, junior), "Same person back: write allowed again");
        guest[dg + PartyLayout.Anchor.DgroupOffset + 5] ^= 0xFF;
        Check(!GameLocator.StillValid(src, party) && !GameLocator.CanWriteMember(src, party, junior), "Anchor changed (game gone): every write refused");
        guest[dg + PartyLayout.Anchor.DgroupOffset + 5] ^= 0xFF;
        Check(GameLocator.StillValid(src, party), "Anchor restored: valid again");

        // Recruit a fourth and fifth member the way the game does (first free slot, order, count, pointer).
        var snap = GameLocator.ReadSnapshot(src, party)!;
        string before = snap.MembershipKey;
        Check(before == "0:250,1:41,2:40" && snap.Money == 175 && snap.Count == 3, "Snapshot: membership key, money, count");
        Put(guest, roster + 3 * 332, MakeRecord("Gramps", Attrs, 30, 30, personId: 17));
        Put(guest, roster + 4 * 332, MakeRecord("Doc Brewhoe", Attrs, 30, 30, personId: 23));
        guest[dg + PartyLayout.PartyCountOffset] = 5;
        guest[dg + PartyLayout.MarchingOrderOffset + 3] = 3;
        guest[dg + PartyLayout.MarchingOrderOffset + 4] = 4;
        WriteU16(guest, dg + PartyLayout.MemberPointersOffset + 6, 0xBF24 + 3 * 332);
        WriteU16(guest, dg + PartyLayout.MemberPointersOffset + 8, 0xBF24 + 4 * 332);
        snap = GameLocator.ReadSnapshot(src, party)!;
        Check(snap.MembershipKey != before, "Recruiting changes the membership key");
        var again = GameLocator.Refresh(src, party);
        Check(again != null && again.Members.Count == 5 && again.Members[4].Record.Name == "Doc Brewhoe" && again.PointersConsistent,
            "Refresh (no sweep) picks up the fourth and fifth members");

        // Store Junior (slot 1) the way the game does: name byte 0, count down, order shifted (0x1045A).
        guest[roster + 332] = 0;
        guest[dg + PartyLayout.PartyCountOffset] = 4;
        byte[] order = { 0, 2, 3, 4, 4 };
        Put(guest, dg + PartyLayout.MarchingOrderOffset, order);
        again = GameLocator.Refresh(src, party);
        Check(again != null && Names(again) == "Ojnab Bob,Ignatz Krebs,Gramps,Doc Brewhoe"
              && again.Members.Select(m => m.Slot).SequenceEqual(new[] { 0, 2, 3, 4 }), "Refresh after storing a member: slot 1 gone, the rest keep their slots");

        // The reorder command zeroes the count while the player picks (0xD33D): order unknown, members still listed.
        guest[dg + PartyLayout.PartyCountOffset] = 0;
        again = GameLocator.Refresh(src, party);
        Check(again != null && again.Members.Count == 4 && !again.OrderConsistent && again.Members.All(m => m.Position == -1),
            "Mid-reorder (count 0): members still listed by slot, positions unknown");

        // A structural locate's guard is its header.
        var sguest = MakeGuest(MakeDgroup(new[] { "S1", "S2" }, anchor: false, validators: 0), dg);
        var ssrc = new FakeMemorySource(sguest, (nuint)GuestBase);
        var sp = GameLocator.Locate(ssrc).Party!;
        Check(sp.Method == LocateMethod.StructuralLive && GameLocator.StillValid(ssrc, sp), "Structural locate: valid while its header agrees");
        sguest[dg + PartyLayout.PartyCountOffset] = 4;
        Check(!GameLocator.StillValid(ssrc, sp) && !GameLocator.CanWriteMember(ssrc, sp, sp.Members[0]), "Structural locate: header disagrees, writes refused");
    }
}
