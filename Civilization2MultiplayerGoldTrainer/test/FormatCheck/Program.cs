// Headless verification harness for the Civilization II Multiplayer Gold Edition trainer.
//
// Needs no running game and no copyrighted files: everything is asserted against constants pinned to
// the addresses the reverse engineering established, or against a synthetic world laid out both as a
// fake process and as a save file. Two further groups run only when they can — one against an
// installed copy of the game, one (with --live) against a running one — and are skipped with a note
// rather than failed when they cannot. Exits 0 when every check passes, 1 otherwise.
//
//   dotnet run --project test\FormatCheck
//   dotnet run --project test\FormatCheck -- --live          also attach, read-only, to a running game
//   dotnet run --project test\FormatCheck -- --no-install    skip the installed-game group

using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Civilization2MultiplayerGoldTrainer;
using Civilization2MultiplayerGoldTrainer.Game;
using Civilization2MultiplayerGoldTrainer.Memory;
using Civilization2MultiplayerGoldTrainer.ViewModels;
using FormatCheck;
using GameTrainers.Common.Memory;

int checks = 0, failures = 0;

void Check(string name, bool condition)
{
    checks++;
    if (condition) return;
    failures++;
    Console.WriteLine($"  FAIL  {name}");
}

void Equal<T>(string name, T actual, T expected)
{
    checks++;
    if (EqualityComparer<T>.Default.Equals(actual, expected)) return;
    failures++;
    Console.WriteLine($"  FAIL  {name}: expected {expected}, got {actual}");
}

void Group(string title) => Console.WriteLine(title);

const uint ImageBase = Civ2Layout.ImageBase;
const int CivSize = Civ2Layout.CivSize, CitySize = Civ2Layout.CitySize, UnitSize = Civ2Layout.UnitSize;

// Number of bytes that differ between two equally long buffers.
static int Differences(ReadOnlySpan<byte> a, ReadOnlySpan<byte> b)
{
    int n = 0;
    for (int i = 0; i < a.Length; i++) if (a[i] != b[i]) n++;
    return n;
}

static SaveFile NewSave(SyntheticWorld? world = null) =>
    SaveFile.Parse((world ?? new SyntheticWorld()).ToSave(), "", out _)!;

// =================================================================================================
Group("Build fingerprint and game facts");
// =================================================================================================

Equal("process name", GameFacts.ProcessName, "civ2");
Equal("known PE timestamp", GameFacts.KnownTimeDateStamp, 0x365099B4u);
Equal("known file size", GameFacts.KnownFileSize, 1_970_688);
Equal("timestamp decodes to the CD's link date",
    DateTimeOffset.FromUnixTimeSeconds(GameFacts.KnownTimeDateStamp).UtcDateTime, new DateTime(1998, 11, 16, 21, 31, 32, DateTimeKind.Utc));
Check("version string names the build", GameFacts.KnownVersionString.StartsWith("5.2.5f"));
Equal("civ slots", GameFacts.MaxCivs, 8);
Equal("city slots", GameFacts.MaxCities, 256);
Equal("unit slots", GameFacts.MaxUnits, 2048);
Equal("advances", GameFacts.TechCount, 100);
Equal("improvement entries", GameFacts.ImprovementCount, 67);
Equal("first wonder + wonders = table size", GameFacts.FirstWonderId + GameFacts.WonderCount, GameFacts.ImprovementCount);
Equal("unit types", GameFacts.UnitTypeCount, 62);
Equal("governments", GameFacts.GovernmentCount, 7);
Equal("treasury cap", GameFacts.MaxTreasury, 30_000);
Check("research bank fits an int16", GameFacts.ResearchBank <= short.MaxValue);
Check("box cap fits an int16", GameFacts.MaxBox <= short.MaxValue);
Check("target hints are lower-case for case-insensitive matching", GameFacts.TargetHints.All(h => h == h.ToLowerInvariant()));
Equal("year formats B.C.", GameFacts.FormatYear(-4000), "4000 B.C.");
Equal("year formats A.D.", GameFacts.FormatYear(1850), "A.D. 1850");
Equal("six difficulty levels", GameFacts.Difficulties.Length, 6);

// =================================================================================================
Group("Layout constants pinned to the recovered absolute addresses");
// =================================================================================================
// Written as VA - ImageBase so a mistyped RVA cannot silently shift the table: each line restates the
// address the live correlation against a save file established.

Equal("unit types", Civ2Layout.RvaUnitTypes, 0x5CFDD8 - ImageBase);
Equal("government names", Civ2Layout.RvaGovernmentNames, 0x5D05C0 - ImageBase);
Equal("tribe names", Civ2Layout.RvaNames, 0x5D0918 - ImageBase);
Equal("improvements", Civ2Layout.RvaImprovements, 0x5D10A8 - ImageBase);
Equal("civs", Civ2Layout.RvaCivs, 0x5D12C0 - ImageBase);
Equal("cities", Civ2Layout.RvaCities, 0x5D3F60 - ImageBase);
Equal("leaders", Civ2Layout.RvaLeaders, 0x5DA118 - ImageBase);
Equal("header", Civ2Layout.RvaHeader, 0x5DA708 - ImageBase);
Equal("units", Civ2Layout.RvaUnits, 0x5DAD10 - ImageBase);
Equal("advances", Civ2Layout.RvaTechs, 0x5B23C0 - ImageBase);
Equal("string pool pointer", Civ2Layout.RvaStringPool, 0x5C5308 - ImageBase);
Equal("terrain pointer", Civ2Layout.RvaMapTiles, 0x5BEA30 - ImageBase);
Equal("view pointers", Civ2Layout.RvaMapViews, 0x5BEA58 - ImageBase);
Equal("map header", Civ2Layout.RvaMapHeader, 0x62E660 - ImageBase);

// The tables butt up against one another, which pins every record size at once: a wrong stride
// anywhere would open a gap or an overlap here.
Equal("name records end where the improvement table starts",
    Civ2Layout.RvaNames + GameFacts.MaxCivs * Civ2Layout.NameRecordSize, Civ2Layout.RvaImprovements);
Equal("improvement table ends where the civ records start",
    Civ2Layout.RvaImprovements + GameFacts.ImprovementCount * Civ2Layout.ImprovementSize, Civ2Layout.RvaCivs);
Equal("civ records end where the city array starts",
    Civ2Layout.RvaCivs + (uint)(GameFacts.MaxCivs * CivSize), Civ2Layout.RvaCities);
Check("unit type table ends before the government names",
    Civ2Layout.RvaUnitTypes + GameFacts.UnitTypeCount * Civ2Layout.UnitTypeSize <= Civ2Layout.RvaGovernmentNames);
Check("city array ends before the leader table",
    Civ2Layout.RvaCities + (uint)(GameFacts.MaxCities * CitySize) <= Civ2Layout.RvaLeaders);
Check("leader table ends before the header",
    Civ2Layout.RvaLeaders + GameFacts.LeaderCount * Civ2Layout.LeaderSize <= Civ2Layout.RvaHeader);
Check("header ends before the unit array", Civ2Layout.RvaHeader + Civ2Layout.HeaderSize <= Civ2Layout.RvaUnits);

Equal("delta: unit types", Civ2Layout.DeltaUnitTypes, -0x12D0);
Equal("delta: government names", Civ2Layout.DeltaGovernmentNames, -0xAE8);
Equal("delta: names", Civ2Layout.DeltaNames, -0x790);
Equal("delta: civs", Civ2Layout.DeltaCivs, 0x218);
Equal("delta: cities", Civ2Layout.DeltaCities, 0x2EB8);
Equal("delta: leaders", Civ2Layout.DeltaLeaders, 0x9070);
Equal("delta: header", Civ2Layout.DeltaHeader, 0x9660);
Equal("delta: units", Civ2Layout.DeltaUnits, 0x9C68);
Equal("delta: map views", Civ2Layout.DeltaMapViews, 0x28);

Equal("header size", Civ2Layout.HeaderSize, 330);
Equal("civ record size", CivSize, 1428);
Equal("city record size", CitySize, 88);
Equal("unit record size", UnitSize, 32);
Equal("name record size", Civ2Layout.NameRecordSize, 242);
Equal("save: header offset", Civ2Layout.SaveHeaderOffset, 12);
Equal("save: names offset", Civ2Layout.SaveNamesOffset, 342);
Equal("save: civs offset", Civ2Layout.SaveCivsOffset, 2278);
Equal("save: map header offset", Civ2Layout.SaveMapHeaderOffset, 13702);
Equal("save: map offset", Civ2Layout.SaveMapOffset, 13716);
Equal("save version (MGE)", (int)Civ2Layout.SaveVersionMge, 44);
Check("save signature", Civ2Layout.SaveSignature.SequenceEqual(new byte[] { 0x43, 0x49, 0x56, 0x49, 0x4C, 0x49, 0x5A, 0x45, 0x00, 0x1A }));

Equal("header: turn", Civ2Layout.HdrTurn, 0x10);
Equal("header: year", Civ2Layout.HdrYear, 0x12);
Equal("header: human civ", Civ2Layout.HdrHumanCiv, 0x1B);
Equal("header: reveal map", Civ2Layout.HdrRevealMap, 0x1F);
Equal("header: unit count", Civ2Layout.HdrUnitCount, 0x2E);
Equal("header: city count", Civ2Layout.HdrCityCount, 0x30);
Equal("header: who-knows table", Civ2Layout.HdrTechKnownMask, 0x9A);
Equal("header: wonder table", Civ2Layout.HdrWonderCity, 0xFE);
Check("who-knows table ends where the wonder table starts",
    Civ2Layout.HdrTechKnownMask + GameFacts.TechCount == Civ2Layout.HdrWonderCity);
Check("wonder table fits in the header", Civ2Layout.HdrWonderCity + GameFacts.WonderCount * 2 <= Civ2Layout.HeaderSize);
Equal("civ: gold", Civ2Layout.CivGold, 0x02);
Equal("civ: tech bits", Civ2Layout.CivTechBits, 0x58);
Equal("civ: tech source", Civ2Layout.CivTechSource, 0x74);
Check("science and tax rates are adjacent (written as one pair)", Civ2Layout.CivTaxRate == Civ2Layout.CivScienceRate + 1);
Check("tech bit field holds every advance", Civ2Layout.CivTechBitsLength * 8 >= GameFacts.TechCount);
Check("improvement bit field holds every building", Civ2Layout.CityImprovementsLength * 8 >= GameFacts.FirstWonderId);
Equal("city: name", Civ2Layout.CityName, 0x20);
Equal("city: improvements", Civ2Layout.CityImprovements, 0x34);
Equal("city: building", Civ2Layout.CityBuilding, 0x39);
Equal("unit: veteran bit", (int)Civ2Layout.UnitVeteranBit, 0x2000);
Equal("unit: serial number", Civ2Layout.UnitId, 0x1A);

// =================================================================================================
Group("Accessors, text fields and map arithmetic");
// =================================================================================================

byte[] sample = { 0x34, 0x12, 0xF0, 0x60, 0x39, 0x30, 0x00, 0x00 };
Equal("U16", (int)Civ2Layout.U16(sample, 0), 0x1234);
Equal("I16 negative (4000 B.C.)", (int)Civ2Layout.I16(new byte[] { 0x60, 0xF0 }, 0), -4000);
Equal("I32", Civ2Layout.I32(sample, 4), 12345);
Check("Bytes(int) round-trips", Civ2Layout.I32(Civ2Layout.Bytes(-123456), 0) == -123456);
Check("Bytes(short) round-trips", Civ2Layout.I16(Civ2Layout.Bytes((short)-2), 0) == -2);
Equal("Text stops at the first NUL", Civ2Layout.Text("Rome\0junk"u8), "Rome");
Equal("Text of an unterminated field", Civ2Layout.Text("ABCD"u8), "ABCD");
Check("EncodeText pads with NULs", Civ2Layout.EncodeText("Rome", 16)!.AsSpan(4).IndexOfAnyExcept((byte)0) < 0);
Equal("EncodeText length", Civ2Layout.EncodeText("Rome", 16)!.Length, 16);
Check("EncodeText keeps room for the terminator", Civ2Layout.EncodeText(new string('x', 15), 16) != null);
Check("EncodeText refuses a name with no room for the terminator", Civ2Layout.EncodeText(new string('x', 16), 16) == null);
Check("EncodeText refuses a character that is not one byte", Civ2Layout.EncodeText("Ro\u4E2De", 16) == null);
Check("EncodeText refuses control characters", Civ2Layout.EncodeText("Ro\tme", 16) == null);
Check("Bit reads bit 9", Civ2Layout.Bit(new byte[] { 0x00, 0x02 }, 9));
Check("Bit past the field is false", !Civ2Layout.Bit(new byte[] { 0xFF }, 8));
Equal("CountBits", Civ2Layout.CountBits(new byte[] { 0x03, 0x01 }, 16), 3);
Check("(21,33) is a square", Civ2Layout.IsMapSquare(21, 33, 100, 80));
Check("(21,32) is not — coordinates must sum to an even number", !Civ2Layout.IsMapSquare(21, 32, 100, 80));
Check("off the east edge", !Civ2Layout.IsMapSquare(100, 0, 100, 80));
Check("a dead unit's position is not a square", !Civ2Layout.IsMapSquare(-200, -200, 100, 80));
// Both confirmed live: Rome stood at (21,33) on square 1660, and a unit stepping to (22,32) lit square 1611.
Equal("tile index of (21,33) on a 50-wide map", Civ2Layout.TileIndex(21, 33, 100), 1660);
Equal("tile index of (22,32) on a 50-wide map", Civ2Layout.TileIndex(22, 32, 100), 1611);

// =================================================================================================
Group("Predicates");
// =================================================================================================

