using System.IO;
using System.Text;
using GodsTrainer.Game;
using GodsTrainer.Memory;
using GodsTrainer.ViewModels;
using GameTrainers.Common.Memory;

namespace FormatCheck;

/// <summary>
/// Headless verification harness for <c>GodsTrainer</c>. Exits 0 when every check passes
/// and 1 otherwise so <c>Run.ps1 -Test</c> can gate on it.
/// </summary>
public static class Program
{
    private static int _passed;
    private static readonly List<string> Failures = new();

    public static int Main()
    {
        Console.WriteLine("Gods trainer — format checks");
        Console.WriteLine(new string('-', 60));

        LayoutConstants();
        BcdArithmeticAndRoundTrip();
        StateArithmeticAndRoundTrip();
        StateValidation();
        ReferenceCatalogues();
        LocatorOverSyntheticMemory();
        ViewModelEditingAndFreezes();
        ShippedBinaryAndAssetVerification();

        Console.WriteLine(new string('-', 60));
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

    private static byte[] LiveStageFixture()
    {
        var w = new byte[GodsFormat.WindowLength];
        int Rel(int dgroup) => dgroup - GodsFormat.WindowStart;

        GodsFormat.WriteI16(w, Rel(GodsFormat.OffCameraX), 128);
        GodsFormat.WriteI16(w, Rel(GodsFormat.OffCameraY), 64);
        w[Rel(GodsFormat.OffLevelNumber)] = 1;
        GodsFormat.WriteI16(w, Rel(GodsFormat.OffCheckpointX), 320);
        GodsFormat.WriteI16(w, Rel(GodsFormat.OffCheckpointY), 480);
        GodsFormat.WriteI16(w, Rel(GodsFormat.OffShieldTimer), -1);
        GodsFormat.WriteI16(w, Rel(GodsFormat.OffRespawnX), 320);
        GodsFormat.WriteI16(w, Rel(GodsFormat.OffRespawnY), 480);
        GodsFormat.WriteU16(w, Rel(GodsFormat.OffFlashTimer), 0);
        GodsFormat.WriteI16(w, Rel(GodsFormat.OffPlayerX), 384);
        GodsFormat.WriteI16(w, Rel(GodsFormat.OffPlayerY), 480);
        GodsFormat.WriteI16(w, Rel(GodsFormat.OffInventorySlots), 0x41);     // Chest Key
        GodsFormat.WriteI16(w, Rel(GodsFormat.OffInventorySlots + 2), -1);   // Empty
        GodsFormat.WriteI16(w, Rel(GodsFormat.OffInventorySlots + 4), -1);   // Empty
        GodsFormat.WriteI16(w, Rel(GodsFormat.OffInventorySlots + 6), -1);   // Empty
        GodsFormat.WriteBcd32(w, Rel(GodsFormat.OffExtraLifeBcd), 50_000);
        GodsFormat.WriteBcd32(w, Rel(GodsFormat.OffBonusGemBcd), 10_000);
        GodsFormat.WriteI16(w, Rel(GodsFormat.OffHealth), 24);
        GodsFormat.WriteU32(w, Rel(GodsFormat.OffGold), 12_500);
        GodsFormat.WriteI16(w, Rel(GodsFormat.OffAliveFlag), 1);
        GodsFormat.WriteU16(w, Rel(GodsFormat.OffFirepower), 225);
        GodsFormat.WriteI16(w, Rel(GodsFormat.OffLives), 3);
        w[Rel(GodsFormat.OffWorldSubIndex)] = 0;
        w[Rel(GodsFormat.OffSelectedSlot)] = 0;
        GodsFormat.WriteBcd32(w, Rel(GodsFormat.OffScoreBcd), 34_560);
        return w;
    }

    private static void LayoutConstants()
    {
        Group("layout constants");

        Eq(GodsFormat.DgroupParagraphDelta, 0x0DF7, "DGROUP paragraph delta at 0000:0000");
        Eq(GodsFormat.UnpackedDgroupLinearOffset, 0x0DF70, "unpacked DGROUP linear offset");
        Eq(GodsFormat.DataSegmentSize, 0xF090, "DGROUP size in unpacked image");

        Eq(GodsFormat.OffCameraX, 0x000A, "camera X offset");
        Eq(GodsFormat.OffCameraY, 0x000C, "camera Y offset");
        Eq(GodsFormat.OffLevelNumber, 0x0042, "level number offset");
        Eq(GodsFormat.OffCheckpointX, 0x013C, "checkpoint X offset");
        Eq(GodsFormat.OffCheckpointY, 0x013E, "checkpoint Y offset");
        Eq(GodsFormat.OffShieldTimer, 0x014A, "shield timer offset");
        Eq(GodsFormat.OffRespawnX, 0x0150, "respawn X offset");
        Eq(GodsFormat.OffRespawnY, 0x0152, "respawn Y offset");
        Eq(GodsFormat.OffFlashTimer, 0x0154, "flash timer offset");
        Eq(GodsFormat.OffGiantJumpTimer, 0x0156, "giant jump timer offset");
        Eq(GodsFormat.OffFallTicks, 0x0158, "fall ticks offset");
        Eq(GodsFormat.OffPlayerX, 0x015C, "player X offset");
        Eq(GodsFormat.OffPlayerY, 0x015E, "player Y offset");
        Eq(GodsFormat.OffInventorySlots, 0x0160, "inventory slots offset");
        Eq(GodsFormat.OffExtraLifeBcd, 0x0168, "extra life BCD threshold offset");
        Eq(GodsFormat.OffBonusGemBcd, 0x016C, "bonus gem BCD threshold offset");
        Eq(GodsFormat.OffHealth, 0x0174, "health offset");
        Eq(GodsFormat.OffGold, 0x0176, "gold uint32 offset");
        Eq(GodsFormat.OffAliveFlag, 0x017C, "alive flag offset");
        Eq(GodsFormat.OffFirepower, 0x019C, "firepower offset");
        Eq(GodsFormat.OffLives, 0x0206, "lives offset");
        Eq(GodsFormat.OffJumpPhase, 0x034A, "jump arc phase offset");
        Eq(GodsFormat.OffWorldSubIndex, 0x034F, "world sub-index offset");
        Eq(GodsFormat.OffSelectedSlot, 0x0358, "selected slot offset");
        Eq(GodsFormat.OffPlayerState, 0x0369, "player state offset");
        Eq(GodsFormat.OffScoreBcd, 0x03A7, "8-digit BCD score offset");

        Eq(GodsFormat.WindowStart, 0x000A, "window start");
        Eq(GodsFormat.WindowLength, 0x03A1, "window length (929 bytes)");

        Eq(GodsFormat.OffJumpVelocityTable, 0xD908, "jump velocity table offset");
        Eq(GodsFormat.JumpVelocityWordCount, 23, "jump velocity table has 23 words");
        Eq(GodsFormat.JumpVelocityTableByteLength, 46, "jump velocity table is 46 bytes");
        Eq(GodsFormat.DefaultJumpVelocityWords.Count, 23, "23 default jump velocity words");
        Eq(GodsFormat.ComputeJumpAscentPixels(100, giantJumpActive: false), 32, "100% jump ascent is 32 px (2 tiles)");
        Eq(GodsFormat.ComputeJumpAscentPixels(100, giantJumpActive: true), 64, "100% Giant Jump ascent is 64 px (4 tiles)");
        Eq(GodsFormat.ComputeJumpAscentPixels(150, giantJumpActive: false), 48, "150% jump ascent is 48 px (3 tiles)");
        Eq(GodsFormat.ComputeJumpAscentPixels(200, giantJumpActive: false), 64, "200% jump ascent is 64 px (4 tiles)");
        Eq(GodsFormat.ComputeJumpAscentPixels(200, giantJumpActive: true), 128, "200% Giant Jump ascent is 128 px (8 tiles)");

        Eq(GodsFormat.OffWeaponSlot0, 0xDCF6, "weapon slot 0 offset");
        Eq(GodsFormat.OffWeaponSlot1, 0xDD88, "weapon slot 1 offset");
        Eq(GodsFormat.OffWeaponSlot2, 0xDE1A, "weapon slot 2 offset");
        Eq(GodsFormat.OffWeaponTable, 0xE29C, "weapon table offset");

        Eq(GodsFormat.PrimaryAnchor.DgroupOffset, 0xEB63, "primary anchor DGROUP offset");
        Eq(GodsFormat.Validators.Length, 3, "3 corroborating validators");
        foreach (var v in GodsFormat.Validators)
            Check(v.DgroupOffset + v.Bytes.Length <= GodsFormat.DataSegmentSize,
                $"validator '{v.Name}' sits inside DGROUP");
    }

    private static void BcdArithmeticAndRoundTrip()
    {
        Group("BCD score encoding & round-trip");

        var buf = new byte[4];
        foreach (int sample in new[] { 0, 5, 42, 1250, 34_560, 123_456, 9_876_543, 99_999_999 })
        {
            GodsFormat.WriteBcd32(buf, 0, sample);
            Check(GodsFormat.IsValidBcd32(buf, 0), $"BCD encoding of {sample} has valid decimal nibbles");
            Eq(GodsFormat.ReadBcd32(buf, 0), sample, $"BCD round-trip of {sample}");
        }

        // Verify byte order for 12,345,678: low byte is 0x78, then 0x56, 0x34, 0x12
        GodsFormat.WriteBcd32(buf, 0, 12_345_678);
        Eq(buf[0], (byte)0x78, "BCD byte 0 of 12345678 is 0x78");
        Eq(buf[1], (byte)0x56, "BCD byte 1 of 12345678 is 0x56");
        Eq(buf[2], (byte)0x34, "BCD byte 2 of 12345678 is 0x34");
        Eq(buf[3], (byte)0x12, "BCD byte 3 of 12345678 is 0x12");

        // Invalid hex nibble rejected
        buf[1] = 0x5A;
        Check(!GodsFormat.IsValidBcd32(buf, 0), "non-BCD nibble 0x5A rejected by IsValidBcd32");
    }

    private static void StateArithmeticAndRoundTrip()
    {
        Group("state arithmetic & round-trip");

        var flushed = new List<(int Off, int Len)>();
        var state = new GodsState(
            LiveStageFixture(),
            new short[] { 0, 6, -1 },
            (off, bytes) => flushed.Add((off, bytes.Length)));

        Eq(state.Health, 24, "fixture health");
        Eq(state.Lives, 3, "fixture lives");
        Eq(state.ShieldTimer, -1, "fixture shield timer");
        Eq(state.Gold, 12_500, "fixture gold");
        Eq(state.Score, 34_560, "fixture BCD score");
        Eq(state.PlayerX, 384, "fixture player X");
        Eq(state.PlayerY, 480, "fixture player Y");
        Eq(state.InventorySlot0, (short)0x41, "fixture inventory slot 0");
        Eq(state.InventorySlot1, (short)-1, "fixture inventory slot 1");
        Eq(state.WeaponSlot0, (short)0, "fixture weapon slot 0 (Knife)");
        Eq(state.WeaponSlot1, (short)6, "fixture weapon slot 1 (Spear)");
        Eq(state.WeaponSlot2, (short)-1, "fixture weapon slot 2 (Empty)");

        // Unchanged write does not flush
        state.Health = 24;
        Eq(flushed.Count, 0, "unchanged write emits no flush");

        // Clamping & exact flush widths
        state.Health = 100;
        Eq(state.Health, 24, "health clamped to 24");

        state.Health = 16;
        Eq(state.Health, 16, "health set to 16");
        Eq(flushed[^1], (GodsFormat.OffHealth, 2), "health flushes 2 bytes at 0x0174");

        state.Gold = 999_999;
        Eq(state.Gold, 500_000, "gold clamped to 500,000");
        Eq(flushed[^1], (GodsFormat.OffGold, 4), "gold flushes 4 bytes at 0x0176");

        state.Score = 750_000;
        Eq(state.Score, 750_000, "BCD score set to 750,000");
        Eq(flushed[^1], (GodsFormat.OffScoreBcd, 4), "score flushes 4 BCD bytes at 0x03A7");

        state.WeaponSlot0 = 4;
        Eq(state.WeaponSlot0, (short)4, "weapon slot 0 set to Lightning Bolt (4)");
        Eq(flushed[^1], (GodsFormat.OffWeaponSlot0, 2), "weapon slot 0 flushes 2 bytes at 0xDCF6");

        state.WeaponSlot2 = 9;
        Eq(state.WeaponSlot2, (short)9, "weapon slot 2 set to Magic Axe (9)");
        Eq(flushed[^1], (GodsFormat.OffWeaponSlot2, 2), "weapon slot 2 flushes 2 bytes at 0xDE1A");

        state.GiantJumpTimer = 340;
        Eq(state.GiantJumpTimer, 340, "GiantJumpTimer set to 340");
        Eq(flushed[^1], (GodsFormat.OffGiantJumpTimer, 2), "GiantJumpTimer flushes 2 bytes at 0x0156");

        state.FallTicks = 30;
        Eq(state.FallTicks, 30, "FallTicks set to 30");
        Eq(flushed[^1], (GodsFormat.OffFallTicks, 2), "FallTicks flushes 2 bytes at 0x0158");

        state.ActivateSuperJump();
        Eq(state.GiantJumpTimer, GodsFormat.DefaultGiantJumpTicks, "ActivateSuperJump sets GiantJumpTimer to 3000");
        Eq(state.FallTicks, 0, "ActivateSuperJump resets FallTicks to 0");

        // Bulk actions
        state.Health = 4;
        state.Lives = 1;
        state.GiantJumpTimer = 0;
        state.FallTicks = 25;
        state.MaxEverything();
        Eq(state.Health, 24, "MaxEverything sets health 24");
        Eq(state.Lives, 99, "MaxEverything sets lives 99");
        Eq(state.Gold, 500_000, "MaxEverything sets gold 500,000");
        Eq(state.GiantJumpTimer, GodsFormat.DefaultGiantJumpTicks, "MaxEverything activates Giant Jump");
        Eq(state.FallTicks, 0, "MaxEverything zeroes FallTicks");
        Eq(state.WeaponSlot0, (short)4, "MaxEverything equips Lightning Bolt");
        Eq(state.WeaponSlot1, (short)8, "MaxEverything equips Hunter");
        Eq(state.WeaponSlot2, (short)9, "MaxEverything equips Magic Axe");
    }

    private static void StateValidation()
    {
        Group("state validation");

        Check(GodsFormat.LooksLikeLiveState(LiveStageFixture()), "live fixture passes LooksLikeLiveState");
        Check(GodsFormat.LooksLikeLiveState(new byte[GodsFormat.WindowLength]), "fresh zeroed DGROUP passes LooksLikeLiveState");
        Check(!GodsFormat.LooksLikeLiveState(new byte[20]), "short buffer rejected");

        var badHealth = LiveStageFixture();
        GodsFormat.WriteI16(badHealth, GodsFormat.OffHealth - GodsFormat.WindowStart, 30);
        Check(!GodsFormat.LooksLikeLiveState(badHealth), "health > 24 rejected");

        var badGold = LiveStageFixture();
        GodsFormat.WriteU32(badGold, GodsFormat.OffGold - GodsFormat.WindowStart, 600_000);
        Check(!GodsFormat.LooksLikeLiveState(badGold), "gold > 500,000 rejected");

        var badBcd = LiveStageFixture();
        badBcd[GodsFormat.OffScoreBcd - GodsFormat.WindowStart] = 0xFF;
        Check(!GodsFormat.LooksLikeLiveState(badBcd), "non-BCD score byte 0xFF rejected");
    }

    private static void ReferenceCatalogues()
    {
        Group("reference catalogues");

        Eq(WeaponBook.All.Count, 11, "11 weapons in WeaponBook");
        Eq(WeaponBook.SlotOptions.Count, 12, "12 weapon slot options (-1..10)");
        Eq(WeaponBook.Name(0), "Knife", "weapon 0 is Knife");
        Eq(WeaponBook.Name(3), "Flame", "weapon 3 is Flame");
        Eq(WeaponBook.Name(4), "Lightning Bolt", "weapon 4 is Lightning Bolt");
        Eq(WeaponBook.Name(8), "Hunter", "weapon 8 is Hunter");
        Eq(WeaponBook.Name(9), "Magic Axe", "weapon 9 is Magic Axe");
        Eq(WeaponBook.Name(10), "Mace", "weapon 10 is Mace");

        Check(ObjectBook.All.Count >= 40, "at least 40 documented objects in ObjectBook");
        Eq(ObjectBook.SlotOptions.Count, 132, "132 object slot options (-1 plus 0..130)");
        Eq(GameFacts.Levels.Count, 4, "4 levels in GameFacts");
        Eq(GameFacts.Controls.Count, 7, "7 controls in GameFacts");
    }

    private static void LocatorOverSyntheticMemory()
    {
        Group("locator over synthetic memory");

        const nuint baseAddr = 0x0200_0000;
        const nuint dgroupAddr = baseAddr + 0x10_0000;
        var mem = new FakeMemorySource(baseAddr, 0x30_0000);

        // 1. Empty memory returns None
        Check(!GameLocator.Locate(mem).Found, "empty memory returns not found");

        // 2. Anchor alone without validators is rejected
        mem.Place(dgroupAddr + (nuint)GodsFormat.PrimaryAnchor.DgroupOffset, GodsFormat.PrimaryAnchor.Bytes);
        Check(!GameLocator.Locate(mem).Found, "anchor with 0 validators rejected");

        // 3. Anchor + 1 validator (< MinValidators = 2) rejected
        mem.Place(dgroupAddr + (nuint)GodsFormat.Validators[0].DgroupOffset, GodsFormat.Validators[0].Bytes);
        Check(!GameLocator.Locate(mem).Found, "anchor with 1 validator rejected");

        // 4. Anchor + all 3 validators + valid state window + weapon slots succeeds
        foreach (var v in GodsFormat.Validators)
            mem.Place(dgroupAddr + (nuint)v.DgroupOffset, v.Bytes);
        mem.Place(dgroupAddr + (nuint)GodsFormat.WindowStart, LiveStageFixture());
        mem.Place(dgroupAddr + (nuint)GodsFormat.OffWeaponSlot0, new byte[] { 0x04, 0x00 });
        mem.Place(dgroupAddr + (nuint)GodsFormat.OffWeaponSlot1, new byte[] { 0x08, 0x00 });
        mem.Place(dgroupAddr + (nuint)GodsFormat.OffWeaponSlot2, new byte[] { 0xFF, 0xFF });

        var found = GameLocator.Locate(mem);
        Check(found.Found, "valid Gods DGROUP located");
        Eq(found.DgroupAddress, dgroupAddr, "located DGROUP address matches");
        Eq(found.ValidatorsMatched, 3, "all 3 validators matched");
        Eq(found.WeaponSlots[0], (short)4, "located weapon slot 0 is 4");
        Eq(found.WeaponSlots[1], (short)8, "located weapon slot 1 is 8");
        Eq(found.WeaponSlots[2], (short)-1, "located weapon slot 2 is -1");
        Check(GameLocator.AnchorStillMatches(mem, dgroupAddr), "AnchorStillMatches true for located DGROUP");

        // 5. Unreadable page salvage
        mem.UnreadablePages.Add(dgroupAddr + 0x4000);
        var salvaged = GameLocator.Locate(mem);
        Check(salvaged.Found, "locator salvages chunk when an unrelated page is unreadable");
        mem.UnreadablePages.Clear();

        // 6. Cancellation
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        bool threw = false;
        try { GameLocator.Locate(mem, cts.Token); }
        catch (OperationCanceledException) { threw = true; }
        Check(threw, "cancelled token throws OperationCanceledException");
    }

    private static void ViewModelEditingAndFreezes()
    {
        Group("view-model editing & freezes");

        var host = new FakeGodsHost();
        var located = new LocateResult(0x10000, LiveStageFixture(), new short[] { 0, -1, -1 }, "synthetic", 3);
        var vm = new GodsViewModel(host, located);

        Eq(vm.Health, 24, "initial VM health");
        Eq(vm.Gold, 12_500, "initial VM gold");
        Eq(vm.Score, 34_560, "initial VM score");

        // Direct edit writes to host
        vm.Gold = 250_000;
        Eq(vm.Gold, 250_000, "VM gold updated to 250,000");
        Eq(host.LastOffset, GodsFormat.OffGold, "host received OffGold write");

        // Freeze Health & Gold
        vm.FreezeHealth = true;
        vm.FreezeGold = true;

        GodsFormat.WriteI16(vm.LiveBuffer, GodsFormat.OffHealth - GodsFormat.WindowStart, 8);
        GodsFormat.WriteU32(vm.LiveBuffer, GodsFormat.OffGold - GodsFormat.WindowStart, 1_000);
        vm.OnPolled();

        Eq(vm.Health, 24, "freeze restores health to 24 after poll");
        Eq(vm.Gold, 250_000, "freeze restores gold to 250,000 after poll");

        // GiveKeys command
        vm.GiveKeysCommand.Execute(null);
        Eq(vm.InventorySlot0, (short)0x12, "GiveKeys sets slot 0 to 0x12 (Door Key)");
        Eq(vm.InventorySlot3, (short)0x80, "GiveKeys sets slot 3 to 0x80 (Armoury Key)");

        // SuperJump command & FreezeSuperJump
        vm.SuperJumpCommand.Execute(null);
        Eq(vm.GiantJumpTimer, GodsFormat.DefaultGiantJumpTicks, "SuperJumpCommand sets GiantJumpTimer to 3000");
        Eq(vm.FallTicks, 0, "SuperJumpCommand resets FallTicks to 0");
        Check(vm.FreezeSuperJump, "SuperJumpCommand enables FreezeSuperJump");

        GodsFormat.WriteU16(vm.LiveBuffer, GodsFormat.OffGiantJumpTimer - GodsFormat.WindowStart, 10);
        GodsFormat.WriteI16(vm.LiveBuffer, GodsFormat.OffFallTicks - GodsFormat.WindowStart, 45);
        vm.OnPolled();
        Eq(vm.GiantJumpTimer, GodsFormat.DefaultGiantJumpTicks, "FreezeSuperJump restores GiantJumpTimer after poll");
        Eq(vm.FallTicks, 0, "FreezeSuperJump zeroes FallTicks after poll");

        // JumpStrengthPercent curve scaling writes 46 bytes to DGROUP:0xD908
        vm.JumpStrengthPercent = 200;
        Eq(vm.JumpStrengthPercent, 200, "VM JumpStrengthPercent updated to 200%");
        Eq(host.LastOffset, GodsFormat.OffJumpVelocityTable, "host received OffJumpVelocityTable write at 0xD908");
        Eq(host.LastBytes.Length, GodsFormat.JumpVelocityTableByteLength, "jump curve write is 46 bytes");
        Eq(GodsFormat.ReadI16(host.LastBytes, 4 * 2), (short)12, "200% curve scales word[4] from 6 to 12");
        Eq(GodsFormat.ReadI16(host.LastBytes, 22 * 2), (short)-6, "200% curve keeps descent word[22] at -6");

        vm.ResetJumpStrengthCommand.Execute(null);
        Eq(vm.JumpStrengthPercent, 100, "ResetJumpStrengthCommand restores 100% curve");
        Eq(GodsFormat.ReadI16(host.LastBytes, 4 * 2), (short)6, "100% curve restores word[4] to 6");
    }

    private static void ShippedBinaryAndAssetVerification()
    {
        Group("shipped binary & asset verification");

        const string unpackedExePath = @"C:\Temp\gods_unpacked.bin";
        if (File.Exists(unpackedExePath))
        {
            byte[] image = File.ReadAllBytes(unpackedExePath);
            Eq(image.Length, 142_064, "unpacked GAME.EXE length is 142,064 bytes");

            // Entry at 0000:0000: B8 F7 0D 8E D8 (mov ax, 0x0DF7 / mov ds, ax)
            Eq(image[0x0000], (byte)0xB8, "entry mov ax opcode 0xB8");
            Eq(image[0x0001], (byte)0xF7, "entry mov ax low byte 0xF7");
            Eq(image[0x0002], (byte)0x0D, "entry mov ax high byte 0x0D");

            int dgroupBase = GodsFormat.UnpackedDgroupLinearOffset;
            Check(image.AsSpan(dgroupBase + GodsFormat.PrimaryAnchor.DgroupOffset,
                  GodsFormat.PrimaryAnchor.Bytes.Length).SequenceEqual(GodsFormat.PrimaryAnchor.Bytes),
                  "primary anchor matches unpacked GAME.EXE at DGROUP:0xEB63");

            byte[] stockCurve = GodsFormat.BuildJumpVelocityCurveBytes(100);
            Check(image.AsSpan(dgroupBase + GodsFormat.OffJumpVelocityTable,
                  GodsFormat.JumpVelocityTableByteLength).SequenceEqual(stockCurve),
                  "stock 23-word jump velocity table matches unpacked GAME.EXE at DGROUP:0xD908");

            foreach (var v in GodsFormat.Validators)
            {
                Check(image.AsSpan(dgroupBase + v.DgroupOffset, v.Bytes.Length).SequenceEqual(v.Bytes),
                      $"validator '{v.Name}' matches unpacked GAME.EXE at DGROUP:0x{v.DgroupOffset:X4}");
            }

            // Locate DGROUP inside real unpacked GAME.EXE image
            var mem = new FakeMemorySource(0x0100_0000, image.Length + 0x10000);
            mem.Place(0x0100_0000, image);
            var located = GameLocator.Locate(mem);
            Check(located.Found, "GameLocator locates DGROUP inside real unpacked GAME.EXE image");
            Eq(located.DgroupAddress, (nuint)(0x0100_0000 + dgroupBase), "located DGROUP matches exact 0x0DF70 offset");
            Eq(located.ValidatorsMatched, 3, "all 3 validators match in real unpacked image");
        }
        else
        {
            Console.WriteLine("  (skipped unpacked GAME.EXE check: C:\\Temp\\gods_unpacked.bin not present)");
        }

        const string unpackedWeaponsPath = @"C:\Temp\gods_data_unpacked\WEAPONS.001";
        if (File.Exists(unpackedWeaponsPath))
        {
            byte[] wbin = File.ReadAllBytes(unpackedWeaponsPath);
            Eq(wbin.Length, 880, "unpacked WEAPONS.001 is 11 x 80 = 880 bytes");

            for (int i = 0; i < WeaponBook.All.Count; i++)
            {
                int rec = i * 80;
                int basePower = (wbin[rec + 0x06] << 8) | wbin[rec + 0x07];
                int beams = (wbin[rec + 0x0A] << 8) | wbin[rec + 0x0B];
                int price = (wbin[rec + 0x4A] << 8) | wbin[rec + 0x4B];
                string rawName = Encoding.ASCII.GetString(wbin, rec + 0x20, 20).TrimEnd('\0', ' ');

                Eq(basePower, WeaponBook.All[i].BasePower, $"WEAPONS.001[{i}] ({rawName}) base power");
                Eq(beams, WeaponBook.All[i].Beams, $"WEAPONS.001[{i}] ({rawName}) beams");
                Eq(price, WeaponBook.All[i].Price, $"WEAPONS.001[{i}] ({rawName}) price");
            }
        }

        const string unpackedObjectsPath = @"C:\Temp\gods_data_unpacked\OBJECTS.001";
        if (File.Exists(unpackedObjectsPath))
        {
            byte[] obin = File.ReadAllBytes(unpackedObjectsPath);
            Eq(obin.Length, 6_288, "unpacked OBJECTS.001 is 131 x 48 = 6,288 bytes");

            foreach (var obj in ObjectBook.All)
            {
                int rec = obj.Id * 48;
                int val = (obin[rec + 0x06] << 8) | obin[rec + 0x07];
                Eq(val, obj.Price, $"OBJECTS.001[{obj.Id}] ({obj.Name}) price/value");
            }
        }
    }

    private sealed class FakeGodsHost : IGodsHost
    {
        public int LastOffset { get; private set; }
        public byte[] LastBytes { get; private set; } = Array.Empty<byte>();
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
        public HashSet<nuint> UnreadablePages { get; } = new();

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
            nuint pageStart = address & ~(nuint)0xFFF;
            nuint pageEnd = (address + (nuint)count - 1) & ~(nuint)0xFFF;
            for (nuint p = pageStart; p <= pageEnd; p += 0x1000)
                if (UnreadablePages.Contains(p)) return 0;

            Array.Copy(_ram, (int)(address - _base), buffer, 0, count);
            return count;
        }

        public byte[] Read(nuint address, int count)
        {
            var buf = new byte[count];
            int n = Read(address, buf, count);
            return n == count ? buf : Array.Empty<byte>();
        }
    }
}
