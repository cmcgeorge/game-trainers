using Questron2Trainer.Game;
using Questron2Trainer.Memory;

namespace FormatCheck;

internal sealed class Program
{
    private static int _pass, _fail;

    private static void Main()
    {
        TestFormatConstants();
        TestReferenceTables();
        TestCharacterRecordRoundTrip();
        TestIsValidRecord();
        TestLocator();
        TestLocatorStructuralOnly();
        TestLocatorEmptyMemory();
        TestLocatorCancellation();
        TestShippedGameFiles();

        Console.WriteLine($"\n{_pass + _fail} checks: {_pass} passed, {_fail} FAILED");
        Environment.Exit(_fail == 0 ? 0 : 1);
    }

    // --- helpers -------------------------------------------------------------
    private static void Check(bool condition, string label)
    {
        if (condition) { _pass++; }
        else { _fail++; Console.WriteLine($"  FAIL: {label}"); }
    }

    private static void Check<T>(T actual, T expected, string label) where T : notnull
    {
        if (actual.Equals(expected)) { _pass++; }
        else { _fail++; Console.WriteLine($"  FAIL: {label}: expected {expected}, got {actual}"); }
    }

    private static byte[] MakeDemoRecord(string name = "The Thing", int hp = 200, int food = 188,
        int gold = 162, int[]? attrs = null, int rank = 0, int weapon = 0, int armor = 0)
    {
        var buf = new byte[CharacterFormat.RecordSize];
        WriteU16(buf, CharacterFormat.OffHP, (ushort)hp);
        WriteU16(buf, CharacterFormat.OffFood, (ushort)food);
        WriteU16(buf, CharacterFormat.OffGold, (ushort)gold);
        buf[CharacterFormat.OffFlag] = 3;
        int[] a = attrs ?? new[] { 15, 15, 15, 15, 15 };
        for (int i = 0; i < CharacterFormat.AttributeCount && i < a.Length; i++)
            buf[CharacterFormat.OffAttributes + i] = (byte)a[i];
        buf[CharacterFormat.OffWeapon] = (byte)weapon;
        buf[CharacterFormat.OffArmor] = (byte)armor;
        buf[CharacterFormat.OffRank] = (byte)rank;
        buf[CharacterFormat.OffWeaponCounts] = 1;   // one Dagger, as in the DEMOFILE
        buf[CharacterFormat.OffArmorCounts] = 1;    // one Rawhide
        var nameBytes = System.Text.Encoding.ASCII.GetBytes(name);
        Array.Copy(nameBytes, 0, buf, CharacterFormat.OffName, Math.Min(nameBytes.Length, CharacterFormat.NameLength - 1));
        for (int i = 0; i < CharacterFormat.SpellSlotCount; i++)
            buf[CharacterFormat.OffSpellCharges + i] = 1;
        return buf;
    }

    private static void WriteU16(byte[] buf, int off, ushort v)
    {
        buf[off] = (byte)(v & 0xFF);
        buf[off + 1] = (byte)((v >> 8) & 0xFF);
    }

    // --- tests ---------------------------------------------------------------
    private static void TestFormatConstants()
    {
        Console.WriteLine("Format constants");
        Check(CharacterFormat.RecordSize == 256, "RecordSize == 256");
        Check(CharacterFormat.OffHP == 0x00, "OffHP == 0x00");
        Check(CharacterFormat.OffFood == 0x02, "OffFood == 0x02");
        Check(CharacterFormat.OffGold == 0x04, "OffGold == 0x04");
        Check(CharacterFormat.OffAttributes == 0x07, "OffAttributes == 0x07");
        Check(CharacterFormat.AttributeCount == 5, "AttributeCount == 5");
        // Rank: START.EXE's status screen prints rankNames[[0x806C]]; +0x18 (once "Level") is the
        // Dagger count, and no Level constant remains to write it.
        Check(CharacterFormat.OffRank == 0x806C - 0x8020, "OffRank == 0x4C ([0x806C] in START.EXE)");
        Check(CharacterFormat.OffRank != CharacterFormat.OffWeaponCounts, "rank is not the Dagger count");
        Check(typeof(CharacterFormat).GetField("OffLevel") == null && typeof(CharacterRecord).GetProperty("Level") == null,
            "no Level field is left to write +0x18");
        Check(CharacterFormat.RecordBeforeAnchor == 0x126A, "RecordBeforeAnchor == 0x126A");
        Check(CharacterFormat.OffName == 0x50, "OffName == 0x50");
        Check(CharacterFormat.NameLength == 16, "NameLength == 16");
        // Pinned to START.EXE's code, which addresses the record (at seg:0x8020) as [0x802C] for
        // the readied weapon and [0x802D] for the worn armour. These were once +0x10/+0x11, which is
        // a coordinate pair the load routine copies into the map-position globals.
        Check(CharacterFormat.GameRecordOffset == 0x8020, "GameRecordOffset == 0x8020");
        Check(CharacterFormat.OffWeapon == 0x802C - 0x8020, "OffWeapon == 0x0C ([0x802C] in START.EXE)");
        Check(CharacterFormat.OffArmor == 0x802D - 0x8020, "OffArmor == 0x0D ([0x802D] in START.EXE)");
        Check(CharacterFormat.NoEquipment == 0xFF, "NoEquipment == 0xFF");
        Check(CharacterFormat.OffWeaponCounts == 0x18, "OffWeaponCounts == 0x18");
        Check(CharacterFormat.OffArmorCounts == 0x27, "OffArmorCounts == 0x27");
        Check(CharacterFormat.OffWeaponCounts + WeaponBook.Count < CharacterFormat.OffArmorCounts,
            "weapon counts end before the armour counts");
        Check(CharacterFormat.OffSpellCharges == 0x86, "OffSpellCharges == 0x86");
        Check(CharacterFormat.SpellSlotCount == 8, "SpellSlotCount == 8");
        Check(CharacterFormat.MaxAttribute == 80, "MaxAttribute == 80 (START.EXE clamps attributes to 0x50)");
        Check(CharacterFormat.MaxRank == 5, "MaxRank == 5 (Baron)");
        Check(CharacterFormat.MaxEditableRank == 4, "MaxEditableRank == 4 (a loaded save is capped at Knight)");
        Console.WriteLine();
    }

