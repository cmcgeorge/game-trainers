using System.Runtime.CompilerServices;
using System.Windows.Input;
using MagicPocketsTrainer.Game;
using MagicPocketsTrainer.Memory;

namespace MagicPocketsTrainer.ViewModels;

/// <summary>
/// View-model for the located <c>Magic Pockets</c> session.
///
/// <para>Separates editable fields (<c>_state</c>) from the read-only live mirror (<c>_live</c>)
/// refreshed by the background poll loop so typing in a text box never fights incoming timer reads.</para>
/// </summary>
public sealed class PocketsViewModel : ObservableObject
{
    private readonly IPocketsHost _host;
    private readonly byte[] _buffer;
    private readonly byte[] _liveBuffer = new byte[PocketsFormat.WindowLength];
    private readonly PocketsState _state;
    private readonly PocketsState _live;
    private bool _polled;
    private bool _writeFailed;

    /// <summary>Live address of <c>DGROUP:0000</c> in the attached process.</summary>
    public nuint DgroupAddress { get; }

    /// <summary>Description of how <c>DGROUP</c> was located.</summary>
    public string LocateMethod { get; }

    /// <summary>Number of corroborating validators matched.</summary>
    public int ValidatorsMatched { get; }

    /// <summary>Catalogue of pocket items for the combo box.</summary>
    public IReadOnlyList<PocketItemInfo> PocketItems => PowerUpBook.PocketItems;

    /// <summary>Catalogue of suit/vehicle modes for the combo box.</summary>
    public IReadOnlyList<SuitModeInfo> SuitModes => PowerUpBook.SuitModes;

    /// <summary>Builds a view-model over a successful <see cref="LocateResult"/>.</summary>
    public PocketsViewModel(IPocketsHost host, LocateResult located)
    {
        ArgumentNullException.ThrowIfNull(host);
        if (!located.Found)
            throw new ArgumentException("Locate result holds no valid state window.", nameof(located));

        _host = host;
        DgroupAddress = located.DgroupAddress;
        LocateMethod = located.Method;
        ValidatorsMatched = located.ValidatorsMatched;

        _buffer = new byte[PocketsFormat.WindowLength];
        Array.Copy(located.Window, _buffer, Math.Min(located.Window.Length, _buffer.Length));
        Array.Copy(located.Window, _liveBuffer, Math.Min(located.Window.Length, _liveBuffer.Length));

        _state = new PocketsState(_buffer, Flush);
        _live = new PocketsState(_liveBuffer);

        HealAndLivesCommand = new RelayCommand(() => Bulk(_state.HealAndTopUpLives, Pins.Lives | Pins.Health,
            $"Damage cleared, {PocketsFormat.InvulnerableTicks} invulnerability ticks granted, and lives set to {PocketsFormat.MaxLives}."));
        MaxWeaponCommand = new RelayCommand(() => Bulk(_state.MaxWeapon, Pins.Weapon,
            "Weapon charge maxed (31/31 whirlwind), fastest charge rate (delay 2, step 3), and power-up tier 3 set."));
        FillPocketsCommand = new RelayCommand(() => Bulk(_state.FillPockets, Pins.Pockets,
            "6 Gold Stars, 99 Smart Bombs, 99 Teleports, and 99 Chalices placed in pockets."));
        MaxScoreCommand = new RelayCommand(() =>
        {
            Score = PocketsFormat.MaxDisplayScore;
            _host.ReportStatus($"Score set to {PocketsFormat.MaxDisplayScore:N0}.");
        });
        MaxEverythingCommand = new RelayCommand(() => Bulk(_state.MaxEverything, Pins.All,
            "Lives, health, whirlwind charge, pocket items, and stage timer maximized."));
        ReloadCommand = new RelayCommand(() => _host.ReportStatus(
            ReloadFromGame()
                ? "Reloaded editable fields from live game memory."
                : "Nothing polled yet — wait a tick and try again."));
    }

