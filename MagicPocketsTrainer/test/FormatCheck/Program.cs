using System.IO;
using MagicPocketsTrainer.Game;
using MagicPocketsTrainer.Memory;
using MagicPocketsTrainer.ViewModels;
using GameTrainers.Common.Memory;

namespace FormatCheck;

/// <summary>
/// Headless verification harness for <c>MagicPocketsTrainer</c>. Exits 0 when every check passes
/// and 1 otherwise so <c>Run.ps1 -Test</c> can gate on it.
/// </summary>
public static class Program
{
    private static int _passed;
    private static readonly List<string> Failures = new();

    public static int Main()
    {
        Console.WriteLine("Magic Pockets trainer — format checks");
        Console.WriteLine(new string('-', 60));

        LayoutConstants();
        StateArithmeticAndRoundTrip();
        StateValidation();
        ReferenceCatalogues();
        LocatorOverSyntheticMemory();
        ViewModelEditingAndFreezes();
        ShippedBinaryVerification();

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
        var w = new byte[PocketsFormat.WindowLength];
        void U8(int dgroup, int v) => w[dgroup - PocketsFormat.WindowStart] = (byte)v;
        void U16(int dgroup, int v) => PocketsFormat.WriteU16(w, dgroup - PocketsFormat.WindowStart, (ushort)v);

        U16(PocketsFormat.OffScore, 1250);
        U16(PocketsFormat.OffHighScore, 5000);
        U16(PocketsFormat.OffNextBonusThreshold, 2000);
        U16(PocketsFormat.OffStarThreshold1, 1300);
        U16(PocketsFormat.OffStarThreshold2, 1300);
        U16(PocketsFormat.OffWorld, 1);
        U16(PocketsFormat.OffStage, 1);
        U8(PocketsFormat.OffChargeCountdown, 1);
        U8(PocketsFormat.OffChargeDelay, PocketsFormat.DefaultChargeDelay);
        U8(PocketsFormat.OffWeaponCharge, 12);
        U8(PocketsFormat.OffChargeStep, PocketsFormat.DefaultChargeStep);
        U8(PocketsFormat.OffWeaponType, 4);
        U8(PocketsFormat.OffSuitState, 0);
        U8(PocketsFormat.OffPlayerStatus, PocketsFormat.InvulnerableTicks);
        U8(PocketsFormat.OffSuperBonusTrigger, 0);
        U8(PocketsFormat.OffPauseFlag, 0);
        U8(PocketsFormat.OffControlMode, 0xFF);
        U8(PocketsFormat.OffTimerSubTicks, 25);
        U8(PocketsFormat.OffTimerSeconds, 45);
        U8(PocketsFormat.OffTimerMinutes, 4);
        U8(PocketsFormat.OffPowerUpTier, 1);
        U8(PocketsFormat.OffDamageTaken, 0);
        U16(PocketsFormat.OffCandyCharge, 35);
        U16(PocketsFormat.OffNextShotSize, 0x18);
        U16(PocketsFormat.OffStarsCollected, 3);
        U8(PocketsFormat.OffSmartBombs, 4);
        U8(PocketsFormat.OffPocketItem, 0x40);
        U8(PocketsFormat.OffTeleportCharges, 2);
        U8(PocketsFormat.OffLives, 3);
        U8(PocketsFormat.OffChalices, 1);
        return w;
    }