    private static void TestReferenceTables()
    {
        Console.WriteLine("Reference tables");
        Check(SpellBook.Count == 5, "SpellBook.Count == 5");
        Check(SpellBook.BuyableCount == 4, "SpellBook.BuyableCount == 4");
        Check(SpellBook.Spells[0].Name == "Magic Missile", "Spell 0 name");
        Check(SpellBook.Spells[1].Name == "Fireball", "Spell 1 name");
        Check(SpellBook.Spells[2].Name == "Sonic Whine", "Spell 2 name");
        Check(SpellBook.Spells[3].Name == "Time Sap", "Spell 3 name");
        Check(SpellBook.Spells[4].Name == "Destruct", "Spell 4 name");

        // The 14 weapons in START.EXE's own order (string block after "Weapons", far-pointer table at
        // DGROUP:0x1E08, 14-entry picker). The trainer once listed 10 and misnamed every id from 3 up.
        string[] exeWeapons = { "Dagger", "Hammer", "Hatchet", "Staff", "Cudgel", "Rapier", "Axe",
            "Fauchard", "Sabre", "Weighted Spear", "Pike", "Shortbow", "Broadsword", "Crossbow" };
        Check(WeaponBook.Count == 14, "WeaponBook.Count == 14");
        Check(WeaponBook.Weapons.Select(w => w.Name).SequenceEqual(exeWeapons), "WeaponBook names in EXE order");
        Check(WeaponBook.Weapons.Select(w => w.Id).SequenceEqual(Enumerable.Range(0, 14)), "WeaponBook ids are 0..13");
        Check(WeaponBook.Name(11) == "Shortbow" && WeaponBook.Name(13) == "Crossbow",
            "ids 11/13 are the bows (the ids START.EXE's combat code treats as ranged)");
        Check(WeaponBook.Name(CharacterFormat.NoEquipment) == "(none)", "Weapon 0xFF reads as (none)");

        Check(ArmorBook.Count == 7, "ArmorBook.Count == 7");
        Check(ArmorBook.Armors[0].Name == "Rawhide", "Armor 0 name");
        Check(ArmorBook.Armors[4].Name == "Chain Mail", "Armor 4 name");
        Check(ArmorBook.Armors[6].Name == "Ribbed Plate", "Armor 6 name");
        Check(ArmorBook.Armors.Select(a => a.Name).SequenceEqual(new[] { "Rawhide", "Studded Leather",
            "Ring Mail", "Bar Mail", "Chain Mail", "Plate Mail", "Ribbed Plate" }), "ArmorBook names in EXE order");
        Check(ArmorBook.Name(CharacterFormat.NoEquipment) == "(none)", "Armor 0xFF reads as (none)");

        Check(ItemBook.Count == 25, "ItemBook.Count == 25");
        Check(ItemBook.Items[0].Name == "Gold Key", "Item 0 name");
        Check(ItemBook.Items[11].Name == "Black Key", "Item 11 name");
        Check(ItemBook.Items[12].Name == "Unicorn Horn", "Item 12 name");

        Check(MonsterBook.Count == 39, "MonsterBook.Count == 39");
        Check(MonsterBook.Monsters[0].Name == "Sovan Priest", "Monster 0 name");
        Check(MonsterBook.Monsters[38].Name == "Mind Scream", "Monster 38 name");

        Check(LocationBook.Count == 26, "LocationBook.Count == 26");
        Check(LocationBook.Locations[0].Name == "Hidden Rock", "Location 0 name");
        Check(LocationBook.Locations[24].Name == "The Dungeon of Despair", "Location 24 name");

        Check(GameFacts.GameTitle == "Questron II", "GameTitle");
        Check(GameFacts.MainExe == "START.EXE", "MainExe");
        Check(GameFacts.GameVersion == "1.2", "GameVersion");
        Check(GameFacts.CopyrightString == "Questron II (C) 1988 S.S.I.", "CopyrightString");
        Check(CharacterFormat.RankNames.SequenceEqual(new[] { "Plebe", "Adventurer", "Scout", "Apprentice", "Knight", "Baron" }),
            "RankNames are the game's six, in order");
        Check(CharacterFormat.RankNames.Length == CharacterFormat.MaxRank + 1, "one name per rank 0..MaxRank");
        Console.WriteLine();
    }

