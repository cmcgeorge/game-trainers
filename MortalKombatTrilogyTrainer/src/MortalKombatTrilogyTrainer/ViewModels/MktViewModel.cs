using System.Windows.Input;
using MortalKombatTrilogyTrainer.Game;
using MortalKombatTrilogyTrainer.Memory;

namespace MortalKombatTrilogyTrainer.ViewModels;

/// <summary>
/// View-model for the located <c>Mortal Kombat Trilogy</c> (<c>MKTRILW.EXE</c>) session.
///
/// <para>Separates editable fields (<c>_state</c>) from the read-only live mirror (<c>_live</c>)
/// refreshed by the background poll loop so typing in a text box never fights incoming timer reads.</para>
/// </summary>
public sealed class MktViewModel : ObservableObject
{
    private readonly IMktHost _host;
    private readonly byte[] _buffer;
    private readonly byte[] _liveBuffer = new byte[MktFormat.WindowLength];
    private readonly MktState _state;
    private readonly MktState _live;
    private bool _polled;
    private bool _writeFailed;

    /// <summary>Live address of <c>DGROUP:0000</c> in the attached process (normally <c>0x00530000</c>).</summary>
    public nuint DgroupAddress { get; }

    /// <summary>Description of how <c>DGROUP</c> was located.</summary>
    public string LocateMethod { get; }

    /// <summary>Number of corroborating validators matched.</summary>
    public int ValidatorsMatched { get; }

    /// <summary>Selectable character options (<c>0..36</c>) for Player 1 and Player 2 combo boxes.</summary>
    public IReadOnlyList<CharacterInfo> CharacterOptions => CharacterBook.All;

    /// <summary>Selectable Kombat Zone / stage options (<c>0..29</c>).</summary>
    public IReadOnlyList<StageInfo> StageOptions => StageBook.All;

    /// <summary>Selectable arcade difficulty options (<c>0..4</c>).</summary>
    public IReadOnlyList<OptionChoice> DifficultyOptions => GameFacts.DifficultyChoices;

    /// <summary>Selectable combo mode options (<c>0..2</c>).</summary>
    public IReadOnlyList<OptionChoice> ComboOptions => GameFacts.ComboChoices;

    /// <summary>Underlying live buffer filled by the poll timer.</summary>
    public byte[] LiveBuffer => _liveBuffer;

    /// <summary>Builds a view-model over a successful <see cref="LocateResult"/>.</summary>
    public MktViewModel(IMktHost host, LocateResult located)
    {
        ArgumentNullException.ThrowIfNull(host);
        if (!located.Found)
            throw new ArgumentException("Locate result holds no valid state window.", nameof(located));

        _host = host;
        DgroupAddress = located.DgroupAddress;
        LocateMethod = located.Method;
        ValidatorsMatched = located.ValidatorsMatched;

        _buffer = new byte[MktFormat.WindowLength];
        Array.Copy(located.Window, _buffer, Math.Min(located.Window.Length, _buffer.Length));
        Array.Copy(located.Window, _liveBuffer, Math.Min(located.Window.Length, _liveBuffer.Length));

        _state = new MktState(_buffer, Flush);
        _live = new MktState(_liveBuffer);

        HealP1Command = new RelayCommand(() => Bulk(_state.MaxPlayer1, Pins.P1Health | Pins.P1Turbo | Pins.P1Aggressor,
            "Player 1 restored to 166/166 Health, 48/48 Turbo, and 204/204 Aggressor."));
        HealP2Command = new RelayCommand(() => Bulk(_state.MaxPlayer2, Pins.P2Health | Pins.P2Turbo | Pins.P2Aggressor,
            "Player 2 restored to 166/166 Health, 48/48 Turbo, and 204/204 Aggressor."));
        WeakenP2Command = new RelayCommand(() =>
        {
            SyncFromLive(MktFormat.OffP2Health, 4);
            SyncFromLive(MktFormat.OffP2Aggressor, 2);
            _state.WeakenPlayer2ForOneHitKo();
            RefreshAll();
            _host.ReportStatus("Player 2 reduced to 1 HP (One-Hit KO ready) with 0 Turbo and 0 Aggressor.");
        });
        WeakenP1Command = new RelayCommand(() =>
        {
            SyncFromLive(MktFormat.OffP1Health, 4);
            SyncFromLive(MktFormat.OffP1Aggressor, 2);
            _state.WeakenPlayer1ForOneHitKo();
            RefreshAll();
            _host.ReportStatus("Player 1 reduced to 1 HP with 0 Turbo and 0 Aggressor.");
        });
        MaxTimerCommand = new RelayCommand(() =>
        {
            ClockSeconds = 99;
            _host.ReportStatus("Round clock set to 99 seconds.");
        });
        EnableAllCheatsCommand = new RelayCommand(() =>
        {
            _state.EnableAllSecretCheats();
            RefreshAll();
            _host.ReportStatus("Enabled 1-Button Fatalities, Instant Aggressor, Normal Boss Damage, Health Recovery, Level Select, Free Play, and 99 Credits.");
        });
        MaxEverythingP1Command = new RelayCommand(() =>
        {
            Bulk(_state.MaxEverythingForP1Victory, Pins.P1Health | Pins.P1Turbo | Pins.P1Aggressor | Pins.Timer,
                "Player 1 maxed (166 HP, 48 Turbo, 204 Aggressor), Player 2 weakened to 1 HP, Timer 99s, and all Secret Konfigure cheats enabled.");
        });
        ReloadCommand = new RelayCommand(() => _host.ReportStatus(
            ReloadFromGame()
                ? "Reloaded editable fields from live game memory."
                : "Nothing polled yet — wait a tick and try again."));
    }