    // --- commands ------------------------------------------------------------

    /// <summary>Clears damage, grants invulnerability ticks, and sets lives to 9.</summary>
    public ICommand HealAndLivesCommand { get; }

    /// <summary>Maxes weapon charge, charge rate/step, and power-up tier.</summary>
    public ICommand MaxWeaponCommand { get; }

    /// <summary>Fills stars, Smart Bombs, Teleports, and Chalices.</summary>
    public ICommand FillPocketsCommand { get; }

    /// <summary>Sets score to 60,000.</summary>
    public ICommand MaxScoreCommand { get; }

    /// <summary>Maximizes all player state fields at once.</summary>
    public ICommand MaxEverythingCommand { get; }

    /// <summary>Copies the live mirror back into the editable fields.</summary>
    public ICommand ReloadCommand { get; }

    // --- editable fields -----------------------------------------------------

    /// <summary>Remaining lives (<c>DGROUP:0x8C0A</c>).</summary>
    public int Lives
    {
        get => _state.Lives;
        set => Edit(PocketsFormat.OffLives, 1, value, 0, PocketsFormat.ByteCeiling,
                    () => _state.Lives, v => _state.Lives = v, () => PinLives(explicitly: true));
    }

    /// <summary>Hits/damage taken (<c>DGROUP:0x8BB3</c>).</summary>
    public int DamageTaken
    {
        get => _state.DamageTaken;
        set => Edit(PocketsFormat.OffDamageTaken, 1, value, 0, PocketsFormat.ByteCeiling,
                    () => _state.DamageTaken, v => _state.DamageTaken = v, () => PinHealth(explicitly: true));
    }

    /// <summary>Invulnerability / status timer (<c>DGROUP:0x8BA1</c>).</summary>
    public int PlayerStatus
    {
        get => _state.PlayerStatus;
        set => Edit(PocketsFormat.OffPlayerStatus, 1, value, 0, PocketsFormat.ByteCeiling,
                    () => _state.PlayerStatus, v => _state.PlayerStatus = v, null);
    }

    /// <summary>Current score (<c>DGROUP:0x8B75</c>).</summary>
    public int Score
    {
        get => _state.Score;
        set => Edit(PocketsFormat.OffScore, 2, value, 0, PocketsFormat.ScoreCeiling,
                    () => _state.Score, v => _state.Score = v, null);
    }

    /// <summary>High score (<c>DGROUP:0x8B79</c>).</summary>
    public int HighScore
    {
        get => _state.HighScore;
        set => Edit(PocketsFormat.OffHighScore, 2, value, 0, PocketsFormat.ScoreCeiling,
                    () => _state.HighScore, v => _state.HighScore = v, null);
    }

    /// <summary>Gold stars collected (<c>DGROUP:0x8BFE</c>, <c>0..6</c>).</summary>
    public int StarsCollected
    {
        get => _state.StarsCollected;
        set => Edit(PocketsFormat.OffStarsCollected, 2, value, 0, PocketsFormat.MaxStars,
                    () => _state.StarsCollected, v => _state.StarsCollected = v, null);
    }

    /// <summary>Golden chalices collected (<c>DGROUP:0x8C0D</c>).</summary>
    public int Chalices
    {
        get => _state.Chalices;
        set => Edit(PocketsFormat.OffChalices, 1, value, 0, PocketsFormat.ByteCeiling,
                    () => _state.Chalices, v => _state.Chalices = v, null);
    }

    /// <summary>Candy charge counter (<c>DGROUP:0x8BF0</c>, <c>0..100</c>).</summary>
    public int CandyCharge
    {
        get => _state.CandyCharge;
        set => Edit(PocketsFormat.OffCandyCharge, 2, value, 0, PocketsFormat.MaxCandyCharge,
                    () => _state.CandyCharge, v => _state.CandyCharge = v, null);
    }