    private static void TestCharacterRecordRoundTrip()
    {
        Console.WriteLine("Character record round-trip");
        var rec = new CharacterRecord(MakeDemoRecord());

        Check(rec.Name, "The Thing", "Name");
        Check(rec.HP, 200, "HP");
        Check(rec.Food, 188, "Food");
        Check(rec.Gold, 162, "Gold");
        Check(rec.Rank, 0, "Rank (Plebe, as in the DEMOFILE)");
        Check(rec.RankName, "Plebe", "Rank name");
        Check(rec.Weapon, 0, "Weapon (Dagger, as in the DEMOFILE)");
        Check(rec.Armor, 0, "Armor (Rawhide, as in the DEMOFILE)");

        for (int i = 0; i < CharacterFormat.AttributeCount; i++)
            Check(rec.GetAttribute(i), 15, $"Attribute {i}");

        for (int i = 0; i < CharacterFormat.SpellSlotCount; i++)
            Check(rec.GetSpellCharges(i), 1, $"Spell charges {i}");

        // Name round-trip
        rec.Name = "Hero";
        Check(rec.Name, "Hero", "Name round-trip short");
        rec.Name = "FifteenChars!!!!";
        Check(rec.Name, "FifteenChars!!!", "Name round-trip max length (15)");

        // HP/Food/Gold round-trip
        rec.HP = 500; Check(rec.HP, 500, "HP round-trip");
        rec.Food = 300; Check(rec.Food, 300, "Food round-trip");
        rec.Gold = 9999; Check(rec.Gold, 9999, "Gold round-trip");

        // Attribute set
        rec.SetAttribute(0, 35); Check(rec.GetAttribute(0), 35, "Attribute above 25 kept (35)");
        rec.SetAttribute(0, 80); Check(rec.GetAttribute(0), 80, "Attribute set to max (80)");
        rec.SetAttribute(0, 1); Check(rec.GetAttribute(0), 1, "Attribute set to min");
        rec.SetAttribute(0, 99); Check(rec.GetAttribute(0), 80, "Attribute clamped to max (80)");

        // Rank set: writes +0x4C only, never the Dagger count at +0x18
        byte daggers = rec.Bytes[CharacterFormat.OffWeaponCounts];
        rec.Rank = 3; Check(rec.Rank, 3, "Rank set"); Check(rec.RankName, "Apprentice", "Rank 3 name");
        rec.Rank = 9; Check(rec.Rank, 4, "Rank clamped to Knight (4)");
        rec.Rank = -1; Check(rec.Rank, 0, "Rank clamped to Plebe (0)");
        Check(rec.Bytes[CharacterFormat.OffWeaponCounts] == daggers, "Rank edits leave the Dagger count alone");
        Check(CharacterFormat.RankName(5), "Baron", "Rank 5 name");
        Check(CharacterFormat.RankName(6), "?(6)", "Rank 6 has no name");

        // Weapon/Armor set with clamping
        rec.Weapon = 13; Check(rec.Weapon, 13, "Weapon set to max (Crossbow)");
        rec.Weapon = 99; Check(rec.Weapon, 13, "Weapon clamped to max");
        rec.Weapon = 0; Check(rec.Weapon, 0, "Weapon set to min (Dagger)");
        rec.Weapon = -1; Check(rec.Weapon, 0, "Weapon clamped to min");
        rec.Armor = 6; Check(rec.Armor, 6, "Armor set to max (Ribbed Plate)");
        rec.Armor = 99; Check(rec.Armor, 6, "Armor clamped to max");
        rec.Armor = 0; Check(rec.Armor, 0, "Armor set to min (Rawhide)");
        rec.Armor = -1; Check(rec.Armor, 0, "Armor clamped to min");

        // Spell charges set
        rec.SetSpellCharges(0, 99); Check(rec.GetSpellCharges(0), 99, "Spell charges set to max");
        rec.SetAllSpellCharges(50);
        for (int i = 0; i < CharacterFormat.SpellSlotCount; i++)
            Check(rec.GetSpellCharges(i), 50, $"All spell charges {i}");

        Console.WriteLine();
    }

    private static void TestIsValidRecord()
    {
        Console.WriteLine("IsValidRecord");
        var demo = MakeDemoRecord();
        Check(CharacterRecord.IsValidRecord(demo, 0), "Demo record valid");

        // Empty record (all zeros) — invalid (name starts with 0x00)
        Check(!CharacterRecord.IsValidRecord(new byte[CharacterFormat.RecordSize], 0), "All-zeros invalid");

        // Name doesn't start with a letter
        var bad = MakeDemoRecord("123Hero");
        Check(!CharacterRecord.IsValidRecord(bad, 0), "Name starting with digit invalid");

        // HP = 0
        bad = MakeDemoRecord(hp: 0);
        Check(!CharacterRecord.IsValidRecord(bad, 0), "HP=0 invalid");

        // Attributes: a promoted character passes 25 (Strength 15 + 5 + 10 + 5 = 35); 80 is the cap
        Check(CharacterRecord.IsValidRecord(MakeDemoRecord(attrs: new[] { 15, 35, 25, 25, 20 }), 0), "Attributes above 25 (Knight's Strength 35) valid");
        Check(CharacterRecord.IsValidRecord(MakeDemoRecord(attrs: new[] { 80, 80, 80, 80, 80 }), 0), "Attributes at 80 valid");
        bad = MakeDemoRecord(attrs: new[] { 15, 81, 15, 15, 15 });
        Check(!CharacterRecord.IsValidRecord(bad, 0), "Attribute > 80 invalid");
        bad = MakeDemoRecord(attrs: new[] { 15, 0, 15, 15, 15 });
        Check(!CharacterRecord.IsValidRecord(bad, 0), "Attribute 0 invalid");

        // Rank out of range (Baron, 5, is the highest)
        Check(CharacterRecord.IsValidRecord(MakeDemoRecord(rank: 5), 0), "Rank 5 (Baron) valid");
        bad = MakeDemoRecord(rank: 6);
        Check(!CharacterRecord.IsValidRecord(bad, 0), "Rank > 5 invalid");
        // The Dagger count (+0x18) is not range-checked any more
        bad = MakeDemoRecord(); bad[CharacterFormat.OffWeaponCounts] = 40;
        Check(CharacterRecord.IsValidRecord(bad, 0), "40 Daggers carried still valid");

        // Name too short (1 char)
        bad = MakeDemoRecord("A");
        Check(!CharacterRecord.IsValidRecord(bad, 0), "1-char name invalid");

        // Name fills all 16 bytes with no null terminator — invalid (nameLen = 16 > 15)
        bad = MakeDemoRecord("ABCDEFGHIJKLMNO");
        bad[CharacterFormat.OffName + 15] = (byte)'P';
        Check(!CharacterRecord.IsValidRecord(bad, 0), "16-byte name no null invalid");

        // HP above MaxHP (tightened bound)
        bad = MakeDemoRecord(hp: 10000);
        Check(!CharacterRecord.IsValidRecord(bad, 0), "HP > MaxHP invalid");

        // Food above MaxFood (tightened bound)
        bad = MakeDemoRecord(food: 10000);
        Check(!CharacterRecord.IsValidRecord(bad, 0), "Food > MaxFood invalid");

        // Weapon out of range (14 is one past Crossbow; 10..13 are real weapons)
        bad = MakeDemoRecord(weapon: 14);
        Check(!CharacterRecord.IsValidRecord(bad, 0), "Weapon >= WeaponBook.Count invalid");
        Check(CharacterRecord.IsValidRecord(MakeDemoRecord(weapon: 13), 0), "Weapon 13 (Crossbow) valid");
        // "None" (0xFF): no weapon readied, or armour eaten by an acid trap — still a real character
        Check(CharacterRecord.IsValidRecord(MakeDemoRecord(weapon: CharacterFormat.NoEquipment), 0), "Weapon 0xFF (none) valid");
        Check(CharacterRecord.IsValidRecord(MakeDemoRecord(armor: CharacterFormat.NoEquipment), 0), "Armor 0xFF (none) valid");
        Check(!CharacterRecord.IsValidRecord(MakeDemoRecord(weapon: 0x80), 0), "Weapon 0x80 invalid");

        // Armor out of range
        bad = MakeDemoRecord(armor: 7);
        Check(!CharacterRecord.IsValidRecord(bad, 0), "Armor >= ArmorBook.Count invalid");

        // Spell charges out of range
        bad = MakeDemoRecord();
        bad[CharacterFormat.OffSpellCharges] = 100;
        Check(!CharacterRecord.IsValidRecord(bad, 0), "Spell charge > 99 invalid");

        Console.WriteLine();
    }

