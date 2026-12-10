using System.Buffers.Binary;
using System.IO;
using System.Text;
using System.Threading;
using GameTrainers.Common.Memory;
using RealmsOfArkaniaBladeOfDestiny;
using RealmsOfArkaniaBladeOfDestiny.Game;
using RealmsOfArkaniaBladeOfDestiny.Memory;
using RealmsOfArkaniaBladeOfDestiny.ViewModels;

namespace FormatCheck;

internal static class Program
{
    private static int _passed;
    private static int _failed;

    public static int Main(string[] args)
    {
        Console.WriteLine("=== Realms of Arkania: Blade of Destiny — FormatCheck ===");

        RunGameFactsAndFormatChecks();
        RunReferenceBooksChecks();
        RunHeroRecordChecks();
        RunWorldStateChecks();
        RunSaveGameFileChecks();
        RunGameLocatorChecks();
        RunViewModelAndXamlChecks();
        RunShippedGogAssetsChecks();

        Console.WriteLine();
        Console.WriteLine($"Total: {_passed + _failed} checks ({_passed} passed, {_failed} failed)");
        return _failed == 0 ? 0 : 1;
    }

    private static void Assert(bool condition, string description)
    {
        if (condition)
        {
            _passed++;
        }
        else
        {
            _failed++;
            Console.Error.WriteLine($"[FAIL] {description}");
        }
    }

    private static void AssertEqual<T>(T actual, T expected, string description)
    {
        if (EqualityComparer<T>.Default.Equals(actual, expected))
        {
            _passed++;
        }
        else
        {
            _failed++;
            Console.Error.WriteLine($"[FAIL] {description}: expected '{expected}', got '{actual}'");
        }
    }

    private static void RunGameFactsAndFormatChecks()
    {
        Console.WriteLine("-> GameFacts & HeroFormat constants...");
        AssertEqual(HeroFormat.RecordSize, 1754, "HeroFormat.RecordSize is 1754 (0x06DA)");
        AssertEqual(GameFacts.HeroRecordSize, 1754, "GameFacts.HeroRecordSize is 1754 (0x06DA)");
        AssertEqual(GameFacts.TotalHeroSlots, 7, "GameFacts.TotalHeroSlots is 7 (6 party + 1 NPC)");
        AssertEqual(GameFacts.PartyHeroSlots, 6, "GameFacts.PartyHeroSlots is 6");
        AssertEqual(GameFacts.PartyBufferSize, 7 * 1754, "GameFacts.PartyBufferSize is 12,278 bytes");
        AssertEqual(GameFacts.AttributeCount, 14, "GameFacts.AttributeCount is 14");
        AssertEqual(GameFacts.PositiveAttributeCount, 7, "7 positive attributes");
        AssertEqual(GameFacts.SkillCount, 52, "52 skills");
        AssertEqual(GameFacts.SpellCount, 85, "85 spells (1..85)");
        AssertEqual(HeroFormat.SpellArrayLength, 86, "Spell array length 86 (slot 0 unused)");
        AssertEqual(GameFacts.InventorySlotCount, 23, "23 inventory slots");
        AssertEqual(HeroFormat.InventorySlotStride, 14, "14 bytes per inventory slot");
        AssertEqual(GameFacts.DiseaseSlotCount, 7, "7 active disease slots (1..7)");
        AssertEqual(HeroFormat.DiseaseEntryCount, 8, "8 disease entries in struct (0..7)");
        AssertEqual(HeroFormat.DiseaseEntryStride, 5, "5 bytes per disease entry");
        AssertEqual(GameFacts.PoisonSlotCount, 9, "9 active poison slots (1..9)");
        AssertEqual(HeroFormat.PoisonEntryCount, 10, "10 poison entries in struct (0..9)");
        AssertEqual(HeroFormat.PoisonEntryStride, 5, "5 bytes per poison entry");
        AssertEqual(GameFacts.MinLifeEnergy, (short)-100, "MinLifeEnergy is -100");
        AssertEqual(GameFacts.WeaponAtPaCount, 7, "7 melee weapon categories");

        AssertEqual(HeroFormat.NameOffset, 0x0000, "NameOffset == 0x0000");
        AssertEqual(HeroFormat.AliasOffset, 0x0010, "AliasOffset == 0x0010");
        AssertEqual(HeroFormat.ItemsNumOffset, 0x0020, "ItemsNumOffset == 0x0020");
        AssertEqual(HeroFormat.ArchetypeOffset, 0x0021, "ArchetypeOffset == 0x0021");
        AssertEqual(HeroFormat.SexOffset, 0x0022, "SexOffset == 0x0022");
        AssertEqual(HeroFormat.HeightOffset, 0x0023, "HeightOffset == 0x0023");
        AssertEqual(HeroFormat.WeightOffset, 0x0024, "WeightOffset == 0x0024");
        AssertEqual(HeroFormat.DeityOffset, 0x0026, "DeityOffset == 0x0026");
        AssertEqual(HeroFormat.LevelOffset, 0x0027, "LevelOffset == 0x0027");
        AssertEqual(HeroFormat.ExperienceOffset, 0x0028, "ExperienceOffset == 0x0028");
        AssertEqual(HeroFormat.MoneyOffset, 0x002C, "MoneyOffset == 0x002C");
        AssertEqual(HeroFormat.AttributesOffset, 0x0034, "AttributesOffset == 0x0034");
        AssertEqual(HeroFormat.LeOffset, 0x005E, "LeOffset == 0x005E");
        AssertEqual(HeroFormat.LeMaxOffset, 0x0060, "LeMaxOffset == 0x0060");
        AssertEqual(HeroFormat.AeOffset, 0x0062, "AeOffset == 0x0062");
        AssertEqual(HeroFormat.AeMaxOffset, 0x0064, "AeMaxOffset == 0x0064");
        AssertEqual(HeroFormat.MrOffset, 0x0066, "MrOffset == 0x0066");
        AssertEqual(HeroFormat.AtpaBaseOffset, 0x0067, "AtpaBaseOffset == 0x0067");
        AssertEqual(HeroFormat.AtWeaponOffset, 0x0068, "AtWeaponOffset == 0x0068");
        AssertEqual(HeroFormat.PaWeaponOffset, 0x006F, "PaWeaponOffset == 0x006F");
        AssertEqual(HeroFormat.HungerOffset, 0x007B, "HungerOffset == 0x007B");
        AssertEqual(HeroFormat.ThirstOffset, 0x007C, "ThirstOffset == 0x007C");
        AssertEqual(HeroFormat.SkillUpsOffset, 0x007F, "SkillUpsOffset == 0x007F");
        AssertEqual(HeroFormat.SlotPosOffset, 0x0080, "SlotPosOffset == 0x0080");
        AssertEqual(HeroFormat.GroupNoOffset, 0x0087, "GroupNoOffset == 0x0087");
        AssertEqual(HeroFormat.DrunkOffset, 0x009B, "DrunkOffset == 0x009B");
        AssertEqual(HeroFormat.Flags1Offset, 0x00AA, "Flags1Offset == 0x00AA");
        AssertEqual(HeroFormat.Flags2Offset, 0x00AB, "Flags2Offset == 0x00AB");
        AssertEqual(HeroFormat.DiseaseOffset, 0x00AE, "DiseaseOffset == 0x00AE");
        AssertEqual(HeroFormat.PoisonOffset, 0x00D6, "PoisonOffset == 0x00D6");
        AssertEqual(HeroFormat.SkillsOffset, 0x0108, "SkillsOffset == 0x0108");
        AssertEqual(HeroFormat.SpellUpsOffset, 0x013C, "SpellUpsOffset == 0x013C");
        AssertEqual(HeroFormat.SpellSchoolOffset, 0x013D, "SpellSchoolOffset == 0x013D");
        AssertEqual(HeroFormat.SpellsOffset, 0x013E, "SpellsOffset == 0x013E");
        AssertEqual(HeroFormat.LoadOffset, 0x0194, "LoadOffset == 0x0194");
        AssertEqual(HeroFormat.InventoryOffset, 0x0196, "InventoryOffset == 0x0196");
        AssertEqual(HeroFormat.PortraitOffset, 0x02D8, "PortraitOffset == 0x02D8");
        AssertEqual(HeroFormat.PortraitOffset + 1024 + 2, HeroFormat.RecordSize, "Portrait (1024 bytes) + 2 bytes tail == RecordSize (0x06DA)");

        AssertEqual(GameLocator.PrimaryAnchorDgroupOffset, 0x525B, "PrimaryAnchorDgroupOffset == 0x525B");
        AssertEqual(GameLocator.PartyFarPointerDgroupOffset, 0xBC28, "PartyFarPointerDgroupOffset == 0xBC28");
        AssertEqual(WorldStateFormat.DgroupBaseOffset, 0x2B5C, "WorldStateFormat.DgroupBaseOffset == 0x2B5C");
        AssertEqual(WorldStateFormat.BlockSize, 0x1740, "WorldStateFormat.BlockSize == 0x1740 (5,952 bytes)");
        AssertEqual(SaveGameFile.GamStatusBlockOffset, 0x0014, "SaveGameFile.GamStatusBlockOffset == 0x0014");
        AssertEqual(SaveGameFile.MinGamHeaderSize, 0x1754, "SaveGameFile.MinGamHeaderSize == 0x1754");
        // ITEMNAME[181] is "THE SWORD GRIMRING.." and BLADEM.EXE compares item IDs against 0xB5 (181), never 0xAF (175).
        AssertEqual(GameFacts.GrimringItemId, (ushort)181, "GameFacts.GrimringItemId == 181 (THE SWORD GRIMRING)");
    }

