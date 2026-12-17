using System.IO;
using System.Text;
using GameTrainers.Common.Memory;
using MortalKombatTrilogyTrainer.Game;
using MortalKombatTrilogyTrainer.Memory;
using MortalKombatTrilogyTrainer.ViewModels;

namespace FormatCheck;

/// <summary>
/// Headless verification harness for <c>MortalKombatTrilogyTrainer</c>. Exits 0 when every check
/// passes and 1 otherwise so <c>Run.ps1 -Test</c> can gate on it.
/// </summary>
public static class Program
{
    private static int _passed;
    private static readonly List<string> Failures = [];

    public static int Main()
    {
        Console.WriteLine("Mortal Kombat Trilogy trainer — format checks");
        Console.WriteLine(new string('-', 64));

        LayoutConstants();
        StateArithmeticAndRoundTrip();
        StateValidation();
        ReferenceCatalogues();
        LocatorOverSyntheticMemory();
        ViewModelEditingAndFreezes();
        ShippedBinaryVerification();

        Console.WriteLine(new string('-', 64));
        if (Failures.Count == 0)
        {
            Console.WriteLine($"All {_passed} checks passed.");
            return 0;
        }

        Console.WriteLine($"{_passed} passed, {Failures.Count} FAILED:");
        foreach (var f in Failures) Console.WriteLine("  " + f);
        return 1;
    }

    private static void Check(bool ok, string what)
    {
        if (ok) _passed++;
        else Failures.Add(what);
    }

    private static void Eq<T>(T actual, T expected, string what)
    {
        if (EqualityComparer<T>.Default.Equals(actual, expected)) _passed++;
        else Failures.Add($"{what}: expected {expected}, got {actual}");
    }

    private static void Group(string name) => Console.WriteLine($"[{name}]");

    private static byte[] LiveMatchFixture()
    {
        var w = new byte[MktFormat.WindowLength];
        int Rel(int dgroup) => dgroup - MktFormat.WindowStart;

        MktFormat.WriteI16(w, Rel(MktFormat.OffClockTens), 9);
        MktFormat.WriteI16(w, Rel(MktFormat.OffClockOnes), 5);
        MktFormat.WriteI16(w, Rel(MktFormat.OffP1RoundWins), 1);
        MktFormat.WriteI16(w, Rel(MktFormat.OffP2RoundWins), 0);
        MktFormat.WriteI16(w, Rel(MktFormat.OffP1CharacterId), 18); // Scorpion
        MktFormat.WriteI16(w, Rel(MktFormat.OffP1Health), 140);
        MktFormat.WriteI16(w, Rel(MktFormat.OffP1Turbo), 48);
        MktFormat.WriteI16(w, Rel(MktFormat.OffP1WinStreak), 3);
        MktFormat.WriteI16(w, Rel(MktFormat.OffP2CharacterId), 4);  // Sub-Zero (Unmasked MK3)
        MktFormat.WriteI16(w, Rel(MktFormat.OffP2Health), 95);
        MktFormat.WriteI16(w, Rel(MktFormat.OffP2Turbo), 32);
        MktFormat.WriteI16(w, Rel(MktFormat.OffP2WinStreak), 0);
        MktFormat.WriteI16(w, Rel(MktFormat.OffNoBlood), 0);
        MktFormat.WriteI16(w, Rel(MktFormat.OffCurrentStage), 0);   // The Subway
        MktFormat.WriteI16(w, Rel(MktFormat.OffDifficultyActive), 2);
        MktFormat.WriteI16(w, Rel(MktFormat.OffDifficulty), 2);
        MktFormat.WriteI16(w, Rel(MktFormat.OffP1HudHealth), 140);
        MktFormat.WriteI16(w, Rel(MktFormat.OffP2HudHealth), 95);
        MktFormat.WriteI16(w, Rel(MktFormat.OffP1HudTurbo), 48);
        MktFormat.WriteI16(w, Rel(MktFormat.OffP2HudTurbo), 32);
        MktFormat.WriteI16(w, Rel(MktFormat.OffOneButtonFatalities), 0);
        MktFormat.WriteI16(w, Rel(MktFormat.OffTimerEnabled), 1);
        MktFormat.WriteI16(w, Rel(MktFormat.OffAggressorEnabled), 1);
        MktFormat.WriteI16(w, Rel(MktFormat.OffCombosP1), 1);
        MktFormat.WriteI16(w, Rel(MktFormat.OffCombosP2), 1);
        MktFormat.WriteI16(w, Rel(MktFormat.OffNormalBossDamage), 0);
        MktFormat.WriteI16(w, Rel(MktFormat.OffInstantAggressor), 0);
        MktFormat.WriteI16(w, Rel(MktFormat.OffLowDamage), 0);
        MktFormat.WriteI16(w, Rel(MktFormat.OffHealthRecovery), 0);
        MktFormat.WriteI16(w, Rel(MktFormat.OffLevelSelect), 0);
        MktFormat.WriteI16(w, Rel(MktFormat.OffVersusScreen), 1);
        MktFormat.WriteI16(w, Rel(MktFormat.OffBuyInScreen), 1);
        MktFormat.WriteI16(w, Rel(MktFormat.OffCredits), 5);
        MktFormat.WriteI16(w, Rel(MktFormat.OffFreePlay), 0);
        MktFormat.WriteI16(w, Rel(MktFormat.OffP1Aggressor), 102);
        MktFormat.WriteI16(w, Rel(MktFormat.OffP2Aggressor), 51);
        return w;
    }