    // --- Commands ------------------------------------------------------------

    /// <summary>Restores Player 1 to 166 HP, 48 Turbo, and 204 Aggressor.</summary>
    public ICommand HealP1Command { get; }

    /// <summary>Restores Player 2 to 166 HP, 48 Turbo, and 204 Aggressor.</summary>
    public ICommand HealP2Command { get; }

    /// <summary>Drops Player 2 to 1 HP and 0 Turbo/Aggressor for a 1-hit victory.</summary>
    public ICommand WeakenP2Command { get; }

    /// <summary>Drops Player 1 to 1 HP and 0 Turbo/Aggressor.</summary>
    public ICommand WeakenP1Command { get; }

    /// <summary>Sets the round clock to 99 seconds.</summary>
    public ICommand MaxTimerCommand { get; }

    /// <summary>Enables all Secret Konfigure cheats and Free Play + 99 Credits.</summary>
    public ICommand EnableAllCheatsCommand { get; }

    /// <summary>Maximizes Player 1, weakens Player 2 to 1 HP, sets timer to 99, and enables all Secret Konfigure cheats.</summary>
    public ICommand MaxEverythingP1Command { get; }

    /// <summary>Copies the live mirror back into the editable fields.</summary>
    public ICommand ReloadCommand { get; }

    // --- Editable fields: Player 1 & Player 2 --------------------------------

    /// <summary>Player 1 health (<c>DGROUP:0x2424E</c>, <c>0..166</c>).</summary>
    public int P1Health
    {
        get => _state.P1Health;
        set => Edit(MktFormat.OffP1Health, 2, value, 0, MktFormat.MaxHealth,
                    () => _state.P1Health, v => _state.P1Health = v, () => PinP1Health(explicitly: true));
    }

    /// <summary>Player 1 run / turbo stamina meter (<c>DGROUP:0x24250</c>, <c>0..48</c>).</summary>
    public int P1Turbo
    {
        get => _state.P1Turbo;
        set => Edit(MktFormat.OffP1Turbo, 2, value, 0, MktFormat.MaxTurbo,
                    () => _state.P1Turbo, v => _state.P1Turbo = v, () => PinP1Turbo(explicitly: true));
    }

    /// <summary>Player 1 Aggressor meter (<c>DGROUP:0x2475A</c>, <c>0..204</c>).</summary>
    public int P1Aggressor
    {
        get => _state.P1Aggressor;
        set => Edit(MktFormat.OffP1Aggressor, 2, value, 0, MktFormat.MaxAggressor,
                    () => _state.P1Aggressor, v => _state.P1Aggressor = v, () => PinP1Aggressor(explicitly: true));
    }

