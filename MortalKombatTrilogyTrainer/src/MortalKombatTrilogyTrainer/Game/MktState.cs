namespace MortalKombatTrilogyTrainer.Game;

/// <summary>
/// Typed, mutable view over the 2,044-byte (<see cref="MktFormat.WindowLength"/>) gameplay and
/// configuration window starting at <see cref="MktFormat.WindowStart"/> (<c>DGROUP:0x23F64..0x24760</c>,
/// VA <c>0x00553F64..0x00554760</c>).
///
/// <para>Every setter clamps its input and reports the exact <c>(dgroupOffset, bytes)</c> payload via
/// <see cref="FlushSlice"/> so the trainer writes only the 2 bytes of the edited field.</para>
/// </summary>
public sealed class MktState
{
    /// <summary>Callback invoked when a setter modifies a slice of <c>DGROUP</c>.</summary>
    public delegate void FlushSlice(int dgroupOffset, byte[] bytes);

    private readonly byte[] _window;
    private readonly FlushSlice? _flush;

    /// <summary>Wraps a <see cref="MktFormat.WindowLength"/>-byte buffer.</summary>
    public MktState(byte[] window, FlushSlice? flush = null)
    {
        ArgumentNullException.ThrowIfNull(window);
        if (window.Length < MktFormat.WindowLength)
            throw new ArgumentException($"Buffer must be at least {MktFormat.WindowLength} bytes.", nameof(window));

        _window = window;
        _flush = flush;
    }

    private static int Rel(int dgroupOffset) => dgroupOffset - MktFormat.WindowStart;

    private short GetI16(int dgroupOffset) => MktFormat.ReadI16(_window, Rel(dgroupOffset));

    private void SetI16(int dgroupOffset, int value, int min, int max)
    {
        short v = (short)Math.Clamp(value, min, max);
        int i = Rel(dgroupOffset);
        if (MktFormat.ReadI16(_window, i) == v) return;
        MktFormat.WriteI16(_window, i, v);
        _flush?.Invoke(dgroupOffset, new[] { _window[i], _window[i + 1] });
    }

    // --- Player 1 Vitals, Meters & Fighter Selection -------------------------

    /// <summary>Player 1 health (<c>DGROUP:0x2424E</c>, VA <c>0x0055424E</c>, <c>0..166</c>).</summary>
    public int P1Health
    {
        get => GetI16(MktFormat.OffP1Health);
        set => SetI16(MktFormat.OffP1Health, value, 0, MktFormat.MaxHealth);
    }

    /// <summary>Player 1 run / turbo stamina meter (<c>DGROUP:0x24250</c>, VA <c>0x00554250</c>, <c>0..48</c>).</summary>
    public int P1Turbo
    {
        get => GetI16(MktFormat.OffP1Turbo);
        set => SetI16(MktFormat.OffP1Turbo, value, 0, MktFormat.MaxTurbo);
    }

    /// <summary>Player 1 Aggressor meter (<c>DGROUP:0x2475A</c>, VA <c>0x0055475A</c>, <c>0..204</c>).</summary>
    public int P1Aggressor
    {
        get => GetI16(MktFormat.OffP1Aggressor);
        set => SetI16(MktFormat.OffP1Aggressor, value, 0, MktFormat.MaxAggressor);
    }

    /// <summary>Player 1 character ID (<c>DGROUP:0x24248</c>, VA <c>0x00554248</c>, <c>0..36</c>).</summary>
    public short P1CharacterId
    {
        get => GetI16(MktFormat.OffP1CharacterId);
        set => SetI16(MktFormat.OffP1CharacterId, value, 0, MktFormat.MaxCharacterId);
    }

    /// <summary>Player 1 round wins in the current match (<c>DGROUP:0x24230</c>, VA <c>0x00554230</c>, <c>0..2</c>).</summary>
    public int P1RoundWins
    {
        get => GetI16(MktFormat.OffP1RoundWins);
        set => SetI16(MktFormat.OffP1RoundWins, value, 0, MktFormat.MaxRoundWins);
    }

    /// <summary>Player 1 win streak (<c>DGROUP:0x24254</c>, VA <c>0x00554254</c>, <c>0..999</c>).</summary>
    public int P1WinStreak
    {
        get => GetI16(MktFormat.OffP1WinStreak);
        set => SetI16(MktFormat.OffP1WinStreak, value, 0, 999);
    }

    // --- Player 2 Vitals, Meters & Fighter Selection -------------------------