    private static void LayoutConstants()
    {
        Group("layout constants");

        Eq(PocketsFormat.DgroupParagraphDelta, 0x5DCD, "DGROUP paragraph delta at 0000:002D");
        Eq(PocketsFormat.UnpackedDgroupLinearOffset, 0x5DCD0, "unpacked DGROUP linear offset");
        Eq(PocketsFormat.DataSegmentSize, 0xFA22, "DGROUP size in unpacked image");

        Eq(PocketsFormat.OffScore, 0x8B75, "score offset");
        Eq(PocketsFormat.OffHighScore, 0x8B79, "high score offset");
        Eq(PocketsFormat.OffNextBonusThreshold, 0x8B7F, "next 1000-pt bonus threshold offset");
        Eq(PocketsFormat.OffStarThreshold1, 0x8B83, "star threshold 1 offset");
        Eq(PocketsFormat.OffStarThreshold2, 0x8B85, "star threshold 2 offset");
        Eq(PocketsFormat.OffWorld, 0x8B89, "world offset");
        Eq(PocketsFormat.OffStage, 0x8B8B, "stage offset");
        Eq(PocketsFormat.OffChargeCountdown, 0x8B8F, "charge countdown offset");
        Eq(PocketsFormat.OffChargeDelay, 0x8B90, "charge delay offset");
        Eq(PocketsFormat.OffWeaponCharge, 0x8B91, "weapon charge offset");
        Eq(PocketsFormat.OffChargeStep, 0x8B93, "charge step offset");
        Eq(PocketsFormat.OffWeaponType, 0x8B97, "weapon type offset");
        Eq(PocketsFormat.OffSuitState, 0x8B98, "suit state offset");
        Eq(PocketsFormat.OffPlayerStatus, 0x8BA1, "player status/invulnerability offset");
        Eq(PocketsFormat.OffSuperBonusTrigger, 0x8BA4, "super bonus trigger offset");
        Eq(PocketsFormat.OffPauseFlag, 0x8BA5, "pause flag offset");
        Eq(PocketsFormat.OffControlMode, 0x8BAA, "control mode offset");
        Eq(PocketsFormat.OffTimerSubTicks, 0x8BAC, "timer sub-ticks offset");
        Eq(PocketsFormat.OffTimerSeconds, 0x8BAD, "timer seconds offset");
        Eq(PocketsFormat.OffTimerMinutes, 0x8BAE, "timer minutes offset");
        Eq(PocketsFormat.OffPowerUpTier, 0x8BB1, "power-up tier offset");
        Eq(PocketsFormat.OffDamageTaken, 0x8BB3, "damage taken offset");
        Eq(PocketsFormat.OffCandyCharge, 0x8BF0, "candy charge offset");
        Eq(PocketsFormat.OffNextShotSize, 0x8BF2, "next shot size offset");
        Eq(PocketsFormat.OffStarsCollected, 0x8BFE, "stars collected offset");
        Eq(PocketsFormat.OffSmartBombs, 0x8C02, "smart bombs offset");
        Eq(PocketsFormat.OffPocketItem, 0x8C03, "pocket item offset");
        Eq(PocketsFormat.OffTeleportCharges, 0x8C09, "teleport charges offset");
        Eq(PocketsFormat.OffLives, 0x8C0A, "lives offset");
        Eq(PocketsFormat.OffChalices, 0x8C0D, "chalices offset");

        Eq(PocketsFormat.WindowStart, 0x8B75, "window start");
        Eq(PocketsFormat.WindowLength, 0x99, "window length (153 bytes)");

        foreach (var (off, width, name) in new[]
        {
            (PocketsFormat.OffScore, 2, "score"),
            (PocketsFormat.OffHighScore, 2, "high score"),
            (PocketsFormat.OffWorld, 2, "world"),
            (PocketsFormat.OffStage, 2, "stage"),
            (PocketsFormat.OffChargeDelay, 1, "charge delay"),
            (PocketsFormat.OffWeaponCharge, 1, "weapon charge"),
            (PocketsFormat.OffChargeStep, 1, "charge step"),
            (PocketsFormat.OffSuitState, 1, "suit state"),
            (PocketsFormat.OffPlayerStatus, 1, "player status"),
            (PocketsFormat.OffTimerSeconds, 1, "timer seconds"),
            (PocketsFormat.OffTimerMinutes, 1, "timer minutes"),
            (PocketsFormat.OffPowerUpTier, 1, "power-up tier"),
            (PocketsFormat.OffDamageTaken, 1, "damage taken"),
            (PocketsFormat.OffCandyCharge, 2, "candy charge"),
            (PocketsFormat.OffStarsCollected, 2, "stars collected"),
            (PocketsFormat.OffSmartBombs, 1, "smart bombs"),
            (PocketsFormat.OffPocketItem, 1, "pocket item"),
            (PocketsFormat.OffTeleportCharges, 1, "teleport charges"),
            (PocketsFormat.OffLives, 1, "lives"),
            (PocketsFormat.OffChalices, 1, "chalices"),
        })
        {
            Check(off >= PocketsFormat.WindowStart && off + width <= PocketsFormat.WindowStart + PocketsFormat.WindowLength,
                $"{name} fits inside the 153-byte window");
        }

        Eq(PocketsFormat.PrimaryAnchor.DgroupOffset, 0x8CAB, "primary anchor DGROUP offset");
        Eq(PocketsFormat.Validators.Length, 4, "4 corroborating validators");
        foreach (var v in PocketsFormat.Validators)
            Check(v.DgroupOffset + v.Bytes.Length <= PocketsFormat.DataSegmentSize,
                $"validator '{v.Name}' sits inside DGROUP");
    }