    /// <summary>Player 1 character ID (<c>DGROUP:0x24248</c>, <c>0..36</c>).</summary>
    public short P1CharacterId
    {
        get => _state.P1CharacterId;
        set
        {
            Edit(MktFormat.OffP1CharacterId, 2, value, 0, MktFormat.MaxCharacterId,
                 () => _state.P1CharacterId, v => _state.P1CharacterId = (short)v);
            OnPropertyChanged(nameof(P1CharacterName));
        }
    }

    /// <summary>Player 1 round wins (<c>DGROUP:0x24230</c>, <c>0..2</c>).</summary>
    public int P1RoundWins
    {
        get => _state.P1RoundWins;
        set => Edit(MktFormat.OffP1RoundWins, 2, value, 0, MktFormat.MaxRoundWins,
                    () => _state.P1RoundWins, v => _state.P1RoundWins = v);
    }

    /// <summary>Player 1 win streak (<c>DGROUP:0x24254</c>, <c>0..999</c>).</summary>
    public int P1WinStreak
    {
        get => _state.P1WinStreak;
        set => Edit(MktFormat.OffP1WinStreak, 2, value, 0, 999,
                    () => _state.P1WinStreak, v => _state.P1WinStreak = v);
    }

    /// <summary>Player 2 health (<c>DGROUP:0x243C6</c>, <c>0..166</c>).</summary>
    public int P2Health
    {
        get => _state.P2Health;
        set => Edit(MktFormat.OffP2Health, 2, value, 0, MktFormat.MaxHealth,
                    () => _state.P2Health, v => _state.P2Health = v, () => PinP2Health(explicitly: true));
    }

    /// <summary>Player 2 run / turbo stamina meter (<c>DGROUP:0x243C8</c>, <c>0..48</c>).</summary>
    public int P2Turbo
    {
        get => _state.P2Turbo;
        set => Edit(MktFormat.OffP2Turbo, 2, value, 0, MktFormat.MaxTurbo,
                    () => _state.P2Turbo, v => _state.P2Turbo = v, () => PinP2Turbo(explicitly: true));
    }

    /// <summary>Player 2 Aggressor meter (<c>DGROUP:0x2475C</c>, <c>0..204</c>).</summary>
    public int P2Aggressor
    {
        get => _state.P2Aggressor;
        set => Edit(MktFormat.OffP2Aggressor, 2, value, 0, MktFormat.MaxAggressor,
                    () => _state.P2Aggressor, v => _state.P2Aggressor = v, () => PinP2Aggressor(explicitly: true));
    }

    /// <summary>Player 2 character ID (<c>DGROUP:0x243C0</c>, <c>0..36</c>).</summary>
    public short P2CharacterId
    {
        get => _state.P2CharacterId;
        set
        {
            Edit(MktFormat.OffP2CharacterId, 2, value, 0, MktFormat.MaxCharacterId,
                 () => _state.P2CharacterId, v => _state.P2CharacterId = (short)v);
            OnPropertyChanged(nameof(P2CharacterName));
        }
    }

    /// <summary>Player 2 round wins (<c>DGROUP:0x24232</c>, <c>0..2</c>).</summary>
    public int P2RoundWins
    {
        get => _state.P2RoundWins;
        set => Edit(MktFormat.OffP2RoundWins, 2, value, 0, MktFormat.MaxRoundWins,
                    () => _state.P2RoundWins, v => _state.P2RoundWins = v);
    }

    /// <summary>Player 2 win streak (<c>DGROUP:0x243CC</c>, <c>0..999</c>).</summary>
    public int P2WinStreak
    {
        get => _state.P2WinStreak;
        set => Edit(MktFormat.OffP2WinStreak, 2, value, 0, 999,
                    () => _state.P2WinStreak, v => _state.P2WinStreak = v);
    }

    // --- Editable fields: Round Clock, Stage & Credits -----------------------

    /// <summary>Combined round timer in seconds (<c>0..99</c>, <c>DGROUP:0x23F64..0x23F67</c>).</summary>
    public int ClockSeconds
    {
        get => _state.ClockSeconds;
        set => Edit(MktFormat.OffClockTens, 4, value, 0, 99,
                    () => _state.ClockSeconds, v => _state.ClockSeconds = v, () => PinTimer(explicitly: true));
    }

