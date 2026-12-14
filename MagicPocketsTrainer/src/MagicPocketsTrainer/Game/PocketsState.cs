namespace MagicPocketsTrainer.Game;

/// <summary>
/// A typed, mutable view over <c>Magic Pockets</c>'s 153-byte live state window
/// (<c>DGROUP:0x8B75..0x8C0D</c>).
///
/// <para>Every setter clamps to the game's valid range and invokes <c>flush(dgroupOffset, length)</c>
/// for only the exact byte range modified, preventing writes from clobbering adjacent game variables.</para>
/// </summary>
public sealed class PocketsState
{
    private readonly byte[] _buffer;
    private readonly Action<int, int>? _flush;

    /// <summary>Wraps a <see cref="PocketsFormat.WindowLength"/>-byte window starting at <see cref="PocketsFormat.WindowStart"/>.</summary>
    public PocketsState(byte[] buffer, Action<int, int>? flush = null)
    {
        ArgumentNullException.ThrowIfNull(buffer);
        if (buffer.Length < PocketsFormat.WindowLength)
            throw new ArgumentException(
                $"State window must be at least {PocketsFormat.WindowLength} bytes.", nameof(buffer));
        _buffer = buffer;
        _flush = flush;
    }

    /// <summary>Underlying byte window.</summary>
    public byte[] Buffer => _buffer;

    private static int Rel(int dgroupOffset) => dgroupOffset - PocketsFormat.WindowStart;

    private byte GetU8(int dgroupOffset) => _buffer[Rel(dgroupOffset)];

    private void SetU8(int dgroupOffset, int value, int min, int max)
    {
        byte v = (byte)Math.Clamp(value, min, max);
        int i = Rel(dgroupOffset);
        if (_buffer[i] == v) return;
        _buffer[i] = v;
        _flush?.Invoke(dgroupOffset, 1);
    }

    private ushort GetU16(int dgroupOffset) => PocketsFormat.ReadU16(_buffer, Rel(dgroupOffset));

    private void SetU16(int dgroupOffset, int value, int min, int max)
    {
        ushort v = (ushort)Math.Clamp(value, min, max);
        int i = Rel(dgroupOffset);
        if (PocketsFormat.ReadU16(_buffer, i) == v) return;
        PocketsFormat.WriteU16(_buffer, i, v);
        _flush?.Invoke(dgroupOffset, 2);
    }

    // --- lives & condition ---------------------------------------------------

    /// <summary>Remaining lives (<c>DGROUP:0x8C0A</c>).</summary>
    public int Lives
    {
        get => GetU8(PocketsFormat.OffLives);
        set => SetU8(PocketsFormat.OffLives, value, 0, PocketsFormat.ByteCeiling);
    }

    /// <summary>Hits/damage taken (<c>DGROUP:0x8BB3</c>, <c>0</c> = unharmed).</summary>
    public int DamageTaken
    {
        get => GetU8(PocketsFormat.OffDamageTaken);
        set => SetU8(PocketsFormat.OffDamageTaken, value, 0, PocketsFormat.ByteCeiling);
    }

    /// <summary>
    /// Player status / invulnerability timer (<c>DGROUP:0x8BA1</c>; <c>0x66</c> = 102 invulnerability ticks,
    /// <c>0x00</c> = vulnerable).
    /// </summary>
    public int PlayerStatus
    {
        get => GetU8(PocketsFormat.OffPlayerStatus);
        set => SetU8(PocketsFormat.OffPlayerStatus, value, 0, PocketsFormat.ByteCeiling);
    }

    // --- score & collectibles ------------------------------------------------

    /// <summary>Current score (<c>DGROUP:0x8B75</c>, <c>uint16</c> LE).</summary>
    public int Score
    {
        get => GetU16(PocketsFormat.OffScore);
        set => SetU16(PocketsFormat.OffScore, value, 0, PocketsFormat.ScoreCeiling);
    }

    /// <summary>High score (<c>DGROUP:0x8B79</c>, <c>uint16</c> LE).</summary>
    public int HighScore
    {
        get => GetU16(PocketsFormat.OffHighScore);
        set => SetU16(PocketsFormat.OffHighScore, value, 0, PocketsFormat.ScoreCeiling);
    }