    private static void LayoutConstants()
    {
        Group("layout constants");

        Eq(MktFormat.ImageBase, 0x00400000u, "PE ImageBase is 0x00400000");
        Eq(MktFormat.DgroupVirtualAddress, 0x00530000u, "DGROUP VA is 0x00530000");
        Eq(MktFormat.DgroupFileOffset, 0x00107000, "DGROUP file offset is 0x00107000");
        Eq(MktFormat.DataSegmentSize, 0x0005A200, "DGROUP raw size is 0x0005A200");

        Eq(MktFormat.OffClockTens, 0x23F64, "clock tens offset");
        Eq(MktFormat.OffClockOnes, 0x23F66, "clock ones offset");
        Eq(MktFormat.OffP1RoundWins, 0x24230, "P1 round wins offset");
        Eq(MktFormat.OffP2RoundWins, 0x24232, "P2 round wins offset");
        Eq(MktFormat.OffP1State, 0x24234, "P1 controller state offset");
        Eq(MktFormat.OffP1CharacterId, 0x24248, "P1 character ID offset");
        Eq(MktFormat.OffP1Health, 0x2424E, "P1 health offset");
        Eq(MktFormat.OffP1Turbo, 0x24250, "P1 turbo offset");
        Eq(MktFormat.OffP1WinStreak, 0x24254, "P1 win streak offset");
        Eq(MktFormat.OffP2State, 0x243AC, "P2 controller state offset");
        Eq(MktFormat.OffP2CharacterId, 0x243C0, "P2 character ID offset");
        Eq(MktFormat.OffP2Health, 0x243C6, "P2 health offset");
        Eq(MktFormat.OffP2Turbo, 0x243C8, "P2 turbo offset");
        Eq(MktFormat.OffP2WinStreak, 0x243CC, "P2 win streak offset");

        // Verify 0x0178 (376-byte) fighter block stride
        Eq(MktFormat.PlayerBlockStride, 0x0178, "player block stride is 0x0178 (376 bytes)");
        Eq(MktFormat.OffP2State - MktFormat.OffP1State, MktFormat.PlayerBlockStride, "P2 - P1 state == 0x0178");
        Eq(MktFormat.OffP2CharacterId - MktFormat.OffP1CharacterId, MktFormat.PlayerBlockStride, "P2 - P1 character ID == 0x0178");
        Eq(MktFormat.OffP2Health - MktFormat.OffP1Health, MktFormat.PlayerBlockStride, "P2 - P1 health == 0x0178");
        Eq(MktFormat.OffP2Turbo - MktFormat.OffP1Turbo, MktFormat.PlayerBlockStride, "P2 - P1 turbo == 0x0178");
        Eq(MktFormat.OffP2WinStreak - MktFormat.OffP1WinStreak, MktFormat.PlayerBlockStride, "P2 - P1 win streak == 0x0178");

        Eq(MktFormat.OffNoBlood, 0x2453E, "no-blood flag offset");
        Eq(MktFormat.OffCurrentStage, 0x24550, "current stage offset");
        Eq(MktFormat.OffDifficultyActive, 0x24552, "active difficulty mirror offset");
        Eq(MktFormat.OffDifficulty, 0x24554, "config difficulty offset");
        Eq(MktFormat.OffP1HudHealth, 0x246EE, "HUD P1 health bar offset");
        Eq(MktFormat.OffP2HudHealth, 0x246F0, "HUD P2 health bar offset");
        Eq(MktFormat.OffP1HudTurbo, 0x246F2, "HUD P1 turbo bar offset");
        Eq(MktFormat.OffP2HudTurbo, 0x246F4, "HUD P2 turbo bar offset");

        Eq(MktFormat.OffOneButtonFatalities, 0x24718, "1-Button Fatalities offset");
        Eq(MktFormat.OffTimerEnabled, 0x2473A, "timer enabled offset");
        Eq(MktFormat.OffAggressorEnabled, 0x2473C, "aggressor enabled offset");
        Eq(MktFormat.OffCombosP1, 0x2473E, "P1 combos offset");
        Eq(MktFormat.OffCombosP2, 0x24740, "P2 combos offset");
        Eq(MktFormat.OffNormalBossDamage, 0x24744, "normal boss damage offset");
        Eq(MktFormat.OffInstantAggressor, 0x24746, "instant aggressor offset");
        Eq(MktFormat.OffLowDamage, 0x24748, "low damage offset");
        Eq(MktFormat.OffHealthRecovery, 0x2474A, "health recovery offset");
        Eq(MktFormat.OffLevelSelect, 0x2474C, "level select offset");
        Eq(MktFormat.OffVersusScreen, 0x2474E, "versus screen offset");
        Eq(MktFormat.OffBuyInScreen, 0x24750, "buy-in screen offset");
        Eq(MktFormat.OffCredits, 0x24754, "credits offset");
        Eq(MktFormat.OffFreePlay, 0x24758, "free play offset");
        Eq(MktFormat.OffP1Aggressor, 0x2475A, "P1 aggressor offset");
        Eq(MktFormat.OffP2Aggressor, 0x2475C, "P2 aggressor offset");

        Eq(MktFormat.WindowStart, 0x23F64, "window start");
        Eq(MktFormat.WindowLength, 0x007FC, "window length (2,044 bytes)");
        Eq(MktFormat.MaxHealth, 166, "max health is 166 (0xA6)");
        Eq(MktFormat.MaxTurbo, 48, "max turbo is 48 (0x30)");
        Eq(MktFormat.MaxAggressor, 204, "max aggressor is 204 (0xCC)");
        Eq(MktFormat.MaxCharacterId, 36, "max character ID is 36");
        Eq(MktFormat.MaxStageId, 29, "max stage ID is 29");
    }