    /// <summary>Current weapon charge (<c>DGROUP:0x8B91</c>, <c>0..31</c>).</summary>
    public int WeaponCharge
    {
        get => _state.WeaponCharge;
        set => Edit(PocketsFormat.OffWeaponCharge, 1, value, 0, PocketsFormat.MaxWeaponCharge,
                    () => _state.WeaponCharge, v => _state.WeaponCharge = v, () => PinWeapon(explicitly: true));
    }

    /// <summary>Weapon charge delay (<c>DGROUP:0x8B90</c>, <c>1..10</c>; <c>2</c> is fastest).</summary>
    public int ChargeDelay
    {
        get => _state.ChargeDelay;
        set => Edit(PocketsFormat.OffChargeDelay, 1, value, 1, 10,
                    () => _state.ChargeDelay, v => _state.ChargeDelay = v, null);
    }

    /// <summary>Weapon charge step (<c>DGROUP:0x8B93</c>, <c>1..10</c>; <c>3</c> is fastest).</summary>
    public int ChargeStep
    {
        get => _state.ChargeStep;
        set => Edit(PocketsFormat.OffChargeStep, 1, value, 1, 10,
                    () => _state.ChargeStep, v => _state.ChargeStep = v, null);
    }

    /// <summary>Toy power-up tier (<c>DGROUP:0x8BB1</c>, <c>0..3</c>).</summary>
    public int PowerUpTier
    {
        get => _state.PowerUpTier;
        set => Edit(PocketsFormat.OffPowerUpTier, 1, value, 0, PocketsFormat.MaxPowerUpTier,
                    () => _state.PowerUpTier, v => _state.PowerUpTier = v, null);
    }

    /// <summary>Held pocket special item code (<c>DGROUP:0x8C03</c>).</summary>
    public byte PocketItem
    {
        get => _state.PocketItem;
        set => Edit(PocketsFormat.OffPocketItem, 1, value, 0, PocketsFormat.ByteCeiling,
                    () => _state.PocketItem, v => _state.PocketItem = (byte)v, null);
    }

    /// <summary>Smart Bomb charges (<c>DGROUP:0x8C02</c>).</summary>
    public int SmartBombs
    {
        get => _state.SmartBombs;
        set => Edit(PocketsFormat.OffSmartBombs, 1, value, 0, PocketsFormat.ByteCeiling,
                    () => _state.SmartBombs, v => _state.SmartBombs = v,
                    () => _pinnedSmartBombs = _state.SmartBombs);
    }

    /// <summary>Teleport charges (<c>DGROUP:0x8C09</c>).</summary>
    public int TeleportCharges
    {
        get => _state.TeleportCharges;
        set => Edit(PocketsFormat.OffTeleportCharges, 1, value, 0, PocketsFormat.ByteCeiling,
                    () => _state.TeleportCharges, v => _state.TeleportCharges = v,
                    () => _pinnedTeleports = _state.TeleportCharges);
    }

    /// <summary>Active suit / vehicle transformation byte (<c>DGROUP:0x8B98</c>).</summary>
    public byte SuitState
    {
        get => _state.SuitState;
        set => Edit(PocketsFormat.OffSuitState, 1, value, 0, PocketsFormat.ByteCeiling,
                    () => _state.SuitState, v => _state.SuitState = (byte)v, null);
    }

    /// <summary>Current world (<c>DGROUP:0x8B89</c>, <c>0..4</c>).</summary>
    public int World
    {
        get => _state.World;
        set => Edit(PocketsFormat.OffWorld, 2, value, 0, 4,
                    () => _state.World, v => _state.World = v, null);
    }

    /// <summary>Current stage/section (<c>DGROUP:0x8B8B</c>, <c>1..9</c>).</summary>
    public int Stage
    {
        get => _state.Stage;
        set => Edit(PocketsFormat.OffStage, 2, value, 1, 9,
                    () => _state.Stage, v => _state.Stage = v, null);
    }