    private static void StateArithmeticAndRoundTrip()
    {
        Group("state arithmetic & round-trip");

        var flushed = new List<(int Off, int Len)>();
        var state = new PocketsState(LiveStageFixture(), (off, len) => flushed.Add((off, len)));

        Eq(state.Score, 1250, "fixture score");
        Eq(state.HighScore, 5000, "fixture high score");
        Eq(state.World, 1, "fixture world");
        Eq(state.WorldName, "World 1: The Cave", "fixture world name");
        Eq(state.Stage, 1, "fixture stage");
        Eq(state.ChargeDelay, 6, "fixture charge delay");
        Eq(state.WeaponCharge, 12, "fixture weapon charge");
        Eq(state.ChargeStep, 1, "fixture charge step");
        Eq(state.SuitState, (byte)0, "fixture suit state");
        Eq(state.SuitStateName, "Normal (On Foot)", "fixture suit state name");
        Eq(state.PlayerStatus, 0x66, "fixture player status");
        Eq(state.TimerMinutes, 4, "fixture timer minutes");
        Eq(state.TimerSeconds, 45, "fixture timer seconds");
        Eq(state.TotalTimerSeconds, 285, "fixture total timer seconds");
        Eq(state.PowerUpTier, 1, "fixture power-up tier");
        Eq(state.DamageTaken, 0, "fixture damage taken");
        Eq(state.CandyCharge, 35, "fixture candy charge");
        Eq(state.StarsCollected, 3, "fixture stars collected");
        Eq(state.SmartBombs, 4, "fixture smart bombs");
        Eq(state.PocketItem, (byte)0x40, "fixture pocket item");
        Eq(state.PocketItemName, "Smart Bomb", "fixture pocket item name");
        Eq(state.TeleportCharges, 2, "fixture teleport charges");
        Eq(state.Lives, 3, "fixture lives");
        Eq(state.Chalices, 1, "fixture chalices");
        Eq(state.ControlMode, (byte)0xFF, "fixture control mode");
        Check(!state.IsPaused, "fixture is not paused");

        // Writing an unchanged value must not flush
        state.Lives = 3;
        Eq(flushed.Count, 0, "unchanged write emits no flush");

        // Clamping & exact flush range checks
        state.Lives = 999;
        Eq(state.Lives, 255, "lives clamped to 255");
        Eq(flushed[^1], (PocketsFormat.OffLives, 1), "lives flush offset and length");

        state.WeaponCharge = 100;
        Eq(state.WeaponCharge, 31, "weapon charge clamped to 31");
        Eq(flushed[^1], (PocketsFormat.OffWeaponCharge, 1), "weapon charge flush offset and length");

        state.StarsCollected = 20;
        Eq(state.StarsCollected, 6, "stars clamped to 6");
        Eq(flushed[^1], (PocketsFormat.OffStarsCollected, 2), "stars flush offset and length");

        state.Score = 70_000;
        Eq(state.Score, 65_535, "score clamped to 65,535");
        Eq(flushed[^1], (PocketsFormat.OffScore, 2), "score flush offset and length");

        state.TotalTimerSeconds = 315;
        Eq(state.TimerMinutes, 5, "timer minutes from 315s");
        Eq(state.TimerSeconds, 15, "timer seconds from 315s");
        Eq(flushed[^1], (PocketsFormat.OffTimerSeconds, 2), "total timer flushes 2 adjacent bytes");

        // Bulk actions
        state.DamageTaken = 3;
        state.PlayerStatus = 0;
        state.HealAndTopUpLives();
        Eq(state.DamageTaken, 0, "HealAndTopUpLives clears damage");
        Eq(state.PlayerStatus, 0x66, "HealAndTopUpLives sets invulnerable ticks");
        Eq(state.Lives, 9, "HealAndTopUpLives sets 9 lives");

        state.MaxWeapon();
        Eq(state.ChargeDelay, 2, "MaxWeapon sets delay 2");
        Eq(state.ChargeStep, 3, "MaxWeapon sets step 3");
        Eq(state.WeaponCharge, 31, "MaxWeapon sets charge 31");
        Eq(state.PowerUpTier, 3, "MaxWeapon sets tier 3");

        state.FillPockets();
        Eq(state.StarsCollected, 6, "FillPockets sets 6 stars");
        Eq(state.SmartBombs, 99, "FillPockets sets 99 smart bombs");
        Eq(state.TeleportCharges, 99, "FillPockets sets 99 teleports");
        Eq(state.Chalices, 99, "FillPockets sets 99 chalices");
    }