    /// <summary>Current Kombat Zone / stage ID (<c>DGROUP:0x24550</c>, <c>0..29</c>).</summary>
    public short CurrentStage
    {
        get => _state.CurrentStage;
        set
        {
            Edit(MktFormat.OffCurrentStage, 2, value, 0, MktFormat.MaxStageId,
                 () => _state.CurrentStage, v => _state.CurrentStage = (short)v);
            OnPropertyChanged(nameof(CurrentStageName));
        }
    }

    /// <summary>Remaining arcade continues / credits (<c>DGROUP:0x24754</c>, <c>0..99</c>).</summary>
    public int Credits
    {
        get => _state.Credits;
        set => Edit(MktFormat.OffCredits, 2, value, 0, 99,
                    () => _state.Credits, v => _state.Credits = v);
    }

    /// <summary>Free Play / unlimited continues (<c>DGROUP:0x24758</c>).</summary>
    public bool FreePlay
    {
        get => _state.FreePlay;
        set => EditBool(MktFormat.OffFreePlay, value, () => _state.FreePlay, v => _state.FreePlay = v);
    }

    // --- Editable fields: Game Konfigure (8 options) -------------------------

    /// <summary>Arcade difficulty (<c>DGROUP:0x24554</c>, <c>0..4</c>).</summary>
    public short Difficulty
    {
        get => _state.Difficulty;
        set => Edit(MktFormat.OffDifficultyActive, 4, value, 0, MktFormat.MaxDifficulty,
                    () => _state.Difficulty, v => _state.Difficulty = (short)v);
    }

    /// <summary>Blood Enabled (<c>DGROUP:0x2453E</c>; <c>0</c> = ON, <c>1</c> = OFF).</summary>
    public bool BloodEnabled
    {
        get => _state.BloodEnabled;
        set => EditBool(MktFormat.OffNoBlood, value, () => _state.BloodEnabled, v => _state.BloodEnabled = v);
    }

    /// <summary>Match Timer Enabled (<c>DGROUP:0x2473A</c>).</summary>
    public bool TimerEnabled
    {
        get => _state.TimerEnabled;
        set => EditBool(MktFormat.OffTimerEnabled, value, () => _state.TimerEnabled, v => _state.TimerEnabled = v);
    }

    /// <summary>Aggressor Mode Enabled (<c>DGROUP:0x2473C</c>).</summary>
    public bool AggressorEnabled
    {
        get => _state.AggressorEnabled;
        set => EditBool(MktFormat.OffAggressorEnabled, value, () => _state.AggressorEnabled, v => _state.AggressorEnabled = v);
    }

    /// <summary>Player 1 Combos setting (<c>DGROUP:0x2473E</c>, <c>0..2</c>).</summary>
    public short CombosP1
    {
        get => _state.CombosP1;
        set => Edit(MktFormat.OffCombosP1, 2, value, 0, MktFormat.MaxComboMode,
                    () => _state.CombosP1, v => _state.CombosP1 = (short)v);
    }

    /// <summary>Player 2 Combos setting (<c>DGROUP:0x24740</c>, <c>0..2</c>).</summary>
    public short CombosP2
    {
        get => _state.CombosP2;
        set => Edit(MktFormat.OffCombosP2, 2, value, 0, MktFormat.MaxComboMode,
                    () => _state.CombosP2, v => _state.CombosP2 = (short)v);
    }

    /// <summary>Versus Screen Enabled (<c>DGROUP:0x2474E</c>).</summary>
    public bool VersusScreenEnabled
    {
        get => _state.VersusScreenEnabled;
        set => EditBool(MktFormat.OffVersusScreen, value, () => _state.VersusScreenEnabled, v => _state.VersusScreenEnabled = v);
    }

    /// <summary>Buy-In Screen Enabled (<c>DGROUP:0x24750</c>).</summary>
    public bool BuyInScreenEnabled
    {
        get => _state.BuyInScreenEnabled;
        set => EditBool(MktFormat.OffBuyInScreen, value, () => _state.BuyInScreenEnabled, v => _state.BuyInScreenEnabled = v);
    }

    // --- Editable fields: Secret Konfigure Cheats ----------------------------

