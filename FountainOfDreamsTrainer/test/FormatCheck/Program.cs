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
        TestLocator();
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
        long xp = 0, long nextLvlXp = 1500, int sex = 1)
    {
        var buf = new byte[CharacterFormat.RecordSize];
        var nameBytes = System.Text.Encoding.ASCII.GetBytes(name);
        Array.Copy(nameBytes, 0, buf, CharacterFormat.OffName, Math.Min(nameBytes.Length, CharacterFormat.NameFieldLength - 1));
        WriteU32(buf, CharacterFormat.OffCash, (uint)cash);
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
        Check(CharacterFormat.MaxSlots == 3, "MaxSlots == 3");
        Check(CharacterFormat.OffName == 0x00, "OffName == 0x00");
        Check(CharacterFormat.OffCash == 0x14, "OffCash == 0x14");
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

        // The game's roster is 5 slots (KEH.EXE 0x70F2: cmp i,5); the locator scans 3.
        Check(CharacterFormat.RosterSlots == 5, "RosterSlots == 5 (party of up to 5)");
        Check(CharacterFormat.MaxSlots == 3, "Locator window MaxSlots == 3");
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
            rank: 5, profession: 1, cash: 1234, itemCount: 0, xp: 5000, nextLvlXp: 200_000);
        buf[CharacterFormat.OffSkills + 20] = 3;   // Brawling
        var rec = new CharacterRecord(buf);

        Check(rec.Name == "TestChar", "Name round-trip");
        Check(rec.GetAttribute(0) == 15, "ST round-trip");
        Check(rec.GetAttribute(6) == 17, "LK round-trip");
        Check(rec.Cash == 1234, "Cash round-trip");
        Check(rec.Con == 20, "Con round-trip");
        Check(rec.MaxCon == 25, "MaxCon round-trip");
        Check(rec.Rank == 5, "Rank round-trip");
        Check(rec.Sex == 1, "Sex round-trip");
        Check(rec.Profession == 1, "Profession round-trip");
        Check(rec.ItemCount == 0, "ItemCount round-trip");
        Check(rec.GetSkill(20) == 3, "Skill byte round-trip (Brawling)");
        Check(rec.Experience == 5000, "Experience round-trip");
        Check(rec.NextLevelXp == 200_000, "NextLevelXp round-trip (uint32, past 65535)");

        // Write back
        rec.Cash = 99999;
        Check(rec.Cash == 99999, "Cash write");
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

        var party = PartyLocator.Find(new FakeMemorySource(d));
        Check(party != null && party.Members.Count == 3 && party.Members[2].Record.Name == "Ignatz Krebs",
            "PartyLocator finds the three DISK1 characters");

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

    // --- fake memory source for locator tests --------------------------------
    private sealed class FakeMemorySource : IMemorySource
    {
        private readonly byte[] _data;
        private readonly nuint _base;

        public FakeMemorySource(byte[] data, nuint baseAddr = 0x10000)
        {
            _data = data;
            _base = baseAddr;
        }

        public IEnumerable<MemoryRegion> EnumerateRegions()
        {
            yield return new MemoryRegion(_base, (nuint)_data.Length);
        }

        public int Read(nuint address, byte[] buffer, int count)
        {
            long off = (long)address - (long)_base;
            if (off < 0 || off >= _data.Length) return 0;
            int n = Math.Min(count, _data.Length - (int)off);
            Array.Copy(_data, (int)off, buffer, 0, n);
            return n;
        }

        public byte[] Read(nuint address, int count)
        {
            long off = (long)address - (long)_base;
            if (off < 0 || off >= _data.Length) return Array.Empty<byte>();
            int n = Math.Min(count, _data.Length - (int)off);
            var result = new byte[n];
            Array.Copy(_data, (int)off, result, 0, n);
            return result;
        }
    }

    private static byte[] MakeRoster(params string[] names)
    {
        var roster = new byte[CharacterFormat.MaxSlots * CharacterFormat.RecordSize];
        var attrs = new[] { 11, 16, 11, 11, 16, 11, 11 };
        for (int i = 0; i < names.Length; i++)
        {
            var rec = MakeRecord(names[i], attrs, 21, 25);
            Array.Copy(rec, 0, roster, i * CharacterFormat.RecordSize, CharacterFormat.RecordSize);
        }
        return roster;
    }

    private static void TestLocator()
    {
        Console.WriteLine("PartyLocator");
        var roster = MakeRoster("Alice", "Bob", "Carol");
        var src = new FakeMemorySource(roster);

        var party = PartyLocator.Find(src);
        Check(party != null, "Party found");
        Check(party!.Members.Count == 3, "3 members found");
        Check(party.Members[0].Record.Name == "Alice", "Member 0 name == Alice");
        Check(party.Members[1].Record.Name == "Bob", "Member 1 name == Bob");
        Check(party.Members[2].Record.Name == "Carol", "Member 2 name == Carol");

        // Partial roster (1 character, 2 empty slots)
        var roster2 = MakeRoster("Solo");
        var src2 = new FakeMemorySource(roster2);
        var party2 = PartyLocator.Find(src2);
        Check(party2 != null, "Solo party found");
        Check(party2!.Members.Count == 1, "Solo party has 1 member");
        Check(party2.Members[0].Record.Name == "Solo", "Solo member name == Solo");
    }

    private static void TestLocatorEmptyMemory()
    {
        Console.WriteLine("PartyLocator empty memory");
        var empty = new byte[1024];
        var src = new FakeMemorySource(empty);
        var party = PartyLocator.Find(src);
        Check(party == null, "No party in empty memory");
    }

    private static void TestLocatorCancellation()
    {
        Console.WriteLine("PartyLocator cancellation");
        var roster = MakeRoster("Alice", "Bob", "Carol");
        var src = new FakeMemorySource(roster);
        var cts = new CancellationTokenSource();
        cts.Cancel();
        try
        {
            _ = PartyLocator.Find(src, cts.Token);
            Check(false, "Cancellation should throw");
        }
        catch (OperationCanceledException)
        {
            Check(true, "Cancellation honoured");
        }
    }
}