    private static void RunReferenceBooksChecks()
    {
        Console.WriteLine("-> Reference Books (Attributes, Classes, Deities, Skills, Spells, Towns, Items)...");

        AssertEqual(AttributeBook.All.Count, 14, "AttributeBook has 14 entries");
        AssertEqual(AttributeBook.All[0].Abbreviation, "CR", "Attribute 0 is CR (Courage)");
        Assert(!AttributeBook.All[6].IsNegative, "Attribute 6 (ST) is positive");
        Assert(AttributeBook.All[7].IsNegative, "Attribute 7 (SN) is negative");
        AssertEqual(AttributeBook.All[13].Abbreviation, "VT", "Attribute 13 is VT (Violent Temper)");

        AssertEqual(ClassDeityBook.Archetypes.Count, 13, "13 archetypes (0..12)");
        AssertEqual(ClassDeityBook.GetArchetypeName(1), "Jester", "Archetype 1 is Jester");
        AssertEqual(ClassDeityBook.GetArchetypeName(6), "Dwarf", "Archetype 6 is Dwarf");
        AssertEqual(ClassDeityBook.GetArchetypeName(9), "Magician", "Archetype 9 is Magician");
        AssertEqual(ClassDeityBook.GetArchetypeName(12), "Silvan Elf", "Archetype 12 is Silvan Elf");

        AssertEqual(ClassDeityBook.Deities.Count, 15, "15 deity entries (0=None + 1..14)");
        AssertEqual(ClassDeityBook.GetDeityName(0), "None", "Deity 0 is None");
        AssertEqual(ClassDeityBook.GetDeityName(1), "Praios", "Deity 1 is Praios");
        AssertEqual(ClassDeityBook.GetDeityName(13), "Swafnir", "Deity 13 is Swafnir");
        AssertEqual(ClassDeityBook.GetDeityName(14), "Ifirn", "Deity 14 is Ifirn");

        AssertEqual(ClassDeityBook.Diseases.Count, 7, "7 diseases (1..7)");
        AssertEqual(ClassDeityBook.Diseases[0].Name, "Tetanus", "Disease 1 is Tetanus");
        AssertEqual(ClassDeityBook.Diseases[6].Name, "Rabies", "Disease 7 is Rabies");

        AssertEqual(ClassDeityBook.Poisons.Count, 9, "9 poisons (1..9)");
        AssertEqual(ClassDeityBook.Poisons[0].Name, "Shurin-Bulb Poison", "Poison 1 is Shurin-Bulb Poison");
        AssertEqual(ClassDeityBook.Poisons[8].Name, "Bane Dust", "Poison 9 is Bane Dust");
        Assert(!ClassDeityBook.IsSpellcaster(6), "Dwarf (6) is not a spellcaster");
        Assert(ClassDeityBook.IsSpellcaster(9), "Magician (9) is a spellcaster");

        AssertEqual(SkillBook.All.Count, 52, "SkillBook has 52 skills");
        AssertEqual(SkillBook.All[0].Name, "UNARMED", "Skill 0 is UNARMED");
        AssertEqual(SkillBook.All[3].Name, "SWORDS", "Skill 3 is SWORDS");
        AssertEqual(SkillBook.All[51].Name, "PERCEPTION", "Skill 51 is PERCEPTION");

        AssertEqual(SpellBook.All.Count, 85, "SpellBook has 85 spells");
        AssertEqual(SpellBook.Schools.Count, 12, "SpellBook has 12 schools");
        AssertEqual(SpellBook.Get(1).Name, "DOMINATION", "Spell 1 is DOMINATION");
        AssertEqual(SpellBook.Get(33).Name, "BALM", "Spell 33 is BALM");
        AssertEqual(SpellBook.Get(52).Name, "FULMINICTUS", "Spell 52 is FULMINICTUS");
        AssertEqual(SpellBook.Get(53).Name, "IGNIFAXUS", "Spell 53 is IGNIFAXUS");
        AssertEqual(SpellBook.Get(85).Name, "CALM THE STORM", "Spell 85 is CALM THE STORM");

        AssertEqual(TownBook.All.Count, 53, "TownBook has 53 entries (0=Wilderness/Dungeon + 52 towns)");
        AssertEqual(TownBook.GetName(1), "THORWAL", "Town 1 is THORWAL");
        AssertEqual(TownBook.GetName(18), "PHEXCAER", "Town 18 is PHEXCAER");
        AssertEqual(TownBook.GetName(39), "PREM", "Town 39 is PREM");
        AssertEqual(TownBook.GetName(40), "DASPOTA", "Town 40 is DASPOTA");
        AssertEqual(TownBook.GetName(52), "RUNIN LIGHTHOUSE", "Town 52 is RUNIN LIGHTHOUSE");

        AssertEqual(ItemBook.All.Count, 254, "ItemBook has 254 entries (0..253)");
        AssertEqual(ItemBook.FindById(0)?.Name, "(Empty)", "Item 0 is (Empty)");
        AssertEqual(ItemBook.FindById(1)?.Name, "SWORD", "Item 1 is SWORD");
        AssertEqual(ItemBook.FindById(253)?.Name, "20 CLIMBING HOOKS", "Item 253 is 20 CLIMBING HOOKS");

        // IDs 162..225 once drifted out of line with ITEMNAME / ITEMS.DAT (Grimring was listed at 175, which is an
        // AMULET). Pin the rows the game's own tables give, spread across that range, so the drift cannot return.
        (ushort Id, string Name)[] itemPins =
        [
            (161, "SICKLE"), (162, "AMULET"), (164, "BONE WITH RUNE"), (166, "EXPURGIC"), (170, "DOCUMENT"),
            (172, "SABRE"), (175, "AMULET"), (176, "DEBT BOOK"), (178, "TWO-HANDED SWORD"), (179, "ORCISH DOCUMENT"),
            (180, "ANTIDOTE"), (181, "THE SWORD GRIMRING"), (182, "DEATH-HEAD BELT"), (183, "GIRDLE OF MIGHT"),
            (190, "MEMBERSHIP SCROLL"), (193, "KUKRIS DAGGER"), (196, "HELMET"), (200, "KUKRIS MENGBILAR"),
            (201, "PLATINUM KEY"), (213, "SILVER HELMET"), (214, "SILVER MACE"), (218, "THROWING DAGGER"),
            (221, "BAG"), (223, "ELIXIR OF HEALTH"), (225, "CRYSTAL"), (226, "ELIXIR OF CR"),
        ];
        foreach (var (id, name) in itemPins)
            AssertEqual(ItemBook.FindById(id)?.Name, name, $"Item {id} is {name} (ITEMNAME[{id}])");

        var grimring = ItemBook.FindById(GameFacts.GrimringItemId);
        Assert(grimring is { IsWeapon: true, Subtype: 3, IsMagic: true }, "Grimring (#181) is a magic sword (ITEMS.DAT flags 0x02, subtype 3)");
        AssertEqual(grimring?.WeightOz, (ushort)80, "Grimring (#181) weighs 80 oz (ITEMS.DAT)");
        Assert(ItemBook.FindById(175) is { IsWeapon: false }, "Item 175 is not a weapon (it is an AMULET)");
        Assert(ItemBook.All.Count(i => i.Name.Contains("GRIMRING", StringComparison.Ordinal)) == 1, "Exactly one item is named GRIMRING");
        Assert(!ItemBook.All.Any(i => i.Name.Contains("PIECE OF MAP", StringComparison.Ordinal)), "No inventory item is a treasure-map piece (ITEMNAME has none)");
        Assert(ItemBook.All.Skip(1).Select((item, i) => (item, i: i + 1)).All(x => x.item.Id == x.i && x.item.Name == ItemBook.ParseSingularName(x.item.RawTemplate)),
            "Every ItemBook row has Id == index and Name == the singular of its ITEMNAME template");
        AssertEqual(ItemBook.ParseSingularName("KNI.FE.VES"), "KNIFE", "ParseSingularName parses singular form");
    }