    private static void StateValidation()
    {
        Group("state validation");

        Check(PocketsFormat.LooksLikeLiveState(LiveStageFixture()), "live fixture passes LooksLikeLiveState");

        var titleScreen = new byte[PocketsFormat.WindowLength];
        PocketsFormat.WriteU16(titleScreen, PocketsFormat.OffStage - PocketsFormat.WindowStart, 1);
        titleScreen[PocketsFormat.OffChargeDelay - PocketsFormat.WindowStart] = 6;
        titleScreen[PocketsFormat.OffChargeStep - PocketsFormat.WindowStart] = 1;
        Check(PocketsFormat.LooksLikeLiveState(titleScreen), "freshly initialized state passes LooksLikeLiveState");

        Check(!PocketsFormat.LooksLikeLiveState(new byte[10]), "short buffer rejected");

        var badWorld = LiveStageFixture();
        PocketsFormat.WriteU16(badWorld, PocketsFormat.OffWorld - PocketsFormat.WindowStart, 9);
        Check(!PocketsFormat.LooksLikeLiveState(badWorld), "world > 4 rejected");

        var badCharge = LiveStageFixture();
        badCharge[PocketsFormat.OffWeaponCharge - PocketsFormat.WindowStart] = 50;
        Check(!PocketsFormat.LooksLikeLiveState(badCharge), "weapon charge > 31 rejected");

        var badTimer = LiveStageFixture();
        badTimer[PocketsFormat.OffTimerSeconds - PocketsFormat.WindowStart] = 75;
        Check(!PocketsFormat.LooksLikeLiveState(badTimer), "timer seconds > 59 rejected");

        var badControl = LiveStageFixture();
        badControl[PocketsFormat.OffControlMode - PocketsFormat.WindowStart] = 0x55;
        Check(!PocketsFormat.LooksLikeLiveState(badControl), "invalid control mode byte rejected");
    }

    private static void ReferenceCatalogues()
    {
        Group("reference catalogues");

        Eq(PowerUpBook.PocketItems.Count, 6, "6 pocket items");
        Eq(PowerUpBook.SuitModes.Count, 5, "5 suit modes");
        Eq(PowerUpBook.Worlds.Count, 4, "4 worlds");
        Eq(GameFacts.Controls.Count, 6, "6 controls");
        Check(GameFacts.Pickups.Count >= 18, "at least 18 pickup entities documented");
        Check(GameFacts.Tips.Count >= 5, "at least 5 tips");

        Eq(PowerUpBook.PocketItemName(0x0E), "Bubblegum", "pocket item 0x0E is Bubblegum");
        Eq(PowerUpBook.PocketItemName(0x1B), "Teleport", "pocket item 0x1B is Teleport");
        Eq(PowerUpBook.PocketItemName(0x40), "Smart Bomb", "pocket item 0x40 is Smart Bomb");
        Eq(PowerUpBook.SuitModeName(0x01), "Bicycle", "suit mode 0x01 is Bicycle");
        Eq(PowerUpBook.SuitModeName(0x15), "Space Hopper", "suit mode 0x15 is Space Hopper");
        Eq(PowerUpBook.SuitModeName(0x1A), "Diving Helmet", "suit mode 0x1A is Diving Helmet");
        Eq(PowerUpBook.SuitModeName(0x21), "Super Cape (Flight)", "suit mode 0x21 is Super Cape");
    }

