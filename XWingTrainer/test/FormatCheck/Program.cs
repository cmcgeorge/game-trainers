using System.IO;
using System.Text;
using GameTrainers.Common.Memory;
using XWingTrainer;
using XWingTrainer.Game;
using XWingTrainer.Memory;
using XWingTrainer.ViewModels;

namespace FormatCheck;

internal static class Program
{
    private static int _passed;
    private static int _failed;

    [STAThread]
    private static int Main()
    {
        Console.WriteLine("=== Star Wars: X-Wing CD (1994) FormatCheck ===");

        CheckFormatConstants();
        CheckReferenceBooks();
        CheckPilotRecordValidationAndRoundTrips();
        CheckPilotFileAndBackup();
        CheckGameLocatorAndInFlightState();
        CheckViewModelsAndXaml();
        CheckInstalledGameAssets();

        Console.WriteLine();
        Console.WriteLine($"Result: {_passed} passed, {_failed} failed.");
        return _failed == 0 ? 0 : 1;
    }

    private static void Check(bool condition, string description)
    {
        if (condition)
        {
            _passed++;
        }
        else
        {
            _failed++;
            Console.Error.WriteLine($"  [FAIL] {description}");
        }
    }

    // ---- 1. Format Constants -------------------------------------------------

    private static void CheckFormatConstants()
    {
        Check(GameFacts.BwingExeSize == 291_871, "BWING.EXE size constant is 291,871");
        Check(GameFacts.BfrontOvlSize == 594_916, "BFRONT.OVL size constant is 594,916");
        Check(GameFacts.BflightOvlSize == 258_366, "BFLIGHT.OVL size constant is 258,366");
        Check(GameFacts.BwingHeaderSize == 0x1600, "BWING.EXE MZ header size is 0x1600");
        Check(GameFacts.BwingDgroupParagraph == 0x3F1C, "BWING.EXE DGROUP paragraph is 0x3F1C");
        Check(GameFacts.BwingDgroupFileOffset == 0x407C0, "BWING.EXE DGROUP file offset is 0x407C0");

        Check(XWingFormat.PilotFileSize == 1706, ".PLT file size is 1,706 (0x06AA) bytes");
        Check(XWingFormat.DgroupOffPrimaryAnchor == 0x038B, "Primary anchor offset is DGROUP:0x038B");
        Check(XWingFormat.DgroupOffMsRuntimeBanner == 0x0008, "MS C 7.0 runtime banner offset is DGROUP:0x0008");
        Check(XWingFormat.DgroupOffUnlimitedWeapons == 0x0597, "Unlimited weapons offset is DGROUP:0x0597");
        Check(XWingFormat.DgroupOffInvulnerability == 0x0598, "Invulnerability offset is DGROUP:0x0598");
        Check(XWingFormat.DgroupOffStarfighterCollision == 0x0599, "Starfighter collision offset is DGROUP:0x0599");
        Check(XWingFormat.DgroupOffCheatDisqualified == 0x0C94, "Cheat disqualification flag offset is DGROUP:0x0C94");
        Check(XWingFormat.DgroupOffTourLengthTable == 0x10C6, "Tour length table offset is DGROUP:0x10C6");
        Check(XWingFormat.DgroupOffRankScoreTable == 0x10F2, "Rank score table offset is DGROUP:0x10F2");
        Check(XWingFormat.DgroupOffKalidorScoreTable == 0x1106, "Kalidor score table offset is DGROUP:0x1106");
        Check(XWingFormat.DgroupOffPilotBufSegment == 0x686E, "Pilot buffer segment word is DGROUP:0x686E");
        Check(XWingFormat.DgroupOffRegPilotBufSegment == 0x6A2C, "Registration pilot buffer segment word is DGROUP:0x6A2C");
        Check(XWingFormat.DgroupOffActivePilotName == 0x6FD6, "Active pilot name offset is DGROUP:0x6FD6");
        Check(XWingFormat.DgroupOffObjectTable == 0x9888, "Space object table offset is DGROUP:0x9888");
        Check(XWingFormat.DgroupOffPlayerCraftPtr == 0xBFAE, "Player craft pointer offset is DGROUP:0xBFAE");
        Check(XWingFormat.DgroupOffPlayerObjectIndex == 0xBFB0, "Player object index offset is DGROUP:0xBFB0");
        Check(XWingFormat.DgroupNegDeltaPilotBuffer == 0x1BBE, "Pilot buffer negative delta from DGROUP is 0x1BBE");
        Check(XWingFormat.DgroupNegDeltaRegPilotBuffer == 0x26AA, "Registration pilot buffer negative delta from DGROUP is 0x26AA");

        Check(XWingFormat.PltOffStatus == 0x0002, ".PLT Status offset is +0x0002");
        Check(XWingFormat.PltOffRank == 0x0003, ".PLT Rank offset is +0x0003");
        Check(XWingFormat.PltOffTourScore == 0x0004, ".PLT TourScore offset is +0x0004");
        Check(XWingFormat.PltOffRookieNumber == 0x0008, ".PLT RookieNumber offset is +0x0008");
        Check(XWingFormat.PltOffTourRibbons == 0x000A, ".PLT TourRibbons offset is +0x000A");
        Check(XWingFormat.PltOffKalidorCrescent == 0x0011, ".PLT KalidorCrescent offset is +0x0011");
        Check(XWingFormat.PltOffProvingGroundScores == 0x0026, ".PLT ProvingGroundScores offset is +0x0026");
        Check(XWingFormat.PltOffProvingGroundLevels == 0x0086, ".PLT ProvingGroundLevels offset is +0x0086");
        Check(XWingFormat.PltOffHistoricalScores == 0x00A0, ".PLT HistoricalScores offset is +0x00A0");
        Check(XWingFormat.PltOffHistoricalCompleted == 0x0220, ".PLT HistoricalCompleted offset is +0x0220");
        Check(XWingFormat.PltOffTourStatus == 0x02E0, ".PLT TourStatus offset is +0x02E0");
        Check(XWingFormat.PltOffTourLastOp == 0x02E8, ".PLT TourLastOp offset is +0x02E8");
        Check(XWingFormat.PltOffTourOpsCompleted == 0x02F0, ".PLT TourOpsCompleted offset is +0x02F0");
        Check(XWingFormat.PltOffTourOpScores == 0x02F8, ".PLT TourOpScores offset is +0x02F8");
        Check(XWingFormat.PltOffTotalKills == 0x0630, ".PLT TotalKills offset is +0x0630");
        Check(XWingFormat.PltOffTotalCaptures == 0x0632, ".PLT TotalCaptures offset is +0x0632");
        Check(XWingFormat.PltOffBonusObjectives == 0x0634, ".PLT BonusObjectives offset is +0x0634");
        Check(XWingFormat.PltOffKillsByType == 0x0636, ".PLT KillsByType offset is +0x0636");
        Check(XWingFormat.PltOffCapturesByType == 0x0666, ".PLT CapturesByType offset is +0x0666");
        Check(XWingFormat.PltOffLasersFired == 0x0696, ".PLT LasersFired offset is +0x0696");
        Check(XWingFormat.PltOffLaserHits == 0x069A, ".PLT LaserHits offset is +0x069A");
        Check(XWingFormat.PltOffWarheadsFired == 0x06A2, ".PLT WarheadsFired offset is +0x06A2");
        Check(XWingFormat.PltOffWarheadHits == 0x06A4, ".PLT WarheadHits offset is +0x06A4");
        Check(XWingFormat.PltOffCraftLost == 0x06A8, ".PLT CraftLost offset is +0x06A8");

        Check(XWingFormat.CraftOffHullDamageTaken == 0x0094, "Craft HullDamageTaken offset is +0x0094");
        Check(XWingFormat.CraftOffHullMaxThreshold == 0x0098, "Craft HullMaxThreshold offset is +0x0098");
        Check(XWingFormat.CraftOffFrontShields == 0x00B6, "Craft FrontShields offset is +0x00B6");
        Check(XWingFormat.CraftOffRearShields == 0x00B8, "Craft RearShields offset is +0x00B8");
        Check(XWingFormat.CraftOffPrimaryLaserCharge == 0x0112, "Craft PrimaryLaserCharge offset is +0x0112");
        Check(XWingFormat.CraftOffWarheadCount0 == 0x0113, "Craft WarheadCount0 offset is +0x0113");
        Check(XWingFormat.CraftOffSecondaryLaserCharge == 0x0116, "Craft SecondaryLaserCharge offset is +0x0116");
        Check(XWingFormat.CraftOffWarheadCount1 == 0x0117, "Craft WarheadCount1 offset is +0x0117");
    }