    /// <summary>Stage timer minutes (<c>DGROUP:0x8BAE</c>, <c>0..59</c>).</summary>
    public int TimerMinutes
    {
        get => _state.TimerMinutes;
        set => Edit(PocketsFormat.OffTimerMinutes, 1, value, 0, 59,
                    () => _state.TimerMinutes, v => _state.TimerMinutes = v, () => PinTimer(explicitly: true));
    }

    /// <summary>Stage timer seconds (<c>DGROUP:0x8BAD</c>, <c>0..59</c>).</summary>
    public int TimerSeconds
    {
        get => _state.TimerSeconds;
        set => Edit(PocketsFormat.OffTimerSeconds, 1, value, 0, 59,
                    () => _state.TimerSeconds, v => _state.TimerSeconds = v, () => PinTimer(explicitly: true));
    }

    // --- freeze toggles ------------------------------------------------------

    private bool _freezeLives;
    private bool _freezeHealth;
    private bool _freezeWeaponCharge;
    private bool _freezePockets;
    private bool _freezeTimer;

    private int _pinnedLives;
    private int _pinnedDamage;
    private int _pinnedWeaponCharge;
    private int _pinnedSmartBombs;
    private int _pinnedTeleports;
    private int _pinnedTimerSeconds;

    /// <summary>Pins remaining lives on every poll tick.</summary>
    public bool FreezeLives
    {
        get => _freezeLives;
        set { if (SetField(ref _freezeLives, value) && value) PinLives(); }
    }

    /// <summary>Pins damage taken at 0 and refreshes invulnerability timer on every poll tick.</summary>
    public bool FreezeHealth
    {
        get => _freezeHealth;
        set { if (SetField(ref _freezeHealth, value) && value) PinHealth(); }
    }

    /// <summary>Pins weapon charge at maximum whirlwind (31) on every poll tick.</summary>
    public bool FreezeWeaponCharge
    {
        get => _freezeWeaponCharge;
        set { if (SetField(ref _freezeWeaponCharge, value) && value) PinWeapon(); }
    }

    /// <summary>Pins Smart Bomb and Teleport charges on every poll tick.</summary>
    public bool FreezePockets
    {
        get => _freezePockets;
        set { if (SetField(ref _freezePockets, value) && value) PinPockets(); }
    }

    /// <summary>Pins the stage countdown timer on every poll tick.</summary>
    public bool FreezeTimer
    {
        get => _freezeTimer;
        set { if (SetField(ref _freezeTimer, value) && value) PinTimer(); }
    }

    private void PinLives(bool explicitly = false)
    {
        int current = explicitly ? _state.Lives : _state.Lives;
        _pinnedLives = Math.Max(1, current);
    }

    private void PinHealth(bool explicitly = false)
    {
        _pinnedDamage = explicitly ? _state.DamageTaken : 0;
    }

    private void PinWeapon(bool explicitly = false)
    {
        int current = _state.WeaponCharge;
        _pinnedWeaponCharge = current > 0 ? current : PocketsFormat.MaxWeaponCharge;
    }

    private void PinPockets(bool explicitly = false)
    {
        _pinnedSmartBombs = Math.Max(1, _state.SmartBombs);
        _pinnedTeleports = Math.Max(1, _state.TeleportCharges);
    }

    private void PinTimer(bool explicitly = false)
    {
        int secs = _state.TotalTimerSeconds;
        _pinnedTimerSeconds = secs > 0 ? secs : 5 * 60;
    }

    // --- live mirror ---------------------------------------------------------

    /// <summary>Buffer refreshed by the poll loop.</summary>
    public byte[] LiveBuffer => _liveBuffer;

    /// <summary>One-line summary of player condition and score.</summary>
    public string LiveStatusLine =>
        $"Lives {_live.Lives}   Damage {_live.DamageTaken}   Invuln {_live.PlayerStatus}   " +
        $"Score {_live.Score:N0} (High {_live.HighScore:N0})   Stars {_live.StarsCollected}/{PocketsFormat.MaxStars}   Chalices {_live.Chalices}";