    /// <summary>1-Button Fatalities cheat (<c>DGROUP:0x24718</c>).</summary>
    public bool OneButtonFatalities
    {
        get => _state.OneButtonFatalities;
        set => EditBool(MktFormat.OffOneButtonFatalities, value, () => _state.OneButtonFatalities, v => _state.OneButtonFatalities = v);
    }

    /// <summary>Instant Aggressor cheat (<c>DGROUP:0x24746</c>).</summary>
    public bool InstantAggressor
    {
        get => _state.InstantAggressor;
        set => EditBool(MktFormat.OffInstantAggressor, value, () => _state.InstantAggressor, v => _state.InstantAggressor = v);
    }

    /// <summary>Normal Boss Damage cheat (<c>DGROUP:0x24744</c>).</summary>
    public bool NormalBossDamage
    {
        get => _state.NormalBossDamage;
        set => EditBool(MktFormat.OffNormalBossDamage, value, () => _state.NormalBossDamage, v => _state.NormalBossDamage = v);
    }

    /// <summary>Low Damage cheat (<c>DGROUP:0x24748</c>).</summary>
    public bool LowDamage
    {
        get => _state.LowDamage;
        set => EditBool(MktFormat.OffLowDamage, value, () => _state.LowDamage, v => _state.LowDamage = v);
    }

    /// <summary>Health Recovery cheat (<c>DGROUP:0x2474A</c>).</summary>
    public bool HealthRecovery
    {
        get => _state.HealthRecovery;
        set => EditBool(MktFormat.OffHealthRecovery, value, () => _state.HealthRecovery, v => _state.HealthRecovery = v);
    }

    /// <summary>Kombat Zone / Stage Select prompt cheat (<c>DGROUP:0x2474C</c>).</summary>
    public bool LevelSelectEnabled
    {
        get => _state.LevelSelectEnabled;
        set => EditBool(MktFormat.OffLevelSelect, value, () => _state.LevelSelectEnabled, v => _state.LevelSelectEnabled = v);
    }

    // --- Live read-only mirror -----------------------------------------------

    public int LiveP1Health => _live.P1Health;
    public int LiveP1Turbo => _live.P1Turbo;
    public int LiveP1Aggressor => _live.P1Aggressor;
    public short LiveP1CharacterId => _live.P1CharacterId;
    public string LiveP1CharacterName => CharacterBook.FindById(_live.P1CharacterId)?.DisplayName ?? $"ID {_live.P1CharacterId}";
    public int LiveP1RoundWins => _live.P1RoundWins;
    public int LiveP1WinStreak => _live.P1WinStreak;

    public int LiveP2Health => _live.P2Health;
    public int LiveP2Turbo => _live.P2Turbo;
    public int LiveP2Aggressor => _live.P2Aggressor;
    public short LiveP2CharacterId => _live.P2CharacterId;
    public string LiveP2CharacterName => CharacterBook.FindById(_live.P2CharacterId)?.DisplayName ?? $"ID {_live.P2CharacterId}";
    public int LiveP2RoundWins => _live.P2RoundWins;
    public int LiveP2WinStreak => _live.P2WinStreak;

    public int LiveClockSeconds => _live.ClockSeconds;
    public short LiveCurrentStage => _live.CurrentStage;
    public string LiveCurrentStageName => StageBook.FindById(_live.CurrentStage)?.DisplayName ?? $"Stage {_live.CurrentStage}";

    public string P1CharacterName => CharacterBook.FindById(_state.P1CharacterId)?.DisplayName ?? $"ID {_state.P1CharacterId}";
    public string P2CharacterName => CharacterBook.FindById(_state.P2CharacterId)?.DisplayName ?? $"ID {_state.P2CharacterId}";
    public string CurrentStageName => StageBook.FindById(_state.CurrentStage)?.DisplayName ?? $"Stage {_state.CurrentStage}";

    public string LiveSummary =>
        $"P1: {LiveP1CharacterName} (HP {LiveP1Health}/{MktFormat.MaxHealth}, Turbo {LiveP1Turbo}/{MktFormat.MaxTurbo}, Agg {LiveP1Aggressor}/{MktFormat.MaxAggressor}, Wins {LiveP1RoundWins})  |  " +
        $"P2: {LiveP2CharacterName} (HP {LiveP2Health}/{MktFormat.MaxHealth}, Turbo {LiveP2Turbo}/{MktFormat.MaxTurbo}, Agg {LiveP2Aggressor}/{MktFormat.MaxAggressor}, Wins {LiveP2RoundWins})  |  " +
        $"Timer: {LiveClockSeconds:D2}s  |  Zone: {LiveCurrentStageName}";