    /// <summary>Player 2 health (<c>DGROUP:0x243C6</c>, VA <c>0x005543C6</c>, <c>0..166</c>).</summary>
    public int P2Health
    {
        get => GetI16(MktFormat.OffP2Health);
        set => SetI16(MktFormat.OffP2Health, value, 0, MktFormat.MaxHealth);
    }

    /// <summary>Player 2 run / turbo stamina meter (<c>DGROUP:0x243C8</c>, VA <c>0x005543C8</c>, <c>0..48</c>).</summary>
    public int P2Turbo
    {
        get => GetI16(MktFormat.OffP2Turbo);
        set => SetI16(MktFormat.OffP2Turbo, value, 0, MktFormat.MaxTurbo);
    }

    /// <summary>Player 2 Aggressor meter (<c>DGROUP:0x2475C</c>, VA <c>0x0055475C</c>, <c>0..204</c>).</summary>
    public int P2Aggressor
    {
        get => GetI16(MktFormat.OffP2Aggressor);
        set => SetI16(MktFormat.OffP2Aggressor, value, 0, MktFormat.MaxAggressor);
    }

    /// <summary>Player 2 character ID (<c>DGROUP:0x243C0</c>, VA <c>0x005543C0</c>, <c>0..36</c>).</summary>
    public short P2CharacterId
    {
        get => GetI16(MktFormat.OffP2CharacterId);
        set => SetI16(MktFormat.OffP2CharacterId, value, 0, MktFormat.MaxCharacterId);
    }

    /// <summary>Player 2 round wins in the current match (<c>DGROUP:0x24232</c>, VA <c>0x00554232</c>, <c>0..2</c>).</summary>
    public int P2RoundWins
    {
        get => GetI16(MktFormat.OffP2RoundWins);
        set => SetI16(MktFormat.OffP2RoundWins, value, 0, MktFormat.MaxRoundWins);
    }

    /// <summary>Player 2 win streak (<c>DGROUP:0x243CC</c>, VA <c>0x005543CC</c>, <c>0..999</c>).</summary>
    public int P2WinStreak
    {
        get => GetI16(MktFormat.OffP2WinStreak);
        set => SetI16(MktFormat.OffP2WinStreak, value, 0, 999);
    }

    // --- Round Clock, Stage & Credits ----------------------------------------

    /// <summary>Round clock tens digit (<c>DGROUP:0x23F64</c>, VA <c>0x00553F64</c>, <c>0..9</c>).</summary>
    public int ClockTens
    {
        get => GetI16(MktFormat.OffClockTens);
        set => SetI16(MktFormat.OffClockTens, value, 0, MktFormat.MaxClockDigit);
    }

    /// <summary>Round clock ones digit (<c>DGROUP:0x23F66</c>, VA <c>0x00553F66</c>, <c>0..9</c>).</summary>
    public int ClockOnes
    {
        get => GetI16(MktFormat.OffClockOnes);
        set => SetI16(MktFormat.OffClockOnes, value, 0, MktFormat.MaxClockDigit);
    }

    /// <summary>Combined round timer in seconds (<c>0..99</c>), reading/writing <see cref="ClockTens"/> and <see cref="ClockOnes"/>.</summary>
    public int ClockSeconds
    {
        get => Math.Clamp(ClockTens * 10 + ClockOnes, 0, 99);
        set
        {
            int clamped = Math.Clamp(value, 0, 99);
            ClockTens = clamped / 10;
            ClockOnes = clamped % 10;
        }
    }

    /// <summary>Current Kombat Zone / stage ID (<c>DGROUP:0x24550</c>, VA <c>0x00554550</c>, <c>0..29</c>).</summary>
    public short CurrentStage
    {
        get => GetI16(MktFormat.OffCurrentStage);
        set => SetI16(MktFormat.OffCurrentStage, value, 0, MktFormat.MaxStageId);
    }

    /// <summary>Remaining arcade continues / credits (<c>DGROUP:0x24754</c>, VA <c>0x00554754</c>, <c>0..99</c>).</summary>
    public int Credits
    {
        get => GetI16(MktFormat.OffCredits);
        set => SetI16(MktFormat.OffCredits, value, 0, 99);
    }

    /// <summary>Free Play / unlimited continues flag (<c>DGROUP:0x24758</c>, VA <c>0x00554758</c>, <c>0..1</c>).</summary>
    public bool FreePlay
    {
        get => GetI16(MktFormat.OffFreePlay) != 0;
        set => SetI16(MktFormat.OffFreePlay, value ? 1 : 0, 0, 1);
    }