var world = new SyntheticWorld();
Check("map header: the synthetic map validates", Civ2Layout.ValidateMapHeader(world.MapHeader));
{
    var h = new byte[14];
    SyntheticWorld.Put16(h, 0, 100); SyntheticWorld.Put16(h, 2, 80); SyntheticWorld.Put16(h, 4, 4000);
    Check("map header: the live game's 50×80 map validates", Civ2Layout.ValidateMapHeader(h));
    SyntheticWorld.Put16(h, 4, 4001);
    Check("map header: area must be width × height", !Civ2Layout.ValidateMapHeader(h));
    SyntheticWorld.Put16(h, 0, 99); SyntheticWorld.Put16(h, 4, 49 * 80);
    Check("map header: doubled width must be even", !Civ2Layout.ValidateMapHeader(h));
    Check("map header: all zeros is not a map", !Civ2Layout.ValidateMapHeader(new byte[14]));
    Check("map header: too short", !Civ2Layout.ValidateMapHeader(new byte[10]));
}

var rulesGame = new FakeGame();
byte[] impTable = rulesGame.Memory.Read(rulesGame.Improvements, GameFacts.ImprovementCount * Civ2Layout.ImprovementSize);
byte[] unitTable = rulesGame.Memory.Read(rulesGame.Block(Civ2Layout.DeltaUnitTypes), GameFacts.UnitTypeCount * Civ2Layout.UnitTypeSize);
byte[] techTable = rulesGame.Memory.Read(rulesGame.Address(rulesGame.RvaTechs), GameFacts.TechCount * Civ2Layout.TechSize);
Check("improvement table validates", Civ2Layout.ValidateImprovementTable(impTable));
Check("unit type table validates", Civ2Layout.ValidateUnitTypeTable(unitTable));
Check("advance table validates", Civ2Layout.ValidateTechTable(techTable));
{
    var bad = (byte[])impTable.Clone(); bad[40 * 8]++;
    Check("improvement table: one name out of sequence fails", !Civ2Layout.ValidateImprovementTable(bad));
    Check("improvement table: all zeros fails", !Civ2Layout.ValidateImprovementTable(new byte[impTable.Length]));
    Check("improvement table: short buffer fails", !Civ2Layout.ValidateImprovementTable(impTable.AsSpan(0, impTable.Length - 1)));
    bad = (byte[])unitTable.Clone(); bad[5 * 20 + Civ2Layout.UtDomain] = 3;
    Check("unit type table: an impossible domain fails", !Civ2Layout.ValidateUnitTypeTable(bad));
    bad = (byte[])unitTable.Clone(); bad[61 * 20] ^= 1;
    Check("unit type table: last name out of sequence fails", !Civ2Layout.ValidateUnitTypeTable(bad));
    Check("the unit table is not mistaken for the improvement table", !Civ2Layout.ValidateImprovementTable(unitTable.AsSpan(0, impTable.Length)));
}

Check("header: the synthetic game validates", Civ2Layout.ValidateHeader(world.Header));
{
    byte[] H(Action<byte[]> edit) { var h = (byte[])world.Header.Clone(); edit(h); return h; }
    Check("header: no human civ is not a game", !Civ2Layout.ValidateHeader(H(h => h[Civ2Layout.HdrHumanCiv] = 0)));
    Check("header: human civ 8 is out of range", !Civ2Layout.ValidateHeader(H(h => h[Civ2Layout.HdrHumanCiv] = 8)));
    Check("header: the human must be alive", !Civ2Layout.ValidateHeader(H(h => h[Civ2Layout.HdrCivsAlive] = 0b1101)));
    Check("header: the human must be flagged human", !Civ2Layout.ValidateHeader(H(h => h[Civ2Layout.HdrHumanMask] = 0b0100)));
    Check("header: difficulty 6 does not exist", !Civ2Layout.ValidateHeader(H(h => h[Civ2Layout.HdrDifficulty] = 6)));
    Check("header: more units than slots", !Civ2Layout.ValidateHeader(H(h => SyntheticWorld.Put16(h, Civ2Layout.HdrUnitCount, 2049))));
    Check("header: more cities than slots", !Civ2Layout.ValidateHeader(H(h => SyntheticWorld.Put16(h, Civ2Layout.HdrCityCount, 257))));
    Check("header: all zeros (the main menu) is not a game", !Civ2Layout.ValidateHeader(new byte[Civ2Layout.HeaderSize]));
    Equal("header: one human", Civ2Layout.HumanCount(world.Header), 1);
    Equal("header: three humans", Civ2Layout.HumanCount(H(h => h[Civ2Layout.HdrHumanMask] = 0b0010_1010)), 3);
}

{
    byte[] civ1 = world.Civs.AsSpan(CivSize, CivSize).ToArray();
    Check("civ: the human's record validates", Civ2Layout.ValidateCiv(civ1));
    var bad = (byte[])civ1.Clone(); bad[Civ2Layout.CivGovernment] = 7;
    Check("civ: government 7 does not exist", !Civ2Layout.ValidateCiv(bad));
    bad = (byte[])civ1.Clone(); bad[Civ2Layout.CivScienceRate] = 6; bad[Civ2Layout.CivTaxRate] = 5;
    Check("civ: rates that total eleven tenths fail", !Civ2Layout.ValidateCiv(bad));
    Check("civ: a short record fails", !Civ2Layout.ValidateCiv(civ1.AsSpan(0, 20)));

    byte[] rome = world.Cities.AsSpan(0, CitySize).ToArray();
    Check("city: Rome is a live city", Civ2Layout.IsLiveCity(rome, SyntheticWorld.Width2, SyntheticWorld.Height));
    Check("city: an empty slot is not", !Civ2Layout.IsLiveCity(world.Cities.AsSpan(2 * CitySize, CitySize), SyntheticWorld.Width2, SyntheticWorld.Height));
    bad = (byte[])rome.Clone(); bad[Civ2Layout.CityPopulation] = 0;
    Check("city: size zero is not a city", !Civ2Layout.IsLiveCity(bad, SyntheticWorld.Width2, SyntheticWorld.Height));
    bad = (byte[])rome.Clone(); bad[Civ2Layout.CityOwner] = 8;
    Check("city: owner 8 is not a civ", !Civ2Layout.IsLiveCity(bad, SyntheticWorld.Width2, SyntheticWorld.Height));
    bad = (byte[])rome.Clone(); bad[Civ2Layout.CityX] = 11;
    Check("city: a position that is not a square", !Civ2Layout.IsLiveCity(bad, SyntheticWorld.Width2, SyntheticWorld.Height));

    byte[] warriors = world.Units.AsSpan(0, UnitSize).ToArray();
    Check("unit: the Warriors are alive", Civ2Layout.IsLiveUnit(warriors, SyntheticWorld.Width2, SyntheticWorld.Height));
    Check("unit: a dead slot (serial 0, off the map) is not", !Civ2Layout.IsLiveUnit(world.Units.AsSpan(UnitSize, UnitSize), SyntheticWorld.Width2, SyntheticWorld.Height));
    Check("unit: a never-used slot is not", !Civ2Layout.IsLiveUnit(world.Units.AsSpan(4 * UnitSize, UnitSize), SyntheticWorld.Width2, SyntheticWorld.Height));
    bad = (byte[])warriors.Clone(); bad[Civ2Layout.UnitType] = 62;
    Check("unit: type 62 does not exist", !Civ2Layout.IsLiveUnit(bad, SyntheticWorld.Width2, SyntheticWorld.Height));
}

// =================================================================================================
Group("String pool");
// =================================================================================================
{
    var pool = StringPool.Parse("zero\0one\0\0\0two\0three\0tail-without-terminator"u8);
    Equal("count", pool.Count, 4);
    Equal("index 0", pool.Get(0), "zero");
    Equal("a run of NULs is one separator, as in the game's own walk", pool.Get(2), "two");
    Equal("index 3", pool.Get(3), "three");
    Equal("an unterminated tail is not a string", pool.Get(4), "");
    Equal("an index past the pool is empty, not an exception", pool.Get(9999), "");
    Equal("an empty buffer has no strings", StringPool.Parse(ReadOnlySpan<byte>.Empty).Count, 0);
}

// =================================================================================================
Group("Stock rules");
// =================================================================================================

var stock = RuleSet.Default;
Equal("advance slots", stock.Techs.Count, GameFacts.TechCount);
Equal("improvement entries", stock.Improvements.Count, GameFacts.ImprovementCount);
Equal("unit types", stock.UnitTypes.Count, GameFacts.UnitTypeCount);
Equal("governments", stock.Governments.Count, GameFacts.GovernmentCount);
Equal("tribes", stock.Tribes.Count, GameFacts.LeaderCount);
Check("ids equal positions (advances)", stock.Techs.Select((t, i) => t.Id == i).All(x => x));
Check("ids equal positions (improvements)", stock.Improvements.Select((t, i) => t.Id == i).All(x => x));
Check("ids equal positions (unit types)", stock.UnitTypes.Select((t, i) => t.Id == i).All(x => x));
// The ids below are the ones the live game used: advance 9 was granted as Ceremonial Burial, and
// wonder 0 written into city 0 appeared on the city screen as the Pyramids.
Equal("advance 1", stock.TechName(1), "Alphabet");
Equal("advance 8", stock.TechName(8), "Bronze Working");
Equal("advance 9", stock.TechName(9), "Ceremonial Burial");
Equal("advance 12", stock.TechName(12), "Code of Laws");
Equal("Future Technology slot", stock.TechName(GameFacts.FutureTechId), "Future Technology");
Equal("researchable advances (88, plus Future Technology; Plumbing is switched off in the stock rules)", stock.Techs.Count(t => t.IsResearchable), 89);
Check("Plumbing is present but not researchable", stock.TechName(63) == "Plumbing" && !stock.Techs[63].IsResearchable);
Check("spare slots are not researchable", !stock.Techs[90].IsResearchable && !stock.Techs[99].IsResearchable);
Equal("Alphabet needs nothing", stock.Techs[1].Prereq1, Civ2Layout.PrereqNone);
Equal("improvement 1", stock.ImprovementName(1), "Palace");
Equal("improvement 2", stock.ImprovementName(2), "Barracks");
Equal("improvement 4", stock.ImprovementName(4), "Temple");
Equal("last building", stock.ImprovementName(GameFacts.LastBuildingId), "Port Facility");
Equal("first wonder", stock.ImprovementName(GameFacts.FirstWonderId), "Pyramids");
Equal("wonder index of the Pyramids", stock.Improvements[GameFacts.FirstWonderId].WonderIndex, 0);
Equal("last wonder", stock.ImprovementName(66), "Cure for Cancer");
Check("wonders are flagged, buildings are not", stock.Improvements[39].IsWonder && !stock.Improvements[38].IsWonder);
Equal("unit type 0", stock.UnitTypeName(0), "Settlers");
Equal("unit type 2", stock.UnitTypeName(2), "Warriors");
Equal("unit type 3", stock.UnitTypeName(3), "Phalanx");
// Read out of the live unit type table: Settlers 0a/1d, 20 hit points, three movement parts, cost 4.
Equal("Settlers: defence", stock.UnitTypes[0].Defense, 1);
Equal("Settlers: hit points", stock.UnitTypes[0].HitPoints, 20);
Equal("Settlers: movement parts", stock.UnitTypes[0].Move, 3);
Equal("Settlers: cost", stock.UnitTypes[0].Cost, 4);
Equal("Phalanx: defence", stock.UnitTypes[3].Defense, 2);
Equal("Phalanx: needs Bronze Working", stock.UnitTypes[3].Prereq, 8);
Equal("government 1", stock.GovernmentName(1), "Despotism");
Equal("government 6", stock.GovernmentName(6), "Democracy");
Equal("tribe 0", stock.TribeName(0), "Romans");
Equal("tribe 15", stock.TribeName(15), "Japanese");
Equal("tribe 20", stock.TribeName(20), "Sioux");
Equal("production 3 is a unit", stock.ProductionName(3), "Phalanx");
Equal("production -4 is a building", stock.ProductionName(-4), "Temple");
Equal("Phalanx costs 20 shields", stock.ProductionCost(3), 20);
Equal("Temple costs 40 shields", stock.ProductionCost(-4), 40);
Equal("Palace costs 100 shields", stock.ProductionCost(-1), 100);
Equal("an unknown production byte costs nothing", stock.ProductionCost(-100), 0);
Equal("names out of range do not throw", stock.UnitTypeName(200), "Unit type 200");