    // ---- 2. Reference Books --------------------------------------------------

    private static void CheckReferenceBooks()
    {
        Check(CraftBook.FlyableCrafts.Count == 4, "CraftBook has 4 flyable Rebel starfighters");
        Check(CraftBook.FlyableCrafts[0].Name == "X-Wing" && CraftBook.FlyableCrafts[0].TopSpeedMglt == 100, "X-Wing speed is 100 MGLT");
        Check(CraftBook.FlyableCrafts[1].Name == "Y-Wing" && CraftBook.FlyableCrafts[1].ShieldSbd == 75, "Y-Wing shields are 75 SBD");
        Check(CraftBook.FlyableCrafts[2].Name == "A-Wing" && CraftBook.FlyableCrafts[2].TopSpeedMglt == 120, "A-Wing speed is 120 MGLT");
        Check(CraftBook.FlyableCrafts[3].Name == "B-Wing" && CraftBook.FlyableCrafts[3].ShieldSbd == 100, "B-Wing shields are 100 SBD");

        Check(CraftBook.TargetTypes.Count == 24, "CraftBook has 24 kill/capture target types");
        for (int i = 0; i < 24; i++)
            Check(CraftBook.TargetTypes[i].Index == i && !string.IsNullOrWhiteSpace(CraftBook.TargetTypes[i].Name), $"TargetType[{i}] index and name valid");

        Check(RankMedalBook.Ranks.Count == 6, "RankMedalBook has 6 ranks (Cadet..General)");
        Check(RankMedalBook.Ranks[0].RequiredTourScore == 0u, "Flight Cadet score threshold is 0");
        Check(RankMedalBook.Ranks[1].RequiredTourScore == 20_000u, "Flight Officer score threshold is 20,000");
        Check(RankMedalBook.Ranks[2].RequiredTourScore == 50_000u, "Lieutenant score threshold is 50,000");
        Check(RankMedalBook.Ranks[3].RequiredTourScore == 100_000u, "Captain score threshold is 100,000");
        Check(RankMedalBook.Ranks[4].RequiredTourScore == 250_000u, "Commander score threshold is 250,000");
        Check(RankMedalBook.Ranks[5].RequiredTourScore == 500_000u, "General score threshold is 500,000");

        Check(RankMedalBook.KalidorTiers.Count == 7, "RankMedalBook has 7 Kalidor Crescent tiers (0..6)");
        Check(RankMedalBook.KalidorTiers[1].SingleMissionScoreThreshold == 10_000u, "Kalidor Crescent threshold is 10,000");
        Check(RankMedalBook.KalidorTiers[6].SingleMissionScoreThreshold == 20_000u && RankMedalBook.KalidorTiers[6].Name == "Talons of Hoth", "Kalidor tier 6 is Talons of Hoth at 20,000");

        Check(RankMedalBook.TourRibbons.Count == 5, "RankMedalBook has 5 Tour of Duty ribbons");
        Check(MissionBook.Tours.Count == 5, "MissionBook has 5 Tours of Duty");
        for (int t = 0; t < 5; t++)
            Check(MissionBook.Tours[t].OperationCount == GameFacts.TourLengths[t], $"Tour {t + 1} operation count matches GameFacts.TourLengths[{t}]");

        Check(MissionBook.HistoricalMissions.Count == 24, "MissionBook has 24 Historical Combat missions (6 per craft)");
        for (int c = 0; c < 4; c++)
        {
            int countForCraft = MissionBook.HistoricalMissions.Count(m => m.CraftIndex == c);
            Check(countForCraft == 6, $"Craft {c} has 6 Historical Combat missions");
        }
    }