    /// <summary>Gold stars collected toward end-of-stage bonus (<c>DGROUP:0x8BFE</c>, <c>0..6</c>).</summary>
    public int StarsCollected
    {
        get => GetU16(PocketsFormat.OffStarsCollected);
        set => SetU16(PocketsFormat.OffStarsCollected, value, 0, PocketsFormat.MaxStars);
    }

    /// <summary>Golden chalices / trophies collected (<c>DGROUP:0x8C0D</c>).</summary>
    public int Chalices
    {
        get => GetU8(PocketsFormat.OffChalices);
        set => SetU8(PocketsFormat.OffChalices, value, 0, PocketsFormat.ByteCeiling);
    }

    /// <summary>Candy / sweets charge counter (<c>DGROUP:0x8BF0</c>, <c>0..100</c>).</summary>
    public int CandyCharge
    {
        get => GetU16(PocketsFormat.OffCandyCharge);
        set => SetU16(PocketsFormat.OffCandyCharge, value, 0, PocketsFormat.MaxCandyCharge);
    }

    // --- weapon charge & gadgets ---------------------------------------------

    /// <summary>Current weapon charge (<c>DGROUP:0x8B91</c>, <c>0..31</c>; <c>&gt;= 24</c> is full whirlwind).</summary>
    public int WeaponCharge
    {
        get => GetU8(PocketsFormat.OffWeaponCharge);
        set => SetU8(PocketsFormat.OffWeaponCharge, value, 0, PocketsFormat.MaxWeaponCharge);
    }

    /// <summary>Weapon charge delay (<c>DGROUP:0x8B90</c>, <c>2</c> = fastest, <c>6</c> = initial).</summary>
    public int ChargeDelay
    {
        get => GetU8(PocketsFormat.OffChargeDelay);
        set => SetU8(PocketsFormat.OffChargeDelay, value, 1, 10);
    }

    /// <summary>Weapon charge step per tick (<c>DGROUP:0x8B93</c>, <c>3</c> = fastest, <c>1</c> = initial).</summary>
    public int ChargeStep
    {
        get => GetU8(PocketsFormat.OffChargeStep);
        set => SetU8(PocketsFormat.OffChargeStep, value, 1, 10);
    }

    /// <summary>Toy / power-up tier (<c>DGROUP:0x8BB1</c>, <c>0..3</c>).</summary>
    public int PowerUpTier
    {
        get => GetU8(PocketsFormat.OffPowerUpTier);
        set => SetU8(PocketsFormat.OffPowerUpTier, value, 0, PocketsFormat.MaxPowerUpTier);
    }

    /// <summary>Held pocket special item code (<c>DGROUP:0x8C03</c>; see <see cref="PowerUpBook.PocketItems"/>).</summary>
    public byte PocketItem
    {
        get => GetU8(PocketsFormat.OffPocketItem);
        set => SetU8(PocketsFormat.OffPocketItem, value, 0, PocketsFormat.ByteCeiling);
    }

    /// <summary>Display name of the held pocket special item.</summary>
    public string PocketItemName => PowerUpBook.PocketItemName(PocketItem);

    /// <summary>Smart Bomb charges (<c>DGROUP:0x8C02</c>).</summary>
    public int SmartBombs
    {
        get => GetU8(PocketsFormat.OffSmartBombs);
        set => SetU8(PocketsFormat.OffSmartBombs, value, 0, PocketsFormat.ByteCeiling);
    }

    /// <summary>Teleport charges (<c>DGROUP:0x8C09</c>).</summary>
    public int TeleportCharges
    {
        get => GetU8(PocketsFormat.OffTeleportCharges);
        set => SetU8(PocketsFormat.OffTeleportCharges, value, 0, PocketsFormat.ByteCeiling);
    }

    /// <summary>Active suit / vehicle transformation byte (<c>DGROUP:0x8B98</c>; see <see cref="PowerUpBook.SuitModes"/>).</summary>
    public byte SuitState
    {
        get => GetU8(PocketsFormat.OffSuitState);
        set => SetU8(PocketsFormat.OffSuitState, value, 0, PocketsFormat.ByteCeiling);
    }

    /// <summary>Display name of the active suit / vehicle mode.</summary>
    public string SuitStateName => PowerUpBook.SuitModeName(SuitState);