// A RULES.TXT rebuilt from the stock table must parse back to the stock table.
static string RulesText(RuleSet r)
{
    string T(int id) => id == Civ2Layout.PrereqNone ? "nil" : id == Civ2Layout.PrereqNever ? "no" : "T" + id;
    var sb = new StringBuilder();
    sb.Append("; comment\r\n@COSMIC\r\n").Append(r.MoveMultiplier).Append("       ; Road movement multiplier\r\n2 ; other\r\n\r\n");
    sb.Append("@CIVILIZE\r\n");
    foreach (var t in r.Techs) sb.Append($"{t.Name}, 4,-2,  {T(t.Prereq1)}, {T(t.Prereq2)}, {t.Epoch}, {t.Category}    ; T{t.Id}\r\n");
    sb.Append("\r\n@IMPROVE\r\n");
    foreach (var i in r.Improvements) sb.Append($"{i.Name}, {i.Cost}, {i.Upkeep}, {T(i.Prereq)},\r\n");
    sb.Append("\r\n@UNITS\r\n");
    foreach (var u in r.UnitTypes)
        sb.Append($"{u.Name}, {T(u.Obsolete)}, {u.Domain}, {u.Move / r.MoveMultiplier}.,0, {u.Attack}a,{u.Defense}d, {u.HitPoints / 10}h,{u.Firepower}f, {u.Cost},{u.Hold}, 1, {T(u.Prereq)}, 000000000000000\r\n");
    sb.Append("\r\n@GOVERNMENTS\r\n");
    foreach (string g in r.Governments) sb.Append($"{g}, King, Queen\r\n");
    sb.Append("\r\n@LEADERS\r\n");
    foreach (string t in r.Tribes) sb.Append($"Leader, Leaderess, 0, 1, 1, {t}, {t}ish, 0, 1, 1,\r\n");
    return sb.ToString();
}
{
    var parsed = RuleSet.FromRulesText(RulesText(stock), "test");
    Check("a rebuilt RULES.TXT parses", parsed != null);
    if (parsed != null)
    {
        Check("advances round-trip", parsed.Techs.Zip(stock.Techs).All(p =>
            p.First.Name == p.Second.Name && p.First.Prereq1 == p.Second.Prereq1 && p.First.Prereq2 == p.Second.Prereq2 && p.First.Epoch == p.Second.Epoch));
        Check("improvements round-trip", parsed.Improvements.SequenceEqual(stock.Improvements));
        Check("unit types round-trip", parsed.UnitTypes.SequenceEqual(stock.UnitTypes));
        Check("governments round-trip", parsed.Governments.SequenceEqual(stock.Governments));
        Check("tribes round-trip", parsed.Tribes.SequenceEqual(stock.Tribes));
        Equal("source is carried", parsed.Source, "test");
    }
    Check("a file with a section missing is ignored whole", RuleSet.FromRulesText(RulesText(stock).Replace("@UNITS", "@UNITZ"), "x") == null);
    Check("a file with a row missing is ignored whole", RuleSet.FromRulesText(RulesText(stock).Replace("Barracks, 4, 1, nil,\r\n", ""), "x") == null);
    Check("text that is not a rules file is ignored", RuleSet.FromRulesText("hello", "x") == null);
}

// =================================================================================================
Group("Save file: parsing");
// =================================================================================================

byte[] saveBytes = world.ToSave();
var save = SaveFile.Parse((byte[])saveBytes.Clone(), "", out string parseError);
Check("the synthetic save parses", save != null && parseError == "");
if (save != null)
{
    Equal("doubled width", save.Width2, SyntheticWorld.Width2);
    Equal("height", save.Height, SyntheticWorld.Height);
    Equal("area", save.Area, SyntheticWorld.Area);
    Equal("unit slots", save.UnitSlots, SyntheticWorld.UnitSlots);
    Equal("city slots", save.CitySlots, SyntheticWorld.CitySlots);
    Check("not live", !save.IsLive);
    Check("not dirty when loaded", !save.IsDirty);
    Equal("header section", save.Section(GameRegion.Header), (12, 330));
    Equal("names section", save.Section(GameRegion.Names), (342, 1936));
    Equal("civs section", save.Section(GameRegion.Civs), (2278, 11424));
    Equal("map header section", save.Section(GameRegion.MapHeader), (13702, 14));
    Equal("view 1 section", save.Section(GameRegion.View1), (13716, SyntheticWorld.Area));
    Equal("view 7 section", save.Section(GameRegion.View7), (13716 + 6 * SyntheticWorld.Area, SyntheticWorld.Area));
    int tilesAt = 13716 + 7 * SyntheticWorld.Area;
    Equal("terrain section", save.Section(GameRegion.Tiles), (tilesAt, SyntheticWorld.Area * 6));
    int unitsAt = tilesAt + SyntheticWorld.Area * 6 + world.Locator.Length + 1024;
    Equal("units section", save.Section(GameRegion.Units), (unitsAt, SyntheticWorld.UnitSlots * 32));
    Equal("cities section", save.Section(GameRegion.Cities), (unitsAt + SyntheticWorld.UnitSlots * 32, SyntheticWorld.CitySlots * 88));
    Equal("tail offset", save.TailOffset, saveBytes.Length - world.Tail.Length);
    foreach (GameRegion region in Enum.GetValues<GameRegion>())
        Check($"region {region} reads back the world's block",
            save.Read(region, 0, world.Region(region).Length).AsSpan().SequenceEqual(world.Region(region)));
    Check("a read past a region is refused", save.Read(GameRegion.Header, 329, 2).Length == 0);
    Check("a negative offset is refused", save.Read(GameRegion.Civs, -1, 4).Length == 0);
    Check("a write past a region is refused", !save.Write(GameRegion.Units, SyntheticWorld.UnitSlots * 32 - 1, new byte[2]));
    Check("a refused write changes nothing", save.Data.SequenceEqual(saveBytes) && !save.IsDirty);
    Check("writing the value already there is not an edit", save.Write(GameRegion.Header, Civ2Layout.HdrTurn, new byte[] { 10, 0 }) && !save.IsDirty);
}
{
    Check("a short file is refused", SaveFile.Parse(new byte[100], "", out string e) == null && e.Contains("too short"));
    var bad = (byte[])saveBytes.Clone(); bad[0] = (byte)'X';
    Check("a wrong signature is refused", SaveFile.Parse(bad, "", out e) == null && e.Contains("CIVILIZE"));
    Check("a classic (version 39) save is refused, and the message says why",
        SaveFile.Parse(world.ToSave(version: 0x27), "", out e) == null && e.Contains("version 39") && e.Contains("44"));
    Check("a Test of Time (version 49) save is refused", SaveFile.Parse(world.ToSave(version: 0x31), "", out e) == null);
    Check("a truncated file is refused", SaveFile.Parse(saveBytes.AsSpan(0, saveBytes.Length - world.Tail.Length - 10).ToArray(), "", out e) == null && e.Contains("truncated"));
    bad = (byte[])saveBytes.Clone(); bad[Civ2Layout.SaveMapHeaderOffset + Civ2Layout.MapArea]++;
    Check("a map header whose area is wrong is refused", SaveFile.Parse(bad, "", out e) == null && e.Contains("map header"));
    bad = (byte[])saveBytes.Clone(); SyntheticWorld.Put16(bad.AsSpan(Civ2Layout.SaveHeaderOffset), Civ2Layout.HdrUnitCount, 5000);
    Check("an impossible unit count is refused", SaveFile.Parse(bad, "", out e) == null && e.Contains("more than the game can hold"));
    Check("a file with nothing after the cities still parses", SaveFile.Parse(saveBytes.AsSpan(0, saveBytes.Length - world.Tail.Length).ToArray(), "", out _) != null);
}