    private static void LocatorOverSyntheticMemory()
    {
        Group("locator over synthetic memory");

        const nuint baseAddr = 0x0200_0000;
        const nuint dgroupAddr = baseAddr + 0x10_0000;
        var mem = new FakeMemorySource(baseAddr, 0x30_0000);

        // 1. Empty memory returns None
        var emptyRes = GameLocator.Locate(mem);
        Check(!emptyRes.Found, "empty memory returns not found");

        // 2. Anchor alone without validators is rejected
        mem.Place(dgroupAddr + (nuint)PocketsFormat.PrimaryAnchor.DgroupOffset, PocketsFormat.PrimaryAnchor.Bytes);
        var noValRes = GameLocator.Locate(mem);
        Check(!noValRes.Found, "anchor with 0 validators rejected");

        // 3. Anchor + 1 validator (< MinValidators = 2) is rejected
        mem.Place(dgroupAddr + (nuint)PocketsFormat.Validators[0].DgroupOffset, PocketsFormat.Validators[0].Bytes);
        var oneValRes = GameLocator.Locate(mem);
        Check(!oneValRes.Found, "anchor with only 1 validator rejected");

        // 4. Anchor + all 4 validators + valid state window succeeds
        foreach (var v in PocketsFormat.Validators)
            mem.Place(dgroupAddr + (nuint)v.DgroupOffset, v.Bytes);
        mem.Place(dgroupAddr + (nuint)PocketsFormat.WindowStart, LiveStageFixture());

        var found = GameLocator.Locate(mem);
        Check(found.Found, "valid DGROUP located");
        Eq(found.DgroupAddress, dgroupAddr, "located DGROUP address matches");
        Eq(found.ValidatorsMatched, 4, "all 4 validators matched");
        Check(GameLocator.AnchorStillMatches(mem, dgroupAddr), "AnchorStillMatches true for located DGROUP");

        // 5. Decoy with 2 validators at lower address loses to full 4-validator match
        nuint decoyDgroup = baseAddr + 0x01_0000;
        mem.Place(decoyDgroup + (nuint)PocketsFormat.PrimaryAnchor.DgroupOffset, PocketsFormat.PrimaryAnchor.Bytes);
        mem.Place(decoyDgroup + (nuint)PocketsFormat.Validators[0].DgroupOffset, PocketsFormat.Validators[0].Bytes);
        mem.Place(decoyDgroup + (nuint)PocketsFormat.Validators[1].DgroupOffset, PocketsFormat.Validators[1].Bytes);
        mem.Place(decoyDgroup + (nuint)PocketsFormat.WindowStart, LiveStageFixture());

        var best = GameLocator.Locate(mem);
        Eq(best.DgroupAddress, dgroupAddr, "4-validator DGROUP beats earlier 2-validator decoy");

        // 6. Unreadable page salvage: mark one page near the anchor unreadable and verify page-by-page salvage
        mem.UnreadablePages.Add(dgroupAddr);
        var salvaged = GameLocator.Locate(mem);
        Check(salvaged.Found, "locator salvages chunk when an unrelated page in the 1 MiB chunk is unreadable");
        Eq(salvaged.DgroupAddress, dgroupAddr, "salvaged DGROUP address matches");
        mem.UnreadablePages.Clear();

        // 7. Cancellation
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

        var host = new FakePocketsHost();
        var located = new LocateResult(0x10000, LiveStageFixture(), "synthetic", 4);
        var vm = new PocketsViewModel(host, located);

        Eq(vm.Lives, 3, "initial VM lives");
        Eq(vm.Score, 1250, "initial VM score");
        Eq(vm.WeaponCharge, 12, "initial VM weapon charge");

        // Direct property edit writes to host
        vm.Lives = 7;
        Eq(vm.Lives, 7, "VM lives updated to 7");
        Eq(host.LastOffset, PocketsFormat.OffLives, "host received OffLives write");
        Eq(host.LastBytes[0], (byte)7, "host received byte 7");

        // Freeze lives + weapon charge: simulate game decrementing lives and resetting charge in LiveBuffer
        vm.FreezeLives = true;
        vm.FreezeWeaponCharge = true;
        vm.WeaponCharge = 31;

        vm.LiveBuffer[PocketsFormat.OffLives - PocketsFormat.WindowStart] = 2;
        vm.LiveBuffer[PocketsFormat.OffWeaponCharge - PocketsFormat.WindowStart] = 0;
        vm.OnPolled();

        Eq(vm.Lives, 7, "freeze restores lives to 7 after poll");
        Eq(vm.WeaponCharge, 31, "freeze restores weapon charge to 31 after poll");

        // Quick action commands
        vm.MaxEverythingCommand.Execute(null);
        Eq(vm.Lives, 9, "MaxEverything sets 9 lives");
        Eq(vm.WeaponCharge, 31, "MaxEverything sets 31 charge");
        Eq(vm.SmartBombs, 99, "MaxEverything sets 99 smart bombs");
        Eq(vm.StarsCollected, 6, "MaxEverything sets 6 stars");
    }