    private static void RunHeroRecordChecks()
    {
        Console.WriteLine("-> HeroRecord layout, dirty tracking & actions...");

        var raw = CreateSyntheticHeroBytes("ARBOSH", 6, 11, 1200, 42, 0);
        var hero = new HeroRecord(raw);

        Assert(hero.IsOccupied, "Synthetic hero is occupied");
        Assert(HeroFormat.LooksLikeOccupiedHero(raw), "Synthetic hero passes LooksLikeOccupiedHero");
        AssertEqual(hero.Name, "ARBOSH", "Decoded Name is ARBOSH");
        AssertEqual(hero.Archetype, (byte)6, "Decoded Archetype is 6 (Dwarf)");
        AssertEqual(hero.Level, (sbyte)4, "Decoded Level is 4");
        AssertEqual(hero.Money, 1200, "Decoded Money is 1200 Heller");
        AssertEqual(hero.Le, (short)42, "Decoded LE is 42");
        AssertEqual(hero.LeMax, (short)42, "Decoded LeMax is 42");

        // Unchanged write sends nothing
        hero.ClearDirty();
        hero.Money = 1200;
        Assert(!hero.HasDirtyBytes, "Setting identical Money does not mark dirty");
        AssertEqual(hero.GetDirtyRanges().Count, 0, "No dirty ranges when value unchanged");

        // Changed write marks exact 4-byte range
        hero.Money = 99900;
        Assert(hero.HasDirtyBytes, "HeroRecord reports HasDirtyBytes after edit");
        var dirtyRanges = hero.GetDirtyRanges();
        AssertEqual(dirtyRanges.Count, 1, "Setting new Money marks 1 contiguous dirty range");
        AssertEqual(dirtyRanges[0], (HeroFormat.MoneyOffset, 4), "Money dirty range is (0x002C, 4)");

        // Test ReplaceFrom with preserveDirty == true keeps pending Money edit
        var freshRaw = CreateSyntheticHeroBytes("ARBOSH", 6, 11, 500, 30, 0);
        hero.ReplaceFrom(freshRaw, preserveDirty: true);
        AssertEqual(hero.Money, 99900, "ReplaceFrom(preserveDirty: true) preserves pending Money edit");
        AssertEqual(hero.Le, (short)30, "ReplaceFrom(preserveDirty: true) updates unedited LE field");

        hero.ClearDirty();
        Assert(!hero.HasDirtyBytes, "ClearDirty resets dirty state");

        // Test diseases & poisons & CureAllConditions (including preserving index 0 padding and positive recovery state)
        var rawWithConditions = hero.ToArray();
        rawWithConditions[HeroFormat.DiseaseOffset] = 0x5A; // Index 0 padding
        rawWithConditions[HeroFormat.PoisonOffset] = 0x6B;  // Index 0 padding
        rawWithConditions[HeroFormat.DiseaseOffset + 1 * HeroFormat.DiseaseEntryStride] = 1; // +1 = recovering/immune, not active
        rawWithConditions[HeroFormat.PoisonOffset + 1 * HeroFormat.PoisonEntryStride] = 1;   // +1 = recovering, not active
        hero.ReplaceFrom(rawWithConditions, preserveDirty: false);
        Assert(!hero.HasAnyDisease(), "HasAnyDisease ignores index 0 padding and positive recovery status (+1)");
        Assert(!hero.HasAnyPoison(), "HasAnyPoison ignores index 0 padding and positive recovery status (+1)");

        hero.SetDiseaseStatus(1, -1);
        hero.SetPoisonStatus(2, -1);
        hero.Flags1 = (byte)(HeroFormat.Flag1Dead | HeroFormat.Flag1Petrified | HeroFormat.Flag1Asleep);
        hero.Hunger = 80;
        hero.Thirst = 75;
        Assert(hero.HasAnyDisease(), "HasAnyDisease returns true when disease 1 status is -1");
        Assert(hero.HasAnyPoison(), "HasAnyPoison returns true when poison 2 status is -1");
        AssertEqual(hero.GetDiseaseStatus(1), (sbyte)-1, "GetDiseaseStatus(1) == -1");
        AssertEqual(hero.GetPoisonStatus(2), (sbyte)-1, "GetPoisonStatus(2) == -1");

        hero.CureAllConditions();
        AssertEqual((byte)(hero.Flags1 & (HeroFormat.Flag1Dead | HeroFormat.Flag1Petrified | HeroFormat.Flag1Asleep)), (byte)0, "CureAllConditions clears adverse Flags1");
        Assert(!hero.HasAnyDisease(), "CureAllConditions clears all diseases (1..7)");
        Assert(!hero.HasAnyPoison(), "CureAllConditions clears all poisons (1..9)");
        AssertEqual(hero.RawBytes[HeroFormat.DiseaseOffset], (byte)0x5A, "CureAllConditions preserves disease index 0 padding byte");
        AssertEqual(hero.RawBytes[HeroFormat.PoisonOffset], (byte)0x6B, "CureAllConditions preserves poison index 0 padding byte");
        AssertEqual(hero.Hunger, (sbyte)0, "CureAllConditions resets Hunger to 0");
        AssertEqual(hero.Thirst, (sbyte)0, "CureAllConditions resets Thirst to 0");

        // Test MaxAttributes (positive -> 20, negative -> 0)
        hero.MaxAttributes();
        for (int i = 0; i < 7; i++)
        {
            AssertEqual(hero.GetAttributeCurrent(i), (sbyte)20, $"Positive attribute {i} current maxed to 20");
            AssertEqual(hero.GetAttributeNormal(i), (sbyte)20, $"Positive attribute {i} normal maxed to 20");
        }
        for (int i = 7; i < 14; i++)
        {
            AssertEqual(hero.GetAttributeCurrent(i), (sbyte)0, $"Negative attribute {i} current cleared to 0");
            AssertEqual(hero.GetAttributeNormal(i), (sbyte)0, $"Negative attribute {i} normal cleared to 0");
        }

        // Test MaxSkills & MaxSpells
        hero.MaxSkills();
        AssertEqual(hero.GetSkill(0), (sbyte)18, "Skill 0 maxed to 18");
        AssertEqual(hero.GetSkill(51), (sbyte)18, "Skill 51 maxed to 18");
        AssertEqual(hero.GetWeaponAt(0), (sbyte)18, "Weapon AT 0 maxed to 18");
        AssertEqual(hero.GetWeaponPa(0), (sbyte)17, "Weapon PA 0 maxed to 17");

        hero.MaxSpells();
        AssertEqual(hero.GetSpell(1), (sbyte)18, "Spell 1 maxed to 18");
        AssertEqual(hero.GetSpell(85), (sbyte)18, "Spell 85 maxed to 18");

        // Test inventory item assignment, weight recount, and repair
        hero.SetInventoryItemId(0, GameFacts.GrimringItemId); // Grimring (80 oz)
        AssertEqual(hero.GetInventoryItemId(0), (ushort)181, "Slot 0 holds Grimring (#181)");
        AssertEqual(hero.ItemsNum, (byte)1, "ItemsNum recounted to 1");
        AssertEqual(hero.Load, (ushort)80, "Load recounted to 80 oz (Grimring weight, ITEMS.DAT record 181)");

        hero.SetInventoryFlags(0, HeroFormat.ItemFlagBroken | HeroFormat.ItemFlagEmpty);
        hero.SetInventoryQuantity(0, 0);
        hero.SetInventoryBf(0, 5);
        hero.SetInventoryRsLost(0, 2);
        hero.RepairAllEquipment();
        AssertEqual((byte)(hero.GetInventoryFlags(0) & HeroFormat.ItemFlagBroken), (byte)0, "RepairAllEquipment clears broken flag");
        AssertEqual(hero.GetInventoryQuantity(0), (short)1, "RepairInventorySlot restores Quantity >= 1 when clearing Empty/HalfEmpty");
        AssertEqual(hero.GetInventoryBf(0), (sbyte)0, "RepairAllEquipment clears BF");
        AssertEqual(hero.GetInventoryRsLost(0), (sbyte)0, "RepairAllEquipment clears RS lost");

        // Verify RepairInventorySlot only sets MagicRevealed on magic items
        hero.SetInventoryItemId(1, 1); // Mundane Sword
        hero.RepairInventorySlot(1);
        AssertEqual((byte)(hero.GetInventoryFlags(1) & HeroFormat.ItemFlagMagicRevealed), (byte)0, "RepairInventorySlot does not set MagicRevealed on mundane item");
        hero.SetInventoryFlags(1, HeroFormat.ItemFlagMagic);
        hero.RepairInventorySlot(1);
        AssertEqual((byte)(hero.GetInventoryFlags(1) & HeroFormat.ItemFlagMagicRevealed), HeroFormat.ItemFlagMagicRevealed, "RepairInventorySlot sets MagicRevealed when ItemFlagMagic is present");

        // Test SetInventoryItemId resets per-instance fields when item ID changes
        hero.SetInventoryQuantity(0, 12);
        hero.SetInventoryBf(0, 5);
        hero.SetInventoryFlags(0, HeroFormat.ItemFlagBroken);
        hero.SetInventoryItemId(0, 1); // Change from #181 to #1 (Sword)
        AssertEqual(hero.GetInventoryQuantity(0), (short)1, "SetInventoryItemId resets quantity to 1 on non-stackable item change");
        AssertEqual(hero.GetInventoryBf(0), (sbyte)0, "SetInventoryItemId resets BF to 0 on item change");
        AssertEqual(hero.GetInventoryFlags(0), (byte)0, "SetInventoryItemId resets flags to 0 on item change");

        // Test CureAllConditions revives dead hero with 0 LE to at least 1 LE
        hero.Le = 0;
        hero.Flags1 = HeroFormat.Flag1Dead;
        hero.CureAllConditions();
        AssertEqual(hero.Le, (short)1, "CureAllConditions raises 0 LE to 1 when reviving a dead hero");

        // Test MaxSpells only grants AE to spellcaster archetypes (7..12)
        var dwarfRaw = CreateSyntheticHeroBytes("ARBOSH", 6, 11, 1000, 40, 0); // Archetype 6 = Dwarf (non-caster)
        var dwarf = new HeroRecord(dwarfRaw);
        dwarf.MaxSpells();
        AssertEqual(dwarf.AeMax, (short)0, "MaxSpells does not grant AeMax to non-caster archetype (Dwarf)");
        AssertEqual(dwarf.Ae, (short)0, "MaxSpells does not grant Ae to non-caster archetype (Dwarf)");

        var mageRaw = CreateSyntheticHeroBytes("TAMION", 9, 5, 1000, 30, 40); // Archetype 9 = Magician (caster)
        var mage = new HeroRecord(mageRaw);
        mage.MaxSpells();
        AssertEqual(mage.AeMax, (short)250, "MaxSpells raises caster AeMax to 250");
        AssertEqual(mage.Ae, (short)250, "MaxSpells raises caster Ae to 250");

        // Test Deity == 0 (None) accepted by LooksLikeOccupiedHero and HeroRecord.Deity setter
        var elfRaw = CreateSyntheticHeroBytes("TALIMEE", 10, 0, 1000, 35, 35); // Archetype 10 = Green Elf, Deity 0 = None
        Assert(HeroFormat.LooksLikeOccupiedHero(elfRaw), "LooksLikeOccupiedHero accepts Deity == 0 (None)");
        var elf = new HeroRecord(elfRaw);
        elf.Deity = 0;
        AssertEqual(elf.Deity, (byte)0, "HeroRecord.Deity accepts 0 (None)");

        // Test Le / LeMax and Ae / AeMax coordination so LooksLikeOccupiedHero remains valid, without destructively clamping Le when typing LeMax
        elf.LeMax = 40;
        elf.Le = 900;
        AssertEqual(elf.LeMax, (short)900, "Setting Le > LeMax raises LeMax to keep hero valid");
        Assert(HeroFormat.LooksLikeOccupiedHero(elf.RawBytes), "Hero with raised Le/LeMax still passes LooksLikeOccupiedHero");
        elf.Le = 40;
        elf.LeMax = 2; // Simulate intermediate keystroke '2' while typing '250'
        elf.LeMax = 250;
        AssertEqual(elf.Le, (short)40, "Typing intermediate LeMax ('2' -> '250') does not destructively clamp Le down to 2");
        elf.Le = -5;
        AssertEqual(elf.Le, (short)-5, "HeroRecord.Le allows negative LE down to -100 for dying heroes");

        // Test inventory sub-setters no-op on empty slot (ItemId == 0)
        elf.SetInventoryItemId(10, 0);
        elf.ClearDirty();
        elf.SetInventoryQuantity(10, 5);
        elf.SetInventoryFlags(10, HeroFormat.ItemFlagMagic);
        elf.SetInventoryBf(10, 3);
        elf.SetInventoryRsLost(10, 1);
        Assert(!elf.HasDirtyBytes, "Inventory sub-setters no-op on empty slot (ItemId == 0)");

        // Test empty slot validation
        var emptyRaw = new byte[HeroFormat.RecordSize];
        Assert(HeroFormat.IsEmptySlot(emptyRaw), "All-zero record passes IsEmptySlot");
        Assert(!HeroFormat.LooksLikeOccupiedHero(emptyRaw), "All-zero record is not occupied");
    }