    private static void StateArithmeticAndRoundTrip()
    {
        Group("state arithmetic & round-trip");

        var buf = LiveMatchFixture();
        int flushedOffset = -1;
        byte[] flushedBytes = [];

        var state = new MktState(buf, (off, bytes) =>
        {
            flushedOffset = off;
            flushedBytes = bytes;
        });

        Eq(state.ClockSeconds, 95, "initial clock is 95s");
        Eq(state.P1CharacterId, (short)18, "initial P1 character is 18 (Scorpion)");
        Eq(state.P1Health, 140, "initial P1 health is 140");
        Eq(state.P1Turbo, 48, "initial P1 turbo is 48");
        Eq(state.P1Aggressor, 102, "initial P1 aggressor is 102");
        Eq(state.P1RoundWins, 1, "initial P1 round wins is 1");
        Eq(state.P1WinStreak, 3, "initial P1 win streak is 3");
        Eq(state.P2CharacterId, (short)4, "initial P2 character is 4 (Sub-Zero)");
        Eq(state.P2Health, 95, "initial P2 health is 95");
        Eq(state.P2Turbo, 32, "initial P2 turbo is 32");
        Eq(state.P2Aggressor, 51, "initial P2 aggressor is 51");
        Check(state.BloodEnabled, "initial blood enabled (NoBlood == 0)");

        // Setting P1Health clamps to 0..166 and flushes OffP1Health
        state.P1Health = 999;
        Eq(state.P1Health, 166, "P1Health clamped to 166");
        Eq(flushedOffset, MktFormat.OffP1Health, "P1Health flushed OffP1Health");
        Eq(flushedBytes.Length, 2, "P1Health flushed 2 bytes");
        Eq(MktFormat.ReadI16(flushedBytes, 0), (short)166, "flushed P1Health value is 166");

        // Setting P1Turbo clamps to 0..48 (write value 40 so it differs from initial 48)
        state.P1Turbo = 40;
        Eq(state.P1Turbo, 40, "P1Turbo set to 40");
        Eq(flushedOffset, MktFormat.OffP1Turbo, "P1Turbo flushed OffP1Turbo");
        state.P1Turbo = 200;
        Eq(state.P1Turbo, 48, "P1Turbo clamped to 48");

        // Setting P1Aggressor clamps to 0..204
        state.P1Aggressor = 500;
        Eq(state.P1Aggressor, 204, "P1Aggressor clamped to 204");
        Eq(flushedOffset, MktFormat.OffP1Aggressor, "P1Aggressor flushed OffP1Aggressor");

        // Setting ClockSeconds writes tens and ones digits as two 2-byte flushes
        state.ClockSeconds = 78;
        Eq(state.ClockTens, 7, "ClockSeconds 78 sets tens = 7");
        Eq(state.ClockOnes, 8, "ClockSeconds 78 sets ones = 8");
        Eq(state.ClockSeconds, 78, "ClockSeconds reads back 78");
        Eq(flushedOffset, MktFormat.OffClockOnes, "ClockSeconds last flushed OffClockOnes");
        Eq(flushedBytes.Length, 2, "ClockSeconds flushed 2 bytes per digit");
        Eq(MktFormat.ReadI16(flushedBytes, 0), (short)8, "last flushed clock digit is 8");

        // Setting Difficulty writes config (0x24554) and active (0x24552) words
        state.Difficulty = 4;
        Eq(state.Difficulty, (short)4, "Difficulty updated to 4 (Very Hard)");
        Eq(flushedOffset, MktFormat.OffDifficultyActive, "Difficulty last flushed OffDifficultyActive");
        Eq(flushedBytes.Length, 2, "Difficulty flushed 2 bytes per word");
        Eq(MktFormat.ReadI16(flushedBytes, 0), (short)4, "active difficulty word is 4");
        Eq(MktFormat.ReadI16(buf, MktFormat.OffDifficulty - MktFormat.WindowStart), (short)4, "config difficulty word in buffer is 4");

        // BloodEnabled inverts OffNoBlood
        state.BloodEnabled = false;
        Check(!state.BloodEnabled, "BloodEnabled set to false");
        Eq(flushedOffset, MktFormat.OffNoBlood, "BloodEnabled flushed OffNoBlood");
        Eq(MktFormat.ReadI16(flushedBytes, 0), (short)1, "OffNoBlood is 1 when BloodEnabled is false");

        // Bulk actions
        state.WeakenPlayer2ForOneHitKo();
        Eq(state.P2Health, 1, "WeakenPlayer2ForOneHitKo sets P2Health to 1");
        Eq(state.P2Turbo, 0, "WeakenPlayer2ForOneHitKo sets P2Turbo to 0");
        Eq(state.P2Aggressor, 0, "WeakenPlayer2ForOneHitKo sets P2Aggressor to 0");

        state.EnableAllSecretCheats();
        Check(state.OneButtonFatalities, "EnableAllSecretCheats enables OneButtonFatalities");
        Check(state.InstantAggressor, "EnableAllSecretCheats enables InstantAggressor");
        Check(state.NormalBossDamage, "EnableAllSecretCheats enables NormalBossDamage");
        Check(state.HealthRecovery, "EnableAllSecretCheats enables HealthRecovery");
        Check(state.LevelSelectEnabled, "EnableAllSecretCheats enables LevelSelectEnabled");
        Check(state.FreePlay, "EnableAllSecretCheats enables FreePlay");
        Eq(state.Credits, 99, "EnableAllSecretCheats sets Credits to 99");
    }