    /// <summary>One-line summary of weapon charge, pocket gadgets, and suit state.</summary>
    public string LiveEquipmentLine =>
        $"Charge {_live.WeaponCharge}/{PocketsFormat.MaxWeaponCharge} (Delay {_live.ChargeDelay}, Step {_live.ChargeStep}, Tier {_live.PowerUpTier})   " +
        $"Pocket: {_live.PocketItemName}   Bombs {_live.SmartBombs}   Teleports {_live.TeleportCharges}   Suit: {_live.SuitStateName}";

    /// <summary>One-line summary of world, stage, timer, and control mode.</summary>
    public string LiveStageLine =>
        $"{_live.WorldName} — Stage {_live.Stage}   Timer {_live.TimerMinutes:D2}:{_live.TimerSeconds:D2}   " +
        (_live.ControlMode == 0xFF ? "Player Control" : "Attract / Demo Mode") +
        (_live.IsPaused ? " [PAUSED]" : string.Empty);

    /// <summary>Called by the poll loop after refreshing <see cref="LiveBuffer"/>.</summary>
    public void OnPolled()
    {
        _polled = true;
        ApplyFreezes();
        OnPropertyChanged(nameof(LiveStatusLine));
        OnPropertyChanged(nameof(LiveEquipmentLine));
        OnPropertyChanged(nameof(LiveStageLine));
    }

    // --- plumbing ------------------------------------------------------------

    [Flags]
    private enum Pins
    {
        None = 0,
        Lives = 1,
        Health = 2,
        Weapon = 4,
        Pockets = 8,
        Timer = 16,
        All = Lives | Health | Weapon | Pockets | Timer,
    }

    private void Flush(int dgroupOffset, int length)
    {
        int i = dgroupOffset - PocketsFormat.WindowStart;
        var bytes = new byte[length];
        Array.Copy(_buffer, i, bytes, 0, length);
        if (_host.WriteBytes(dgroupOffset, bytes))
        {
            _writeFailed = false;
            return;
        }

        if (_writeFailed) return;
        _writeFailed = true;
        _host.ReportStatus($"Write to DGROUP:0x{dgroupOffset:X4} failed — is the game still running?");
    }

    private void SyncFromLive(int dgroupOffset, int length)
    {
        int i = dgroupOffset - PocketsFormat.WindowStart;
        Array.Copy(_liveBuffer, i, _buffer, i, length);
    }

    private void Edit(int dgroupOffset, int length, int requested, int min, int max,
                      Func<int> read, Action<int> apply, Action? repin,
                      [CallerMemberName] string? name = null)
    {
        SyncFromLive(dgroupOffset, length);

        int clamped = Math.Clamp(requested, min, max);
        bool moved = clamped != read();
        if (moved) apply(clamped);

        repin?.Invoke();

        if (moved || clamped != requested)
            OnPropertyChanged(name);
    }

    private void Bulk(Action action, Pins pins, string message)
    {
        ReloadFromGame();
        action();
        if ((pins & Pins.Lives) != 0) PinLives(explicitly: true);
        if ((pins & Pins.Health) != 0) PinHealth(explicitly: true);
        if ((pins & Pins.Weapon) != 0) PinWeapon(explicitly: true);
        if ((pins & Pins.Pockets) != 0) PinPockets(explicitly: true);
        if ((pins & Pins.Timer) != 0) PinTimer(explicitly: true);
        RefreshAll();
        _host.ReportStatus(message);
    }

    /// <summary>Copies the live buffer into the editable buffer.</summary>
    public bool ReloadFromGame()
    {
        if (!_polled) return false;
        Array.Copy(_liveBuffer, _buffer, _buffer.Length);
        RefreshAll();
        return true;
    }