    private static void RunWorldStateChecks()
    {
        Console.WriteLine("-> WorldStateRecord layout & group synchronization...");

        var status = new byte[WorldStateFormat.LivePrefixLength];
        BinaryPrimitives.WriteUInt16LittleEndian(status.AsSpan(WorldStateFormat.XPrevRelOffset, 2), 4);
        BinaryPrimitives.WriteUInt16LittleEndian(status.AsSpan(WorldStateFormat.YPrevRelOffset, 2), 5);
        var world = new WorldStateRecord(status);
        world.Direction = 2;
        world.X = 9;
        world.Y = 8;
        world.CurrentTown = 1;
        world.DayOfMonth = 17;
        world.Month = 1;
        world.Year = 15;
        world.Hour = 8;
        world.Minute = 30;

        Assert(WorldStateFormat.LooksLikeStatusPrefix(world.RawPrefix), "Configured Thorwal WorldState passes LooksLikeStatusPrefix");
        AssertEqual(world.X, (ushort)9, "World X == 9");
        AssertEqual(world.Y, (ushort)8, "World Y == 8");
        AssertEqual(BinaryPrimitives.ReadUInt16LittleEndian(world.RawPrefix.Slice(WorldStateFormat.GroupXRelOffset, 2)), (ushort)9, "GroupX[0] synchronized to 9");
        AssertEqual(BinaryPrimitives.ReadUInt16LittleEndian(world.RawPrefix.Slice(WorldStateFormat.GroupYRelOffset, 2)), (ushort)8, "GroupY[0] synchronized to 8");
        AssertEqual(BinaryPrimitives.ReadUInt16LittleEndian(world.RawPrefix.Slice(WorldStateFormat.XPrevRelOffset, 2)), (ushort)4, "XPrev (4) is preserved untouched when X changes");
        AssertEqual(BinaryPrimitives.ReadUInt16LittleEndian(world.RawPrefix.Slice(WorldStateFormat.YPrevRelOffset, 2)), (ushort)5, "YPrev (5) is preserved untouched when Y changes");
        AssertEqual(world.RawPrefix[WorldStateFormat.GroupTownsRelOffset], (byte)1, "GroupTowns[0] synchronized to 1");
        AssertEqual(world.RawPrefix[WorldStateFormat.GroupDirectionsRelOffset], (byte)2, "GroupDirections[0] synchronized to 2");
        AssertEqual(world.Hour, 8, "Hour == 8");
        AssertEqual(world.Minute, 30, "Minute == 30");

        // Test Nameless Days (Month 13) day validation and clamping
        world.Month = 13;
        AssertEqual(world.DayOfMonth, (sbyte)5, "Setting Month = 13 clamps DayOfMonth from 17 to 5");
        Assert(WorldStateFormat.LooksLikeStatusPrefix(world.RawPrefix), "Month 13 Day 5 passes LooksLikeStatusPrefix");
        var invalidNameless = world.RawPrefix.ToArray();
        invalidNameless[WorldStateFormat.DayOfMonthRelOffset] = 6;
        Assert(!WorldStateFormat.LooksLikeStatusPrefix(invalidNameless), "Month 13 Day 6 is rejected by LooksLikeStatusPrefix");

        // Test single-field calendar edit from 0/0/0 initializes a complete valid date (including Month = 13 Nameless Days)
        var zeroCalendar = new WorldStateRecord(new byte[WorldStateFormat.LivePrefixLength]);
        zeroCalendar.DayOfMonth = 12;
        Assert(WorldStateFormat.LooksLikeStatusPrefix(zeroCalendar.RawPrefix), "Editing DayOfMonth from 0/0/0 initializes Month/Year so LooksLikeStatusPrefix passes");

        var zeroNameless = new WorldStateRecord(new byte[WorldStateFormat.LivePrefixLength]);
        zeroNameless.Month = 13;
        AssertEqual(zeroNameless.DayOfMonth, (sbyte)5, "Setting Month = 13 from 0/0/0 clamps default DayOfMonth (17) to 5");
        Assert(WorldStateFormat.LooksLikeStatusPrefix(zeroNameless.RawPrefix), "Setting Month = 13 from 0/0/0 produces a valid status prefix");

        // Test partial ClearDirtyRange
        world.ClearDirty();
        world.CurrentTown = 18;
        Assert(world.HasDirtyBytes, "WorldState HasDirtyBytes after CurrentTown change");
        world.ClearDirtyRange(WorldStateFormat.CurrentTownRelOffset, 1);
        Assert(world.HasDirtyBytes, "Partial ClearDirtyRange leaves GroupTowns[0] dirty");
        world.ClearDirtyRange(WorldStateFormat.GroupTownsRelOffset, 1);
        Assert(!world.HasDirtyBytes, "Clearing remaining dirty range clears HasDirtyBytes");
    }