    // --- Freezes -------------------------------------------------------------

    private bool _freezeP1Health;
    private int _pinnedP1Health = MktFormat.MaxHealth;

    /// <summary>When enabled, pins Player 1 Health on each poll tick.</summary>
    public bool FreezeP1Health
    {
        get => _freezeP1Health;
        set
        {
            if (!SetField(ref _freezeP1Health, value)) return;
            if (value)
            {
                PinP1Health(explicitly: false);
                ReassertP1Health();
            }
        }
    }

    private bool _freezeP1Turbo;
    private int _pinnedP1Turbo = MktFormat.MaxTurbo;

    /// <summary>When enabled, pins Player 1 Run/Turbo stamina on each poll tick.</summary>
    public bool FreezeP1Turbo
    {
        get => _freezeP1Turbo;
        set
        {
            if (!SetField(ref _freezeP1Turbo, value)) return;
            if (value)
            {
                PinP1Turbo(explicitly: false);
                ReassertP1Turbo();
            }
        }
    }

    private bool _freezeP1Aggressor;
    private int _pinnedP1Aggressor = MktFormat.MaxAggressor;

    /// <summary>When enabled, pins Player 1 Aggressor meter on each poll tick.</summary>
    public bool FreezeP1Aggressor
    {
        get => _freezeP1Aggressor;
        set
        {
            if (!SetField(ref _freezeP1Aggressor, value)) return;
            if (value)
            {
                PinP1Aggressor(explicitly: false);
                ReassertP1Aggressor();
            }
        }
    }

    private bool _freezeP2Health;
    private int _pinnedP2Health = MktFormat.MaxHealth;

    /// <summary>When enabled, pins Player 2 Health on each poll tick.</summary>
    public bool FreezeP2Health
    {
        get => _freezeP2Health;
        set
        {
            if (!SetField(ref _freezeP2Health, value)) return;
            if (value)
            {
                PinP2Health(explicitly: false);
                ReassertP2Health();
            }
        }
    }

    private bool _freezeP2Turbo;
    private int _pinnedP2Turbo = MktFormat.MaxTurbo;

    /// <summary>When enabled, pins Player 2 Run/Turbo stamina on each poll tick.</summary>
    public bool FreezeP2Turbo
    {
        get => _freezeP2Turbo;
        set
        {
            if (!SetField(ref _freezeP2Turbo, value)) return;
            if (value)
            {
                PinP2Turbo(explicitly: false);
                ReassertP2Turbo();
            }
        }
    }

    private bool _freezeP2Aggressor;
    private int _pinnedP2Aggressor = MktFormat.MaxAggressor;

    /// <summary>When enabled, pins Player 2 Aggressor meter on each poll tick.</summary>
    public bool FreezeP2Aggressor
    {
        get => _freezeP2Aggressor;
        set
        {
            if (!SetField(ref _freezeP2Aggressor, value)) return;
            if (value)
            {
                PinP2Aggressor(explicitly: false);
                ReassertP2Aggressor();
            }
        }
    }

    private bool _freezeP2OneHitKo;

    /// <summary>When enabled, continuously clamps Player 2's health to at most 1 HP so any strike wins the round.</summary>
    public bool FreezeP2OneHitKo
    {
        get => _freezeP2OneHitKo;
        set
        {
            if (!SetField(ref _freezeP2OneHitKo, value)) return;
            if (value)
            {
                ReassertP2OneHitKo();
            }
        }
    }

    private bool _freezeTimer;
    private int _pinnedTimer = 99;

    /// <summary>When enabled, pins the round timer to <c>_pinnedTimer</c> (default 99s) on each poll tick.</summary>
    public bool FreezeTimer
    {
        get => _freezeTimer;
        set
        {
            if (!SetField(ref _freezeTimer, value)) return;
            if (value)
            {
                PinTimer(explicitly: false);
                ReassertTimer();
            }
        }
    }