    private static void ShippedBinaryVerification()
    {
        Group("shipped binary verification");

        const string unpackedPath = @"C:\Temp\pockets_unpacked.bin";
        if (!File.Exists(unpackedPath))
        {
            Console.WriteLine("  (skipped: C:\\Temp\\pockets_unpacked.bin not present)");
            return;
        }

        byte[] image = File.ReadAllBytes(unpackedPath);
        Eq(image.Length, 448_242, "unpacked POCKETS.EXE length is 448,242 bytes");

        // Verify entry instruction at 0000:002D: B8 CD 5D 8E D8 8E C0 (mov ax, 0x5DCD / mov ds, ax / mov es, ax)
        Eq(image[0x002D], (byte)0xB8, "entry mov ax opcode 0xB8");
        Eq(image[0x002E], (byte)0xCD, "entry mov ax low byte 0xCD");
        Eq(image[0x002F], (byte)0x5D, "entry mov ax high byte 0x5D");
        Eq(image[0x0030], (byte)0x8E, "entry mov ds, ax opcode 0x8E");
        Eq(image[0x0031], (byte)0xD8, "entry mov ds, ax modrm 0xD8");

        int dgroupBase = PocketsFormat.UnpackedDgroupLinearOffset;
        Check(image.AsSpan(dgroupBase + PocketsFormat.PrimaryAnchor.DgroupOffset,
              PocketsFormat.PrimaryAnchor.Bytes.Length).SequenceEqual(PocketsFormat.PrimaryAnchor.Bytes),
              "primary anchor matches unpacked POCKETS.EXE at DGROUP:0x8CAB");

        foreach (var v in PocketsFormat.Validators)
        {
            Check(image.AsSpan(dgroupBase + v.DgroupOffset, v.Bytes.Length).SequenceEqual(v.Bytes),
                  $"validator '{v.Name}' matches unpacked POCKETS.EXE at DGROUP:0x{v.DgroupOffset:X4}");
        }

        // Run GameLocator over the real unpacked binary image
        var mem = new FakeMemorySource(0x0100_0000, image.Length + 0x10000);
        mem.Place(0x0100_0000, image);
        var located = GameLocator.Locate(mem);
        Check(located.Found, "GameLocator locates DGROUP inside real unpacked POCKETS.EXE image");
        Eq(located.DgroupAddress, (nuint)(0x0100_0000 + dgroupBase), "located DGROUP matches exact 0x5DCD0 offset");
        Eq(located.ValidatorsMatched, 4, "all 4 validators match in real unpacked image");
    }

    private sealed class FakePocketsHost : IPocketsHost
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