    private static void StateValidation()
    {
        Group("state validation");

        var valid = LiveMatchFixture();
        Check(MktFormat.LooksLikeLiveState(valid), "valid live match fixture passes LooksLikeLiveState");

        // Short buffer rejected
        Check(!MktFormat.LooksLikeLiveState(new byte[100]), "short buffer rejected");

        // Out-of-range P1 health rejected
        var badHealth = (byte[])valid.Clone();
        MktFormat.WriteI16(badHealth, MktFormat.OffP1Health - MktFormat.WindowStart, 2000);
        Check(!MktFormat.LooksLikeLiveState(badHealth), "P1Health = 2000 rejected");

        // Out-of-range clock tens rejected
        var badClock = (byte[])valid.Clone();
        MktFormat.WriteI16(badClock, MktFormat.OffClockTens - MktFormat.WindowStart, 150);
        Check(!MktFormat.LooksLikeLiveState(badClock), "ClockTens = 150 rejected");

        // Out-of-range NoBlood rejected
        var badBlood = (byte[])valid.Clone();
        MktFormat.WriteI16(badBlood, MktFormat.OffNoBlood - MktFormat.WindowStart, 5);
        Check(!MktFormat.LooksLikeLiveState(badBlood), "NoBlood = 5 rejected");

        // Out-of-range stage ID rejected
        var badStage = (byte[])valid.Clone();
        MktFormat.WriteI16(badStage, MktFormat.OffCurrentStage - MktFormat.WindowStart, 99);
        Check(!MktFormat.LooksLikeLiveState(badStage), "CurrentStage = 99 rejected");

        // Out-of-range difficulty rejected
        var badDiff = (byte[])valid.Clone();
        MktFormat.WriteI16(badDiff, MktFormat.OffDifficulty - MktFormat.WindowStart, 25);
        Check(!MktFormat.LooksLikeLiveState(badDiff), "Difficulty = 25 rejected");
    }