    /// <summary>1,000-pt bonus trigger flag (<c>DGROUP:0x8BA4</c>, <c>0</c> or <c>1</c>).</summary>
    public int SuperBonusTrigger
    {
        get => GetU8(PocketsFormat.OffSuperBonusTrigger);
        set => SetU8(PocketsFormat.OffSuperBonusTrigger, value, 0, 1);
    }

    // --- stage & timer -------------------------------------------------------

    /// <summary>Current world (<c>DGROUP:0x8B89</c>, <c>0..4</c>).</summary>
    public int World
    {
        get => GetU16(PocketsFormat.OffWorld);
        set => SetU16(PocketsFormat.OffWorld, value, 0, 4);
    }

    /// <summary>Display name of the current world.</summary>
    public string WorldName => PowerUpBook.WorldName(World);

    /// <summary>Current stage/section within the world (<c>DGROUP:0x8B8B</c>, <c>1..9</c>).</summary>
    public int Stage
    {
        get => GetU16(PocketsFormat.OffStage);
        set => SetU16(PocketsFormat.OffStage, value, 1, 9);
    }

    /// <summary>Stage timer minutes (<c>DGROUP:0x8BAE</c>, <c>0..59</c>).</summary>
    public int TimerMinutes
    {
        get => GetU8(PocketsFormat.OffTimerMinutes);
        set => SetU8(PocketsFormat.OffTimerMinutes, value, 0, 59);
    }

    /// <summary>Stage timer seconds (<c>DGROUP:0x8BAD</c>, <c>0..59</c>).</summary>
    public int TimerSeconds
    {
        get => GetU8(PocketsFormat.OffTimerSeconds);
        set => SetU8(PocketsFormat.OffTimerSeconds, value, 0, 59);
    }

    /// <summary>Total stage timer in seconds (<c>Minutes * 60 + Seconds</c>).</summary>
    public int TotalTimerSeconds
    {
        get => PocketsFormat.ComposeTimerSeconds(TimerMinutes, TimerSeconds);
        set
        {
            var (min, sec) = PocketsFormat.SplitTimerSeconds(value);
            int iSec = Rel(PocketsFormat.OffTimerSeconds);
            if (_buffer[iSec] == sec && _buffer[iSec + 1] == min) return;
            _buffer[iSec] = sec;
            _buffer[iSec + 1] = min;
            _flush?.Invoke(PocketsFormat.OffTimerSeconds, 2);
        }
    }

    /// <summary>Control mode (<c>DGROUP:0x8BAA</c>; <c>0xFF</c> = Player Control, <c>0x01</c> = Attract Demo).</summary>
    public byte ControlMode => GetU8(PocketsFormat.OffControlMode);

    /// <summary>Pause flag (<c>DGROUP:0x8BA5</c>; <c>0xFF</c> = Paused, <c>0x00</c> = Running).</summary>
    public bool IsPaused => GetU8(PocketsFormat.OffPauseFlag) != 0;

    // --- bulk actions --------------------------------------------------------

    /// <summary>Restores unharmed condition, grants invulnerability ticks, and tops up lives.</summary>
    public void HealAndTopUpLives()
    {
        DamageTaken = 0;
        PlayerStatus = PocketsFormat.InvulnerableTicks;
        Lives = PocketsFormat.MaxLives;
    }

    /// <summary>Sets maximum whirlwind charge and fastest charge speed/step.</summary>
    public void MaxWeapon()
    {
        ChargeDelay = PocketsFormat.FastestChargeDelay;
        ChargeStep = PocketsFormat.FastestChargeStep;
        WeaponCharge = PocketsFormat.MaxWeaponCharge;
        PowerUpTier = PocketsFormat.MaxPowerUpTier;
    }

    /// <summary>Fills stars, Smart Bombs, Teleport charges, and chalices.</summary>
    public void FillPockets()
    {
        StarsCollected = PocketsFormat.MaxStars;
        SmartBombs = 99;
        TeleportCharges = 99;
        Chalices = 99;
    }

    /// <summary>Maximizes condition, lives, weapon charge speed, pocket items, and stage timer.</summary>
    public void MaxEverything()
    {
        HealAndTopUpLives();
        MaxWeapon();
        FillPockets();
        TotalTimerSeconds = 9 * 60 + 59;
    }
}