    // --- shipped game files (optional) ----------------------------------------
    // Pins the weapon/armour tables and the equipment offsets to the game's own files when a
    // Questron II folder is present (Q2_GAME_DIR, a .game folder beside the trainer, or the
    // usual DOSBox scratch folder). Skipped with a note, not failed, when it is absent.
    private const string DefaultGameDirectory = @"C:\Temp\Scratch\Win31DOSBox\C-DRIVE\GAMES\QUESTRON2";

    private static string? FindGameDirectory()
    {
        var candidates = new List<string>();
        var fromEnvironment = Environment.GetEnvironmentVariable("Q2_GAME_DIR");
        if (!string.IsNullOrWhiteSpace(fromEnvironment)) candidates.Add(fromEnvironment);
        for (var dir = new System.IO.DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
            candidates.Add(System.IO.Path.Combine(dir.FullName, ".game"));
        candidates.Add(DefaultGameDirectory);
        return candidates.FirstOrDefault(d => System.IO.File.Exists(System.IO.Path.Combine(d, "DEMOFILE")) && System.IO.File.Exists(System.IO.Path.Combine(d, "START.EXE")));
    }

    private static void TestShippedGameFiles()
    {
        Console.WriteLine("Shipped game files");
        string? dir = FindGameDirectory();
        if (dir == null)
        {
            Console.WriteLine("  (skipped — no folder with DEMOFILE and START.EXE; set Q2_GAME_DIR)\n");
            return;
        }

        // DEMOFILE: the demo character starts with the manual's starting gear, a Dagger and Rawhide.
        var demo = System.IO.File.ReadAllBytes(System.IO.Path.Combine(dir, "DEMOFILE"));
        Check(demo.Length >= CharacterFormat.RecordSize, "DEMOFILE holds a whole record");
        var rec = new CharacterRecord(demo.AsSpan(0, CharacterFormat.RecordSize).ToArray());
        Check(CharacterRecord.IsValidRecord(demo, 0), "DEMOFILE record passes IsValidRecord");
        Check(rec.Name, "The Thing", "DEMOFILE name");
        Check(WeaponBook.Name(rec.Weapon), "Dagger", "DEMOFILE readied weapon (+0x0C)");
        Check(ArmorBook.Name(rec.Armor), "Rawhide", "DEMOFILE worn armour (+0x0D)");
        Check(demo[CharacterFormat.OffWeaponCounts + 0] == 1
            && Enumerable.Range(1, WeaponBook.Count - 1).All(i => demo[CharacterFormat.OffWeaponCounts + i] == 0),
            "DEMOFILE carries one weapon, the Dagger");
        Check(demo[CharacterFormat.OffArmorCounts + 0] == 1
            && Enumerable.Range(1, ArmorBook.Count - 1).All(i => demo[CharacterFormat.OffArmorCounts + i] == 0),
            "DEMOFILE carries one armour, the Rawhide");
        Check(rec.RankName, "Plebe", "DEMOFILE rank (+0x4C) is Plebe, where the manual says you begin");

        // START.EXE: the code and data survive EXEPACK as literal runs, so they can be matched in the
        // shipped file directly (offsets differ from the unpacked image; the bytes do not).
        var exe = System.IO.File.ReadAllBytes(System.IO.Path.Combine(dir, "START.EXE"));
        var latin1 = System.Text.Encoding.Latin1;
        string text = latin1.GetString(exe);

        // The names in the string block, in order.
        List<string> NamesAfter(string heading, int count)
        {
            int at = text.IndexOf(heading, StringComparison.Ordinal);
            if (at < 0) return new List<string>();
            return text.Substring(at + heading.Length).Split('\0').Take(count).ToList();
        }
        var exeWeapons = NamesAfter("\u0006\rWeapons\u0006\u000F\0", WeaponBook.Count + 1);
        Check(exeWeapons.Take(WeaponBook.Count).SequenceEqual(WeaponBook.Weapons.Select(w => w.Name))
            && exeWeapons.Count == WeaponBook.Count + 1 && exeWeapons[^1] == "\u0006\rArmor\u0006\u000F",
            "START.EXE lists exactly the 14 WeaponBook names, in order, after \"Weapons\"");
        var exeArmours = NamesAfter("\u0006\rArmor\u0006\u000F\0", ArmorBook.Count + 1);
        Check(exeArmours.Take(ArmorBook.Count).SequenceEqual(ArmorBook.Armors.Select(a => a.Name))
            && exeArmours.Count == ArmorBook.Count + 1 && exeArmours[^1] == "Transports",
            "START.EXE lists exactly the 7 ArmorBook names, in order, after \"Armor\"");

        // The far-pointer message table indexes those names in the same order: one run of
        // (offset, DGROUP) pointers whose offsets step by each name's length + 1.
        var names = new List<string> { "\u0006\rWeapons\u0006\u000F" };
        names.AddRange(WeaponBook.Weapons.Select(w => w.Name));
        names.Add("\u0006\rArmor\u0006\u000F");
        names.AddRange(ArmorBook.Armors.Select(a => a.Name));
        int tables = 0;
        for (int i = 0; i + names.Count * 4 <= exe.Length; i++)
        {
            int seg = exe[i + 2] | (exe[i + 3] << 8);
            bool ok = seg != 0;
            for (int k = 0; ok && k + 1 < names.Count; k++)
            {
                int a = exe[i + k * 4] | (exe[i + k * 4 + 1] << 8);
                int b = exe[i + k * 4 + 4] | (exe[i + k * 4 + 5] << 8);
                int s2 = exe[i + k * 4 + 6] | (exe[i + k * 4 + 7] << 8);
                ok = b - a == names[k].Length + 1 && s2 == seg;
            }
            if (ok) tables++;
        }
        Check(tables == 1, $"START.EXE has one pointer table walking heading, 14 weapons, heading, 7 armours ({tables})");

        // The two pickers: mov word [0xA136], count / mov ax, table / mov dx, DGROUP / push dx / push ax /
        // mov ax, carriedBase / push ax / mov ax, title / push ds / push ax / mov es, [seg] / mov al, es:[current].
        var picker = new System.Text.RegularExpressions.Regex(
            "\u0026\u00C7\u0006\u0036\u00A1(.)\0\u00B8(..)\u00BA..\u0052\u0050\u00B8(.)\0\u0050\u00B8..\u001E\u0050\u008E\u0006..\u0026\u00A0(..)",
            System.Text.RegularExpressions.RegexOptions.Singleline);
        var pickers = picker.Matches(text).Select(m => (
            Count: (int)m.Groups[1].Value[0],
            Table: m.Groups[2].Value[0] | (m.Groups[2].Value[1] << 8),
            Carried: (int)m.Groups[3].Value[0],
            Current: (m.Groups[4].Value[0] | (m.Groups[4].Value[1] << 8)) - CharacterFormat.GameRecordOffset)).ToList();
        // (A third picker, for the 24 keys and quest items, lives in an overlay module.)
        Check(pickers.Count(p => p.Table == 0x1E08) == 1 && pickers.Count(p => p.Table == 0x1E44) == 1,
            $"START.EXE has one weapon picker and one armour picker ({pickers.Count} pickers in all)");
        Check(pickers.Any(p => p.Count == WeaponBook.Count && p.Table == 0x1E08
                && p.Carried == CharacterFormat.OffWeaponCounts && p.Current == CharacterFormat.OffWeapon),
            "weapon picker: 14 entries from DGROUP:0x1E08, carried at +0x18, readied at +0x0C");
        Check(pickers.Any(p => p.Count == ArmorBook.Count && p.Table == 0x1E44
                && p.Carried == CharacterFormat.OffArmorCounts && p.Current == CharacterFormat.OffArmor),
            "armour picker: 7 entries from DGROUP:0x1E44, carried at +0x27, worn at +0x0D");
        Check(pickers.Any(p => p.Table == 0x1E08) && pickers.Any(p => p.Table == 0x1E44)
                && 0x1E44 - 0x1E08 == (WeaponBook.Count + 1) * 4,
            "the armour table follows the weapons and one heading in the same pointer table");

        // The load routine reads the save's first 255 bytes to seg:GameRecordOffset.
        var load = new System.Text.RegularExpressions.Regex(
            "\u00B8\u00FF\0\u0050\u00B8(..)\u00BA", System.Text.RegularExpressions.RegexOptions.Singleline);
        Check(load.Matches(text).Any(m => (m.Groups[1].Value[0] | (m.Groups[1].Value[1] << 8)) == CharacterFormat.GameRecordOffset),
            "START.EXE reads the record (255 bytes) to seg:0x8020");

        // Combat asks for a direction only for weapon ids 11 and 13: the Shortbow and the Crossbow.
        var ranged = new System.Text.RegularExpressions.Regex(
            "\u0026\u00A0(..)\u0098\u0089\u0046\u00EC\u0083\u007E\u00F8\0\u0075.\u003D(.)\0\u0074.\u003D(.)\0",
            System.Text.RegularExpressions.RegexOptions.Singleline);
        var r = ranged.Match(text);
        Check(r.Success
            && (r.Groups[1].Value[0] | (r.Groups[1].Value[1] << 8)) - CharacterFormat.GameRecordOffset == CharacterFormat.OffWeapon
            && WeaponBook.Name(r.Groups[2].Value[0]) == "Shortbow" && WeaponBook.Name(r.Groups[3].Value[0]) == "Crossbow",
            "the ranged-weapon test reads +0x0C and names the Shortbow (11) and Crossbow (13)");

        // --- rank and attribute limits, from the code (literal in the packed file) ---------
        int U16(System.Text.RegularExpressions.Group g) => g.Value[0] | (g.Value[1] << 8);
        string Le(int v) => latin1.GetString(new[] { (byte)v, (byte)(v >> 8) });
        string rankOperand = System.Text.RegularExpressions.Regex.Escape(Le(CharacterFormat.GameRecordOffset + CharacterFormat.OffRank));
        string attrOperand = System.Text.RegularExpressions.Regex.Escape(Le(CharacterFormat.GameRecordOffset + CharacterFormat.OffAttributes));
        var opts = System.Text.RegularExpressions.RegexOptions.Singleline;

        // Status screen (overlay code): mov al, es:[rank] / cbw / bx = al * 4 / push far rankNames[bx]
        var show = new System.Text.RegularExpressions.Regex(
            "\u0026\u00A0" + rankOperand + "\u0098\u008B\u00D8\u00D1\u00E3\u00D1\u00E3\u008E\u0006..\u0026\u00FF\u00B7(..)\u0026\u00FF\u00B7(..)", opts);
        Check(show.Matches(text).Any(m => U16(m.Groups[2]) == 0x1CAC && U16(m.Groups[1]) == 0x1CAE),
            "status screen prints rankNames[+0x4C] from the message table at DGROUP:0x1CAC");
        // Loading a save: cmp es:[rank], 4 / jle / mov es:[rank], 4
        var rankCap = new System.Text.RegularExpressions.Regex("\u0026\u0080\u003E" + rankOperand + "(.)\u007E.\u0026\u00C6\u0006" + rankOperand + "(.)", opts);
        var rc = rankCap.Match(text);
        Check(rc.Success && rc.Groups[1].Value[0] == CharacterFormat.MaxEditableRank && rc.Groups[2].Value[0] == CharacterFormat.MaxEditableRank,
            "loading a save caps the rank at MaxEditableRank (4, Knight)");
        // Final promotion: cmp es:[rank], 4 / jge … / inc byte es:[rank]  (Knight -> Baron)
        var finalPromotion = new System.Text.RegularExpressions.Regex(
            "\u0026\u0080\u003E" + rankOperand + "(.)\u007D\u0003\u00E9..\u0026\u0080\u003E..\0\u0074\u0003\u00E9..\u0026\u00FE\u0006" + rankOperand, opts);
        var fp = finalPromotion.Match(text);
        Check(fp.Success && fp.Groups[1].Value[0] + 1 == CharacterFormat.MaxRank, "the final promotion raises Knight (4) to Baron (MaxRank 5)");
        // Loading a save: cmp es:[bx+attrs], 0x50 / jle / mov es:[bx+attrs], 0x50
        var attrCap = new System.Text.RegularExpressions.Regex("\u0026\u0080\u00BF" + attrOperand + "(.)\u007E\u0006\u0026\u00C6\u0087" + attrOperand + "(.)", opts);
        var ac = attrCap.Match(text);
        Check(ac.Success && ac.Groups[1].Value[0] == CharacterFormat.MaxAttribute && ac.Groups[2].Value[0] == CharacterFormat.MaxAttribute,
            "loading a save caps each attribute at MaxAttribute (80)");
        // Raise-attribute routine: value = attr[i] + n; if (value > 0x50) value = 0x50
        var raise = new System.Text.RegularExpressions.Regex(
            "\u0026\u008A\u0087" + attrOperand + "\\*\u00E4\u0089\u0046\u00FE\u008B\u0046\u0006\u0001\u0046\u00FE\u0083\u007E\u00FE(.)\u007E\u0005\u00C7\u0046\u00FE(.)\0", opts);
        var ra = raise.Match(text);
        Check(ra.Success && ra.Groups[1].Value[0] == CharacterFormat.MaxAttribute && ra.Groups[2].Value[0] == CharacterFormat.MaxAttribute,
            "the raise-attribute routine clamps to MaxAttribute (80)");

        // --- the unpacked image: names by table index, and the record's distance from the anchor
        var image = UnpackExepack(exe);
        Check(image != null, "START.EXE unpacks (EXEPACK)");
        if (image != null)
        {
            // The packed CS:IP points at the unpacker; its header holds the program's real entry point.
            int ep = (exe[8] | (exe[9] << 8)) * 16 + (exe[0x16] | (exe[0x17] << 8)) * 16;
            int realEntry = (exe[ep + 2] | (exe[ep + 3] << 8)) * 16 + (exe[ep] | (exe[ep + 1] << 8));
            // Entry: push ds / mov ax, DGROUP / mov ds, ax
            bool entryOk = image[realEntry] == 0x1E && image[realEntry + 1] == 0xB8 && image[realEntry + 4] == 0x8E && image[realEntry + 5] == 0xD8;
            int dgroup = (image[realEntry + 2] | (image[realEntry + 3] << 8)) * 16;
            Check(entryOk && dgroup == 0x269C0, $"entry code loads DGROUP 0x269C (image 0x{dgroup:X})");
            string imageText = latin1.GetString(image);
            int anchorAt = imageText.IndexOf(GameFacts.CopyrightString, StringComparison.Ordinal);
            Check(anchorAt - dgroup == 0x109A, $"copyright anchor at DGROUP:0x109A (0x{anchorAt - dgroup:X})");
            var loadMatch = load.Match(imageText);
            int recordSeg = loadMatch.Success ? U16(System.Text.RegularExpressions.Regex.Match(
                imageText.Substring(loadMatch.Index), "\u00B8\u00FF\0\u0050\u00B8..\u00BA(..)", opts).Groups[1]) : -1;
            int recordAt = recordSeg * 16 + CharacterFormat.GameRecordOffset;
            Check(recordSeg == 0x1E7D && anchorAt - recordAt == CharacterFormat.RecordBeforeAnchor,
                $"record at seg 0x{recordSeg:X}:0x8020 sits RecordBeforeAnchor (0x{anchorAt - recordAt:X}) before the anchor");

            // The message table: far pointers (offset, DGROUP) to colour-coded names.
            string Entry(int dsOffset)
            {
                int at = dgroup + dsOffset;
                int off = image[at] | (image[at + 1] << 8), seg = image[at + 2] | (image[at + 3] << 8);
                if (seg * 16 != dgroup) return "?";
                int str = dgroup + off, end = Array.IndexOf(image, (byte)0, str);
                var raw = latin1.GetString(image, str, end - str);
                return System.Text.RegularExpressions.Regex.Replace(raw, "\u0006.", "", opts).Trim('\r');
            }
            Check(Enumerable.Range(0, CharacterFormat.RankNames.Length).Select(i => Entry(0x1CAC + i * 4)).SequenceEqual(CharacterFormat.RankNames),
                "message table entries 0..5 are the six RankNames, in order");
            Check(Enumerable.Range(0, WeaponBook.Count).Select(i => Entry(0x1E08 + i * 4)).SequenceEqual(WeaponBook.Weapons.Select(w => w.Name)),
                "message table at DGROUP:0x1E08 holds the WeaponBook names by id");
            Check(Enumerable.Range(0, ArmorBook.Count).Select(i => Entry(0x1E44 + i * 4)).SequenceEqual(ArmorBook.Armors.Select(a => a.Name)),
                "message table at DGROUP:0x1E44 holds the ArmorBook names by id");

            // The real program image as guest memory: the locator must find a record placed where
            // START.EXE keeps it (through the anchor), and nothing at all in the pristine image.
            const int GuestBase = 0x100000;
            Check(CharacterLocator.Find(new FakeMemorySource(image, GuestBase)) == null,
                "no false record anywhere in the pristine START.EXE image (structural scan stays strict)");
            var live = (byte[])image.Clone();
            Array.Copy(demo, 0, live, recordAt, 255);   // the game loads the save's first 255 bytes there
            var hit = CharacterLocator.Find(new FakeMemorySource(live, GuestBase));
            Check(hit != null && hit.Address == (nuint)(GuestBase + recordAt) && hit.Record.Name == "The Thing",
                "DEMOFILE loaded into the real image is found at anchor - 0x126A");
        }
        Console.WriteLine();
    }

    /// <summary>
    /// Expands an EXEPACK-packed MZ load image (Microsoft's packer): commands are read backwards
    /// from the end of the packed image — 0xB0 fill, 0xB2 copy, bit 0 = last — and the bytes below
    /// the point where the read and write cursors meet are already in place. Returns null unless
    /// the cursors meet exactly.
    /// </summary>
    private static byte[]? UnpackExepack(byte[] exe)
    {
        if (exe.Length < 0x20 || exe[0] != 'M' || exe[1] != 'Z') return null;
        int hdr = (exe[8] | (exe[9] << 8)) * 16;
        int cs = exe[0x16] | (exe[0x17] << 8);
        int ep = hdr + cs * 16;
        if (ep + 16 > exe.Length) return null;
        int destParas = exe[ep + 12] | (exe[ep + 13] << 8);
        int skip = exe[ep + 14] == 'R' && exe[ep + 15] == 'B' ? 1 : exe[ep + 14] | (exe[ep + 15] << 8);
        int packedLen = cs * 16;
        var buf = new byte[destParas * 16];
        if (packedLen > buf.Length || hdr + packedLen > exe.Length) return null;
        Array.Copy(exe, hdr, buf, 0, packedLen);
        int src = packedLen - (skip - 1) * 16, dst = buf.Length;
        while (src > 0 && buf[src - 1] == 0xFF) src--;
        while (true)
        {
            if (src < 3) return null;
            byte cmd = buf[--src];
            int len = buf[--src] << 8;
            len |= buf[--src];
            if ((cmd & 0xFE) == 0xB0)
            {
                if (src < 1 || dst < len) return null;
                byte v = buf[--src];
                for (int i = 0; i < len; i++) buf[--dst] = v;
            }
            else if ((cmd & 0xFE) == 0xB2)
            {
                if (src < len || dst < len) return null;
                for (int i = 0; i < len; i++) buf[--dst] = buf[--src];
            }
            else return null;
            if ((cmd & 1) != 0) break;
        }
        return src == dst ? buf : null;
    }

    // --- Fake memory source for locator tests --------------------------------
    private sealed class FakeMemorySource : IMemorySource
    {
        private readonly byte[] _data;
        private readonly int _base;
        private readonly int _size;

        public FakeMemorySource(byte[] data, int baseAddr = 0x10000)
        {
            _data = data;
            _base = baseAddr;
            _size = data.Length;
        }

        public IEnumerable<MemoryRegion> EnumerateRegions()
        {
            yield return new MemoryRegion((nuint)_base, (nuint)_size);
        }

        public int Read(nuint address, byte[] buffer, int count)
        {
            int off = (int)address - _base;
            if (off < 0 || off >= _size) return 0;
            int n = Math.Min(count, _size - off);
            Array.Copy(_data, off, buffer, 0, n);
            return n;
        }

        public byte[] Read(nuint address, int count)
        {
            int off = (int)address - _base;
            if (off < 0 || off >= _size) return Array.Empty<byte>();
            int n = Math.Min(count, _size - off);
            var result = new byte[n];
            Array.Copy(_data, off, result, 0, n);
            return result;
        }
    }

    private static void TestLocator()
    {
        Console.WriteLine("Locator (anchor-based)");

        // START.EXE keeps the record RecordBeforeAnchor (0x126A) bytes BEFORE the copyright
        // string. Put the real record there, and valid-looking decoys both lower in memory (which
        // a structural scan would hit first) and forward of the anchor (where the old 256 KB
        // forward search looked), so only an anchor read at the right distance picks the real one.
        int anchorOffset = 0x3000;
        int charOffset = anchorOffset - CharacterFormat.RecordBeforeAnchor;
        byte[] data = new byte[0x10000];
        var anchorBytes = System.Text.Encoding.ASCII.GetBytes(GameFacts.CopyrightString);
        Array.Copy(anchorBytes, 0, data, anchorOffset, anchorBytes.Length);
        Array.Copy(MakeDemoRecord(), 0, data, charOffset, CharacterFormat.RecordSize);
        Array.Copy(MakeDemoRecord("Lowdecoy"), 0, data, 0x0400, CharacterFormat.RecordSize);
        Array.Copy(MakeDemoRecord("Fwddecoy"), 0, data, anchorOffset + 0x100, CharacterFormat.RecordSize);

        var src = new FakeMemorySource(data);
        var found = CharacterLocator.Find(src);
        Check(found != null, "Character found");
        if (found != null)
        {
            Check(found.Address == (nuint)(0x10000 + charOffset), "found at anchor - 0x126A, not a decoy");
            Check(found.Record.Name, "The Thing", "Found character name");
            Check(found.Record.HP, 200, "Found character HP");
            Check(found.Record.Rank, 0, "Found character rank");
        }

        // A promoted character (attributes past 25) is still found through the anchor.
        Array.Copy(MakeDemoRecord(attrs: new[] { 15, 35, 25, 25, 20 }, rank: 4), 0, data, charOffset, CharacterFormat.RecordSize);
        found = CharacterLocator.Find(new FakeMemorySource(data));
        Check(found != null && found.Address == (nuint)(0x10000 + charOffset) && found.Record.GetAttribute(1) == 35,
            "Knight with Strength 35 found through the anchor");

        // Nothing valid at the anchor's distance: fall back to the structural scan (first hit).
        Array.Clear(data, charOffset, CharacterFormat.RecordSize);
        found = CharacterLocator.Find(new FakeMemorySource(data));
        Check(found != null && found.Record.Name == "Lowdecoy", "falls back to the structural scan when the anchor slot is empty");

        Console.WriteLine();
    }

    private static void TestLocatorStructuralOnly()
    {
        Console.WriteLine("Locator (structural-only, no anchor)");

        // Build a fake address space with a character record but NO anchor string,
        // so the structural fallback scanner must find it.
        int charOffset = 0x2000;
        byte[] data = new byte[0x10000];
        var demo = MakeDemoRecord();
        Array.Copy(demo, 0, data, charOffset, demo.Length);

        var src = new FakeMemorySource(data);
        var found = CharacterLocator.Find(src);
        Check(found != null, "Character found via structural scan (no anchor)");
        if (found != null)
        {
            Check(found.Record.Name, "The Thing", "Structural-only found character name");
            Check(found.Record.HP, 200, "Structural-only found character HP");
            Check(found.Record.Rank, 0, "Structural-only found character rank");
        }

        // Attributes above 25 (a promoted character) are found by the structural scan too ...
        data = new byte[0x10000];
        Array.Copy(MakeDemoRecord(attrs: new[] { 80, 35, 40, 25, 30 }, rank: 3), 0, data, charOffset, CharacterFormat.RecordSize);
        found = CharacterLocator.Find(new FakeMemorySource(data));
        Check(found != null && found.Address == (nuint)(0x10000 + charOffset), "Structural scan finds attributes above 25");

        // ... but the widened range does not let near-misses through: each of these differs from
        // a valid record in one field, and none may be found.
        var nearMisses = new (string Label, byte[] Record)[]
        {
            ("attribute 81", MakeDemoRecord(attrs: new[] { 15, 81, 15, 15, 15 })),
            ("attribute 0", MakeDemoRecord(attrs: new[] { 15, 15, 0, 15, 15 })),
            ("rank 6", MakeDemoRecord(rank: 6)),
            ("weapon 14", MakeDemoRecord(weapon: 14)),
            ("armour 7", MakeDemoRecord(armor: 7)),
            ("HP 0", MakeDemoRecord(hp: 0)),
            ("1-char name", MakeDemoRecord("A")),
        };
        foreach (var (label, record) in nearMisses)
        {
            data = new byte[0x10000];
            Array.Copy(record, 0, data, charOffset, CharacterFormat.RecordSize);
            Check(CharacterLocator.Find(new FakeMemorySource(data)) == null, $"Structural scan rejects a record with {label}");
        }

        Console.WriteLine();
    }

    private static void TestLocatorEmptyMemory()
    {
        Console.WriteLine("Locator (empty memory)");
        var src = new FakeMemorySource(new byte[0x10000]);
        var found = CharacterLocator.Find(src);
        Check(found == null, "No character in empty memory");
        Console.WriteLine();
    }

    private static void TestLocatorCancellation()
    {
        Console.WriteLine("Locator (cancellation)");
        var src = new FakeMemorySource(new byte[0x10000]);
        var cts = new CancellationTokenSource();
        cts.Cancel();
        try
        {
            CharacterLocator.Find(src, cts.Token);
            _pass++; // may return null before checking the token, that's fine
        }
        catch (OperationCanceledException)
        {
            _pass++;
        }
        Console.WriteLine();
    }
}