    private static void ReferenceCatalogues()
    {
        Group("reference catalogues");

        Eq(CharacterBook.All.Count, 37, "37 characters in CharacterBook");
        for (int i = 0; i < 37; i++)
        {
            var c = CharacterBook.FindById(i);
            Check(c is not null && c.Id == i, $"CharacterBook[{i}] has matching Id {i}");
        }
        Eq(CharacterBook.FindById(0)!.DisplayName, "Kano (MK3)", "character 0 is Kano (MK3)");
        Eq(CharacterBook.FindById(18)!.DisplayName, "Scorpion", "character 18 is Scorpion");
        Eq(CharacterBook.FindById(24)!.DisplayName, "Motaro", "character 24 is Motaro");
        Eq(CharacterBook.FindById(25)!.DisplayName, "Shao Kahn", "character 25 is Shao Kahn");
        Eq(CharacterBook.FindById(27)!.DisplayName, "Chameleon", "character 27 is Chameleon");
        Eq(CharacterBook.FindById(30)!.DisplayName, "Kintaro", "character 30 is Kintaro");
        Eq(CharacterBook.FindById(32)!.DisplayName, "Goro", "character 32 is Goro");
        Eq(CharacterBook.FindById(33)!.DisplayName, "Classic Kung Lao (MK2)", "character 33 is Classic Kung Lao (MK2)");
        Eq(CharacterBook.FindById(36)!.DisplayName, "Classic Kano (MK1)", "character 36 is Classic Kano (MK1)");
        Check(CharacterBook.FindById(-1) is null, "CharacterBook.FindById(-1) returns null");
        Check(CharacterBook.FindById(37) is null, "CharacterBook.FindById(37) returns null");

        Eq(StageBook.All.Count, 30, "30 Kombat Zones in StageBook");
        for (int i = 0; i < 30; i++)
        {
            var s = StageBook.FindById(i);
            Check(s is not null && s.Id == i, $"StageBook[{i}] has matching Id {i}");
        }
        Eq(StageBook.FindById(0)!.DisplayName, "The Subway", "stage 0 is The Subway");
        Eq(StageBook.FindById(24)!.DisplayName, "The Dead Pool", "stage 24 is The Dead Pool");
        Eq(StageBook.FindById(29)!.DisplayName, "The Pit Bottom", "stage 29 is The Pit Bottom");
        Check(StageBook.FindById(-1) is null, "StageBook.FindById(-1) returns null");
        Check(StageBook.FindById(30) is null, "StageBook.FindById(30) returns null");

        Eq(TreasureBook.Treasures.Count, 12, "12 Shao Kahn's Lost Treasures");
        Eq(TreasureBook.KombatKodes.Count, 41, "41 Versus Kombat Kodes");

        var refVm = new ReferenceViewModel();
        Eq(refVm.Characters.Count, 37, "ReferenceViewModel initially shows 37 characters");
        refVm.CharacterFilter = "Chameleon";
        Eq(refVm.Characters.Count, 1, "ReferenceViewModel filters 'Chameleon' to 1 character");
        refVm.CharacterFilter = string.Empty;

        refVm.StageFilter = "Dead Pool";
        Eq(refVm.Stages.Count, 1, "ReferenceViewModel filters 'Dead Pool' to 1 stage");
        refVm.StageFilter = string.Empty;

        refVm.KodeFilter = "Galaga";
        Eq(refVm.KombatKodes.Count, 1, "ReferenceViewModel filters 'Galaga' to 1 kode");
    }