// =================================================================================================
Group("Save file: writing and the one-shot backup");
// =================================================================================================
{
    string dir = Path.Combine(Path.GetTempPath(), "civ2mge-formatcheck-" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(dir);
    try
    {
        string path = Path.Combine(dir, "TEST.SAV");
        File.WriteAllBytes(path, saveBytes);
        var f = SaveFile.Load(path, out string e);
        Check("loads from disk", f != null && e == "");
        if (f != null)
        {
            var editor = new GameEditor(f);
            Check("an edit is accepted", editor.SetGold(1, 12345));
            Check("the file is now dirty", f.IsDirty);
            Check("nothing is written before Save", File.ReadAllBytes(path).AsSpan().SequenceEqual(saveBytes));
            f.Save();
            Check("clean after Save", !f.IsDirty);
            Check("the backup holds the original", File.ReadAllBytes(SaveFile.BackupPathFor(path)).AsSpan().SequenceEqual(saveBytes));
            byte[] written = File.ReadAllBytes(path);
            Equal("exactly the treasury's bytes changed on disk", Differences(written, saveBytes), 2);
            Equal("the new treasury is on disk", Civ2Layout.I32(written, Civ2Layout.SaveCivsOffset + CivSize + Civ2Layout.CivGold), 12345);
            Check("the tail is carried across untouched", written.AsSpan(f.TailOffset).SequenceEqual(world.Tail));

            editor.SetGold(1, 222);
            f.Save();
            Check("a second Save leaves the backup alone", File.ReadAllBytes(SaveFile.BackupPathFor(path)).AsSpan().SequenceEqual(saveBytes));
            var again = SaveFile.Load(path, out _);
            Check("the saved file reloads", again != null && Civ2Layout.I32(new GameEditor(again).Civ(1), Civ2Layout.CivGold) == 222);
        }
        Check("a missing file is reported, not thrown", SaveFile.Load(Path.Combine(dir, "NOPE.SAV"), out e) == null && e.Length > 0);
        Check("an in-memory image cannot be saved", ((Func<bool>)(() => { try { NewSave().Save(); return false; } catch (InvalidOperationException) { return true; } }))());
    }
    finally { Directory.Delete(dir, recursive: true); }
}

// =================================================================================================
Group("Editor: civilizations");
// =================================================================================================
{
    var f = NewSave();
    var e = new GameEditor(f);
    byte[] before = f.Data.ToArray();
    int civ1 = Civ2Layout.SaveCivsOffset + CivSize;

    Check("set gold", e.SetGold(1, 12345));
    Equal("gold landed", Civ2Layout.I32(f.Data, civ1 + Civ2Layout.CivGold), 12345);
    Equal("only the treasury changed", Differences(f.Data, before), 2);
    Check("gold of 30,000 is accepted", e.SetGold(1, 30000));
    Check("gold above the cap is refused", !e.SetGold(1, 30001));
    Check("negative gold is refused", !e.SetGold(1, -1));
    Equal("a refused write leaves the value", Civ2Layout.I32(f.Data, civ1 + Civ2Layout.CivGold), 30000);
    Check("civ 8 does not exist", !e.SetGold(8, 5));
    Check("civ -1 does not exist", !e.SetGold(-1, 5));

    Check("set research points", e.SetBeakers(1, 30000) && Civ2Layout.I16(f.Data, civ1 + Civ2Layout.CivBeakers) == 30000);
    Check("research points past an int16 are refused", !e.SetBeakers(1, 40000));
    Check("set research goal", e.SetResearching(1, 12) && Civ2Layout.I16(f.Data, civ1 + Civ2Layout.CivResearching) == 12);
    Check("research goal -1 (ask again)", e.SetResearching(1, -1) && Civ2Layout.I16(f.Data, civ1 + Civ2Layout.CivResearching) == -1);
    Check("research goal 100 is refused", !e.SetResearching(1, 100));
    Check("set rates", e.SetRates(1, tax: 3, science: 5));
    Check("rates landed as the pair science, tax", f.Data[civ1 + Civ2Layout.CivScienceRate] == 5 && f.Data[civ1 + Civ2Layout.CivTaxRate] == 3);
    Check("rates totalling eleven are refused", !e.SetRates(1, 6, 5));
    Check("a negative rate is refused", !e.SetRates(1, -1, 5));
    Check("set government", e.SetGovernment(1, 6) && f.Data[civ1 + Civ2Layout.CivGovernment] == 6);
    Check("government 7 is refused", !e.SetGovernment(1, 7));

    // A record that no longer looks like a civ is not written to.
    var broken = NewSave();
    broken.Write(GameRegion.Civs, CivSize + Civ2Layout.CivGovernment, new byte[] { 9 });
    byte[] brokenBefore = broken.Data.ToArray();
    Check("an invalid record refuses gold", !new GameEditor(broken).SetGold(1, 99));
    Check("an invalid record refuses an advance", !new GameEditor(broken).GrantTech(1, 20));
    Check("and nothing was written", broken.Data.SequenceEqual(brokenBefore));
}

// =================================================================================================
Group("Editor: granting and revoking advances");
// =================================================================================================
{
    var f = NewSave();
    var e = new GameEditor(f);
    byte[] before = f.Data.ToArray();
    int civ1 = Civ2Layout.SaveCivsOffset + CivSize;
    int hdr = Civ2Layout.SaveHeaderOffset;

    Check("civ 1 does not know advance 9 yet", !GameEditor.HasTech(e.Civ(1), 9));
    Check("grant advance 9 (the one being researched)", e.GrantTech(1, 9));
    // Exactly what the game's own Technology Advance cheat changed, diffed live: the bit, the per-advance
    // slot, the count, and the civ's bit in the header — plus the research goal, cleared because it was 9.
    Check("the civ's bit is set", (f.Data[civ1 + Civ2Layout.CivTechBits + 1] & 0x02) != 0);
    Equal("the per-advance slot reads acquired", f.Data[civ1 + Civ2Layout.CivTechSource + 9], Civ2Layout.TechSourceGranted);
    Equal("the advance count went up by one", (int)f.Data[civ1 + Civ2Layout.CivTechCount], before[civ1 + Civ2Layout.CivTechCount] + 1);
    Equal("the header's who-knows byte gained civ 1", (int)f.Data[hdr + Civ2Layout.HdrTechKnownMask + 9], 0x02);
    Equal("the research goal was cleared", (int)Civ2Layout.I16(f.Data, civ1 + Civ2Layout.CivResearching), -1);
    Equal("and nothing else in the file moved", Differences(f.Data, before), 6);
    Check("HasTech now agrees", GameEditor.HasTech(e.Civ(1), 9));

    byte[] granted = f.Data.ToArray();
    Check("granting it again succeeds", e.GrantTech(1, 9));
    Check("and writes nothing", f.Data.SequenceEqual(granted));

    Check("revoke it", e.RevokeTech(1, 9));
    Equal("everything is back except the research goal, which stays cleared", Differences(f.Data, before), 2);
    Check("revoking it again succeeds and writes nothing", e.RevokeTech(1, 9) && Differences(f.Data, before) == 2);

    var g = NewSave();
    var ge = new GameEditor(g);
    Check("grant an advance that is not the research goal", ge.GrantTech(1, 12));
    Equal("the research goal is left alone", (int)Civ2Layout.I16(g.Data, civ1 + Civ2Layout.CivResearching), 9);
    Check("a second civ's grant keeps the first civ's bit", ge.GrantTech(2, 12) && g.Data[hdr + Civ2Layout.HdrTechKnownMask + 12] == 0x06);
    Check("revoking for civ 2 leaves civ 1's bit", ge.RevokeTech(2, 12) && g.Data[hdr + Civ2Layout.HdrTechKnownMask + 12] == 0x02);
    Check("advance 99 can be granted (the field holds all 100)", ge.GrantTech(1, 99) && GameEditor.HasTech(ge.Civ(1), 99));
    Check("advance 100 is refused", !ge.GrantTech(1, 100));
    Check("the barbarians are not granted advances", !ge.GrantTech(0, 5));
    g.Write(GameRegion.Civs, CivSize + Civ2Layout.CivTechCount, new byte[] { 255 });
    Check("a full count does not wrap", ge.GrantTech(1, 30) && g.Data[civ1 + Civ2Layout.CivTechCount] == 255);
}

// =================================================================================================
Group("Editor: cities, buildings and wonders");
// =================================================================================================
{
    var f = NewSave();
    var e = new GameEditor(f);
    byte[] before = f.Data.ToArray();
    int city0 = f.Section(GameRegion.Cities).Offset;
    int hdr = Civ2Layout.SaveHeaderOffset;

    Check("set size", e.SetCitySize(0, 5) && f.Data[city0 + Civ2Layout.CityPopulation] == 5);
    Check("size 0 is refused", !e.SetCitySize(0, 0));
    Check("size 41 is refused", !e.SetCitySize(0, 41));
    Check("an empty city slot is refused", !e.SetCitySize(2, 5));
    Check("a slot past the file's cities is refused", !e.SetCitySize(3, 5));
    Check("set food", e.SetCityFood(0, 40) && Civ2Layout.I16(f.Data, city0 + Civ2Layout.CityFood) == 40);
    Check("negative food is refused", !e.SetCityFood(0, -1));
    Check("set shields", e.SetCityShields(0, 30) && Civ2Layout.I16(f.Data, city0 + Civ2Layout.CityShields) == 30);
    Check("shields past the cap are refused", !e.SetCityShields(0, 30001));

    Check("rename to a long name", e.SetCityName(0, "Constantinople1"));
    Check("rename to a short one", e.SetCityName(0, "Roma"));
    Check("the whole field was rewritten — nothing of the long name survives",
        f.Data.Slice(city0 + Civ2Layout.CityName, 16).SequenceEqual("Roma\0\0\0\0\0\0\0\0\0\0\0\0"u8));
    Check("a 16-character name has no room for its terminator", !e.SetCityName(0, new string('A', 16)));
    Check("an empty name is refused", !e.SetCityName(0, "   "));

    Check("set production to a building", e.SetCityBuilding(0, -4) && f.Data[city0 + Civ2Layout.CityBuilding] == 0xFC);
    Check("set production to a unit", e.SetCityBuilding(0, 5) && f.Data[city0 + Civ2Layout.CityBuilding] == 5);
    Check("unit type 62 is refused", !e.SetCityBuilding(0, 62));
    Check("improvement 67 is refused", !e.SetCityBuilding(0, -67));

    Check("Rome has its Palace", GameEditor.HasImprovement(e.City(0), 1));
    Check("add a Temple", e.SetCityImprovement(0, 4, true) && GameEditor.HasImprovement(e.City(0), 4));
    Equal("as one bit", (int)f.Data[city0 + Civ2Layout.CityImprovements], 0x12);
    Check("add building 34 (the last)", e.SetCityImprovement(0, 34, true) && (f.Data[city0 + Civ2Layout.CityImprovements + 4] & 0x04) != 0);
    Check("remove the Temple", e.SetCityImprovement(0, 4, false) && !GameEditor.HasImprovement(e.City(0), 4));
    Check("the Palace is still there", GameEditor.HasImprovement(e.City(0), 1));
    Check("improvement 0 is not a building", !e.SetCityImprovement(0, 0, true));
    Check("a wonder is not a city building", !e.SetCityImprovement(0, 39, true));

    Equal("the Pyramids are unbuilt", GameEditor.WonderCity(e.Header(), 0), -1);
    Check("put the Pyramids in Rome", e.SetWonderCity(0, 0) && GameEditor.WonderCity(e.Header(), 0) == 0);
    Equal("as one int16 in the header", (int)Civ2Layout.I16(f.Data, hdr + Civ2Layout.HdrWonderCity), 0);
    Check("move them to Kyoto", e.SetWonderCity(0, 1) && GameEditor.WonderCity(e.Header(), 0) == 1);
    Check("return them to unbuilt", e.SetWonderCity(0, -1) && GameEditor.WonderCity(e.Header(), 0) == -1);
    Check("the last wonder has a slot", e.SetWonderCity(27, 0) && Civ2Layout.I16(f.Data, hdr + Civ2Layout.HdrWonderCity + 54) == 0);
    Check("wonder 28 does not exist", !e.SetWonderCity(28, 0));
    Check("a wonder cannot go in an empty slot", !e.SetWonderCity(1, 2));
    Equal("wonder 1 is still unbuilt", GameEditor.WonderCity(e.Header(), 1), -1);
    Check("no city edit touched a unit or a civ",
        f.Data.Slice(Civ2Layout.SaveCivsOffset, 8 * CivSize).SequenceEqual(before.AsSpan(Civ2Layout.SaveCivsOffset, 8 * CivSize)) &&
        f.Data.Slice(f.Section(GameRegion.Units).Offset, SyntheticWorld.UnitSlots * UnitSize)
              .SequenceEqual(before.AsSpan(f.Section(GameRegion.Units).Offset, SyntheticWorld.UnitSlots * UnitSize)));
}

// =================================================================================================
Group("Editor: units");
// =================================================================================================
{
    var f = NewSave();
    var e = new GameEditor(f);
    int unit0 = f.Section(GameRegion.Units).Offset;

    Check("heal", e.SetUnitHpLost(0, 0) && f.Data[unit0 + Civ2Layout.UnitHpLost] == 0);
    Check("restore movement", e.SetUnitMovesSpent(0, 0) && f.Data[unit0 + Civ2Layout.UnitMovesSpent] == 0);
    Check("damage of 256 is refused", !e.SetUnitHpLost(0, 256));
    Check("make veteran", e.SetUnitVeteran(0, true));
    Equal("the veteran bit joined the bits already there", (int)Civ2Layout.U16(f.Data, unit0 + Civ2Layout.UnitAttributes), 0x2040);
    Check("un-veteran the Phalanx", e.SetUnitVeteran(2, false));
    Equal("only the veteran bit left", (int)Civ2Layout.U16(f.Data, unit0 + 2 * UnitSize + Civ2Layout.UnitAttributes), 0x0800);
    f.Write(GameRegion.Units, Civ2Layout.UnitHpLost, new byte[] { 7 });
    Check("change type", e.SetUnitType(0, 5) && f.Data[unit0 + Civ2Layout.UnitType] == 5);
    Equal("damage is cleared with the type", (int)f.Data[unit0 + Civ2Layout.UnitHpLost], 0);
    Check("unit type 62 is refused", !e.SetUnitType(0, 62));
    byte[] before = f.Data.ToArray();
    Check("a dead unit's slot is refused", !e.SetUnitHpLost(1, 0) && !e.SetUnitVeteran(1, true) && !e.SetUnitType(1, 3));
    Check("a never-used slot is refused", !e.SetUnitMovesSpent(4, 0));
    Check("a slot past the file's units is refused", !e.SetUnitMovesSpent(5, 0));
    Check("and none of those wrote anything", f.Data.SequenceEqual(before));
}

// =================================================================================================
Group("Editor: the header and the map");
// =================================================================================================
{
    var f = NewSave();
    var e = new GameEditor(f);
    byte[] before = f.Data.ToArray();
    int hdr = Civ2Layout.SaveHeaderOffset;

    Equal("map size", e.Map(), new MapSize(SyntheticWorld.Width2, SyntheticWorld.Height, SyntheticWorld.Area));
    Check("reveal on", e.SetRevealMap(true) && f.Data[hdr + Civ2Layout.HdrRevealMap] == 1);
    Equal("one byte", Differences(f.Data, before), 1);
    Check("reveal off", e.SetRevealMap(false) && f.Data.SequenceEqual(before));

    f.Write(GameRegion.Header, Civ2Layout.HdrCheatUsedByte, new byte[] { 0x14 });
    Check("clear the cheat marker", e.ClearCheatMarker());
    Equal("only the marker bit was cleared", (int)f.Data[hdr + Civ2Layout.HdrCheatUsedByte], 0x04);

    var m = NewSave();
    var me = new GameEditor(m);
    var (tilesAt, _) = m.Section(GameRegion.Tiles);
    var (viewAt, _) = m.Section(GameRegion.View1);
    byte[] mBefore = m.Data.ToArray();
    Equal("explore: squares newly explored", me.ExploreMap(1), SyntheticWorld.Area - 50);
    bool allSeen = true, othersKept = true, restKept = true, viewCurrent = true;
    for (int i = 0; i < SyntheticWorld.Area; i++)
    {
        int at = tilesAt + i * 6;
        allSeen &= (m.Data[at + Civ2Layout.TileVisibility] & 0x02) != 0;
        othersKept &= (m.Data[at + Civ2Layout.TileVisibility] & ~0x02) == (mBefore[at + Civ2Layout.TileVisibility] & ~0x02);
        for (int b = 0; b < 6; b++) if (b != Civ2Layout.TileVisibility) restKept &= m.Data[at + b] == mBefore[at + b];
        viewCurrent &= m.Data[viewAt + i] == m.Data[at + Civ2Layout.TileImprovements];
    }
    Check("explore: every square now carries civ 1's bit", allSeen);
    Check("explore: other civs' bits are untouched", othersKept);
    Check("explore: terrain, improvements and ownership are untouched", restKept);
    Check("explore: civ 1's view matches the real map", viewCurrent);
    Check("explore: civ 2's view is untouched",
        m.Data.Slice(m.Section(GameRegion.View2).Offset, SyntheticWorld.Area).SequenceEqual(mBefore.AsSpan(m.Section(GameRegion.View2).Offset, SyntheticWorld.Area)));
    Equal("explore: a second pass finds nothing to do", me.ExploreMap(1), 0);
    Equal("explore: the barbarians have no map", me.ExploreMap(0), -1);
    Equal("explore: civ 8 does not exist", me.ExploreMap(8), -1);
    Check("view region helper rejects civ 0", ((Func<bool>)(() => { try { GameRegions.View(0); return false; } catch (ArgumentOutOfRangeException) { return true; } }))());
}

// =================================================================================================
Group("PE header");
// =================================================================================================
{
    var game = new FakeGame();
    var pe = PeImage.Parse(game.Memory.Read(game.Memory.ModuleBase, PeImage.HeaderReadSize));
    Check("parses", pe != null);
    if (pe != null)
    {
        Equal("machine", (int)pe.Machine, 0x014C);
        Equal("timestamp", pe.TimeDateStamp, GameFacts.KnownTimeDateStamp);
        Equal("sections", pe.Sections.Count, 3);
        Check(".text is executable and not writable data", pe.Section(".text")!.Value.IsExecutable && !pe.Section(".text")!.Value.IsWritableData);
        Check(".data is writable data", pe.Section(".data")!.Value.IsWritableData && !pe.Section(".data")!.Value.IsExecutable);
        Check(".rdata is neither", !pe.Section(".rdata")!.Value.IsWritableData && !pe.Section(".rdata")!.Value.IsExecutable);
        Check("no ASLR", !pe.HasAslr);
    }
    Check("garbage is not a PE header", PeImage.Parse(new byte[PeImage.HeaderReadSize]) == null);
}

// =================================================================================================
Group("Locator: the known build");
// =================================================================================================
{
    var game = new FakeGame();
    var locator = new GameLocator(game.Memory);
    var loc = locator.Locate();
    Check("locates", loc != null && locator.LastError == "");
    if (loc != null)
    {
        Equal("by the static offsets", loc.Chain, LocateChain.StaticGlobals);
        Check("recognises the build", loc.IsKnownBuild);
        Equal("improvements", loc.Improvements, (nuint)0x5D10A8);
        Equal("unit types", loc.UnitTypes, (nuint)0x5CFDD8);
        Equal("government names", loc.GovernmentNames, (nuint)0x5D05C0);
        Equal("names", loc.Names, (nuint)0x5D0918);
        Equal("civs", loc.Civs, (nuint)0x5D12C0);
        Equal("cities", loc.Cities, (nuint)0x5D3F60);
        Equal("leaders", loc.Leaders, (nuint)0x5DA118);
        Equal("header", loc.Header, (nuint)0x5DA708);
        Equal("units", loc.Units, (nuint)0x5DAD10);
        Equal("advances", loc.Techs, (nuint)0x5B23C0);
        Equal("string pool pointer", loc.StringPool, (nuint)0x5C5308);
        Equal("terrain pointer", loc.MapTiles, (nuint)0x5BEA30);
        Equal("view pointers", loc.MapViews, (nuint)0x5BEA58);
        Equal("map header", loc.MapHeader, (nuint)0x62E660);
        Equal("the located game still checks out", locator.Check(loc), LocateVerdict.Located);
    }

    // The module is not guaranteed to load at its preferred base.
    var moved = new FakeGame(options: new FakeGameOptions { ModuleBase = 0x00990000 });
    var movedLoc = new GameLocator(moved.Memory).Locate();
    Check("relocated module: locates", movedLoc != null);
    if (movedLoc != null)
    {
        Equal("relocated module: still the static chain", movedLoc.Chain, LocateChain.StaticGlobals);
        Equal("relocated module: civs follow the module", movedLoc.Civs, (nuint)(0x00990000 + Civ2Layout.RvaCivs));
        Equal("relocated module: map header follows the module", movedLoc.MapHeader, (nuint)(0x00990000 + Civ2Layout.RvaMapHeader));
    }
}

// =================================================================================================
Group("Locator: a build whose globals moved (structural chain)");
// =================================================================================================
{
    var options = new FakeGameOptions { TimeDateStamp = 0x36FB9A00, BlockShift = 0x3B3E0, MapShift = -0x2A40, TechShift = 0x520, PoolShift = 0x1C0 };
    var game = new FakeGame(options: options);
    var locator = new GameLocator(game.Memory);
    var loc = locator.Locate();
    Check("locates", loc != null);
    if (loc != null)
    {
        Equal("by the structural scan", loc.Chain, LocateChain.StructuralScan);
        Check("does not claim the known build", !loc.IsKnownBuild);
        Equal("improvements", loc.Improvements, game.Improvements);
        Equal("unit types", loc.UnitTypes, game.Block(Civ2Layout.DeltaUnitTypes));
        Equal("civs", loc.Civs, game.Block(Civ2Layout.DeltaCivs));
        Equal("cities", loc.Cities, game.Block(Civ2Layout.DeltaCities));
        Equal("header", loc.Header, game.Block(Civ2Layout.DeltaHeader));
        Equal("units", loc.Units, game.Block(Civ2Layout.DeltaUnits));
        Equal("advances (by their compiled-in abbreviations)", loc.Techs, game.Address(game.RvaTechs));
        Equal("string pool pointer (from the lookup routine, not the decoy pool)", loc.StringPool, game.Address(game.RvaStringPool));
        Equal("terrain pointer", loc.MapTiles, game.Address(game.RvaMapTiles));
        Equal("view pointers", loc.MapViews, game.Address(game.RvaMapTiles) + (nuint)Civ2Layout.DeltaMapViews);
        Equal("map header", loc.MapHeader, game.Address(game.RvaMapHeader));

        var rules = RuleSet.FromMemory(game.Memory, loc);
        Equal("rules resolve through the relocated tables", rules.UnitTypeName(0), "Unit Settlers");
        var image = new LiveGameImage(game.Memory, loc);
        Check("the relocated game is editable", new GameEditor(image).SetGold(1, 777) &&
            Civ2Layout.I32(game.Memory.Read(game.Block(Civ2Layout.DeltaCivs) + (nuint)(CivSize + Civ2Layout.CivGold), 4), 0) == 777);
    }

    // The structural chain must agree with the static one about the real layout — this is the check
    // that it is finding the right things, not merely finding something.
    var standard = new FakeGame();
    var a = new GameLocator(standard.Memory).Locate();
    var b = new GameLocator(standard.Memory) { SkipStaticChain = true }.Locate();
    Check("standard layout: both chains locate", a != null && b != null);
    if (a != null && b != null)
    {
        Equal("standard layout: the structural chain ran", b.Chain, LocateChain.StructuralScan);
        Check("standard layout: both chains agree on every address",
            a.Improvements == b.Improvements && a.UnitTypes == b.UnitTypes && a.GovernmentNames == b.GovernmentNames &&
            a.Names == b.Names && a.Civs == b.Civs && a.Cities == b.Cities && a.Leaders == b.Leaders &&
            a.Header == b.Header && a.Units == b.Units && a.Techs == b.Techs && a.StringPool == b.StringPool &&
            a.MapTiles == b.MapTiles && a.MapViews == b.MapViews && a.MapHeader == b.MapHeader);
    }

    // A lone improvement-shaped table is a pattern, not the game: without a unit type table at the
    // fixed distance before it, it must be passed over.
    var decoyed = new FakeGame(options: options);
    byte[] decoy = decoyed.Memory.Read(decoyed.Improvements, GameFacts.ImprovementCount * Civ2Layout.ImprovementSize);
    decoy.CopyTo(decoyed.Image, (int)FakeGame.DataRva + 0x3000);
    var decoyLoc = new GameLocator(decoyed.Memory).Locate();
    Check("a decoy improvement table at a lower address is not adopted", decoyLoc != null && decoyLoc.Improvements == decoyed.Improvements);

    // One unreadable page in the data section costs that page, not the locate.
    var holed = new FakeGame(options: options);
    holed.Memory.Poison(holed.Address(FakeGame.DataRva + 0x80000), 0x1000);
    var holedLoc = new GameLocator(holed.Memory).Locate();
    Check("an unreadable page elsewhere in the data does not stop the scan", holedLoc != null && holedLoc.Improvements == holed.Improvements);

    // No lookup routine: the game is still located, and the names fall back to the stock rules.
    var mute = new FakeGame(options: new FakeGameOptions { TimeDateStamp = 1, BlockShift = 0x40, MapShift = 0x40, OmitPoolSignature = true });
    var muteLoc = new GameLocator(mute.Memory).Locate();
    Check("without the lookup routine the game is still located", muteLoc != null && muteLoc.StringPool == 0);
    if (muteLoc != null)
    {
        var rules = RuleSet.FromMemory(mute.Memory, muteLoc);
        Check("and the rules fall back to the stock table, saying so", rules.UnitTypeName(0) == "Settlers" && rules.Source.Contains("stock"));
    }
}

// =================================================================================================
Group("Locator: refusals");
// =================================================================================================
{
    GameLocator L(FakeGameOptions o, out Civ2Location? loc)
    {
        var locator = new GameLocator(new FakeGame(options: o).Memory);
        loc = locator.Locate();
        return locator;
    }

    var menu = L(new FakeGameOptions { NoGame = true }, out var menuLoc);
    Check("main menu: not located", menuLoc == null);
    Check("main menu: says no game is in progress", menu.LastError.Contains("no game is in progress"));

    var menuMoved = L(new FakeGameOptions { NoGame = true, TimeDateStamp = 7, BlockShift = 0x100 }, out var menuMovedLoc);
    Check("main menu, other build: not located, same advice", menuMovedLoc == null && menuMoved.LastError.Contains("no game is in progress"));

    var starting = L(new FakeGameOptions { NoRules = true }, out var startingLoc);
    Check("still starting: not located", startingLoc == null);
    Check("still starting: says the known build has not finished starting", starting.LastError.Contains("has not finished starting"));

    var foreign = L(new FakeGameOptions { NoRules = true, TimeDateStamp = 0x12345678 }, out var foreignLoc);
    Check("not the game: not located", foreignLoc == null);
    Check("not the game: names the timestamp it saw", foreign.LastError.Contains("0x12345678"));

    var headless = L(new FakeGameOptions { OmitPeHeader = true }, out var headlessLoc);
    Check("no PE header: refused", headlessLoc == null && headless.LastError.Contains("PE header"));

    var sixtyFour = L(new FakeGameOptions { Machine = 0x8664 }, out var sixtyFourLoc);
    Check("64-bit image: refused", sixtyFourLoc == null && sixtyFour.LastError.Contains("32-bit"));

    var empty = new FakeModule { ModuleBase = 0x400000, ModuleSize = 0x1000 };
    var emptyLocator = new GameLocator(empty);
    Check("unreadable module: refused", emptyLocator.Locate() == null && emptyLocator.LastError.Length > 0);

    // One corrupted record in the rule table: neither chain may accept it.
    var corrupt = new FakeGame();
    corrupt.Image[(int)Civ2Layout.RvaImprovements + 30 * 8] ^= 0x40;
    Check("a corrupted improvement table is not the game", new GameLocator(corrupt.Memory).Locate() == null);

    // Verdicts on a game that changes under a located trainer.
    var live = new FakeGame();
    var liveLocator = new GameLocator(live.Memory);
    var liveLoc = liveLocator.Locate()!;
    live.Image[(int)Civ2Layout.RvaHeader + Civ2Layout.HdrHumanCiv] = 0;
    Equal("header cleared (back at the menu): no game in progress", liveLocator.Check(liveLoc), LocateVerdict.NoGameInProgress);
    live.Image[(int)Civ2Layout.RvaHeader + Civ2Layout.HdrHumanCiv] = 1;
    Equal("header restored: located again", liveLocator.Check(liveLoc), LocateVerdict.Located);
    SyntheticWorld.Put16(live.Image.AsSpan((int)Civ2Layout.RvaMapTiles), 0, 0);
    SyntheticWorld.Put16(live.Image.AsSpan((int)Civ2Layout.RvaMapTiles), 2, 0);
    Equal("terrain pointer null: no game in progress", liveLocator.Check(liveLoc), LocateVerdict.NoGameInProgress);
    live.LoadMap(0x07000000, 0x07100000);
    Equal("a new map allocated elsewhere: located again", liveLocator.Check(liveLoc), LocateVerdict.Located);
    live.Image[(int)Civ2Layout.RvaUnitTypes + Civ2Layout.UtDomain] = 9;
    Equal("rule table damaged: not the game", liveLocator.Check(liveLoc), LocateVerdict.NotTheGame);
}

// =================================================================================================
Group("Live game image");
// =================================================================================================
{
    var game = new FakeGame();
    var loc = new GameLocator(game.Memory).Locate()!;
    var image = new LiveGameImage(game.Memory, loc);
    Check("is live", image.IsLive);
    foreach (GameRegion region in Enum.GetValues<GameRegion>())
        Check($"region {region} reads back the world's block",
            image.Read(region, 0, game.World.Region(region).Length).AsSpan().SequenceEqual(game.World.Region(region)));
    Check("the city array is the full 256 slots", image.Read(GameRegion.Cities, 255 * CitySize, CitySize).Length == CitySize);
    Check("a read past the city array is refused", image.Read(GameRegion.Cities, 256 * CitySize, 1).Length == 0);
    Check("the unit array is the full 2,048 slots", image.Read(GameRegion.Units, 2047 * UnitSize, UnitSize).Length == UnitSize);
    Check("a read past the terrain block is refused", image.Read(GameRegion.Tiles, SyntheticWorld.Area * 6 - 1, 2).Length == 0);
    Check("a write past a view is refused", !image.Write(GameRegion.View1, SyntheticWorld.Area, new byte[1]));

    Check("a write lands", image.Write(GameRegion.Civs, CivSize + Civ2Layout.CivGold, Civ2Layout.Bytes(4321)) &&
        Civ2Layout.I32(game.Image, (int)Civ2Layout.RvaCivs + CivSize + Civ2Layout.CivGold) == 4321);
    bool gate = false;
    image.WriteGate = () => gate;
    game.Memory.ResetCounts();
    Check("a closed gate refuses the write", !image.Write(GameRegion.Civs, CivSize + Civ2Layout.CivGold, Civ2Layout.Bytes(1)));
    Equal("and nothing reaches the process", game.Memory.WriteCount, 0);
    gate = true;

    // The map is re-resolved on every access: after the game loads another map, a write must follow
    // the new pointer rather than land in the old block.
    Check("resolve gives the terrain's heap address", image.Resolve(GameRegion.Tiles, out nuint tilesAddress, out int tilesSize) &&
        tilesAddress == FakeGame.TilesHeap && tilesSize == SyntheticWorld.Area * 6);
    byte[] oldBlock = game.Memory.Read(FakeGame.TilesHeap, SyntheticWorld.Area * 6);
    game.LoadMap(0x07000000, 0x07100000);
    Check("a write after a map reload", image.Write(GameRegion.Tiles, Civ2Layout.TileVisibility, new byte[] { 0x7E }));
    Check("lands in the new block", game.Memory.Read(0x07000000 + (nuint)Civ2Layout.TileVisibility, 1)[0] == 0x7E);
    Check("and not in the old one", game.Memory.Read(FakeGame.TilesHeap, SyntheticWorld.Area * 6).AsSpan().SequenceEqual(oldBlock));
    Check("view 3 resolves through its own pointer", image.Resolve(GameRegion.View3, out nuint viewAddress, out _) && viewAddress == 0x07100000 + 3 * 0x1000);

    var menu = new FakeGame();
    var menuLoc = new GameLocator(menu.Memory).Locate()!;
    Array.Clear(menu.Image, (int)Civ2Layout.RvaMapHeader, 14);
    var menuImage = new LiveGameImage(menu.Memory, menuLoc);
    Check("with no map loaded the terrain region does not exist", menuImage.Read(GameRegion.Tiles, 0, 6).Length == 0 && !menuImage.Write(GameRegion.Tiles, 0, new byte[1]));
    Equal("and exploring reports failure rather than writing", new GameEditor(menuImage).ExploreMap(1), -1);
}

// =================================================================================================
Group("Rules read from the running game");
// =================================================================================================
{
    var game = new FakeGame();
    var loc = new GameLocator(game.Memory).Locate()!;
    var rules = RuleSet.FromMemory(game.Memory, loc);
    // The fake pool has a double NUL after its sixth string; every name below is past it, so each of
    // these would be one index out if the tokeniser counted an empty string there.
    Equal("unit 0", rules.UnitTypeName(0), "Unit Settlers");
    Equal("unit 61", rules.UnitTypeName(61), "Unit " + DefaultRules.UnitTypes[61].Name);
    Equal("improvement 1", rules.ImprovementName(1), "Imp Palace");
    Equal("improvement 39", rules.ImprovementName(39), "Imp Pyramids");
    Equal("advance 9", rules.TechName(9), "Tech Ceremonial Burial");
    Equal("advance 0's abbreviation comes from the table", rules.Techs[0].Abbreviation, "AFl");
    Equal("government 1", rules.GovernmentName(1), "Gov Despotism");
    Equal("tribe 15", rules.TribeName(15), "Tribe Japanese");
    Check("unit numbers match the table", rules.UnitTypes.Zip(DefaultRules.UnitTypes).All(p =>
        p.First.Attack == p.Second.Attack && p.First.Defense == p.Second.Defense && p.First.HitPoints == p.Second.HitPoints &&
        p.First.Move == p.Second.Move && p.First.Cost == p.Second.Cost && p.First.Domain == p.Second.Domain &&
        p.First.Prereq == p.Second.Prereq && p.First.Obsolete == p.Second.Obsolete));
    Check("improvement numbers match the table", rules.Improvements.Zip(DefaultRules.Improvements).All(p =>
        p.First.Cost == p.Second.Cost && p.First.Upkeep == p.Second.Upkeep && p.First.Prereq == p.Second.Prereq));
    Check("advance prerequisites match the table", rules.Techs.Zip(DefaultRules.Techs).All(p =>
        p.First.Prereq1 == p.Second.Prereq1 && p.First.Prereq2 == p.Second.Prereq2 && p.First.Epoch == p.Second.Epoch));
    Check("the source says where they came from", rules.Source.Contains("running game"));

    BitConverter.GetBytes(0u).CopyTo(game.Image, (int)Civ2Layout.RvaStringPool);
    var fallback = RuleSet.FromMemory(game.Memory, loc);
    Check("a null pool pointer falls back to the stock rules", fallback.UnitTypeName(0) == "Settlers" && fallback.Source.Contains("stock"));
}

// =================================================================================================
Group("One editor, two backings: a save file and a running game end up byte-identical");
// =================================================================================================
{
    var file = NewSave();
    var game = new FakeGame();
    var live = new LiveGameImage(game.Memory, new GameLocator(game.Memory).Locate()!);

    void Edits(GameEditor e)
    {
        e.SetGold(1, 25000); e.SetBeakers(1, 500); e.SetRates(1, 2, 7); e.SetGovernment(1, 5);
        e.GrantTech(1, 9); e.GrantTech(1, 40); e.GrantTech(2, 40); e.RevokeTech(1, 8);
        e.SetCitySize(0, 8); e.SetCityFood(0, 90); e.SetCityShields(1, 5); e.SetCityName(1, "Edo"); e.SetCityBuilding(0, -39);
        e.SetCityImprovement(0, 2, true); e.SetCityImprovement(0, 1, false); e.SetWonderCity(3, 1);
        e.SetUnitHpLost(0, 0); e.SetUnitMovesSpent(0, 1); e.SetUnitVeteran(3, true); e.SetUnitType(2, 10);
        e.SetRevealMap(true); e.ExploreMap(1);
    }
    Edits(new GameEditor(file));
    Edits(new GameEditor(live));

    foreach (GameRegion region in Enum.GetValues<GameRegion>())
    {
        int length = file.Section(region).Size;
        Check($"region {region} matches", file.Read(region, 0, length).AsSpan().SequenceEqual(live.Read(region, 0, length)));
    }
}

// =================================================================================================
Group("View-models: rows over a save file");
// =================================================================================================
{
    var f = NewSave();
    var host = new FakeHost { Editor = new GameEditor(f) };
    int civ1 = Civ2Layout.SaveCivsOffset + CivSize;

    var civ = new CivRowViewModel(host, 1);
    civ.Refresh(host.Editor.Civ(1), "Romans", true, 1, 2);
    Equal("civ: label marks the human", civ.RowLabel, "Romans  (you)");
    Equal("civ: treasury", civ.Treasury, 50);
    Equal("civ: tax", civ.TaxRate, 4);
    Equal("civ: science", civ.ScienceRate, 6);
    Equal("civ: luxury is the remainder", civ.LuxuryRate, 0);
    Equal("civ: government", civ.Government, 1);
    Equal("civ: researching", civ.Researching, 9);
    Equal("civ: advances known", civ.TechsKnown, 2);
    Equal("civ: refresh wrote nothing", f.IsDirty, false);

    civ.Treasury = 500;
    Equal("civ: an edit reaches the file", Civ2Layout.I32(f.Data, civ1 + Civ2Layout.CivGold), 500);
    Equal("civ: the host heard about it", host.Edits, 1);
    int reports = host.Reports.Count;
    civ.Treasury = 40000;
    Check("civ: 40,000 gold is refused with a reason", civ.Treasury == 500 && host.Reports.Count == reports + 1 && host.Reports[^1].Contains("30,000"));
    civ.TaxRate = 8;
    Check("civ: raising tax past the room left lowers science to fit", civ.TaxRate == 8 && civ.ScienceRate == 2 && civ.LuxuryRate == 0);
    Check("civ: the pair on disk agrees", f.Data[civ1 + Civ2Layout.CivTaxRate] == 8 && f.Data[civ1 + Civ2Layout.CivScienceRate] == 2);
    civ.ScienceRate = 5;
    Check("civ: raising science lowers tax to fit", civ.ScienceRate == 5 && civ.TaxRate == 5);
    civ.TaxRate = 2;
    Check("civ: lowering tax leaves the difference as luxury", civ.TaxRate == 2 && civ.ScienceRate == 5 && civ.LuxuryRate == 3);
    civ.TaxRate = 11;
    Check("civ: a rate of eleven is refused", civ.TaxRate == 2);
    civ.Government = 3;
    Check("civ: government edit", f.Data[civ1 + Civ2Layout.CivGovernment] == 3 && host.Reports[^1].Contains("Communism"));
    civ.Researching = 12;
    Check("civ: research goal edit", Civ2Layout.I16(f.Data, civ1 + Civ2Layout.CivResearching) == 12);
    Check("civ: finish research banks the full amount", civ.FinishResearch() && civ.Beakers == GameFacts.ResearchBank &&
        Civ2Layout.I16(f.Data, civ1 + Civ2Layout.CivBeakers) == GameFacts.ResearchBank);
    Check("civ: max treasury", civ.MaxTreasury(30000) && civ.Treasury == 30000);
    civ.FreezeTreasury = true;
    Check("civ: a freeze is refused on a save file", !civ.FreezeTreasury && host.Reports[^1].Contains("save file"));

    var city = new CityRowViewModel(host, 0);
    city.Refresh(host.Editor.City(0));
    Equal("city: name", city.Name, "Rome");
    Equal("city: position", city.Position, "10, 10");
    Equal("city: size", city.Size, 3);
    Equal("city: building", city.Building, 3);
    Equal("city: cost of a Phalanx", city.BuildingCost, 20);
    Equal("city: buildings owned", city.BuildingCount, 1);
    Equal("city: per turn", city.PerTurn, "4 / 2");
    Check("city: mine", city.IsMine);
    Check("city: fill shields", city.FillShields() && city.Shields == 20);
    Check("city: a full box is left alone", !city.FillShields());
    Check("city: fill food to ten per size plus one", city.FillFood() && city.Food == 40);
    Check("city: a full food box is left alone", !city.FillFood());
    city.Building = -39;
    Check("city: switching to a wonder changes the cost", city.BuildingCost == 200 && city.FillShields() && city.Shields == 200);
    city.Name = "Roma";
    Equal("city: rename reaches the file", Civ2Layout.Text(host.Editor.City(0).AsSpan(Civ2Layout.CityName, 16)), "Roma");
    city.Name = "ThisNameIsFarTooLong";
    Equal("city: an over-long name is refused", city.Name, "Roma");
    city.Size = 0;
    Equal("city: size 0 is refused", city.Size, 3);
    var kyoto = new CityRowViewModel(host, 1);
    kyoto.Refresh(host.Editor.City(1));
    Check("city: Kyoto is not mine", !kyoto.IsMine && kyoto.Building == -4 && kyoto.BuildingCost == 40);

    var unit = new UnitRowViewModel(host, 0);
    unit.Refresh(host.Editor.Unit(0));
    Equal("unit: type", unit.TypeId, 2);
    Equal("unit: health reads the way the game draws it", unit.Health, "6 / 10");
    Equal("unit: moves left after spending the lot", unit.MovesLeft, "0");
    Equal("unit: orders", unit.Orders, "No orders");
    Equal("unit: home city", unit.Home, "City0");
    Check("unit: heal", unit.Heal() && unit.HpLost == 0 && unit.Health == "10 / 10");
    Check("unit: an undamaged unit needs no write", !unit.Heal());
    Check("unit: restore movement", unit.RestoreMoves() && unit.MovesLeft == "1");
    Check("unit: a fresh unit needs no write", !unit.RestoreMoves());
    unit.MovesSpent = 1;
    Equal("unit: a part-spent move shows as thirds", unit.MovesLeft, "2/3");
    Check("unit: make veteran", unit.MakeVeteran() && unit.Veteran && !unit.MakeVeteran());
    unit.HpLost = 10;
    Check("unit: damage equal to its hit points is refused", unit.HpLost == 0 && host.Reports[^1].Contains("hit points"));
    unit.HpLost = 9;
    Equal("unit: nine of ten lost is allowed", unit.Health, "1 / 10");
    unit.TypeId = 0;
    Check("unit: retyping clears damage and takes the new type's hit points", unit.TypeId == 0 && unit.HpLost == 0 && unit.Health == "20 / 20");
    Equal("unit: an unnamed order shows by number", UnitRowViewModel.OrderName(7), "Order 7");
    Equal("unit: fortified", UnitRowViewModel.OrderName(2), "Fortified");
    var foreign = new UnitRowViewModel(host, 3);
    foreign.Refresh(host.Editor.Unit(3));
    Check("unit: a rival's unit is not mine and has no home", !foreign.IsMine && foreign.Home == "—");

    var tech = new TechRowViewModel(host, 1, RuleSet.Default.Techs[20]);
    tech.Refresh(host.Editor.Civ(1));
    Check("tech: starts unknown", !tech.Known);
    tech.Known = true;
    Check("tech: ticking grants", tech.Known && GameEditor.HasTech(host.Editor.Civ(1), 20));
    tech.Known = false;
    Check("tech: unticking revokes", !tech.Known && !GameEditor.HasTech(host.Editor.Civ(1), 20));
    Check("tech: prerequisites are named", new TechRowViewModel(host, 1, RuleSet.Default.Techs[0]).Requires.Contains(RuleSet.Default.TechName(RuleSet.Default.Techs[0].Prereq1)));
    Equal("tech: nothing required reads as empty", new TechRowViewModel(host, 1, RuleSet.Default.Techs[1]).Requires, "");

    var building = new ImprovementRowViewModel(host, 0, RuleSet.Default.Improvements[4]);
    building.Refresh(host.Editor.City(0));
    Check("building: label carries the upkeep", building.Label.Contains("gold/turn"));
    building.Owned = true;
    Check("building: ticking adds it", GameEditor.HasImprovement(host.Editor.City(0), 4));
    building.Owned = false;
    Check("building: unticking removes it", !GameEditor.HasImprovement(host.Editor.City(0), 4));

    var wonder = new WonderRowViewModel(host, 0, RuleSet.Default.Improvements[39]);
    wonder.Refresh(host.Editor.Header());
    Check("wonder: unbuilt reads as a dash", !wonder.Here && wonder.Location == "—");
    wonder.Here = true;
    Check("wonder: ticking puts it here", wonder.Here && wonder.Location == "City0" && GameEditor.WonderCity(host.Editor.Header(), 0) == 0);
    var elsewhere = new WonderRowViewModel(host, 1, RuleSet.Default.Improvements[39]);
    elsewhere.Refresh(host.Editor.Header());
    Check("wonder: seen from another city it is elsewhere", !elsewhere.Here && elsewhere.Location == "City0");
    elsewhere.Here = true;
    wonder.Refresh(host.Editor.Header());
    Check("wonder: ticking it there moves it", elsewhere.Here && !wonder.Here && GameEditor.WonderCity(host.Editor.Header(), 0) == 1);
    elsewhere.Here = false;
    Check("wonder: unticking returns it to unbuilt", GameEditor.WonderCity(host.Editor.Header(), 0) == -1);

    // With writes blocked, every setter declines, says why, and leaves the file alone.
    host.WritesAllowed = false;
    byte[] frozen = f.Data.ToArray();
    reports = host.Reports.Count;
    civ.Treasury = 1; city.Size = 9; unit.Veteran = false; tech.Known = true; building.Owned = true; wonder.Here = true;
    Check("blocked: nothing was written", f.Data.SequenceEqual(frozen));
    Check("blocked: every attempt was explained", host.Reports.Count == reports + 6);
    Check("blocked: the properties kept their values", civ.Treasury == 30000 && city.Size == 3 && unit.Veteran && !tech.Known);
    Check("blocked: bulk helpers decline too", !unit.Heal() && !city.FillFood());
}

// =================================================================================================
Group("View-models: holds over a running game");
// =================================================================================================
{
    var game = new FakeGame();
    var loc = new GameLocator(game.Memory).Locate()!;
    var host = new FakeHost { Editor = new GameEditor(new LiveGameImage(game.Memory, loc)), Rules = RuleSet.FromMemory(game.Memory, loc) };
    int goldAt = (int)Civ2Layout.RvaCivs + CivSize + Civ2Layout.CivGold;

    var civ = new CivRowViewModel(host, 1);
    civ.Refresh(host.Editor.Civ(1), "Romans", true, 1, 2);
    civ.FreezeTreasury = true;
    Check("freeze is accepted on a running game", civ.FreezeTreasury);
    game.Memory.ResetCounts();
    civ.ApplyFreeze();
    Equal("a treasury already at the frozen amount costs no write", game.Memory.WriteCount, 0);
    Civ2Layout.Bytes(41).CopyTo(game.Image, goldAt);          // the game spends nine gold
    civ.Refresh(host.Editor.Civ(1), "Romans", true, 1, 2);
    civ.ApplyFreeze();
    Equal("the frozen amount is written back", Civ2Layout.I32(game.Image, goldAt), 50);
    Equal("in one write", game.Memory.WriteCount, 1);
    civ.Treasury = 900;
    Civ2Layout.Bytes(905).CopyTo(game.Image, goldAt);
    civ.Refresh(host.Editor.Civ(1), "Romans", true, 1, 2);
    civ.ApplyFreeze();
    Equal("editing a frozen treasury moves the amount it is held at", Civ2Layout.I32(game.Image, goldAt), 900);
    civ.Release();
    Civ2Layout.Bytes(1).CopyTo(game.Image, goldAt);
    civ.Refresh(host.Editor.Civ(1), "Romans", true, 1, 2);
    civ.ApplyFreeze();
    Equal("a released freeze stops writing", Civ2Layout.I32(game.Image, goldAt), 1);

    var unit = new UnitRowViewModel(host, 0);
    unit.Refresh(host.Editor.Unit(0));
    int reports = host.Reports.Count, edits = host.Edits;
    Check("a quiet heal writes", unit.Heal(quiet: true) && game.Image[(int)Civ2Layout.RvaUnits + Civ2Layout.UnitHpLost] == 0);
    Check("a quiet restore writes", unit.RestoreMoves(quiet: true) && game.Image[(int)Civ2Layout.RvaUnits + Civ2Layout.UnitMovesSpent] == 0);
    Check("quietly: no status chatter and no refresh request", host.Reports.Count == reports && host.Edits == edits);
    game.Memory.ResetCounts();
    Check("a held unit at rest costs nothing", !unit.Heal(quiet: true) && !unit.RestoreMoves(quiet: true) && game.Memory.WriteCount == 0);

    var city = new CityRowViewModel(host, 0);
    city.Refresh(host.Editor.City(0));
    Check("production hold tops the box up", city.FillShields(quiet: true) && Civ2Layout.I16(game.Image, (int)Civ2Layout.RvaCities + Civ2Layout.CityShields) == 20);
    game.Memory.ResetCounts();
    Check("and costs nothing once it is full", !city.FillShields(quiet: true) && game.Memory.WriteCount == 0);

    game.Memory.RefuseWrites = true;
    unit.Refresh(host.Editor.Unit(3));
    game.Image[(int)Civ2Layout.RvaUnits + Civ2Layout.UnitHpLost] = 5;
    unit.Refresh(host.Editor.Unit(0));
    Check("a write the process refuses is not reported as done", !unit.Heal(quiet: true) && unit.HpLost == 5);
}

// =================================================================================================
Group("View-models: the shell over a save file");
// =================================================================================================
{
    string dir = Path.Combine(Path.GetTempPath(), "civ2mge-formatcheck-" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(dir);
    try
    {
        string path = Path.Combine(dir, "SHELL.SAV");
        File.WriteAllBytes(path, saveBytes);
        string notSave = Path.Combine(dir, "NOTES.TXT");
        File.WriteAllText(notSave, "not a saved game at all");

        using var vm = new MainViewModel(autoAttach: false);
        Check("starts with nothing open", !vm.IsOpen && !vm.IsSaveOpen && !vm.WritesAllowed);
        Check("a file that is not a save is refused with a reason", !vm.OpenSaveFile(notSave) && !vm.IsOpen && vm.Status.Length > 0);

        Check("opens a save", vm.OpenSaveFile(path) && vm.IsOpen && vm.IsSaveOpen && !vm.IsLive && vm.WritesAllowed);
        Equal("civilizations alive", vm.Civs.Count, 3);
        Equal("names come from the leader ids", string.Join(",", vm.Civs.Select(c => c.Name)), "Romans,Japanese,Germans");
        Check("the human is marked and selected", vm.Civs[0].IsHuman && vm.SelectedCiv == vm.Civs[0]);
        Equal("advance tick boxes: every researchable advance", vm.Techs.Count, 89);
        Equal("two of them ticked", vm.Techs.Count(t => t.Known), 2);
        Equal("my cities", vm.Cities.Count, 1);
        Equal("my units (the dead slot is not one)", vm.Units.Count, 2);
        Check("per-civ counts", vm.Civs[0].CityCount == 1 && vm.Civs[0].UnitCount == 2 && vm.Civs[1].UnitCount == 1);
        Check("the summary names the file and the year", vm.SessionSummary.Contains("SHELL.SAV") && vm.SessionSummary.Contains("3500 B.C."));
        Check("world info lists the map", vm.WorldInfo.Contains("20 × 20"));
        Check("the cheat marker reads clear", vm.CheatMarker.Contains("clear"));

        vm.MineOnly = false;
        Check("everyone's cities and units", vm.Cities.Count == 2 && vm.Units.Count == 3);
        vm.MineOnly = true;
        Check("back to mine", vm.Cities.Count == 1 && vm.Units.Count == 2);

        vm.HoldMyUnitMoves = true;
        Check("a hold is refused on a save file", !vm.HoldMyUnitMoves && vm.Status.Contains("save file"));
        vm.CompleteProduction = true;
        Check("so is the production hold", !vm.CompleteProduction);

        vm.MaxTreasuryAmount = 99999;
        Check("a treasury preset above the cap is refused", vm.MaxTreasuryAmount == 30000);
        vm.MaxTreasuryAmount = 1234;
        vm.MaxTreasuryCommand.Execute(null);
        Equal("set my treasury", vm.Civs[0].Treasury, 1234);
        vm.FinishResearchCommand.Execute(null);
        Equal("finish my research", vm.Civs[0].Beakers, GameFacts.ResearchBank);

        vm.GrantAllTechsCommand.Execute(null);
        Equal("grant every advance leaves only Future Technology", vm.Techs.Count(t => !t.Known), 1);
        Check("which is the one unticked", !vm.Techs.Single(t => t.Id == GameFacts.FutureTechId).Known);
        vm.RefreshNow();
        Equal("the civ row counts them", vm.Civs[0].TechsKnown, 88);

        vm.SelectedCity = vm.Cities[0];
        Equal("building tick boxes", vm.CityBuildings.Count, GameFacts.LastBuildingId);
        Equal("wonder rows", vm.Wonders.Count, GameFacts.WonderCount);
        vm.MineOnly = false;
        vm.SelectedCity = vm.Cities.Single(c => c.Name == "Kyoto");
        vm.AddBuildingsCommand.Execute(null);
        Check("add every building: all but the Palace", vm.CityBuildings.Where(b => b.Id != GameFacts.PalaceId).All(b => b.Owned) &&
            !vm.CityBuildings.Single(b => b.Id == GameFacts.PalaceId).Owned);
        Check("and the upkeep is spelled out", vm.Status.Contains("gold a turn"));
        vm.Wonders[0].Here = true;
        vm.RefreshNow();
        Equal("a wonder ticked there stands there", vm.Wonders[0].Location, "Kyoto");
        vm.MineOnly = true;

        vm.FillShieldsCommand.Execute(null);
        Equal("fill shield boxes", vm.Cities[0].Shields, 20);
        vm.FillFoodCommand.Execute(null);
        Equal("fill food boxes", vm.Cities[0].Food, 40);
        vm.HealAllCommand.Execute(null);
        Check("heal all", vm.Units.All(u => u.HpLost == 0) && vm.Status.Contains("1 of your 2"));
        vm.RestoreMovesCommand.Execute(null);
        vm.VeteranAllCommand.Execute(null);
        Check("restore movement and veterans", vm.Units.All(u => u.MovesSpent == 0 && u.Veteran));
        vm.HealAllCommand.Execute(null);
        Check("a second heal says nothing needed it", vm.Status.Contains("None of your 2"));

        vm.RevealMap = true;
        Check("reveal map is written", vm.RevealMap && vm.Editor!.Header()[Civ2Layout.HdrRevealMap] == 1);
        vm.ExploreMapCommand.Execute(null);
        Check("explore reports how many squares", vm.Status.Contains("350"));
        vm.Editor!.Image.Write(GameRegion.Header, Civ2Layout.HdrCheatUsedByte, new byte[] { 0x10 });
        vm.RefreshNow();
        Check("a set cheat marker is shown", vm.CheatMarker.Contains("SET"));
        vm.ClearCheatMarkerCommand.Execute(null);
        Check("and can be cleared", vm.CheatMarker.Contains("clear"));

        Check("the summary says the file has unwritten edits", vm.SessionSummary.Contains("not yet written"));
        Check("nothing has touched the disk yet", File.ReadAllBytes(path).AsSpan().SequenceEqual(saveBytes));
        vm.WriteSaveCommand.Execute(null);
        Check("write: the backup is the original", File.ReadAllBytes(SaveFile.BackupPathFor(path)).AsSpan().SequenceEqual(saveBytes));
        var reread = SaveFile.Load(path, out _);
        Check("write: the edits are on disk", reread != null && Civ2Layout.I32(new GameEditor(reread).Civ(1), Civ2Layout.CivGold) == 1234 &&
            GameEditor.HasTech(new GameEditor(reread).Civ(1), 50));
        Check("write: the summary no longer says edited", !vm.SessionSummary.Contains("not yet written"));

        vm.Civs[0].Treasury = 5;
        int asked = 0;
        vm.Confirm = _ => { asked++; return false; };
        vm.CloseSaveCommand.Execute(null);
        Check("closing with unwritten edits asks first, and 'no' keeps the file open", asked == 1 && vm.IsSaveOpen);
        vm.Confirm = _ => { asked++; return true; };
        vm.CloseSaveCommand.Execute(null);
        Check("'yes' closes it and empties the tabs", asked == 2 && !vm.IsOpen && vm.Civs.Count == 0 && vm.Units.Count == 0 && vm.Techs.Count == 0);
        Check("the discarded edit never reached the disk", Civ2Layout.I32(File.ReadAllBytes(path), civ1Gold()) == 1234);
        static int civ1Gold() => Civ2Layout.SaveCivsOffset + Civ2Layout.CivSize + Civ2Layout.CivGold;

        // RULES.TXT beside a save is used for its names.
        File.WriteAllText(Path.Combine(dir, "RULES.TXT"), RulesText(RuleSet.Default).Replace("Phalanx,", "Hoplite,"), Encoding.Latin1);
        Check("reopens", vm.OpenSaveFile(path));
        Check("names come from the RULES.TXT beside the save", vm.Rules.UnitTypeName(3) == "Hoplite" && vm.RulesSource.Contains("RULES.TXT"));
        vm.Confirm = _ => true;
        vm.CloseSaveCommand.Execute(null);
    }
    finally { Directory.Delete(dir, recursive: true); }
}

// =================================================================================================
Group("Process picker");
// =================================================================================================

Equal("the game", ProcessPicker.Rank("civ2"), ProcessMatch.Exact);
Equal("case does not matter", ProcessPicker.Rank("CIV2"), ProcessMatch.Exact);
Equal("the map editor is only a hint", ProcessPicker.Rank("Civ2Map"), ProcessMatch.Hint);
Equal("the trainer's own name is only a hint", ProcessPicker.Rank("Civ2MgeTrainer"), ProcessMatch.Hint);
Equal("something else", ProcessPicker.Rank("notepad"), ProcessMatch.None);
Check("the trainer never offers itself", !ProcessPicker.IsSelectable(42, 42) && ProcessPicker.IsSelectable(41, 42));
{
    var entries = new[] { ("notepad", 1), ("Civ2Map", 2), ("civ2", 3), ("Civ2MgeTrainer", 4) };
    var ordered = ProcessPicker.Order(entries, e => ProcessPicker.Rank(e.Item1), e => e.Item1).Select(e => e.Item1).ToArray();
    Equal("exact first, then hints by name, then the rest", string.Join(",", ordered), "civ2,Civ2Map,Civ2MgeTrainer,notepad");
    var boxed = ordered.Select((n, i) => new ProcessEntry(i + 1, n, ProcessPicker.Rank(n))).ToArray();
    Equal("the default is the exact match", ProcessPicker.ChooseDefault(boxed, e => e.Match, e => e.Id, null)?.Name, "civ2");
    Equal("a previous selection wins", ProcessPicker.ChooseDefault(boxed, e => e.Match, e => e.Id, 4)?.Name, "notepad");
    var hintsOnly = boxed.Where(e => e.Match != ProcessMatch.Exact).ToArray();
    Check("with only hints running, nothing is pre-selected", ProcessPicker.ChooseDefault(hintsOnly, e => e.Match, e => e.Id, null) == null);
}

// =================================================================================================
Group("Window");
// =================================================================================================
{
    // A control inside a DataGrid CellTemplate joins the row's BindingGroup, which withholds its source
    // update until a commit that never comes — unless the binding says UpdateSourceTrigger=PropertyChanged.
    // The symptom is silent (the control moves, nothing is written), so the XAML itself is checked.
    string xamlPath = FindUp(Path.Combine("src", "Civilization2MultiplayerGoldTrainer", "MainWindow.xaml"));
    Check("MainWindow.xaml found beside the harness", xamlPath.Length > 0);
    if (xamlPath.Length > 0)
    {
        string xaml = File.ReadAllText(xamlPath);
        var templates = Regex.Matches(xaml, @"<DataGridTemplateColumn\.CellTemplate>.*?</DataGridTemplateColumn\.CellTemplate>", RegexOptions.Singleline);
        Check("the grids have editable template columns", templates.Count >= 6);
        int editable = 0, safe = 0;
        foreach (Match t in templates)
            foreach (Match b in Regex.Matches(t.Value, @"(IsChecked|SelectedValue|Text)=""\{Binding ([^}]*)\}"""))
            {
                editable++;
                if (b.Groups[2].Value.Contains("UpdateSourceTrigger=PropertyChanged")) safe++;
            }
        Check("every editable binding in a cell template updates on PropertyChanged", editable > 0 && editable == safe);
        Check("tooltips wrap (an implicit ToolTip style is present)", xaml.Contains("<Style TargetType=\"ToolTip\">"));
    }

    // And the real window must construct: a typo in a binding path is a run-time warning, but a typo in
    // a resource key, an event handler or the XAML itself only shows when the window is built.
    Exception? windowError = null;
    string title = "";
    int tabs = 0;
    var sta = new Thread(() =>
    {
        try
        {
            var vm = new MainViewModel(autoAttach: false);
            var window = new MainWindow(vm);
            title = window.Title;
            tabs = ((System.Windows.Controls.TabControl)((System.Windows.Controls.DockPanel)window.Content).Children[^1]).Items.Count;
            window.Close();
        }
        catch (Exception ex) { windowError = ex; }
    });
    sta.SetApartmentState(ApartmentState.STA);
    sta.Start();
    sta.Join();
    Check("the window constructs" + (windowError == null ? "" : ": " + windowError.Message), windowError == null);
    Check("with its title", title.Contains("Civilization II"));
    Equal("and its five tabs", tabs, 5);
}

static string FindUp(string relative)
{
    for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
    {
        string candidate = Path.Combine(dir.FullName, relative);
        if (File.Exists(candidate) || Directory.Exists(candidate)) return candidate;
    }
    return "";
}

// =================================================================================================
Group("Installed game (skipped when no copy is found)");
// =================================================================================================
{
    string? install = new[]
    {
        Environment.GetEnvironmentVariable("CIV2MGE_DIR"),
        FindUp(".game"),
        @"C:\Games\Civilization II Multiplayer Gold Edition",
        @"C:\Program Files (x86)\MicroProse Software\Civilization II Multiplayer Gold Edition",
        @"C:\MPS\CIV2",
    }.FirstOrDefault(d => !string.IsNullOrEmpty(d) && File.Exists(Path.Combine(d, "civ2.exe")) && File.Exists(Path.Combine(d, "RULES.TXT")));

    // --no-install runs the harness as a machine without the game would: useful for checking that
    // nothing outside this group quietly depends on a copy being present.
    if (args.Contains("--no-install")) install = null;

    if (install == null)
    {
        Console.WriteLine("  note  no installed copy found (set CIV2MGE_DIR to check against one) — group skipped");
    }
    else
    {
        Console.WriteLine($"  note  checking against {install}");
        string exePath = Path.Combine(install, "civ2.exe");
        string originalPath = exePath + ".original";
        byte[] exe = File.ReadAllBytes(exePath);
        var pe = PeImage.Parse(exe.AsSpan(0, PeImage.HeaderReadSize));
        Check("civ2.exe is a 32-bit PE", pe != null && pe.Machine == 0x014C);
        if (pe != null && pe.TimeDateStamp == GameFacts.KnownTimeDateStamp)
        {
            Equal("file size", exe.Length, GameFacts.KnownFileSize);
            Equal("preferred image base", pe.ImageBase, ImageBase);
            Check("no ASLR, so the offsets hold", !pe.HasAslr);

            // .text and .data file offsets, read from the section table rather than assumed.
            int FileOffset(uint rva)
            {
                int e = BitConverter.ToInt32(exe, 0x3C), count = BitConverter.ToUInt16(exe, e + 6);
                int table = e + 24 + BitConverter.ToUInt16(exe, e + 20);
                for (int i = 0; i < count; i++)
                {
                    int s = table + i * 40;
                    uint va = BitConverter.ToUInt32(exe, s + 12), raw = BitConverter.ToUInt32(exe, s + 20), rawSize = BitConverter.ToUInt32(exe, s + 16);
                    if (rva >= va && rva < va + rawSize) return (int)(raw + rva - va);
                }
                return -1;
            }

            int version = FileOffset(0x5B2DAC - ImageBase);
            Check("the version string sits where the notes say", version > 0 &&
                Encoding.ASCII.GetString(exe, version, GameFacts.KnownVersionString.Length) == GameFacts.KnownVersionString);

            int lookup = FileOffset(0x41BCA5 - ImageBase);
            Check("the string lookup routine loads the pool pointer the layout names", lookup > 0 && exe[lookup] == 0xA1 &&
                BitConverter.ToUInt32(exe, lookup + 1) == ImageBase + Civ2Layout.RvaStringPool);
            Check("and continues as the signature expects", exe.AsSpan(lookup + 5, 7).SequenceEqual(new byte[] { 0x89, 0x45, 0xFC, 0x83, 0x7D, 0x08, 0x00 }));

            int techs = FileOffset(Civ2Layout.RvaTechs);
            Check("the advance table's compiled-in abbreviations are at the layout's address", techs > 0 &&
                exe.AsSpan(techs, 4).SequenceEqual("AFl\0"u8) && exe.AsSpan(techs + 16, 4).SequenceEqual("Alp\0"u8) &&
                exe.AsSpan(techs + 32, 4).SequenceEqual("Amp\0"u8));

            // The 64-bit edit-box fault: the window procedure reads its object pointer from a hard-coded
            // offset 10; the fix makes it 12.
            int edit = FileOffset(0x57253A - ImageBase);
            Check("the edit-box read is 'push imm8' followed by the GetWindowLong call sequence", edit > 0 && exe[edit] == 0x6A &&
                exe.AsSpan(edit + 2, 6).SequenceEqual(new byte[] { 0x8B, 0x45, 0x08, 0x50, 0xFF, 0x15 }));
            Check("its operand is the shipped 0x0A or the 64-bit fix 0x0C", edit > 0 && exe[edit + 1] is 0x0A or 0x0C);
            Console.WriteLine(edit > 0 && exe[edit + 1] == 0x0C
                ? "  note  civ2.exe carries the one-byte 64-bit edit-box fix"
                : "  note  civ2.exe is unpatched: it will crash when a text box opens on 64-bit Windows");

            byte[] pristine = File.Exists(originalPath) ? File.ReadAllBytes(originalPath) : exe;
            if (edit > 0 && pristine[edit + 1] == 0x0A)
                Equal("the unmodified executable's SHA-256", Convert.ToHexString(SHA256.HashData(pristine)), GameFacts.OriginalSha256);
            if (File.Exists(originalPath))
                Equal("the fix differs from the original in exactly one byte", Differences(exe, pristine), exe[edit + 1] == 0x0C ? 1 : 0);
        }
        else
        {
            Console.WriteLine($"  note  civ2.exe is a different build (timestamp 0x{pe?.TimeDateStamp:X8}); build-specific checks skipped");
        }

        var parsed = RuleSet.FromRulesText(File.ReadAllText(Path.Combine(install, "RULES.TXT"), Encoding.Latin1), "installed");
        Check("the installed RULES.TXT parses", parsed != null);
        if (parsed != null)
        {
            Check("advances match the built-in table record for record", parsed.Techs.Zip(stock.Techs).All(p =>
                p.First.Name == p.Second.Name && p.First.Prereq1 == p.Second.Prereq1 && p.First.Prereq2 == p.Second.Prereq2 &&
                p.First.Epoch == p.Second.Epoch && p.First.Category == p.Second.Category));
            Check("improvements match the built-in table record for record", parsed.Improvements.SequenceEqual(stock.Improvements));
            Check("unit types match the built-in table record for record", parsed.UnitTypes.SequenceEqual(stock.UnitTypes));
            Check("governments match", parsed.Governments.SequenceEqual(stock.Governments));
            Check("tribes match", parsed.Tribes.SequenceEqual(stock.Tribes));
            Equal("movement multiplier", parsed.MoveMultiplier, stock.MoveMultiplier);
        }

        int mge = 0, other = 0;
        foreach (string file in Directory.EnumerateFiles(install).Where(f => f.EndsWith(".sav", StringComparison.OrdinalIgnoreCase) ||
                                                                             f.EndsWith(".scn", StringComparison.OrdinalIgnoreCase)))
        {
            byte[] data = File.ReadAllBytes(file);
            if (data.Length < 12 || !data.AsSpan(0, 10).SequenceEqual(Civ2Layout.SaveSignature)) continue;
            string name = Path.GetFileName(file);
            var real = SaveFile.Parse((byte[])data.Clone(), file, out string error);
            if (Civ2Layout.U16(data, Civ2Layout.SaveVersionOffset) != Civ2Layout.SaveVersionMge)
            {
                other++;
                Check($"{name}: an older-format file is refused, not misread", real == null && error.Contains("version"));
                continue;
            }
            mge++;
            Check($"{name}: parses", real != null);
            if (real == null) continue;
            var e = new GameEditor(real);
            Check($"{name}: header validates", Civ2Layout.ValidateHeader(e.Header()));
            Check($"{name}: the human's civ record validates", Civ2Layout.ValidateCiv(e.Civ(e.Header()[Civ2Layout.HdrHumanCiv])));
            int liveCities = 0, namedCities = 0;
            for (int s = 0; s < real.CitySlots; s++)
            {
                byte[] city = e.City(s);
                if (!Civ2Layout.IsLiveCity(city, real.Width2, real.Height)) continue;
                liveCities++;
                string cityName = Civ2Layout.Text(city.AsSpan(Civ2Layout.CityName, Civ2Layout.CityNameLength));
                if (cityName.Length > 0 && cityName.All(c => c >= ' ')) namedCities++;
            }
            Check($"{name}: every live city has a printable name ({liveCities})", liveCities == namedCities);
            int liveUnits = 0;
            for (int s = 0; s < real.UnitSlots; s++) if (Civ2Layout.IsLiveUnit(e.Unit(s), real.Width2, real.Height)) liveUnits++;
            Check($"{name}: its units decode ({liveUnits} alive in {real.UnitSlots} slots)", real.UnitSlots == 0 || liveUnits > 0);
            byte[] tiles = real.Read(GameRegion.Tiles, 0, real.Area * 6);
            Check($"{name}: every square holds a real terrain type",
                Enumerable.Range(0, real.Area).All(i => (tiles[i * 6] & Civ2Layout.TerrainTypeMask) < Civ2Layout.TerrainTypeCount));
            Check($"{name}: untouched, the image is the file byte for byte", real.Data.SequenceEqual(data) && !real.IsDirty);
        }
        Console.WriteLine($"  note  {mge} Multiplayer Gold Edition file(s) parsed, {other} older-format file(s) refused");
    }
}

// =================================================================================================
if (args.Contains("--live"))
{
    Group("Running game (--live; read-only)");
    var process = Process.GetProcessesByName(GameFacts.ProcessName).FirstOrDefault();
    if (process == null)
    {
        Console.WriteLine("  note  civ2.exe is not running — group skipped");
    }
    else
    {
        ProcessMemory? mem = null;
        try { mem = ProcessMemory.Open(process.Id); }
        catch (Exception ex) { Console.WriteLine($"  note  could not open the game ({ex.Message}) — group skipped"); }
        if (mem != null)
        {
            using (mem)
            {
                var module = process.MainModule!;
                var source = new ProcessMemorySource(mem, (nuint)(long)module.BaseAddress, module.ModuleMemorySize);
                var sw = Stopwatch.StartNew();
                var staticLocator = new GameLocator(source);
                var a = staticLocator.Locate();
                double staticMs = sw.Elapsed.TotalMilliseconds;
                if (a == null)
                {
                    Console.WriteLine($"  note  not located ({staticLocator.LastError}) — start or load a game; group skipped");
                }
                else
                {
                    sw.Restart();
                    var b = new GameLocator(source) { SkipStaticChain = true }.Locate();
                    double structuralMs = sw.Elapsed.TotalMilliseconds;
                    Console.WriteLine($"  note  located by {a.Chain} in {staticMs:F1} ms; structural chain alone took {structuralMs:F1} ms");
                    Check("the structural chain locates the real game on its own", b != null && b.Chain == LocateChain.StructuralScan);
                    if (b != null)
                        Check("and agrees with the static offsets on every address",
                            a.Improvements == b.Improvements && a.UnitTypes == b.UnitTypes && a.GovernmentNames == b.GovernmentNames &&
                            a.Names == b.Names && a.Civs == b.Civs && a.Cities == b.Cities && a.Leaders == b.Leaders &&
                            a.Header == b.Header && a.Units == b.Units && a.Techs == b.Techs && a.StringPool == b.StringPool &&
                            a.MapTiles == b.MapTiles && a.MapViews == b.MapViews && a.MapHeader == b.MapHeader);

                    var rules = RuleSet.FromMemory(source, a);
                    Check("rules come from the game's own tables", rules.Source.Contains("running game's own"));
                    Check("the unit table holds 62 named types", rules.UnitTypes.Count == 62 && rules.UnitTypes.All(u => u.Name.Length > 0));
                    Check("the government names are seven distinct strings", rules.Governments.Distinct().Count() == 7);

                    var editor = new GameEditor(new LiveGameImage(source, a) { WriteGate = () => false });
                    byte[] header = editor.Header();
                    Check("the header validates", Civ2Layout.ValidateHeader(header));
                    int human = header[Civ2Layout.HdrHumanCiv];
                    Check("the human's civ record validates", Civ2Layout.ValidateCiv(editor.Civ(human)));
                    Check("the map is loaded", editor.Map() != null);
                    Console.WriteLine($"  note  {GameFacts.FormatYear(Civ2Layout.I16(header, Civ2Layout.HdrYear))}, turn {Civ2Layout.U16(header, Civ2Layout.HdrTurn)}, " +
                                      $"playing civ {human} under {rules.GovernmentName(editor.Civ(human)[Civ2Layout.CivGovernment])} with " +
                                      $"{Civ2Layout.I32(editor.Civ(human), Civ2Layout.CivGold)} gold");
                    Check("a gated image writes nothing", !editor.SetGold(human, 1));
                }
            }
        }
    }
}

Console.WriteLine();
Console.WriteLine(failures == 0
    ? $"OK — {checks} checks passed."
    : $"FAILED — {failures} of {checks} checks failed.");
return failures == 0 ? 0 : 1;