    // ---- 3. PilotRecord Validation & Round-Trips -----------------------------

    private static void CheckPilotRecordValidationAndRoundTrips()
    {
        var raw = new byte[XWingFormat.PilotFileSize];
        Check(XWingFormat.LooksLikePilotRecord(raw), "Fresh zeroed 1,706-byte .PLT buffer passes LooksLikePilotRecord");
        Check(!XWingFormat.LooksLikePilotRecord(new byte[100]), "Too-short buffer rejected by LooksLikePilotRecord");

        // Test rejection of invalid fields
        var badStatus = (byte[])raw.Clone();
        badStatus[XWingFormat.PltOffStatus] = 3;
        Check(!XWingFormat.LooksLikePilotRecord(badStatus), "Status > 2 rejected by LooksLikePilotRecord");

        var badRank = (byte[])raw.Clone();
        badRank[XWingFormat.PltOffRank] = 6;
        Check(!XWingFormat.LooksLikePilotRecord(badRank), "Rank > 5 rejected by LooksLikePilotRecord");

        var badKalidor = (byte[])raw.Clone();
        badKalidor[XWingFormat.PltOffKalidorCrescent] = 7;
        Check(!XWingFormat.LooksLikePilotRecord(badKalidor), "Kalidor > 6 rejected by LooksLikePilotRecord");

        var badMaze = (byte[])raw.Clone();
        badMaze[XWingFormat.PltOffProvingGroundLevels] = 9;
        Check(!XWingFormat.LooksLikePilotRecord(badMaze), "Proving Ground level > 8 rejected by LooksLikePilotRecord");

        var badTourOps = (byte[])raw.Clone();
        badTourOps[XWingFormat.PltOffTourOpsCompleted] = 13; // Tour 1 max is 12
        Check(!XWingFormat.LooksLikePilotRecord(badTourOps), "Tour 1 ops > 12 rejected by LooksLikePilotRecord");

        // Place sentinel byte in an unedited region to verify byte preservation
        raw[0x0000] = 0xAA;
        raw[0x0001] = 0x55;
        raw[0x0620] = 0x7E;

        var rec = new PilotRecord(raw);
        Check(!rec.HasDirtyRanges, "New PilotRecord has no dirty ranges");

        rec.Status = XWingFormat.StatusKilled;
        rec.Rank = 4;
        rec.TourScore = 275_400u;
        rec.RookieNumber = 19;
        rec.KalidorCrescent = 5;
        rec.SetTourRibbon(2, true);
        rec.SetProvingGroundLevel(0, 7);
        rec.SetProvingGroundScore(0, 31_000u);
        rec.SetHistoricalMissionComplete(3, 5, true);
        rec.SetHistoricalMissionScore(3, 5, 18_500u);
        rec.SetTourStatus(1, XWingFormat.TourStatusComplete);
        rec.SetTourOperationsCompleted(1, 12);
        rec.SetTourOperationScore(1, 11, 22_300u);
        rec.TotalKills = 123;
        rec.TotalCaptures = 14;
        rec.BonusObjectives = 9;
        rec.LasersFired = 4000u;
        rec.LaserHits = 2500u;
        rec.WarheadsFired = 40;
        rec.WarheadHits = 35;
        rec.CraftLost = 3;
        rec.SetKillsByTargetType(3, 55); // 55 TIE Fighters

        Check(rec.Status == XWingFormat.StatusKilled, "Status round-trip (Killed)");
        Check(rec.Rank == 4 && rec.RankName == "Commander", "Rank round-trip (Commander)");
        Check(rec.TourScore == 275_400u, "TourScore round-trip");
        Check(rec.RookieNumber == 19, "RookieNumber round-trip");
        Check(rec.KalidorCrescent == 5 && rec.KalidorCrescentName == "Diamond Eyes", "KalidorCrescent round-trip");
        Check(rec.GetTourRibbon(2) && !rec.GetTourRibbon(0), "TourRibbon round-trip");
        Check(rec.GetProvingGroundLevel(0) == 7 && rec.GetProvingGroundScore(0) == 31_000u, "Proving Ground round-trip");
        Check(rec.IsHistoricalMissionComplete(3, 5) && rec.GetHistoricalMissionScore(3, 5) == 18_500u, "Historical mission round-trip");
        Check(rec.GetTourStatus(1) == XWingFormat.TourStatusComplete && rec.GetTourOperationsCompleted(1) == 12, "Tour 2 status & ops round-trip");
        Check(rec.GetTourOperationScore(1, 11) == 22_300u, "Tour 2 op 12 score round-trip");
        Check(rec.TotalKills == 123 && rec.TotalCaptures == 14 && rec.BonusObjectives == 9, "Kills/Captures/Bonus round-trip");
        Check(rec.LasersFired == 4000u && rec.LaserHits == 2500u, "LasersFired/Hits round-trip");
        Check(rec.WarheadsFired == 40 && rec.WarheadHits == 35 && rec.CraftLost == 3, "Warheads/CraftLost round-trip");
        Check(rec.GetKillsByTargetType(3) == 55, "KillsByTargetType(TIE Fighter) round-trip");

        // Verify untouched sentinel bytes are intact
        byte[] exported = rec.ToByteArray();
        Check(exported[0x0000] == 0xAA && exported[0x0001] == 0x55 && exported[0x0620] == 0x7E, "Untouched bytes in .PLT buffer preserved verbatim");

        var dirty = rec.TakeDirtyRanges();
        Check(dirty.Count > 0 && !rec.HasDirtyRanges, "TakeDirtyRanges returns dirty ranges and clears dirty list");

        // Bulk actions
        rec.RevivePilot();
        Check(rec.Status == XWingFormat.StatusAlive && rec.CraftLost == 0, "RevivePilot sets Alive and CraftLost = 0");

        rec.MaxEverything();
        Check(rec.Status == XWingFormat.StatusAlive, "MaxEverything sets Status = Alive");
        Check(rec.Rank == XWingFormat.MaxRank, "MaxEverything sets Rank = General");
        Check(rec.KalidorCrescent == XWingFormat.MaxKalidorLevel, "MaxEverything sets Kalidor = Talons of Hoth");
        Check(rec.TourScore >= 1_000_000u, "MaxEverything sets TourScore >= 1,000,000");
        for (int c = 0; c < 4; c++)
        {
            Check(rec.GetProvingGroundLevel(c) == 8, $"MaxEverything sets Proving Ground craft {c} level = 8");
            for (int m = 0; m < 6; m++)
                Check(rec.IsHistoricalMissionComplete(c, m), $"MaxEverything completes Historical mission ({c}, {m})");
        }
        for (int t = 0; t < 5; t++)
        {
            Check(rec.GetTourRibbon(t), $"MaxEverything awards Tour {t + 1} ribbon");
            Check(rec.GetTourStatus(t) == XWingFormat.TourStatusComplete, $"MaxEverything completes Tour {t + 1} status");
            Check(rec.GetTourOperationsCompleted(t) == GameFacts.TourLengths[t], $"MaxEverything sets Tour {t + 1} ops = {GameFacts.TourLengths[t]}");
        }
        Check(XWingFormat.LooksLikePilotRecord(rec.RawBytes), "Maxed PilotRecord still passes LooksLikePilotRecord");
    }