    private static void LocatorOverSyntheticMemory()
    {
        Group("locator over synthetic memory");

        // 1. Tier 1 direct probe at fixed PE DGROUP VA 0x00530000
        var memDirect = new FakeMemorySource(MktFormat.DgroupVirtualAddress, MktFormat.DataSegmentSize + 0x10000);
        PopulateValidDgroup(memDirect, MktFormat.DgroupVirtualAddress);

        var resDirect = GameLocator.Locate(memDirect);
        Check(resDirect.Found, "Tier 1 direct probe finds DGROUP at 0x00530000");
        Eq(resDirect.DgroupAddress, (nuint)MktFormat.DgroupVirtualAddress, "Tier 1 located address is 0x00530000");
        Eq(resDirect.ValidatorsMatched, 3, "Tier 1 matched all 3 validators");
        Check(resDirect.Method.Contains("fixed PE DGROUP", StringComparison.Ordinal), "Tier 1 reports fixed PE DGROUP method");

        // 2. Tier 2 full region sweep when relocated to 0x02000000
        nuint relocatedBase = 0x02000000;
        var memRelocated = new FakeMemorySource(relocatedBase, MktFormat.DataSegmentSize + 0x40000);
        nuint candidateDgroup = relocatedBase + 0x12000;
        PopulateValidDgroup(memRelocated, candidateDgroup);

        var resSweep = GameLocator.Locate(memRelocated);
        Check(resSweep.Found, "Tier 2 sweep finds relocated DGROUP at 0x02012000");
        Eq(resSweep.DgroupAddress, candidateDgroup, "Tier 2 located address is 0x02012000");
        Eq(resSweep.ValidatorsMatched, 3, "Tier 2 matched all 3 validators");
        Check(resSweep.Method.Contains("swept anchor", StringComparison.Ordinal), "Tier 2 reports swept anchor method");

        // 3. Rejects decoy anchor without validators
        var memDecoy = new FakeMemorySource(relocatedBase, MktFormat.DataSegmentSize + 0x40000);
        memDecoy.Place(candidateDgroup + (nuint)MktFormat.PrimaryAnchor.DgroupOffset, MktFormat.PrimaryAnchor.Bytes);
        var resDecoy = GameLocator.Locate(memDecoy);
        Check(!resDecoy.Found, "decoy anchor with 0 validators is rejected");

        // 4. AnchorStillMatches checks primary anchor
        Check(GameLocator.AnchorStillMatches(memDirect, MktFormat.DgroupVirtualAddress), "AnchorStillMatches returns true for valid DGROUP");
        Check(!GameLocator.AnchorStillMatches(memDirect, MktFormat.DgroupVirtualAddress + 0x100), "AnchorStillMatches returns false for wrong address");
    }

    private static void PopulateValidDgroup(FakeMemorySource mem, nuint dgroupBase)
    {
        mem.Place(dgroupBase + (nuint)MktFormat.PrimaryAnchor.DgroupOffset, MktFormat.PrimaryAnchor.Bytes);
        foreach (var v in MktFormat.Validators)
            mem.Place(dgroupBase + (nuint)v.DgroupOffset, v.Bytes);
        mem.Place(dgroupBase + (nuint)MktFormat.WindowStart, LiveMatchFixture());
    }