    private void ApplyFreezes()
    {
        if (_freezeLives && _live.Lives != _pinnedLives)
            Restore(PocketsFormat.OffLives, 1, () =>
            {
                _state.Lives = _pinnedLives;
                _live.Lives = _pinnedLives;
                OnPropertyChanged(nameof(Lives));
            });

        if (_freezeHealth)
        {
            if (_live.DamageTaken != _pinnedDamage)
                Restore(PocketsFormat.OffDamageTaken, 1, () =>
                {
                    _state.DamageTaken = _pinnedDamage;
                    _live.DamageTaken = _pinnedDamage;
                    OnPropertyChanged(nameof(DamageTaken));
                });
            if (_live.PlayerStatus < 0x20)
                Restore(PocketsFormat.OffPlayerStatus, 1, () =>
                {
                    _state.PlayerStatus = PocketsFormat.InvulnerableTicks;
                    _live.PlayerStatus = PocketsFormat.InvulnerableTicks;
                    OnPropertyChanged(nameof(PlayerStatus));
                });
        }

        if (_freezeWeaponCharge && _live.WeaponCharge != _pinnedWeaponCharge)
            Restore(PocketsFormat.OffWeaponCharge, 1, () =>
            {
                _state.WeaponCharge = _pinnedWeaponCharge;
                _live.WeaponCharge = _pinnedWeaponCharge;
                OnPropertyChanged(nameof(WeaponCharge));
            });

        if (_freezePockets)
        {
            if (_live.SmartBombs != _pinnedSmartBombs)
                Restore(PocketsFormat.OffSmartBombs, 1, () =>
                {
                    _state.SmartBombs = _pinnedSmartBombs;
                    _live.SmartBombs = _pinnedSmartBombs;
                    OnPropertyChanged(nameof(SmartBombs));
                });
            if (_live.TeleportCharges != _pinnedTeleports)
                Restore(PocketsFormat.OffTeleportCharges, 1, () =>
                {
                    _state.TeleportCharges = _pinnedTeleports;
                    _live.TeleportCharges = _pinnedTeleports;
                    OnPropertyChanged(nameof(TeleportCharges));
                });
        }

        if (_freezeTimer && _live.TotalTimerSeconds != _pinnedTimerSeconds)
            Restore(PocketsFormat.OffTimerSeconds, 2, () =>
            {
                _state.TotalTimerSeconds = _pinnedTimerSeconds;
                _live.TotalTimerSeconds = _pinnedTimerSeconds;
                OnPropertyChanged(nameof(TimerMinutes));
                OnPropertyChanged(nameof(TimerSeconds));
            });
    }

    private void Restore(int dgroupOffset, int length, Action apply)
    {
        SyncFromLive(dgroupOffset, length);
        apply();
    }

    private void RefreshAll()
    {
        OnPropertyChanged(nameof(Lives));
        OnPropertyChanged(nameof(DamageTaken));
        OnPropertyChanged(nameof(PlayerStatus));
        OnPropertyChanged(nameof(Score));
        OnPropertyChanged(nameof(HighScore));
        OnPropertyChanged(nameof(StarsCollected));
        OnPropertyChanged(nameof(Chalices));
        OnPropertyChanged(nameof(CandyCharge));
        OnPropertyChanged(nameof(WeaponCharge));
        OnPropertyChanged(nameof(ChargeDelay));
        OnPropertyChanged(nameof(ChargeStep));
        OnPropertyChanged(nameof(PowerUpTier));
        OnPropertyChanged(nameof(PocketItem));
        OnPropertyChanged(nameof(SmartBombs));
        OnPropertyChanged(nameof(TeleportCharges));
        OnPropertyChanged(nameof(SuitState));
        OnPropertyChanged(nameof(World));
        OnPropertyChanged(nameof(Stage));
        OnPropertyChanged(nameof(TimerMinutes));
        OnPropertyChanged(nameof(TimerSeconds));
    }
}