    // ---- 4. PilotFile & One-Shot Backup --------------------------------------

    private static void CheckPilotFileAndBackup()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), "XWingFormatCheck_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        try
        {
            string pltPath = Path.Combine(tempDir, "LUKE.PLT");
            var initial = new byte[XWingFormat.PilotFileSize];
            initial[0x0000] = 0x12;
            initial[XWingFormat.PltOffRank] = 2;
            XWingFormat.WriteU32(initial, XWingFormat.PltOffTourScore, 60_000u);
            File.WriteAllBytes(pltPath, initial);

            var discovered = PilotFile.DiscoverPilotFiles(tempDir);
            Check(discovered.Count == 1 && discovered[0] == pltPath, "DiscoverPilotFiles finds LUKE.PLT");

            var pf = PilotFile.Load(pltPath);
            Check(pf.PilotName == "LUKE" && pf.Record.Rank == 2 && pf.Record.TourScore == 60_000u, "PilotFile.Load reads LUKE.PLT");

            pf.Record.PromoteToGeneral();
            bool createdBak1 = pf.Save(createBackup: true);
            Check(createdBak1 && File.Exists(pltPath + ".bak"), "First PilotFile.Save creates .PLT.bak");
            Check(File.ReadAllBytes(pltPath + ".bak").AsSpan().SequenceEqual(initial), ".PLT.bak matches original pre-edit bytes");

            pf.Record.TourScore = 750_000u;
            bool createdBak2 = pf.Save(createBackup: true);
            Check(!createdBak2, "Second PilotFile.Save does not overwrite existing .PLT.bak");
            Check(File.ReadAllBytes(pltPath + ".bak").AsSpan().SequenceEqual(initial), ".PLT.bak still holds original bytes after second save");

            var reloaded = PilotFile.Load(pltPath);
            Check(reloaded.Record.Rank == 5 && reloaded.Record.TourScore == 750_000u && reloaded.Record.RawBytes[0] == 0x12, "Saved .PLT reloads with edits and preserves byte 0");
        }
        finally
        {
            try { Directory.Delete(tempDir, recursive: true); } catch { }
        }
    }

    // ---- 5. GameLocator & InFlightState over Synthetic Memory ----------------

    private static void CheckGameLocatorAndInFlightState()
    {
        var fake = new FakeMemorySource(0x10_0000, 0x8_0000);
        nint dgroupBase = 0x12_0000;
        PopulateSyntheticDgroup(fake, dgroupBase, relocatedSegPilot: 0x5100, pilotName: "KEYAN", inFlight: true);

        // Also plant an unrelocated disk-cache decoy earlier in memory to verify scoring prefers the live relocated DGROUP
        nint decoyBase = 0x10_5000;
        PopulateSyntheticDgroup(fake, decoyBase, relocatedSegPilot: 0x3D60, pilotName: "", inFlight: false);

        LocateResult? located = GameLocator.Locate(fake);
        Check(located is not null, "GameLocator.Locate finds BWING.EXE DGROUP");
        if (located is not null)
        {
            Check(located.DgroupBase == dgroupBase, "GameLocator prefers active relocated DGROUP over unrelocated disk cache decoy");
            Check(located.PilotBufferAddress == dgroupBase - XWingFormat.DgroupNegDeltaPilotBuffer, "PilotBufferAddress is DGROUP - 0x1BBE");
            Check(located.RegistrationPilotBufferAddress == dgroupBase - XWingFormat.DgroupNegDeltaRegPilotBuffer, "RegistrationPilotBufferAddress is DGROUP - 0x26AA");
            Check(located.ValidatorCount == 4, "All 4 corroborating DGROUP tables verified");
            Check(located.HasLoadedPilot && located.ActivePilotName == "KEYAN", "Active pilot KEYAN detected");

            // Read InFlightState
            InFlightState? state = GameLocator.ReadInFlightState(fake, located.DgroupBase);
            Check(state is not null && state.IsInFlight, "ReadInFlightState detects active 3D flight via [DGROUP:0xBFAE]");
            if (state is not null)
            {
                Check(state.HullDamageTaken == 15 && state.HullMaxThreshold == 60 && state.HullIntegrityPercent == 75, "In-flight hull integrity decoded (45/60 = 75%)");
                Check(state.FrontShields == 40 && state.RearShields == 35, "In-flight front/rear shields decoded");
                Check(state.PrimaryLaserCharge == 80 && state.SecondaryLaserCharge == 90, "In-flight laser bank charges decoded");
                Check(state.WarheadCountPrimary == 4 && state.WarheadCountSecondary == 5, "In-flight warhead counts decoded");
            }

            // Write cheats and clear cheat penalty
            Check(GameLocator.WriteUnlimitedWeapons(fake, dgroupBase, true), "WriteUnlimitedWeapons succeeds");
            Check(GameLocator.WriteInvulnerability(fake, dgroupBase, true), "WriteInvulnerability succeeds");
            Check(GameLocator.WriteStarfighterCollision(fake, dgroupBase, false), "WriteStarfighterCollision(false) succeeds");
            Check(GameLocator.ClearCheatDisqualifiedFlag(fake, dgroupBase), "ClearCheatDisqualifiedFlag succeeds");

            // Repair craft & recharge shields/lasers/warheads
            Check(GameLocator.RepairInFlightHullAndSubsystems(fake, dgroupBase), "RepairInFlightHullAndSubsystems succeeds");
            Check(GameLocator.WriteInFlightShields(fake, dgroupBase, 200, 200), "WriteInFlightShields(200, 200) succeeds");
            Check(GameLocator.WriteInFlightLaserCharge(fake, dgroupBase, 127, 127), "WriteInFlightLaserCharge(127, 127) succeeds");
            Check(GameLocator.WriteInFlightWarheads(fake, dgroupBase, 20, 20), "WriteInFlightWarheads(20, 20) succeeds");

            InFlightState? after = GameLocator.ReadInFlightState(fake, dgroupBase);
            Check(after is not null
                && after.UnlimitedWeapons
                && after.Invulnerability
                && after.NoCollisionsCheatActive
                && after.CheatDisqualifiedFlag == 0
                && after.HullDamageTaken == 0
                && after.HullIntegrityPercent == 100
                && after.FrontShields == 200
                && after.RearShields == 200
                && after.PrimaryLaserCharge == 127
                && after.SecondaryLaserCharge == 127
                && after.WarheadCountPrimary == 20
                && after.WarheadCountSecondary == 20,
                "InFlightState reflects all cheat toggles, cleared 0x0C94 penalty, and repaired/recharged craft");

            // Live pilot dirty-range write & mirror to registration buffer
            byte[]? livePltBytes = fake.ReadBytes(located.PilotBufferAddress, XWingFormat.PilotFileSize);
            Check(livePltBytes is not null, "Read live pilot buffer");
            if (livePltBytes is not null)
            {
                var liveRec = new PilotRecord(livePltBytes);
                liveRec.PromoteToGeneral();
                liveRec.AwardAllMedalsAndRibbons();
                Check(GameLocator.WriteLivePilotDirtyRanges(fake, located, liveRec), "WriteLivePilotDirtyRanges writes to DGROUP - 0x1BBE and mirrors to DGROUP - 0x26AA");

                byte[]? verifyMain = fake.ReadBytes(located.PilotBufferAddress, XWingFormat.PilotFileSize);
                byte[]? verifyReg = fake.ReadBytes(located.RegistrationPilotBufferAddress, XWingFormat.PilotFileSize);
                Check(verifyMain is not null && verifyMain[XWingFormat.PltOffRank] == 5 && verifyMain[XWingFormat.PltOffKalidorCrescent] == 6,
                    "Main pilot buffer at DGROUP - 0x1BBE updated");
                Check(verifyReg is not null && verifyReg[XWingFormat.PltOffRank] == 5 && verifyReg[XWingFormat.PltOffKalidorCrescent] == 6,
                    "Registration pilot buffer at DGROUP - 0x26AA mirrored");
            }

            // Corrupt primary anchor -> StillValid must fail and refuse writes
            fake.WriteBytes(dgroupBase + XWingFormat.DgroupOffPrimaryAnchor, "CORRUPTED_ANCHOR"u8);
            Check(!GameLocator.StillValid(fake, dgroupBase), "StillValid returns false after anchor corruption");
            Check(!GameLocator.WriteInvulnerability(fake, dgroupBase, false), "WriteInvulnerability refused after anchor corruption");
        }
    }

    // ---- 6. ViewModels & XAML Smoke Test -------------------------------------

    private static void CheckViewModelsAndXaml()
    {
        var fake = new FakeMemorySource(0x10_0000, 0x8_0000);
        nint dgroupBase = 0x12_0000;
        PopulateSyntheticDgroup(fake, dgroupBase, relocatedSegPilot: 0x5100, pilotName: "FARLANDER", inFlight: true);

        using var liveVm = new LiveTrainerViewModel();
        Check(liveVm.AttachToSource(fake, "Synthetic DOSBox"), "LiveTrainerViewModel.AttachToSource succeeds");
        Check(liveVm.IsLocated && liveVm.ActivePilotName == "FARLANDER", "LiveTrainerViewModel reads ActivePilotName = FARLANDER");

        liveVm.EnableAllFlightCheatsCommand.Execute(null);
        Check(liveVm.UnlimitedWeapons && liveVm.Invulnerability && liveVm.NoCollisions && liveVm.PinBypassCheatPenalty,
            "EnableAllFlightCheatsCommand activates all flight cheats and penalty pin");

        // Simulate the game setting DGROUP:0x0C94 = 1 when closing the options menu, then PollTick clearing it
        Span<byte> disqOne = stackalloc byte[2] { 1, 0 };
        fake.WriteBytes(dgroupBase + XWingFormat.DgroupOffCheatDisqualified, disqOne);
        liveVm.PollTick();
        byte[]? disqAfter = fake.ReadBytes(dgroupBase + XWingFormat.DgroupOffCheatDisqualified, 2);
        Check(disqAfter is not null && XWingFormat.ReadU16(disqAfter, 0) == 0,
            "LiveTrainerViewModel.PollTick automatically clears DGROUP:0x0C94 when PinBypassCheatPenalty is active");

        // Test LivePilotEditor inside LiveTrainerViewModel
        Check(liveVm.LivePilotEditor.HasRecord, "LivePilotEditor bound to live pilot buffer");
        liveVm.LivePilotEditor.MaxEverythingCommand.Execute(null);
        liveVm.LivePilotEditor.CommitChangesCommand.Execute(null);
        byte[]? updatedPlt = fake.ReadBytes(dgroupBase - XWingFormat.DgroupNegDeltaPilotBuffer, XWingFormat.PilotFileSize);
        Check(updatedPlt is not null && updatedPlt[XWingFormat.PltOffRank] == 5 && updatedPlt[XWingFormat.PltOffKalidorCrescent] == 6,
            "LivePilotEditor CommitChangesCommand writes maxed pilot to guest memory");

        // ReferenceViewModel filtering
        var refVm = new ReferenceViewModel();
        Check(refVm.FilteredCrafts.Count == 4 && refVm.FilteredTargetTypes.Count == 24 && refVm.FilteredHistoricalMissions.Count == 24,
            "ReferenceViewModel unfiltered counts match");
        refVm.SearchFilter = "B-Wing";
        Check(refVm.FilteredCrafts.Count == 1 && refVm.FilteredCrafts[0].Name == "B-Wing", "ReferenceViewModel filter 'B-Wing' isolates B-Wing");
        refVm.SearchFilter = string.Empty;

        // XAML instantiation smoke test
        try
        {
            var win = new MainWindow();
            Check(win.DataContext is MainViewModel, "MainWindow XAML constructs cleanly and binds MainViewModel");
            win.Close();
        }
        catch (Exception ex)
        {
            Check(false, $"MainWindow XAML smoke test failed: {ex.Message}");
        }
    }

    // ---- 7. Installed Game Assets Verification -------------------------------

    private static void CheckInstalledGameAssets()
    {
        string? installDir = PilotFile.FindInstalledGameDirectory();
        if (installDir is null)
        {
            Console.WriteLine("  [Note] Installed Star Wars: X-Wing CD (1994) directory not found; skipping installed-asset checks.");
            return;
        }

        string bwingPath = Path.Combine(installDir, GameFacts.MainExecutable);
        byte[] bwing = File.ReadAllBytes(bwingPath);
        Check(bwing.Length == GameFacts.BwingExeSize, $"Installed BWING.EXE is {GameFacts.BwingExeSize} bytes");

        ReadOnlySpan<byte> dgroup = bwing.AsSpan(GameFacts.BwingDgroupFileOffset);
        Check(XWingFormat.ValidateDgroup(dgroup, out int validators) && validators == 4,
            $"Installed BWING.EXE DGROUP at file offset 0x407C0 passes ValidateDgroup with 4/4 validators (got {validators})");

        Check(dgroup[XWingFormat.DgroupOffStarfighterCollision] == 1, "Installed BWING.EXE initial StarfighterCollision at DGROUP:0x0599 is 1");
        Check(XWingFormat.ReadU16(dgroup, XWingFormat.DgroupOffPilotBufSegment) == 0x3D60, "Installed BWING.EXE DGROUP:0x686E unrelocated segment is 0x3D60");
        Check(XWingFormat.ReadU16(dgroup, XWingFormat.DgroupOffRegPilotBufSegment) == 0x3CAB, "Installed BWING.EXE DGROUP:0x6A2C unrelocated segment is 0x3CAB");

        string topAcePath = Path.Combine(installDir, "TOPACE5.PLT");
        if (File.Exists(topAcePath))
        {
            byte[] rawTopAce = File.ReadAllBytes(topAcePath);
            var pf = PilotFile.Load(topAcePath);
            PilotRecord r = pf.Record;

            Check(r.Status == XWingFormat.StatusAlive, "TOPACE5.PLT Status is 0 (Alive)");
            Check(r.Rank == 5 && r.RankName == "General", "TOPACE5.PLT Rank is 5 (General)");
            Check(r.TourScore == 9999u, "TOPACE5.PLT TourScore is 9,999");
            Check(r.RookieNumber == 0xFFFF, "TOPACE5.PLT RookieNumber is 0xFFFF (65535)");
            Check(r.KalidorCrescent == 6 && r.KalidorCrescentName == "Talons of Hoth", "TOPACE5.PLT KalidorCrescent is 6 (Talons of Hoth)");
            for (int t = 0; t < 4; t++)
            {
                Check(r.GetTourRibbon(t), $"TOPACE5.PLT has Tour {t + 1} ribbon");
            }
            Check(!r.GetTourRibbon(4), "TOPACE5.PLT Tour 5 ribbon not yet awarded (starter pilot for Tour 5)");
            for (int t = 0; t < 5; t++)
            {
                Check(r.GetTourOperationsCompleted(t) == GameFacts.TourLengths[t], $"TOPACE5.PLT Tour {t + 1} operations completed == {GameFacts.TourLengths[t]}");
            }
            for (int c = 0; c < 3; c++)
            {
                Check(r.GetProvingGroundLevel(c) == 8, $"TOPACE5.PLT craft {c} Proving Ground level == 8");
                for (int m = 0; m < 6; m++)
                    Check(r.IsHistoricalMissionComplete(c, m), $"TOPACE5.PLT Historical mission ({c}, {m}) completed");
            }
            Check(r.GetProvingGroundLevel(3) == 0, "TOPACE5.PLT B-Wing Proving Ground level == 0");
            for (int m = 0; m < 6; m++)
                Check(!r.IsHistoricalMissionComplete(3, m), $"TOPACE5.PLT B-Wing Historical mission (3, {m}) not yet completed");

            Check(r.TotalKills == 370 && r.TotalCaptures == 0, "TOPACE5.PLT TotalKills == 370 and TotalCaptures == 0");
            Check(r.ToByteArray().AsSpan().SequenceEqual(rawTopAce), "TOPACE5.PLT round-trips byte-for-byte");
        }
    }

    // ---- Synthetic Guest Memory Helper ---------------------------------------

    private static void PopulateSyntheticDgroup(FakeMemorySource fake, nint dgroupBase, ushort relocatedSegPilot, string pilotName, bool inFlight)
    {
        fake.WriteBytes(dgroupBase + XWingFormat.DgroupOffPrimaryAnchor, XWingFormat.PrimaryAnchorBytes);
        fake.WriteBytes(dgroupBase + XWingFormat.DgroupOffMsRuntimeBanner, XWingFormat.MsRuntimeBannerBytes);
        fake.WriteBytes(dgroupBase + XWingFormat.DgroupOffTourLengthTable, XWingFormat.TourLengthTableBytes);
        fake.WriteBytes(dgroupBase + XWingFormat.DgroupOffRankScoreTable, XWingFormat.RankScoreTableBytes);
        fake.WriteBytes(dgroupBase + XWingFormat.DgroupOffKalidorScoreTable, XWingFormat.KalidorScoreTableBytes);
        fake.WriteBytes(dgroupBase + XWingFormat.DgroupOffFontLfdTable, XWingFormat.FontLfdTableBytes);

        // Cheat flags: 0, 0, 1 (normal collision)
        fake.WriteBytes(dgroupBase + XWingFormat.DgroupOffUnlimitedWeapons, new byte[] { 0, 0, 1 });
        // Cheat disqualified flag: 1 (to verify ClearCheatDisqualifiedFlag)
        fake.WriteBytes(dgroupBase + XWingFormat.DgroupOffCheatDisqualified, new byte[] { 1, 0 });

        // Relocated segments at 0x686E and 0x6A2C (difference 0x00B5)
        Span<byte> segBuf = stackalloc byte[2];
        XWingFormat.WriteU16(segBuf, 0, relocatedSegPilot);
        fake.WriteBytes(dgroupBase + XWingFormat.DgroupOffPilotBufSegment, segBuf);
        XWingFormat.WriteU16(segBuf, 0, (ushort)(relocatedSegPilot - 0x00B5));
        fake.WriteBytes(dgroupBase + XWingFormat.DgroupOffRegPilotBufSegment, segBuf);

        // Active pilot name at 0x6FD6
        byte[] nameBytes = new byte[XWingFormat.ActivePilotNameMaxLength];
        Encoding.ASCII.GetBytes(pilotName, 0, pilotName.Length, nameBytes, 0);
        fake.WriteBytes(dgroupBase + XWingFormat.DgroupOffActivePilotName, nameBytes);

        // Valid 1,706-byte pilot records at DGROUP - 0x1BBE and DGROUP - 0x26AA
        var plt = new byte[XWingFormat.PilotFileSize];
        plt[XWingFormat.PltOffStatus] = XWingFormat.StatusAlive;
        plt[XWingFormat.PltOffRank] = 2;
        XWingFormat.WriteU32(plt, XWingFormat.PltOffTourScore, 55_000u);
        fake.WriteBytes(dgroupBase - XWingFormat.DgroupNegDeltaPilotBuffer, plt);
        fake.WriteBytes(dgroupBase - XWingFormat.DgroupNegDeltaRegPilotBuffer, plt);

        if (inFlight)
        {
            ushort craftOffset = 0xC400;
            short playerIdx = 2;

            Span<byte> ptrPair = stackalloc byte[4];
            XWingFormat.WriteU16(ptrPair, 0, craftOffset);
            XWingFormat.WriteI16(ptrPair, 2, playerIdx);
            fake.WriteBytes(dgroupBase + XWingFormat.DgroupOffPlayerCraftPtr, ptrPair);

            // Matching entry in space object table at DGROUP:0x9888 + playerIdx * 0x54 + 0x4E
            int entryOff = XWingFormat.DgroupOffObjectTable + playerIdx * XWingFormat.ObjectTableStride + XWingFormat.ObjectEntryOffCraftStatePtr;
            Span<byte> craftPtrWord = stackalloc byte[2];
            XWingFormat.WriteU16(craftPtrWord, 0, craftOffset);
            fake.WriteBytes(dgroupBase + entryOff, craftPtrWord);

            // Populate craft struct at dgroupBase + craftOffset
            var craft = new byte[XWingFormat.CraftStateReadSize];
            XWingFormat.WriteU16(craft, XWingFormat.CraftOffHullDamageTaken, 15);
            XWingFormat.WriteU16(craft, XWingFormat.CraftOffHullSubsystemThreshold, 30);
            XWingFormat.WriteU16(craft, XWingFormat.CraftOffHullMaxThreshold, 60);
            craft[XWingFormat.CraftOffSubsystemsMaskA] = 0x7F;
            craft[XWingFormat.CraftOffSubsystemsMaskB] = 0x7F;
            XWingFormat.WriteI16(craft, XWingFormat.CraftOffFrontShields, 40);
            XWingFormat.WriteI16(craft, XWingFormat.CraftOffRearShields, 35);
            craft[XWingFormat.CraftOffPrimaryLaserCharge] = 80;
            craft[XWingFormat.CraftOffWarheadCount0] = 4;
            craft[XWingFormat.CraftOffSecondaryLaserCharge] = 90;
            craft[XWingFormat.CraftOffWarheadCount1] = 5;
            fake.WriteBytes(dgroupBase + craftOffset, craft);
        }
    }

    private sealed class FakeMemorySource : IMemorySource
    {
        private readonly nint _baseAddress;
        private readonly byte[] _ram;

        public FakeMemorySource(nint baseAddress, int size)
        {
            _baseAddress = baseAddress;
            _ram = new byte[size];
        }

        public bool IsOpen => true;

        public IEnumerable<MemoryRegion> EnumerateRegions() =>
            new[] { new MemoryRegion((nuint)_baseAddress, (nuint)_ram.Length) };

        public byte[]? ReadBytes(nint address, int count)
        {
            long off = address - _baseAddress;
            if (off < 0 || count < 0 || off + count > _ram.Length) return null;
            var result = new byte[count];
            Array.Copy(_ram, (int)off, result, 0, count);
            return result;
        }

        public bool WriteBytes(nint address, ReadOnlySpan<byte> data)
        {
            long off = address - _baseAddress;
            if (off < 0 || off + data.Length > _ram.Length) return false;
            data.CopyTo(_ram.AsSpan((int)off, data.Length));
            return true;
        }
    }
}