    private static void ViewModelEditingAndFreezes()
    {
        Group("view-model editing & freezes");

        var host = new FakeMktHost();
        var located = new LocateResult(MktFormat.DgroupVirtualAddress, LiveMatchFixture(), "synthetic", 3);
        var vm = new MktViewModel(host, located);

        Eq(vm.P1Health, 140, "initial VM P1Health is 140");
        Eq(vm.P2Health, 95, "initial VM P2Health is 95");
        Eq(vm.ClockSeconds, 95, "initial VM ClockSeconds is 95");

        // Direct edit writes to host
        vm.P1Health = 166;
        Eq(vm.P1Health, 166, "VM P1Health updated to 166");
        Eq(host.LastOffset, MktFormat.OffP1Health, "host received OffP1Health write");

        // Freeze P1 Health, Turbo, Aggressor, Timer, and P2 One-Hit KO
        vm.FreezeP1Health = true;
        vm.FreezeP1Turbo = true;
        vm.FreezeP1Aggressor = true;
        vm.FreezeP2OneHitKo = true;
        vm.FreezeTimer = true;

        // Simulate game tick damaging P1, draining Turbo/Aggressor, healing P2, and ticking clock down
        MktFormat.WriteI16(vm.LiveBuffer, MktFormat.OffP1Health - MktFormat.WindowStart, 50);
        MktFormat.WriteI16(vm.LiveBuffer, MktFormat.OffP1Turbo - MktFormat.WindowStart, 10);
        MktFormat.WriteI16(vm.LiveBuffer, MktFormat.OffP1Aggressor - MktFormat.WindowStart, 0);
        MktFormat.WriteI16(vm.LiveBuffer, MktFormat.OffP2Health - MktFormat.WindowStart, 166);
        MktFormat.WriteI16(vm.LiveBuffer, MktFormat.OffClockTens - MktFormat.WindowStart, 4);
        MktFormat.WriteI16(vm.LiveBuffer, MktFormat.OffClockOnes - MktFormat.WindowStart, 2);

        vm.OnPolled();

        Eq(vm.P1Health, 166, "FreezeP1Health restores P1Health to 166 after poll");
        Eq(vm.P1Turbo, 48, "FreezeP1Turbo restores P1Turbo to 48 after poll");
        Eq(vm.P1Aggressor, 102, "FreezeP1Aggressor restores P1Aggressor to 102 after poll");
        Eq(vm.P2Health, 1, "FreezeP2OneHitKo clamps P2Health to 1 HP after poll");
        Eq(vm.ClockSeconds, 95, "FreezeTimer restores ClockSeconds to 95s after poll");

        // Commands
        vm.HealP1Command.Execute(null);
        Eq(vm.P1Health, 166, "HealP1Command sets P1Health to 166");
        Eq(vm.P1Turbo, 48, "HealP1Command sets P1Turbo to 48");
        Eq(vm.P1Aggressor, 204, "HealP1Command sets P1Aggressor to 204");

        vm.EnableAllCheatsCommand.Execute(null);
        Check(vm.OneButtonFatalities, "EnableAllCheatsCommand enables OneButtonFatalities");
        Check(vm.InstantAggressor, "EnableAllCheatsCommand enables InstantAggressor");
        Check(vm.NormalBossDamage, "EnableAllCheatsCommand enables NormalBossDamage");
        Check(vm.FreePlay, "EnableAllCheatsCommand enables FreePlay");
        Eq(vm.Credits, 99, "EnableAllCheatsCommand sets Credits to 99");
    }