    private void PinP1Health(bool explicitly) =>
        _pinnedP1Health = explicitly || _state.P1Health > 0 ? _state.P1Health : MktFormat.MaxHealth;

    private void PinP1Turbo(bool explicitly) =>
        _pinnedP1Turbo = explicitly || _state.P1Turbo > 0 ? _state.P1Turbo : MktFormat.MaxTurbo;

    private void PinP1Aggressor(bool explicitly) =>
        _pinnedP1Aggressor = explicitly || _state.P1Aggressor > 0 ? _state.P1Aggressor : MktFormat.MaxAggressor;

    private void PinP2Health(bool explicitly) =>
        _pinnedP2Health = explicitly || _state.P2Health > 0 ? _state.P2Health : MktFormat.MaxHealth;

    private void PinP2Turbo(bool explicitly) =>
        _pinnedP2Turbo = explicitly || _state.P2Turbo > 0 ? _state.P2Turbo : MktFormat.MaxTurbo;

    private void PinP2Aggressor(bool explicitly) =>
        _pinnedP2Aggressor = explicitly || _state.P2Aggressor > 0 ? _state.P2Aggressor : MktFormat.MaxAggressor;

    private void PinTimer(bool explicitly) =>
        _pinnedTimer = explicitly || _state.ClockSeconds > 0 ? _state.ClockSeconds : 99;

    // --- Poll & Reassert -----------------------------------------------------

    /// <summary>Called by the shell after <see cref="LiveBuffer"/> is refreshed from process memory.</summary>
    public void OnPolled()
    {
        _polled = true;
        if (_freezeP1Health) ReassertP1Health();
        if (_freezeP1Turbo) ReassertP1Turbo();
        if (_freezeP1Aggressor) ReassertP1Aggressor();
        if (_freezeP2Health) ReassertP2Health();
        if (_freezeP2Turbo) ReassertP2Turbo();
        if (_freezeP2Aggressor) ReassertP2Aggressor();
        if (_freezeP2OneHitKo) ReassertP2OneHitKo();
        if (_freezeTimer) ReassertTimer();
        RaiseLiveProperties();
    }

    /// <summary>Copies the latest live poll buffer into the editable buffer and refreshes all bound properties.</summary>
    public bool ReloadFromGame()
    {
        if (!_polled) return false;
        Array.Copy(_liveBuffer, _buffer, _buffer.Length);
        RefreshAll();
        return true;
    }

    private void ReassertP1Health()
    {
        SyncFromLive(MktFormat.OffP1Health, 2);
        _state.P1Health = _pinnedP1Health;
    }

    private void ReassertP1Turbo()
    {
        SyncFromLive(MktFormat.OffP1Turbo, 2);
        _state.P1Turbo = _pinnedP1Turbo;
    }

    private void ReassertP1Aggressor()
    {
        SyncFromLive(MktFormat.OffP1Aggressor, 2);
        _state.P1Aggressor = _pinnedP1Aggressor;
    }

    private void ReassertP2Health()
    {
        SyncFromLive(MktFormat.OffP2Health, 2);
        _state.P2Health = _pinnedP2Health;
    }

    private void ReassertP2Turbo()
    {
        SyncFromLive(MktFormat.OffP2Turbo, 2);
        _state.P2Turbo = _pinnedP2Turbo;
    }

    private void ReassertP2Aggressor()
    {
        SyncFromLive(MktFormat.OffP2Aggressor, 2);
        _state.P2Aggressor = _pinnedP2Aggressor;
    }

    private void ReassertP2OneHitKo()
    {
        SyncFromLive(MktFormat.OffP2Health, 2);
        if (_live.P2Health > MktFormat.OneHitHealth)
            _state.P2Health = MktFormat.OneHitHealth;
    }

    private void ReassertTimer()
    {
        SyncFromLive(MktFormat.OffClockTens, 4);
        _state.ClockSeconds = _pinnedTimer;
    }

    // --- Edit plumbing -------------------------------------------------------

    [Flags]
    private enum Pins
    {
        None = 0,
        P1Health = 1 << 0,
        P1Turbo = 1 << 1,
        P1Aggressor = 1 << 2,
        P2Health = 1 << 3,
        P2Turbo = 1 << 4,
        P2Aggressor = 1 << 5,
        Timer = 1 << 6,
    }