    // --- Game Konfigure Settings (8 options) ---------------------------------

    /// <summary>
    /// Difficulty setting (<c>DGROUP:0x24554</c>, VA <c>0x00554554</c>, <c>0..4</c>:
    /// <c>0</c> = Very Easy, <c>1</c> = Easy, <c>2</c> = Medium, <c>3</c> = Hard, <c>4</c> = Very Hard).
    /// Also synchronizes <see cref="MktFormat.OffDifficultyActive"/> (<c>0x24552</c>).
    /// </summary>
    public short Difficulty
    {
        get => GetI16(MktFormat.OffDifficulty);
        set
        {
            SetI16(MktFormat.OffDifficulty, value, 0, MktFormat.MaxDifficulty);
            SetI16(MktFormat.OffDifficultyActive, value, 0, MktFormat.MaxDifficulty);
        }
    }

    /// <summary>
    /// Blood Enabled (<c>DGROUP:0x2453E</c>, VA <c>0x0055453E</c>; underlying variable is <c>f_no_blood</c>,
    /// where <c>0</c> = Blood ON and <c>1</c> = Blood OFF).
    /// </summary>
    public bool BloodEnabled
    {
        get => GetI16(MktFormat.OffNoBlood) == 0;
        set => SetI16(MktFormat.OffNoBlood, value ? 0 : 1, 0, 1);
    }

    /// <summary>Match Timer Enabled (<c>DGROUP:0x2473A</c>, VA <c>0x0055473A</c>: <c>1</c> = Enabled, <c>0</c> = Disabled).</summary>
    public bool TimerEnabled
    {
        get => GetI16(MktFormat.OffTimerEnabled) != 0;
        set => SetI16(MktFormat.OffTimerEnabled, value ? 1 : 0, 0, 1);
    }

    /// <summary>Aggressor Mode Enabled (<c>DGROUP:0x2473C</c>, VA <c>0x0055473C</c>: <c>1</c> = On, <c>0</c> = Off).</summary>
    public bool AggressorEnabled
    {
        get => GetI16(MktFormat.OffAggressorEnabled) != 0;
        set => SetI16(MktFormat.OffAggressorEnabled, value ? 1 : 0, 0, 1);
    }

    /// <summary>Player 1 Combos mode (<c>DGROUP:0x2473E</c>, VA <c>0x0055473E</c>: <c>0</c> = Off, <c>1</c> = On, <c>2</c> = Auto).</summary>
    public short CombosP1
    {
        get => GetI16(MktFormat.OffCombosP1);
        set => SetI16(MktFormat.OffCombosP1, value, 0, MktFormat.MaxComboMode);
    }

    /// <summary>Player 2 Combos mode (<c>DGROUP:0x24740</c>, VA <c>0x00554740</c>: <c>0</c> = Off, <c>1</c> = On, <c>2</c> = Auto).</summary>
    public short CombosP2
    {
        get => GetI16(MktFormat.OffCombosP2);
        set => SetI16(MktFormat.OffCombosP2, value, 0, MktFormat.MaxComboMode);
    }

    /// <summary>Versus Screen Enabled (<c>DGROUP:0x2474E</c>, VA <c>0x0055474E</c>: <c>1</c> = On, <c>0</c> = Off).</summary>
    public bool VersusScreenEnabled
    {
        get => GetI16(MktFormat.OffVersusScreen) != 0;
        set => SetI16(MktFormat.OffVersusScreen, value ? 1 : 0, 0, 1);
    }

    /// <summary>Buy-In Screen Enabled (<c>DGROUP:0x24750</c>, VA <c>0x00554750</c>: <c>1</c> = On, <c>0</c> = Off).</summary>
    public bool BuyInScreenEnabled
    {
        get => GetI16(MktFormat.OffBuyInScreen) != 0;
        set => SetI16(MktFormat.OffBuyInScreen, value ? 1 : 0, 0, 1);
    }

    // --- Secret Konfigure Cheat Options (5 built-in cheats + Level Select) ---

    /// <summary>1-Button Fatalities cheat (<c>DGROUP:0x24718</c>, VA <c>0x00554718</c>: <c>1</c> = On, <c>0</c> = Off).</summary>
    public bool OneButtonFatalities
    {
        get => GetI16(MktFormat.OffOneButtonFatalities) != 0;
        set => SetI16(MktFormat.OffOneButtonFatalities, value ? 1 : 0, 0, 1);
    }