    private static void RunSaveGameFileChecks()
    {
        Console.WriteLine("-> SaveGameFile (.GAM & .CHR) round-trip & backup...");

        string tempDir = Path.Combine(Path.GetTempPath(), "RoAFormatCheck_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        try
        {
            // 1. Test .CHR single-hero file
            string chrPath = Path.Combine(tempDir, "TESTHERO.CHR");
            byte[] chrBytes = CreateSyntheticHeroBytes("THORGAR", 5, 13, 5000, 55, 0);
            File.WriteAllBytes(chrPath, chrBytes);

            var chrSave = SaveGameFile.Load(chrPath);
            Assert(chrSave.IsCharacterFile, ".CHR recognized as single character file");
            AssertEqual(chrSave.Heroes[0].Name, "THORGAR", ".CHR hero name is THORGAR");
            chrSave.Heroes[0].Money = 77700;
            chrSave.Save();

            Assert(File.Exists(chrPath + ".bak"), ".CHR.bak one-shot backup created");
            var chrBackupBytes = File.ReadAllBytes(chrPath + ".bak");
            Assert(chrBackupBytes.AsSpan().SequenceEqual(chrBytes), ".CHR.bak matches original bytes verbatim");

            var chrReloaded = SaveGameFile.Load(chrPath);
            AssertEqual(chrReloaded.Heroes[0].Money, 77700, "Reloaded .CHR preserves edited Money");

            // Verify all-zero 1,754-byte .CHR is rejected
            bool rejectedEmptyChr = false;
            try
            {
                _ = SaveGameFile.LoadFromBytes("EMPTY.CHR", new byte[HeroFormat.RecordSize]);
            }
            catch (InvalidDataException)
            {
                rejectedEmptyChr = true;
            }
            Assert(rejectedEmptyChr, "SaveGameFile.LoadFromBytes rejects all-zero 1,754-byte .CHR file");

            // 2. Test .GAM party save file
            string gamPath = Path.Combine(tempDir, "TESTGAME.GAM");
            int chrSectionOff = SaveGameFile.MinGamHeaderSize + 128; // Include synthetic dungeon/town tail between status and heroes
            int gamLength = chrSectionOff + (7 * HeroFormat.RecordSize);
            byte[] gamBytes = new byte[gamLength];
            SaveGameFile.GamMagicBytes.CopyTo(gamBytes, SaveGameFile.GamMagicOffset);
            SaveGameFile.GamVersionBytes.CopyTo(gamBytes, SaveGameFile.GamVersionOffset);
            BinaryPrimitives.WriteUInt32LittleEndian(gamBytes.AsSpan(SaveGameFile.GamChrOffsetField, 4), (uint)chrSectionOff);

            // Configure plausible status
            gamBytes[SaveGameFile.GamStatusBlockOffset + WorldStateFormat.TotalHeroesRelOffset] = 6;
            gamBytes[SaveGameFile.GamStatusBlockOffset + WorldStateFormat.CurrentTownRelOffset] = 1;
            BinaryPrimitives.WriteUInt16LittleEndian(gamBytes.AsSpan(SaveGameFile.GamStatusBlockOffset + WorldStateFormat.XTargetRelOffset, 2), 9);
            BinaryPrimitives.WriteUInt16LittleEndian(gamBytes.AsSpan(SaveGameFile.GamStatusBlockOffset + WorldStateFormat.YTargetRelOffset, 2), 8);
            gamBytes[SaveGameFile.GamStatusBlockOffset + WorldStateFormat.DayOfMonthRelOffset] = 17;
            gamBytes[SaveGameFile.GamStatusBlockOffset + WorldStateFormat.MonthRelOffset] = 1;
            gamBytes[SaveGameFile.GamStatusBlockOffset + WorldStateFormat.YearRelOffset] = 15;

            // Populate sentinel bytes in the intermediate region so we can verify untouched preservation
            for (int k = SaveGameFile.MinGamHeaderSize; k < chrSectionOff; k++)
                gamBytes[k] = (byte)(0xA5 ^ (k & 0xFF));

            string[] partyNames = ["ARBOSH", "RHENAYA", "HJALDIS", "TALIMEE", "TAMION", "YARANO"];
            for (int i = 0; i < 6; i++)
            {
                var h = CreateSyntheticHeroBytes(partyNames[i], (byte)(i + 3), (byte)(i + 1), 1000 * (i + 1), 40, 20);
                h.CopyTo(gamBytes, chrSectionOff + i * HeroFormat.RecordSize);
            }

            File.WriteAllBytes(gamPath, gamBytes);

            var gamSave = SaveGameFile.Load(gamPath);
            Assert(!gamSave.IsCharacterFile, ".GAM recognized as party save file");
            AssertEqual(gamSave.ChrSectionOffset, chrSectionOff, ".GAM dynamic ChrSectionOffset parsed from +0x0010");
            AssertEqual(gamSave.Heroes.Count, 6, ".GAM loaded 6 heroes");
            AssertEqual(gamSave.Heroes[0].Name, "ARBOSH", ".GAM Hero 0 is ARBOSH");
            AssertEqual(gamSave.WorldState!.CurrentTown, (byte)1, ".GAM WorldState town is 1 (Thorwal)");

            // Verify unedited round-trip is byte-for-byte identical
            Assert(gamSave.ToBytes().AsSpan().SequenceEqual(gamBytes), "Unedited .GAM round-trips byte-for-byte");

            // Edit and save
            gamSave.Heroes[0].Le = 250;
            gamSave.Heroes[0].LeMax = 250;
            gamSave.WorldState.CurrentTown = 39; // Prem
            gamSave.Save();

            Assert(File.Exists(gamPath + ".bak"), ".GAM.bak one-shot backup created");
            var gamReloaded = SaveGameFile.Load(gamPath);
            AssertEqual(gamReloaded.Heroes[0].Le, (short)250, "Reloaded .GAM preserves Hero 0 LE");
            AssertEqual(gamReloaded.WorldState!.CurrentTown, (byte)39, "Reloaded .GAM preserves edited CurrentTown (39 = Prem)");

            // Verify intermediate region was untouched
            var reloadedRaw = File.ReadAllBytes(gamPath);
            bool intermediateUntouched = true;
            for (int k = SaveGameFile.MinGamHeaderSize; k < chrSectionOff; k++)
            {
                if (reloadedRaw[k] != (byte)(0xA5 ^ (k & 0xFF)))
                {
                    intermediateUntouched = false;
                    break;
                }
            }
            Assert(intermediateUntouched, ".GAM intermediate non-hero/non-status bytes preserved verbatim");
        }
        finally
        {
            try { Directory.Delete(tempDir, recursive: true); } catch { }
        }
    }

    private static void RunGameLocatorChecks()
    {
        Console.WriteLine("-> GameLocator (DGROUP + BIOS Data Area + 0xBC28 far pointer & structural fallback)...");

        const nint regionBase = 0x10000000;
        const int guestPad = 0x2020; // Non-zero padding inside DOSBox host allocation
        const nint guestBase = regionBase + guestPad;
        const int dsSeg = 0x160D;
        const nint dgroupAddr = guestBase + (dsSeg * 16);
        const ushort heroSeg = 0x2E7B;
        const ushort heroOff = 0x0004;
        const int heroLinear = (heroSeg * 16) + heroOff;
        const nint heroHostAddr = guestBase + heroLinear;

        byte[] guestRam = new byte[0x70000];

        // 1. Populate BIOS Data Area at guest linear +0x400
        BinaryPrimitives.WriteUInt16LittleEndian(guestRam.AsSpan(guestPad + GameLocator.BiosDataAreaLinearOffset, 2), GameLocator.ExpectedCom1Port);
        BinaryPrimitives.WriteUInt16LittleEndian(guestRam.AsSpan(guestPad + GameLocator.BiosMemorySizeLinearOffset, 2), GameLocator.ExpectedConventionalMemKb);

        // 2. Populate DGROUP anchors & validators
        int dgroupOffInRegion = guestPad + (dsSeg * 16);
        GameLocator.PrimaryAnchorBytes.CopyTo(guestRam, dgroupOffInRegion + GameLocator.PrimaryAnchorDgroupOffset);
        GameLocator.BorlandBannerBytes.CopyTo(guestRam, dgroupOffInRegion + GameLocator.BorlandBannerDgroupOffset);
        GameLocator.PauseStringBytes.CopyTo(guestRam, dgroupOffInRegion + GameLocator.PauseStringDgroupOffset);
        GameLocator.DsaVersionBytes.CopyTo(guestRam, dgroupOffInRegion + GameLocator.DsaVersionDgroupOffset);
        GameLocator.BladeDatBytes.CopyTo(guestRam, dgroupOffInRegion + GameLocator.BladeDatDgroupOffset);

        // 3. Populate plausible WorldState at DGROUP:0x2B5C
        int statusOff = dgroupOffInRegion + WorldStateFormat.DgroupBaseOffset;
        guestRam[statusOff + WorldStateFormat.CurrentTownRelOffset] = 1;
        BinaryPrimitives.WriteUInt16LittleEndian(guestRam.AsSpan(statusOff + WorldStateFormat.XTargetRelOffset, 2), 9);
        BinaryPrimitives.WriteUInt16LittleEndian(guestRam.AsSpan(statusOff + WorldStateFormat.YTargetRelOffset, 2), 8);
        guestRam[statusOff + WorldStateFormat.DayOfMonthRelOffset] = 17;
        guestRam[statusOff + WorldStateFormat.MonthRelOffset] = 1;
        guestRam[statusOff + WorldStateFormat.YearRelOffset] = 15;

        // 4. Write DGROUP:0xBC28 far pointer -> 2E7B:0004
        BinaryPrimitives.WriteUInt16LittleEndian(guestRam.AsSpan(dgroupOffInRegion + GameLocator.PartyFarPointerDgroupOffset, 2), heroOff);
        BinaryPrimitives.WriteUInt16LittleEndian(guestRam.AsSpan(dgroupOffInRegion + GameLocator.PartyFarPointerDgroupOffset + 2, 2), heroSeg);

        // 5. Write 6 heroes at 2E7B:0004
        int heroOffInRegion = guestPad + heroLinear;
        string[] names = ["ARBOSH", "RHENAYA", "HJALDIS", "TALIMEE", "TAMION", "YARANO"];
        for (int i = 0; i < 6; i++)
        {
            var h = CreateSyntheticHeroBytes(names[i], (byte)(i + 5), 1, 1000, 40, 20);
            h.CopyTo(guestRam, heroOffInRegion + (i * HeroFormat.RecordSize));
        }

        var locator = new GameLocator();
        var fakeMem = new FakeMemorySource((regionBase, guestRam));
        var locate = locator.Locate(fakeMem);
        Assert(locate.Found, "GameLocator locates primary DGROUP + 0xBC28 fixture");
        Assert(!locate.UsedStructuralFallback, "Primary locate did not use structural fallback");
        AssertEqual(locate.ValidatorCount, 4, "4/4 DGROUP validators matched");
        AssertEqual(locate.GuestLinearZeroAddress, guestBase, "Resolved GuestLinearZeroAddress via BIOS Data Area");
        AssertEqual(locate.DgroupAddress, dgroupAddr, "Resolved DgroupAddress");
        AssertEqual(locate.PartyBufferAddress, heroHostAddr, "Resolved PartyBufferAddress via 0xBC28 far pointer");
        AssertEqual(locate.WorldStateAddress, dgroupAddr + WorldStateFormat.DgroupBaseOffset, "Resolved WorldStateAddress");
        AssertEqual(locate.OccupiedHeroCount, 6, "Counted 6 occupied heroes");
        Assert(GameLocator.StillValid(fakeMem, locate), "StillValid returns true on valid locate");

        // Test StillValid detects when DGROUP:0xBC28 far pointer changes on in-game load/realloc
        byte[] mutatedPtrRam = (byte[])guestRam.Clone();
        BinaryPrimitives.WriteUInt16LittleEndian(mutatedPtrRam.AsSpan(dgroupOffInRegion + GameLocator.PartyFarPointerDgroupOffset + 2, 2), (ushort)(heroSeg + 0x100));
        var mutatedPtrMem = new FakeMemorySource((regionBase, mutatedPtrRam));
        Assert(!GameLocator.StillValid(mutatedPtrMem, locate), "StillValid returns false when 0xBC28 far pointer moves");

        // Test structural fallback when DGROUP anchor is absent
        byte[] structuralOnlyRam = new byte[0x50000];
        Array.Copy(guestRam, heroOffInRegion, structuralOnlyRam, 0x8000, GameFacts.PartyBufferSize);
        var structuralMem = new FakeMemorySource((regionBase, structuralOnlyRam));
        var fallbackLocate = locator.Locate(structuralMem);
        Assert(fallbackLocate.Found, "Structural fallback locates 7-slot hero buffer without DGROUP");
        Assert(fallbackLocate.UsedStructuralFallback, "Fallback reports UsedStructuralFallback == true");
        AssertEqual(fallbackLocate.PartyBufferAddress, regionBase + 0x8000, "Structural fallback finds exact buffer offset");
        AssertEqual(fallbackLocate.OccupiedHeroCount, 6, "Structural fallback finds 6 occupied heroes");
        Assert(GameLocator.StillValid(structuralMem, fallbackLocate), "StillValid returns true when structural fallback party has occupied heroes");

        // Zeroing all slots of a structural fallback party causes StillValid to return false
        byte[] zeroedStructuralRam = new byte[0x50000];
        var zeroedStructuralMem = new FakeMemorySource((regionBase, zeroedStructuralRam));
        Assert(!GameLocator.StillValid(zeroedStructuralMem, fallbackLocate), "StillValid returns false when structural fallback buffer becomes all-zero");

        // Test that a DGROUP-backed locate with fewer occupied heroes outranks a structural fallback with more occupied heroes
        byte[] oneHeroDgroupRam = new byte[0x70000];
        BinaryPrimitives.WriteUInt16LittleEndian(oneHeroDgroupRam.AsSpan(guestPad + GameLocator.BiosDataAreaLinearOffset, 2), GameLocator.ExpectedCom1Port);
        BinaryPrimitives.WriteUInt16LittleEndian(oneHeroDgroupRam.AsSpan(guestPad + GameLocator.BiosMemorySizeLinearOffset, 2), GameLocator.ExpectedConventionalMemKb);
        GameLocator.PrimaryAnchorBytes.CopyTo(oneHeroDgroupRam, dgroupOffInRegion + GameLocator.PrimaryAnchorDgroupOffset);
        GameLocator.BorlandBannerBytes.CopyTo(oneHeroDgroupRam, dgroupOffInRegion + GameLocator.BorlandBannerDgroupOffset);
        GameLocator.PauseStringBytes.CopyTo(oneHeroDgroupRam, dgroupOffInRegion + GameLocator.PauseStringDgroupOffset);
        GameLocator.DsaVersionBytes.CopyTo(oneHeroDgroupRam, dgroupOffInRegion + GameLocator.DsaVersionDgroupOffset);
        GameLocator.BladeDatBytes.CopyTo(oneHeroDgroupRam, dgroupOffInRegion + GameLocator.BladeDatDgroupOffset);
        BinaryPrimitives.WriteUInt16LittleEndian(oneHeroDgroupRam.AsSpan(dgroupOffInRegion + GameLocator.PartyFarPointerDgroupOffset, 2), heroOff);
        BinaryPrimitives.WriteUInt16LittleEndian(oneHeroDgroupRam.AsSpan(dgroupOffInRegion + GameLocator.PartyFarPointerDgroupOffset + 2, 2), heroSeg);
        var soloHero = CreateSyntheticHeroBytes("SOLOHERO", 5, 1, 500, 40, 0);
        soloHero.CopyTo(oneHeroDgroupRam, heroOffInRegion);
        var dgroupPriorityMem = new FakeMemorySource((regionBase, oneHeroDgroupRam), (regionBase + 0x100000, structuralOnlyRam));
        var dgroupPriorityResult = locator.Locate(dgroupPriorityMem);
        Assert(dgroupPriorityResult.Found && !dgroupPriorityResult.UsedStructuralFallback, "DGROUP-backed 1-hero candidate outranks structural 6-hero decoy");
        AssertEqual(dgroupPriorityResult.OccupiedHeroCount, 1, "Selected DGROUP-backed 1-hero party");

        // Test empty memory returns NotFound
        var emptyMem = new FakeMemorySource((regionBase, new byte[0x20000]));
        Assert(!locator.Locate(emptyMem).Found, "Empty memory returns Found == false");

        // Test cancellation honoured
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        bool threwCancel = false;
        try
        {
            _ = locator.Locate(fakeMem, cts.Token);
        }
        catch (OperationCanceledException)
        {
            threwCancel = true;
        }
        Assert(threwCancel, "Cancelled token throws OperationCanceledException immediately");
    }

    private static void RunViewModelAndXamlChecks()
    {
        Console.WriteLine("-> ViewModels & XAML smoke test...");

        using var vm = new MainViewModel(customMemorySource: null, startTimer: false);
        AssertEqual(vm.Heroes.Count, 7, "MainViewModel initializes 7 hero slot ViewModels");
        Assert(vm.SelectedHero is not null, "SelectedHero defaults to slot 0");
        AssertEqual(vm.FilteredItems.Count, 253, "FilteredItems defaults to 253 obtainable items");
        AssertEqual(vm.FilteredSpells.Count, 85, "FilteredSpells defaults to 85 spells");
        AssertEqual(vm.FilteredSkills.Count, 52, "FilteredSkills defaults to 52 skills");

        vm.ReferenceFilter = "GRIMRING";
        AssertEqual(vm.FilteredItems.Count, 1, "Filtering by 'GRIMRING' leaves 1 item");
        AssertEqual(vm.FilteredItems[0].Id, (ushort)181, "Filtered GRIMRING is item #181");
        vm.ReferenceFilter = string.Empty;

        // Test MainViewModel against a synthetic live memory fixture
        const nint regionBase = 0x10000000;
        const int guestPad = 0x2020;
        const int dsSeg = 0x160D;
        const ushort heroSeg = 0x2E7B;
        const ushort heroOff = 0x0004;
        const int heroLinear = (heroSeg * 16) + heroOff;
        byte[] liveRam = new byte[0x70000];
        BinaryPrimitives.WriteUInt16LittleEndian(liveRam.AsSpan(guestPad + GameLocator.BiosDataAreaLinearOffset, 2), GameLocator.ExpectedCom1Port);
        BinaryPrimitives.WriteUInt16LittleEndian(liveRam.AsSpan(guestPad + GameLocator.BiosMemorySizeLinearOffset, 2), GameLocator.ExpectedConventionalMemKb);
        int dgroupOff = guestPad + (dsSeg * 16);
        GameLocator.PrimaryAnchorBytes.CopyTo(liveRam, dgroupOff + GameLocator.PrimaryAnchorDgroupOffset);
        GameLocator.BorlandBannerBytes.CopyTo(liveRam, dgroupOff + GameLocator.BorlandBannerDgroupOffset);
        GameLocator.PauseStringBytes.CopyTo(liveRam, dgroupOff + GameLocator.PauseStringDgroupOffset);
        GameLocator.DsaVersionBytes.CopyTo(liveRam, dgroupOff + GameLocator.DsaVersionDgroupOffset);
        GameLocator.BladeDatBytes.CopyTo(liveRam, dgroupOff + GameLocator.BladeDatDgroupOffset);
        int statusOff = dgroupOff + WorldStateFormat.DgroupBaseOffset;
        liveRam[statusOff + WorldStateFormat.CurrentTownRelOffset] = 1;
        BinaryPrimitives.WriteUInt16LittleEndian(liveRam.AsSpan(statusOff + WorldStateFormat.XTargetRelOffset, 2), 9);
        BinaryPrimitives.WriteUInt16LittleEndian(liveRam.AsSpan(statusOff + WorldStateFormat.YTargetRelOffset, 2), 8);
        liveRam[statusOff + WorldStateFormat.DayOfMonthRelOffset] = 17;
        liveRam[statusOff + WorldStateFormat.MonthRelOffset] = 1;
        liveRam[statusOff + WorldStateFormat.YearRelOffset] = 15;
        BinaryPrimitives.WriteUInt16LittleEndian(liveRam.AsSpan(dgroupOff + GameLocator.PartyFarPointerDgroupOffset, 2), heroOff);
        BinaryPrimitives.WriteUInt16LittleEndian(liveRam.AsSpan(dgroupOff + GameLocator.PartyFarPointerDgroupOffset + 2, 2), heroSeg);
        var heroBytes = CreateSyntheticHeroBytes("ARBOSH", 6, 11, 1000, 40, 0);
        heroBytes.CopyTo(liveRam, guestPad + heroLinear);

        using var liveVm = new MainViewModel(new FakeMemorySource((regionBase, liveRam)), startTimer: false);
        liveVm.AttachAndLocate();
        Assert(liveVm.IsLiveLocated, "MainViewModel AttachAndLocate succeeds against synthetic RAM");
        Assert(liveVm.CanActOnSelectedHero, "CanActOnSelectedHero is true for occupied Slot 0");
        Assert(liveVm.CanEditTownId, "CanEditTownId is true when LocationType == 0");

        // Test GiveGrimringHeroCommand places item #181 in first empty knapsack slot (slot 7) and never overwrites equipped slot 3
        liveVm.SelectedHero!.Inventory[3].ItemId = 1; // Equipped Sword in right hand (slot 3)
        liveVm.GiveGrimringHeroCommand.Execute(null);
        AssertEqual(liveVm.SelectedHero.Inventory[3].ItemId, (ushort)1, "GiveGrimring does not overwrite equipped Right Hand (slot 3)");
        AssertEqual(liveVm.SelectedHero.Inventory[7].ItemId, GameFacts.GrimringItemId, "GiveGrimring places item #181 in first empty knapsack slot (slot 7)");

        // Fill all knapsack slots (7..22) and verify GiveGrimring refuses without overwriting any slot
        for (int s = 7; s < GameFacts.InventorySlotCount; s++)
            liveVm.SelectedHero.Inventory[s].ItemId = 2;
        liveVm.GiveGrimringHeroCommand.Execute(null);
        Assert(liveVm.StatusMessage.Contains("full", StringComparison.OrdinalIgnoreCase), "GiveGrimring reports full knapsack when slots 7..22 are occupied");
        AssertEqual(liveVm.SelectedHero.Inventory[3].ItemId, (ushort)1, "Full knapsack refusal leaves slot 3 untouched");

        // Test GiveSelectedReferenceItemCommand places selected item into first freed knapsack slot
        liveVm.SelectedHero.Inventory[8].ClearSlotCommand.Execute(null);
        liveVm.SelectedReferenceItem = ItemBook.FindById(221); // BAG
        Assert(liveVm.CanGiveSelectedReferenceItem, "CanGiveSelectedReferenceItem is true when BAG is selected");
        liveVm.GiveSelectedReferenceItemCommand.Execute(null);
        AssertEqual(liveVm.SelectedHero.Inventory[8].ItemId, (ushort)221, "GiveSelectedReferenceItemCommand places BAG (#221) in knapsack slot #8");

        // Test RepairAllHeroCommand repairs broken knapsack/equipped items
        liveVm.SelectedHero.Inventory[3].IsBroken = true;
        liveVm.RepairAllHeroCommand.Execute(null);
        Assert(!liveVm.SelectedHero.Inventory[3].IsBroken, "RepairAllHeroCommand clears Broken flag on equipped item");

        // Test baseline slot identity guard when user renames hero AND live slot changes underneath before WriteChanges
        liveVm.AutoRefresh = false;
        liveVm.SelectedHero.Name = "RENAMED";
        HeroFormat.WriteAsciiString(liveRam.AsSpan( guestPad + heroLinear + HeroFormat.NameOffset, HeroFormat.NameFieldLength), "IMPOSTOR");
        bool renameWriteOk = liveVm.WriteChanges();
        Assert(!renameWriteOk, "WriteChanges refuses write when live slot name changed from baseline even if Name is dirty");
        HeroFormat.WriteAsciiString(liveRam.AsSpan(guestPad + heroLinear + HeroFormat.NameOffset, HeroFormat.NameFieldLength), "ARBOSH");
        Assert(liveVm.WriteChanges(), "WriteChanges succeeds when live slot still matches baseline name");
        AssertEqual(HeroFormat.ReadAsciiString(liveRam.AsSpan(guestPad + heroLinear + HeroFormat.NameOffset, HeroFormat.NameFieldLength)), "RENAMED", "Live hero name updated to RENAMED");
        liveVm.AutoRefresh = true;

        // Test live CurrentTown guard when LocationType != 0 (inside building/temple/dungeon)
        liveRam[statusOff + WorldStateFormat.LocationTypeRelOffset] = 2; // Temple
        liveVm.ReadFromSource();
        Assert(!liveVm.CanEditTownId, "CanEditTownId is false in live mode when LocationType != 0");
        liveVm.CurrentTown = 39; // Attempt to change town while inside temple
        AssertEqual(liveVm.CurrentTown, (byte)1, "CurrentTown edit is refused in live mode when LocationType != 0");

        // Test WriteChanges refuses staged town edit if party enters a building before WriteChanges is clicked
        liveRam[statusOff + WorldStateFormat.LocationTypeRelOffset] = 0; // Back on street
        liveVm.ReadFromSource();
        liveVm.CurrentTown = 39; // Stage town change while LocationType == 0
        liveRam[statusOff + WorldStateFormat.LocationTypeRelOffset] = 3; // Party enters tavern before WriteChanges
        bool writeOk = liveVm.WriteChanges();
        Assert(!writeOk, "WriteChanges refuses staged CurrentTown edit when live LocationType != 0");
        AssertEqual(liveRam[statusOff + WorldStateFormat.CurrentTownRelOffset], (byte)1, "Live CurrentTown byte remains 1 when town write is refused");
        liveRam[statusOff + WorldStateFormat.LocationTypeRelOffset] = 0;
        liveVm.ReadFromSource();

        // Test FreezeLe revives dead/unconscious hero and reads live LeMax
        int hero0Off = guestPad + heroLinear;
        BinaryPrimitives.WriteInt16LittleEndian(liveRam.AsSpan(hero0Off + HeroFormat.LeOffset, 2), 0);
        liveRam[hero0Off + HeroFormat.Flags1Offset] = (byte)(HeroFormat.Flag1Dead | HeroFormat.Flag1Unconscious);
        liveVm.FreezeLe = true;
        liveVm.OnPollTick();
        AssertEqual(BinaryPrimitives.ReadInt16LittleEndian(liveRam.AsSpan(hero0Off + HeroFormat.LeOffset, 2)), (short)40, "FreezeLe restores live LE to live LeMax (40)");
        AssertEqual((byte)(liveRam[hero0Off + HeroFormat.Flags1Offset] & (HeroFormat.Flag1Dead | HeroFormat.Flag1Unconscious)), (byte)0, "FreezeLe clears Dead and Unconscious flags in live memory");
        liveVm.FreezeLe = false;

        // Test OnPollTick roster change preserves dirty edits on unchanged slot 0 when slot 1 changes
        liveVm.SelectedHero.Money = 123456;
        var secondHero = CreateSyntheticHeroBytes("RHENAYA", 9, 5, 800, 30, 40);
        secondHero.CopyTo(liveRam, hero0Off + HeroFormat.RecordSize);
        liveVm.OnPollTick();
        AssertEqual(liveVm.Heroes[0].Money, 123456, "OnPollTick preserves pending Money edit on unchanged Slot 0 when Slot 1 joins");
        AssertEqual(liveVm.Heroes[1].Name, "RHENAYA", "OnPollTick loads newly joined hero in Slot 1");

        // Test LoadOfflineFile detaches live mode cleanly
        string tempChr = Path.Combine(Path.GetTempPath(), "RoAVmTest_" + Guid.NewGuid().ToString("N") + ".CHR");
        try
        {
            File.WriteAllBytes(tempChr, CreateSyntheticHeroBytes("OFFLINE", 5, 1, 2500, 50, 0));
            liveVm.LoadOfflineFile(tempChr);
            Assert(liveVm.HasLoadedSaveFile, "LoadOfflineFile sets HasLoadedSaveFile == true");
            Assert(!liveVm.IsLiveLocated, "LoadOfflineFile clears IsLiveLocated");
            AssertEqual(liveVm.SelectedHero!.Name, "OFFLINE", "LoadOfflineFile binds offline hero");
        }
        finally
        {
            try { File.Delete(tempChr); } catch { }
        }

        // XAML smoke test on STA thread
        Exception? xamlEx = null;
        var sta = new Thread(() =>
        {
            try
            {
                using var windowVm = new MainViewModel(customMemorySource: null, startTimer: false);
                var window = new MainWindow(windowVm);
                _ = window.Title;
            }
            catch (Exception ex)
            {
                xamlEx = ex;
            }
        });
        sta.SetApartmentState(ApartmentState.STA);
        sta.Start();
        sta.Join();
        Assert(xamlEx is null, $"MainWindow XAML instantiation succeeded ({xamlEx?.Message ?? "OK"})");
    }

    private static void RunShippedGogAssetsChecks()
    {
        const string gogRoot = @"C:\Program Files (x86)\GOG Galaxy\Games\Realms of Arkania";
        const string gameDir = @"C:\Program Files (x86)\GOG Galaxy\Games\Realms of Arkania\GAME";

        string startGam = Path.Combine(gameDir, "START___.GAM");
        if (!File.Exists(startGam) && Directory.Exists(gogRoot))
        {
            string? cloudStart = Directory.EnumerateFiles(gogRoot, "START___.GAM", SearchOption.AllDirectories).FirstOrDefault();
            if (cloudStart is not null)
            {
                startGam = cloudStart;
            }
        }

        if (!File.Exists(startGam))
        {
            Console.WriteLine("-> [SKIP] Shipped GOG files not present on this machine.");
            return;
        }

        Console.WriteLine($"-> Shipped GOG assets verification ({startGam})...");
        var save = SaveGameFile.Load(startGam);
        Assert(!save.IsCharacterFile, "START___.GAM is a party save file");
        var actualNames = save.Heroes.Take(6).Select(h => h.Name).OrderBy(n => n, StringComparer.Ordinal).ToArray();
        string[] expectedNames = ["ARBOSH", "HJALDIS", "RHENAYA", "TALIMEE", "TAMION", "YARANO"];
        for (int i = 0; i < expectedNames.Length; i++)
        {
            AssertEqual(actualNames[i], expectedNames[i], $"START___.GAM contains starter hero {expectedNames[i]}");
        }

        Assert(save.WorldState is not null && WorldStateFormat.LooksLikeStatusPrefix(save.WorldState.RawPrefix), "START___.GAM WorldState is plausible");
        AssertEqual(save.WorldState!.CurrentTown, (byte)1, "START___.GAM starts in Thorwal (Town 1)");
        AssertEqual(save.WorldState.X, (ushort)9, "START___.GAM starts at X=9");
        AssertEqual(save.WorldState.Y, (ushort)8, "START___.GAM starts at Y=8");
        AssertEqual(save.WorldState.DayOfMonth, (sbyte)17, "START___.GAM starts on Day 17");
        AssertEqual(save.WorldState.Month, (sbyte)1, "START___.GAM starts in Month 1 (Praios)");
        AssertEqual(save.WorldState.Year, (sbyte)15, "START___.GAM starts in Year 15 Hal");

        RunShippedItemTableChecks(gogRoot);
    }

    /// <summary>
    /// Compares every ItemBook row with the game's own ITEMNAME / ITEMS.DAT, read out of the shipped BLADE.DAT
    /// through the 308-name directory BLADEM.EXE carries at its PrimaryAnchorBytes, and checks that the
    /// executable's own Grimring tests use <see cref="GameFacts.GrimringItemId"/>.
    /// </summary>
    private static void RunShippedItemTableChecks(string gogRoot)
    {
        string? exePath = Directory.EnumerateFiles(gogRoot, GameFacts.ExeName, SearchOption.AllDirectories).FirstOrDefault();
        string? datPath = exePath is null ? null : Path.Combine(Path.GetDirectoryName(exePath)!, GameFacts.ArchiveName);
        if (exePath is null || datPath is null || !File.Exists(datPath))
        {
            Console.WriteLine("-> [SKIP] Shipped BLADEM.EXE / BLADE.DAT not present; item table not compared.");
            return;
        }

        Console.WriteLine($"-> Shipped item table verification ({datPath})...");
        byte[] exe = File.ReadAllBytes(exePath);
        byte[] dat = File.ReadAllBytes(datPath);

        int directory = exe.AsSpan().IndexOf(GameLocator.PrimaryAnchorBytes);
        Assert(directory > 0, "BLADEM.EXE carries the BLADE.DAT name directory");
        if (directory <= 0) return;
        const int entryCount = 308;
        var names = new List<string>(entryCount);
        for (int i = 0, p = directory; i < entryCount; i++)
        {
            int end = Array.IndexOf(exe, (byte)0, p);
            names.Add(Encoding.ASCII.GetString(exe, p, end - p));
            p = end + 1;
        }

        byte[] Entry(string name)
        {
            int slot = names.IndexOf(name);
            int start = BinaryPrimitives.ReadInt32LittleEndian(dat.AsSpan(slot * 4, 4));
            int next = slot + 1 < entryCount ? BinaryPrimitives.ReadInt32LittleEndian(dat.AsSpan((slot + 1) * 4, 4)) : dat.Length;
            return dat[start..next];
        }

        AssertEqual(names.IndexOf("ITEMNAME"), 208, "ITEMNAME is BLADE.DAT slot 208");
        AssertEqual(names.IndexOf("ITEMS.DAT"), 220, "ITEMS.DAT is BLADE.DAT slot 220");
        string[] templates = Encoding.ASCII.GetString(Entry("ITEMNAME")).Split('\0');
        byte[] records = Entry("ITEMS.DAT");
        Assert(templates.Length >= ItemBook.All.Count && records.Length >= ItemBook.All.Count * 12, "ITEMNAME / ITEMS.DAT hold at least 254 entries");
        if (templates.Length < ItemBook.All.Count || records.Length < ItemBook.All.Count * 12) return;

        int mismatches = 0;
        foreach (var item in ItemBook.All)
        {
            ReadOnlySpan<byte> r = records.AsSpan(item.Id * 12, 12);
            bool same = item.RawTemplate == templates[item.Id]
                && item.Flags == r[2]
                && item.Subtype == r[3]
                && item.WeightOz == BinaryPrimitives.ReadUInt16LittleEndian(r[5..])
                && item.PriceUnit == r[7]
                && item.BasePrice == BinaryPrimitives.ReadUInt16LittleEndian(r[8..])
                && item.IsMagic == (r[11] != 0);
            if (!same)
            {
                mismatches++;
                Console.Error.WriteLine($"   item {item.Id}: ItemBook '{item.RawTemplate}' vs ITEMNAME '{templates[item.Id]}' / ITEMS.DAT {Convert.ToHexString(r)}");
            }
        }
        AssertEqual(mismatches, 0, "Every ItemBook row (0..253) matches ITEMNAME + ITEMS.DAT in the shipped BLADE.DAT");
        AssertEqual(templates[GameFacts.GrimringItemId], "THE SWORD GRIMRING..", "Shipped ITEMNAME[GrimringItemId] is THE SWORD GRIMRING");

        // cmp word ptr es:[bx+0x1C0], 0xB5 (right-hand slot, BLADEM.EXE file 0x2FCE5) and
        // cmp word ptr [bp-0x10], 0xB5 ahead of "add si, 5" (the damage bonus, file 0x36E50).
        byte[] lo = BitConverter.GetBytes(GameFacts.GrimringItemId);
        Assert(exe.AsSpan().IndexOf(new byte[] { 0x81, 0xBF, 0xC0, 0x01, lo[0], lo[1] }) == 0x2FCE6, "BLADEM.EXE tests the right-hand slot (hero +0x1C0) for GrimringItemId at 0x2FCE5");
        Assert(exe.AsSpan().IndexOf(new byte[] { 0x81, 0x7E, 0xF0, lo[0], lo[1] }) == 0x36E50, "BLADEM.EXE's +5 weapon-damage bonus tests GrimringItemId at 0x36E50");
    }

    private static byte[] CreateSyntheticHeroBytes(
        string name,
        byte archetype,
        byte deity,
        int moneyHeller,
        short le,
        short ae)
    {
        byte[] raw = new byte[HeroFormat.RecordSize];
        HeroFormat.WriteAsciiString(raw.AsSpan(HeroFormat.NameOffset, HeroFormat.NameFieldLength), name);
        HeroFormat.WriteAsciiString(raw.AsSpan(HeroFormat.AliasOffset, HeroFormat.NameFieldLength), name);

        raw[HeroFormat.ItemsNumOffset] = 0;
        raw[HeroFormat.ArchetypeOffset] = archetype;
        raw[HeroFormat.SexOffset] = 0;
        raw[HeroFormat.DeityOffset] = deity;
        raw[HeroFormat.LevelOffset] = 4;
        BinaryPrimitives.WriteInt32LittleEndian(raw.AsSpan(HeroFormat.ExperienceOffset, 4), 1500);
        BinaryPrimitives.WriteInt32LittleEndian(raw.AsSpan(HeroFormat.MoneyOffset, 4), moneyHeller);

        for (int i = 0; i < 7; i++)
        {
            int cell = HeroFormat.AttributesOffset + (i * HeroFormat.AttributeStride);
            raw[cell] = 13;
            raw[cell + 1] = 13;
        }
        for (int i = 7; i < 14; i++)
        {
            int cell = HeroFormat.AttributesOffset + (i * HeroFormat.AttributeStride);
            raw[cell] = 3;
            raw[cell + 1] = 3;
        }

        BinaryPrimitives.WriteInt16LittleEndian(raw.AsSpan(HeroFormat.LeOffset, 2), le);
        BinaryPrimitives.WriteInt16LittleEndian(raw.AsSpan(HeroFormat.LeMaxOffset, 2), le);
        BinaryPrimitives.WriteInt16LittleEndian(raw.AsSpan(HeroFormat.AeOffset, 2), ae);
        BinaryPrimitives.WriteInt16LittleEndian(raw.AsSpan(HeroFormat.AeMaxOffset, 2), ae);
        raw[HeroFormat.MrOffset] = 5;
        raw[HeroFormat.AtpaBaseOffset] = 8;

        for (int i = 0; i < 7; i++)
        {
            raw[HeroFormat.AtWeaponOffset + i] = 10;
            raw[HeroFormat.PaWeaponOffset + i] = 8;
        }

        raw[HeroFormat.GroupNoOffset] = 1;
        return raw;
    }

    private sealed class FakeMemorySource : IMemorySource
    {
        private readonly List<(nint BaseAddress, byte[] Data)> _regions = [];

        public FakeMemorySource(params (nint BaseAddress, byte[] Data)[] regions)
        {
            _regions.AddRange(regions);
        }

        public bool IsAttached => true;
        public int ProcessId => 1234;
        public string ProcessName => "DOSBox";

        public IReadOnlyList<MemoryRegion> GetReadableRegions()
        {
            return _regions.Select(r => new MemoryRegion((nuint)r.BaseAddress, (nuint)r.Data.Length)).ToList();
        }

        public bool ReadBytes(nint address, Span<byte> buffer)
        {
            byte[]? bytes = ReadBytes(address, buffer.Length);
            if (bytes is null)
                return false;
            bytes.AsSpan().CopyTo(buffer);
            return true;
        }

        public byte[]? ReadBytes(nint address, int count)
        {
            foreach (var (baseAddr, data) in _regions)
            {
                if (address >= baseAddr && address + count <= baseAddr + data.Length)
                {
                    int offset = (int)(address - baseAddr);
                    byte[] copy = new byte[count];
                    Array.Copy(data, offset, copy, 0, count);
                    return copy;
                }
            }
            return null;
        }

        public bool WriteBytes(nint address, ReadOnlySpan<byte> data)
        {
            foreach (var (baseAddr, regionData) in _regions)
            {
                if (address >= baseAddr && address + data.Length <= baseAddr + regionData.Length)
                {
                    int offset = (int)(address - baseAddr);
                    data.CopyTo(regionData.AsSpan(offset, data.Length));
                    return true;
                }
            }
            return false;
        }

        public void Dispose() { }
    }
}