    private void Bulk(Action mutate, Pins pins, string statusMessage)
    {
        if (_polled)
            Array.Copy(_liveBuffer, _buffer, _buffer.Length);

        _writeFailed = false;
        mutate();

        if (!_writeFailed)
        {
            if (pins.HasFlag(Pins.P1Health)) PinP1Health(explicitly: false);
            if (pins.HasFlag(Pins.P1Turbo)) PinP1Turbo(explicitly: false);
            if (pins.HasFlag(Pins.P1Aggressor)) PinP1Aggressor(explicitly: false);
            if (pins.HasFlag(Pins.P2Health)) PinP2Health(explicitly: false);
            if (pins.HasFlag(Pins.P2Turbo)) PinP2Turbo(explicitly: false);
            if (pins.HasFlag(Pins.P2Aggressor)) PinP2Aggressor(explicitly: false);
            if (pins.HasFlag(Pins.Timer)) PinTimer(explicitly: false);
            _host.ReportStatus(statusMessage);
        }

        RefreshAll();
    }

    private void Edit(
        int dgroupOffset,
        int byteCount,
        int value,
        int min,
        int max,
        Func<int> getter,
        Action<int> setter,
        Action? onSuccess = null,
        [System.Runtime.CompilerServices.CallerMemberName] string? prop = null)
    {
        SyncFromLive(dgroupOffset, byteCount);
        _writeFailed = false;
        setter(value);
        if (!_writeFailed) onSuccess?.Invoke();
        if (value < min || value > max || _writeFailed || getter() != value)
            OnPropertyChanged(prop);
    }

    private void EditBool(
        int dgroupOffset,
        bool value,
        Func<bool> getter,
        Action<bool> setter,
        [System.Runtime.CompilerServices.CallerMemberName] string? prop = null)
    {
        SyncFromLive(dgroupOffset, 2);
        _writeFailed = false;
        setter(value);
        OnPropertyChanged(prop);
    }

    private void SyncFromLive(int dgroupOffset, int byteCount)
    {
        if (!_polled) return;
        int rel = dgroupOffset - MktFormat.WindowStart;
        if (rel >= 0 && rel + byteCount <= _buffer.Length)
            Array.Copy(_liveBuffer, rel, _buffer, rel, byteCount);
    }

    private void Flush(int dgroupOffset, byte[] bytes)
    {
        if (!_host.WriteBytes(dgroupOffset, bytes))
        {
            _writeFailed = true;
            _host.ReportStatus($"Write failed at DGROUP:0x{dgroupOffset:X5} — verify Mortal Kombat Trilogy is still running.");
            return;
        }

        int rel = dgroupOffset - MktFormat.WindowStart;
        if (rel >= 0 && rel + bytes.Length <= _liveBuffer.Length)
        {
            Array.Copy(bytes, 0, _liveBuffer, rel, bytes.Length);
            RaiseLiveProperties();
        }
    }

    private void RefreshAll()
    {
        OnPropertyChanged(string.Empty);
    }

    private void RaiseLiveProperties()
    {
        OnPropertyChanged(nameof(LiveP1Health));
        OnPropertyChanged(nameof(LiveP1Turbo));
        OnPropertyChanged(nameof(LiveP1Aggressor));
        OnPropertyChanged(nameof(LiveP1CharacterId));
        OnPropertyChanged(nameof(LiveP1CharacterName));
        OnPropertyChanged(nameof(LiveP1RoundWins));
        OnPropertyChanged(nameof(LiveP1WinStreak));
        OnPropertyChanged(nameof(LiveP2Health));
        OnPropertyChanged(nameof(LiveP2Turbo));
        OnPropertyChanged(nameof(LiveP2Aggressor));
        OnPropertyChanged(nameof(LiveP2CharacterId));
        OnPropertyChanged(nameof(LiveP2CharacterName));
        OnPropertyChanged(nameof(LiveP2RoundWins));
        OnPropertyChanged(nameof(LiveP2WinStreak));
        OnPropertyChanged(nameof(LiveClockSeconds));
        OnPropertyChanged(nameof(LiveCurrentStage));
        OnPropertyChanged(nameof(LiveCurrentStageName));
        OnPropertyChanged(nameof(LiveSummary));
    }
}