    private static void ShippedBinaryVerification()
    {
        Group("shipped binary verification");

        const string exePath = @"C:\Program Files (x86)\GOG Galaxy\Games\Mortal Kombat Trilogy\MKTRILW.EXE";
        if (!File.Exists(exePath))
        {
            Console.WriteLine($"  (skipped shipped MKTRILW.EXE check: {exePath} not present)");
            return;
        }

        byte[] exe = File.ReadAllBytes(exePath);
        Eq(exe.Length, 1_639_936, "shipped MKTRILW.EXE is 1,639,936 bytes");

        int dgroupFileBase = MktFormat.DgroupFileOffset;

        // Verify PrimaryAnchor at DGROUP:0x4D0D0
        Check(exe.AsSpan(dgroupFileBase + MktFormat.PrimaryAnchor.DgroupOffset,
              MktFormat.PrimaryAnchor.Bytes.Length).SequenceEqual(MktFormat.PrimaryAnchor.Bytes),
              "PrimaryAnchor matches shipped MKTRILW.EXE at DGROUP:0x4D0D0");

        // Verify all 3 corroborating validators
        foreach (var v in MktFormat.Validators)
        {
            Check(exe.AsSpan(dgroupFileBase + v.DgroupOffset, v.Bytes.Length).SequenceEqual(v.Bytes),
                  $"Validator '{v.Description}' matches shipped MKTRILW.EXE at DGROUP:0x{v.DgroupOffset:X5}");
        }

        // Verify initial gameplay window at DGROUP:0x23F64..0x24760 passes LooksLikeLiveState
        var initialWindow = exe.AsSpan(dgroupFileBase + MktFormat.WindowStart, MktFormat.WindowLength).ToArray();
        Check(MktFormat.LooksLikeLiveState(initialWindow), "initial DGROUP gameplay window in MKTRILW.EXE passes LooksLikeLiveState");

        // Verify GameLocator finds DGROUP when the real MKTRILW.EXE DGROUP section is mapped at 0x00530000
        var mem = new FakeMemorySource(MktFormat.DgroupVirtualAddress, MktFormat.DataSegmentSize);
        mem.Place(MktFormat.DgroupVirtualAddress, exe.AsSpan(dgroupFileBase, MktFormat.DataSegmentSize).ToArray());

        var located = GameLocator.Locate(mem);
        Check(located.Found, "GameLocator locates DGROUP in real MKTRILW.EXE section image");
        Eq(located.DgroupAddress, (nuint)MktFormat.DgroupVirtualAddress, "located DGROUP address is 0x00530000");
        Eq(located.ValidatorsMatched, 3, "all 3 validators match in real MKTRILW.EXE section image");

        // Verify all 30 stage names in DGROUP:0x4EEA8..0x4F209
        string stageSlab = Encoding.ASCII.GetString(exe, dgroupFileBase + 0x4EEA8, 0x370);
        foreach (var stage in StageBook.All)
        {
            Check(stageSlab.Contains(stage.InternalName, StringComparison.Ordinal),
                  $"StageBook[{stage.Id}] internal name '{stage.InternalName}' present in MKTRILW.EXE stage table");
        }
    }

    private sealed class FakeMktHost : IMktHost
    {
        public int LastOffset { get; private set; }
        public byte[] LastBytes { get; private set; } = [];
        public string LastStatus { get; private set; } = string.Empty;

        public bool WriteBytes(int dgroupOffset, byte[] bytes)
        {
            LastOffset = dgroupOffset;
            LastBytes = (byte[])bytes.Clone();
            return true;
        }

        public void ReportStatus(string message) => LastStatus = message;
    }

    private sealed class FakeMemorySource : IMemorySource
    {
        private readonly nuint _base;
        private readonly byte[] _ram;

        public FakeMemorySource(nuint baseAddress, int size)
        {
            _base = baseAddress;
            _ram = new byte[size];
        }

        public void Place(nuint address, byte[] data)
        {
            int off = (int)(address - _base);
            Array.Copy(data, 0, _ram, off, data.Length);
        }

        public IEnumerable<MemoryRegion> EnumerateRegions()
        {
            yield return new MemoryRegion(_base, (nuint)_ram.Length);
        }

        public int Read(nuint address, byte[] buffer, int count)
        {
            if (address < _base || address + (nuint)count > _base + (nuint)_ram.Length)
                return 0;
            Array.Copy(_ram, (int)(address - _base), buffer, 0, count);
            return count;
        }

        public byte[] Read(nuint address, int count)
        {
            var buf = new byte[count];
            int n = Read(address, buf, count);
            return n == count ? buf : [];
        }
    }
}