    /// <summary>Instant Aggressor cheat (<c>DGROUP:0x24746</c>, VA <c>0x00554746</c>: <c>1</c> = On, <c>0</c> = Off).</summary>
    public bool InstantAggressor
    {
        get => GetI16(MktFormat.OffInstantAggressor) != 0;
        set => SetI16(MktFormat.OffInstantAggressor, value ? 1 : 0, 0, 1);
    }

    /// <summary>Normal Boss Damage cheat (<c>DGROUP:0x24744</c>, VA <c>0x00554744</c>: <c>1</c> = On, <c>0</c> = Off).</summary>
    public bool NormalBossDamage
    {
        get => GetI16(MktFormat.OffNormalBossDamage) != 0;
        set => SetI16(MktFormat.OffNormalBossDamage, value ? 1 : 0, 0, 1);
    }

    /// <summary>Low Damage cheat (<c>DGROUP:0x24748</c>, VA <c>0x00554748</c>: <c>1</c> = On, <c>0</c> = Off).</summary>
    public bool LowDamage
    {
        get => GetI16(MktFormat.OffLowDamage) != 0;
        set => SetI16(MktFormat.OffLowDamage, value ? 1 : 0, 0, 1);
    }

    /// <summary>Health Recovery cheat (<c>DGROUP:0x2474A</c>, VA <c>0x0055474A</c>: <c>1</c> = On, <c>0</c> = Off).</summary>
    public bool HealthRecovery
    {
        get => GetI16(MktFormat.OffHealthRecovery) != 0;
        set => SetI16(MktFormat.OffHealthRecovery, value ? 1 : 0, 0, 1);
    }

    /// <summary>Kombat Zone / Stage Select prompt flag (<c>DGROUP:0x2474C</c>, VA <c>0x0055474C</c>: <c>1</c> = On, <c>0</c> = Off).</summary>
    public bool LevelSelectEnabled
    {
        get => GetI16(MktFormat.OffLevelSelect) != 0;
        set => SetI16(MktFormat.OffLevelSelect, value ? 1 : 0, 0, 1);
    }

    // --- Bulk actions --------------------------------------------------------

    /// <summary>Restores Player 1 to 100% health (166), full Turbo (48), and full Aggressor (204).</summary>
    public void MaxPlayer1()
    {
        P1Health = MktFormat.MaxHealth;
        P1Turbo = MktFormat.MaxTurbo;
        P1Aggressor = MktFormat.MaxAggressor;
    }

    /// <summary>Restores Player 2 to 100% health (166), full Turbo (48), and full Aggressor (204).</summary>
    public void MaxPlayer2()
    {
        P2Health = MktFormat.MaxHealth;
        P2Turbo = MktFormat.MaxTurbo;
        P2Aggressor = MktFormat.MaxAggressor;
    }

    /// <summary>Drops Player 2 to 1 HP (<see cref="MktFormat.OneHitHealth"/>) and 0 Turbo/Aggressor for an instant 1-hit victory.</summary>
    public void WeakenPlayer2ForOneHitKo()
    {
        P2Health = MktFormat.OneHitHealth;
        P2Turbo = 0;
        P2Aggressor = 0;
    }

    /// <summary>Drops Player 1 to 1 HP (<see cref="MktFormat.OneHitHealth"/>) and 0 Turbo/Aggressor.</summary>
    public void WeakenPlayer1ForOneHitKo()
    {
        P1Health = MktFormat.OneHitHealth;
        P1Turbo = 0;
        P1Aggressor = 0;
    }

    /// <summary>Enables all beneficial Secret Konfigure cheats (1-Button Fatalities, Instant Aggressor, Normal Boss Damage, Health Recovery, Level Select, Free Play, 99 Credits).</summary>
    public void EnableAllSecretCheats()
    {
        OneButtonFatalities = true;
        InstantAggressor = true;
        NormalBossDamage = true;
        HealthRecovery = true;
        LevelSelectEnabled = true;
        FreePlay = true;
        Credits = MktFormat.DefaultMaxCredits;
    }

    /// <summary>Maximizes Player 1, weakens Player 2 to 1 HP, sets timer to 99, and enables all beneficial Secret Konfigure cheats.</summary>
    public void MaxEverythingForP1Victory()
    {
        MaxPlayer1();
        WeakenPlayer2ForOneHitKo();
        ClockSeconds = 99;
        EnableAllSecretCheats();
    }
}
