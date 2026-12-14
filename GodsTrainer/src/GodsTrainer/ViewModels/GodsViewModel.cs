using System.Runtime.CompilerServices;
using System.Windows.Input;
using GodsTrainer.Game;
using GodsTrainer.Memory;

namespace GodsTrainer.ViewModels;

/// <summary>
/// View-model for the located <c>Gods</c> session.
///
/// <para>Separates editable fields (<c>_state</c>) from the read-only live mirror (<c>_live</c>)
/// refreshed by the background poll loop so typing in a text box never fights incoming timer reads.</para>
/// </summary>
public sealed class GodsViewModel : ObservableObject
{
    private readonly IGodsHost _host;
    private readonly byte[] _buffer;
    private readonly byte[] _liveBuffer = new byte[GodsFormat.WindowLength];
    private readonly short[] _liveWeaponSlots = { -1, -1, -1 };
    private readonly GodsState _state;
    private readonly GodsState _live;
    private bool _polled;
    private bool _writeFailed;

    /// <summary>Live address of <c>DGROUP:0000</c> in the attached process.</summary>
    public nuint DgroupAddress { get; }

    /// <summary>Description of how <c>DGROUP</c> was located.</summary>
    public string LocateMethod { get; }

    /// <summary>Number of corroborating validators matched.</summary>
    public int ValidatorsMatched { get; }

    /// <summary>Weapon options (<c>-1..10</c>) for the three equipped weapon combo boxes.</summary>
    public IReadOnlyList<WeaponInfo> WeaponOptions => WeaponBook.SlotOptions;

    /// <summary>Object options (<c>-1..130</c>) for the four carried inventory combo boxes.</summary>
    public IReadOnlyList<ObjectInfo> ObjectOptions => ObjectBook.SlotOptions;

    /// <summary>Selectable jump velocity curve presets (<c>75%..400%</c>) for <c>DGROUP:0xD908</c>.</summary>
    public IReadOnlyList<JumpStrengthPreset> JumpStrengthOptions => GameFacts.JumpStrengthPresets;

    /// <summary>Builds a view-model over a successful <see cref="LocateResult"/>.</summary>
    public GodsViewModel(IGodsHost host, LocateResult located)
    {
        ArgumentNullException.ThrowIfNull(host);
        if (!located.Found)
            throw new ArgumentException("Locate result holds no valid state window.", nameof(located));

        _host = host;
        DgroupAddress = located.DgroupAddress;
        LocateMethod = located.Method;
        ValidatorsMatched = located.ValidatorsMatched;

        _buffer = new byte[GodsFormat.WindowLength];
        Array.Copy(located.Window, _buffer, Math.Min(located.Window.Length, _buffer.Length));
        Array.Copy(located.Window, _liveBuffer, Math.Min(located.Window.Length, _liveBuffer.Length));
        for (int i = 0; i < Math.Min(3, located.WeaponSlots.Length); i++)
            _liveWeaponSlots[i] = located.WeaponSlots[i];

        _state = new GodsState(_buffer, located.WeaponSlots, Flush);
        _live = new GodsState(_liveBuffer, _liveWeaponSlots);

        FullHealCommand = new RelayCommand(() => Bulk(_state.FullHealAndShield, Pins.Health | Pins.Shield | Pins.Lives,
            "Health restored to 24/24, shield invulnerability granted, and lives topped up."));
        SuperJumpCommand = new RelayCommand(() =>
        {
            Bulk(_state.ActivateSuperJump, Pins.SuperJump,
                $"Activated 2× Giant Jump ({GodsFormat.DefaultGiantJumpTicks} ticks at 0x0156), cleared fall damage (0x0158), and pinned Super Jump.");
            FreezeSuperJump = true;
        });
        ApplyJumpStrengthCommand = new RelayCommand(() => ApplyJumpStrengthCurve(report: true));
        ResetJumpStrengthCommand = new RelayCommand(() =>
        {
            JumpStrengthPercent = GodsFormat.DefaultJumpStrengthPercent;
            _host.ReportStatus("Restored stock 1.0× jump velocity curve at DGROUP:0xD908 (32 px normal / 64 px Giant Jump).");
        });
        MaxGoldCommand = new RelayCommand(() => Bulk(_state.MaxWealth, Pins.Gold,
            $"Gold set to {GodsFormat.MaxGold:N0} (engine maximum)."));
        EquipBestWeaponsCommand = new RelayCommand(() =>
        {
            _state.EquipBestWeapons();
            RefreshAll();
            _host.ReportStatus("Equipped Lightning Bolt (Slot 1), Hunter (Slot 2), and Magic Axe (Slot 3).");
        });
        MaxEverythingCommand = new RelayCommand(() => Bulk(_state.MaxEverything, Pins.All,
            "Health 24/24, Shield, Giant Jump, 99 Lives, 500,000 Gold, and Lightning Bolt + Hunter + Magic Axe equipped."));
        SetCheckpointHereCommand = new RelayCommand(() =>
        {
            SyncFromLive(GodsFormat.OffPlayerX, 4);
            _state.SetCheckpointHere();
            RefreshAll();
            _host.ReportStatus($"Respawn & Checkpoint saved at X={_state.RespawnX}, Y={_state.RespawnY}.");
        });
        TeleportToRespawnCommand = new RelayCommand(() =>
        {
            SyncFromLive(GodsFormat.OffRespawnX, 4);
            _state.TeleportToRespawn();
            RefreshAll();
            _host.ReportStatus($"Teleported player to Respawn X={_state.PlayerX}, Y={_state.PlayerY}.");
        });
        GiveKeysCommand = new RelayCommand(() =>
        {
            InventorySlot0 = 0x12; // Door Key (#18)
            InventorySlot1 = 0x13; // Treasure Room Key (#19)
            InventorySlot2 = 0x14; // Crypt / World Key (#20)
            InventorySlot3 = 0x80; // Armoury / Teleport Key (#128)
            _host.ReportStatus("Placed Door Key (#18), Treasure Room Key (#19), Crypt Key (#20), and Armoury Key (#128) into slots 1–4.");
        });
        ReloadCommand = new RelayCommand(() => _host.ReportStatus(
            ReloadFromGame()
                ? "Reloaded editable fields from live game memory."
                : "Nothing polled yet — wait a tick and try again."));
    }

    // --- commands ------------------------------------------------------------

    /// <summary>Restores health to 24/24, grants shield invulnerability, and tops up lives.</summary>
    public ICommand FullHealCommand { get; }

    /// <summary>Activates the 2× Giant Jump buff, clears fall damage, and enables <see cref="FreezeSuperJump"/>.</summary>
    public ICommand SuperJumpCommand { get; }

    /// <summary>Writes the scaled 23-word jump velocity curve to <c>DGROUP:0xD908</c>.</summary>
    public ICommand ApplyJumpStrengthCommand { get; }

    /// <summary>Restores the stock 1.0× jump velocity curve (<c>100%</c>) at <c>DGROUP:0xD908</c>.</summary>
    public ICommand ResetJumpStrengthCommand { get; }

    /// <summary>Sets Gold to 500,000.</summary>
    public ICommand MaxGoldCommand { get; }

    /// <summary>Equips Lightning Bolt, Hunter, and Magic Axe across the 3 weapon slots.</summary>
    public ICommand EquipBestWeaponsCommand { get; }

    /// <summary>Maximizes health, shield, lives, gold, and equips the best weapons.</summary>
    public ICommand MaxEverythingCommand { get; }

    /// <summary>Saves current Player X/Y into Respawn X/Y and Checkpoint X/Y.</summary>
    public ICommand SetCheckpointHereCommand { get; }

    /// <summary>Teleports Player X/Y to Respawn X/Y.</summary>
    public ICommand TeleportToRespawnCommand { get; }

    /// <summary>Fills the 4 carried inventory slots with Chest, Door, Secret Room, and World Keys.</summary>
    public ICommand GiveKeysCommand { get; }

    /// <summary>Copies the live mirror back into the editable fields.</summary>
    public ICommand ReloadCommand { get; }

    // --- editable fields: vitals, gold & score -------------------------------

    /// <summary>Player health (<c>DGROUP:0x0174</c>, <c>0..24</c>).</summary>
    public int Health
    {
        get => _state.Health;
        set => Edit(GodsFormat.OffHealth, 2, value, 0, GodsFormat.MaxHealth,
                    () => _state.Health, v => _state.Health = v, () => PinHealth(explicitly: true));
    }

    /// <summary>Remaining lives (<c>DGROUP:0x0206</c>, <c>0..99</c>).</summary>
    public int Lives
    {
        get => _state.Lives;
        set => Edit(GodsFormat.OffLives, 2, value, 0, GodsFormat.MaxLives,
                    () => _state.Lives, v => _state.Lives = v, () => PinLives(explicitly: true));
    }

    /// <summary>Shield invulnerability timer (<c>DGROUP:0x014A</c>, <c>-1..32767</c>).</summary>
    public int ShieldTimer
    {
        get => _state.ShieldTimer;
        set => Edit(GodsFormat.OffShieldTimer, 2, value, -1, short.MaxValue,
                    () => _state.ShieldTimer, v => _state.ShieldTimer = v, () => PinShield(explicitly: true));
    }

    /// <summary>Post-hit flash invulnerability timer (<c>DGROUP:0x0154</c>, <c>0..65535</c>).</summary>
    public int FlashTimer
    {
        get => _state.FlashTimer;
        set => Edit(GodsFormat.OffFlashTimer, 2, value, 0, ushort.MaxValue,
                    () => _state.FlashTimer, v => _state.FlashTimer = v, null);
    }

    /// <summary>Giant Jump active timer (<c>DGROUP:0x0156</c>, <c>0..65535</c>; <c>&gt; 0</c> = 2× jump ascent).</summary>
    public int GiantJumpTimer
    {
        get => _state.GiantJumpTimer;
        set => Edit(GodsFormat.OffGiantJumpTimer, 2, value, 0, ushort.MaxValue,
                    () => _state.GiantJumpTimer, v => _state.GiantJumpTimer = v, () => PinSuperJump(explicitly: true));
    }

    /// <summary>Fall distance tick counter (<c>DGROUP:0x0158</c>, <c>0..32767</c>; <c>&gt; 20</c> deals fall damage on landing).</summary>
    public int FallTicks
    {
        get => _state.FallTicks;
        set => Edit(GodsFormat.OffFallTicks, 2, value, 0, short.MaxValue,
                    () => _state.FallTicks, v => _state.FallTicks = v, null);
    }

    private int _jumpStrengthPercent = GodsFormat.DefaultJumpStrengthPercent;

    /// <summary>
    /// Upward jump velocity curve percentage (<c>50%..400%</c>, default <c>100%</c>) written to
    /// the 23-word table at <c>DGROUP:0xD908..0xD935</c>.
    /// </summary>
    public int JumpStrengthPercent
    {
        get => _jumpStrengthPercent;
        set
        {
            int clamped = Math.Clamp(value, GodsFormat.MinJumpStrengthPercent, GodsFormat.MaxJumpStrengthPercent);
            if (_jumpStrengthPercent == clamped)
            {
                if (value != clamped) OnPropertyChanged();
                return;
            }
            _jumpStrengthPercent = clamped;
            ApplyJumpStrengthCurve(report: true);
            OnPropertyChanged();
            OnPropertyChanged(nameof(JumpStrengthSummary));
            OnPropertyChanged(nameof(LiveStatusLine));
        }
    }

    /// <summary>Human-readable summary of the active jump ascent in pixels and tiles.</summary>
    public string JumpStrengthSummary
    {
        get
        {
            int normalPx = GodsFormat.ComputeJumpAscentPixels(_jumpStrengthPercent, giantJumpActive: false);
            int giantPx = GodsFormat.ComputeJumpAscentPixels(_jumpStrengthPercent, giantJumpActive: true);
            return $"{_jumpStrengthPercent}% curve ({normalPx} px / {normalPx / 16.0:0.##} tiles normal; {giantPx} px / {giantPx / 16.0:0.##} tiles with Giant Jump)";
        }
    }

    private void ApplyJumpStrengthCurve(bool report)
    {
        byte[] curve = GodsFormat.BuildJumpVelocityCurveBytes(_jumpStrengthPercent);
        if (_host.WriteBytes(GodsFormat.OffJumpVelocityTable, curve))
        {
            _writeFailed = false;
            if (report)
                _host.ReportStatus($"Wrote {_jumpStrengthPercent}% jump velocity curve to DGROUP:0x{GodsFormat.OffJumpVelocityTable:X4} — {JumpStrengthSummary}.");
            return;
        }

        if (_writeFailed) return;
        _writeFailed = true;
        _host.ReportStatus($"Write to DGROUP:0x{GodsFormat.OffJumpVelocityTable:X4} failed — is the game still running?");
    }

    /// <summary>Gold / treasure wealth (<c>DGROUP:0x0176..0x0179</c>, <c>0..500,000</c>).</summary>
    public int Gold
    {
        get => _state.Gold;
        set => Edit(GodsFormat.OffGold, 4, value, 0, GodsFormat.MaxGold,
                    () => _state.Gold, v => _state.Gold = v, () => PinGold(explicitly: true));
    }

    /// <summary>8-digit BCD Score (<c>DGROUP:0x03A7..0x03AA</c>, <c>0..99,999,999</c>).</summary>
    public int Score
    {
        get => _state.Score;
        set => Edit(GodsFormat.OffScoreBcd, 4, value, 0, GodsFormat.MaxScore,
                    () => _state.Score, v => _state.Score = v, null);
    }

    /// <summary>Total equipped weapon firepower (<c>DGROUP:0x019C</c>, <c>0..65535</c>).</summary>
    public int Firepower
    {
        get => _state.Firepower;
        set => Edit(GodsFormat.OffFirepower, 2, value, 0, ushort.MaxValue,
                    () => _state.Firepower, v => _state.Firepower = v, null);
    }

    // --- editable fields: equipped weapons & carried inventory ---------------

    /// <summary>Primary equipped weapon ID (<c>DGROUP:0xDCF6</c>, <c>-1..10</c>).</summary>
    public short WeaponSlot0
    {
        get => _state.WeaponSlot0;
        set
        {
            short clamped = (short)Math.Clamp((int)value, -1, 10);
            if (_state.WeaponSlot0 == clamped) return;
            _state.WeaponSlot0 = clamped;
            OnPropertyChanged();
        }
    }

    /// <summary>Secondary equipped weapon ID (<c>DGROUP:0xDD88</c>, <c>-1..10</c>).</summary>
    public short WeaponSlot1
    {
        get => _state.WeaponSlot1;
        set
        {
            short clamped = (short)Math.Clamp((int)value, -1, 10);
            if (_state.WeaponSlot1 == clamped) return;
            _state.WeaponSlot1 = clamped;
            OnPropertyChanged();
        }
    }

    /// <summary>Tertiary equipped weapon ID (<c>DGROUP:0xDE1A</c>, <c>-1..10</c>).</summary>
    public short WeaponSlot2
    {
        get => _state.WeaponSlot2;
        set
        {
            short clamped = (short)Math.Clamp((int)value, -1, 10);
            if (_state.WeaponSlot2 == clamped) return;
            _state.WeaponSlot2 = clamped;
            OnPropertyChanged();
        }
    }

    /// <summary>Carried inventory slot 0 (<c>DGROUP:0x0160</c>, <c>-1..130</c>).</summary>
    public short InventorySlot0
    {
        get => _state.InventorySlot0;
        set => Edit(GodsFormat.OffInventorySlots, 2, value, -1, 130,
                    () => _state.InventorySlot0, v => _state.InventorySlot0 = (short)v, null);
    }

    /// <summary>Carried inventory slot 1 (<c>DGROUP:0x0162</c>, <c>-1..130</c>).</summary>
    public short InventorySlot1
    {
        get => _state.InventorySlot1;
        set => Edit(GodsFormat.OffInventorySlots + 2, 2, value, -1, 130,
                    () => _state.InventorySlot1, v => _state.InventorySlot1 = (short)v, null);
    }

    /// <summary>Carried inventory slot 2 (<c>DGROUP:0x0164</c>, <c>-1..130</c>).</summary>
    public short InventorySlot2
    {
        get => _state.InventorySlot2;
        set => Edit(GodsFormat.OffInventorySlots + 4, 2, value, -1, 130,
                    () => _state.InventorySlot2, v => _state.InventorySlot2 = (short)v, null);
    }

    /// <summary>Carried inventory slot 3 (<c>DGROUP:0x0166</c>, <c>-1..130</c>).</summary>
    public short InventorySlot3
    {
        get => _state.InventorySlot3;
        set => Edit(GodsFormat.OffInventorySlots + 6, 2, value, -1, 130,
                    () => _state.InventorySlot3, v => _state.InventorySlot3 = (short)v, null);
    }

    // --- editable fields: coordinates & level --------------------------------

    /// <summary>Player X in pixels (<c>DGROUP:0x015C</c>).</summary>
    public int PlayerX
    {
        get => _state.PlayerX;
        set => Edit(GodsFormat.OffPlayerX, 2, value, 0, short.MaxValue,
                    () => _state.PlayerX, v => _state.PlayerX = v, null);
    }

    /// <summary>Player Y in pixels (<c>DGROUP:0x015E</c>).</summary>
    public int PlayerY
    {
        get => _state.PlayerY;
        set => Edit(GodsFormat.OffPlayerY, 2, value, 0, short.MaxValue,
                    () => _state.PlayerY, v => _state.PlayerY = v, null);
    }

    /// <summary>Respawn X in pixels (<c>DGROUP:0x0150</c>).</summary>
    public int RespawnX
    {
        get => _state.RespawnX;
        set => Edit(GodsFormat.OffRespawnX, 2, value, 0, short.MaxValue,
                    () => _state.RespawnX, v => _state.RespawnX = v, null);
    }

    /// <summary>Respawn Y in pixels (<c>DGROUP:0x0152</c>).</summary>
    public int RespawnY
    {
        get => _state.RespawnY;
        set => Edit(GodsFormat.OffRespawnY, 2, value, 0, short.MaxValue,
                    () => _state.RespawnY, v => _state.RespawnY = v, null);
    }

    /// <summary>Checkpoint X in pixels (<c>DGROUP:0x013C</c>).</summary>
    public int CheckpointX
    {
        get => _state.CheckpointX;
        set => Edit(GodsFormat.OffCheckpointX, 2, value, 0, short.MaxValue,
                    () => _state.CheckpointX, v => _state.CheckpointX = v, null);
    }

    /// <summary>Checkpoint Y in pixels (<c>DGROUP:0x013E</c>).</summary>
    public int CheckpointY
    {
        get => _state.CheckpointY;
        set => Edit(GodsFormat.OffCheckpointY, 2, value, 0, short.MaxValue,
                    () => _state.CheckpointY, v => _state.CheckpointY = v, null);
    }

    /// <summary>Current level (<c>DGROUP:0x0042</c>, <c>1..4</c>).</summary>
    public int LevelNumber
    {
        get => _state.LevelNumber;
        set => Edit(GodsFormat.OffLevelNumber, 1, value, 1, 4,
                    () => _state.LevelNumber, v => _state.LevelNumber = v, null);
    }

    /// <summary>Current world section sub-index (<c>DGROUP:0x034F</c>, <c>0..2</c>).</summary>
    public int WorldSubIndex
    {
        get => _state.WorldSubIndex;
        set => Edit(GodsFormat.OffWorldSubIndex, 1, value, 0, 2,
                    () => _state.WorldSubIndex, v => _state.WorldSubIndex = v, null);
    }

    // --- freeze toggles ------------------------------------------------------

    private bool _freezeHealth;
    private bool _freezeLives;
    private bool _freezeShield;
    private bool _freezeSuperJump;
    private bool _freezeGold;

    private int _pinnedHealth = GodsFormat.MaxHealth;
    private int _pinnedLives = 9;
    private int _pinnedShield = GodsFormat.DefaultShieldTicks;
    private int _pinnedSuperJump = GodsFormat.DefaultGiantJumpTicks;
    private int _pinnedGold = GodsFormat.MaxGold;

    /// <summary>Pins Health at 24/24 and AliveFlag at 1 on every poll tick.</summary>
    public bool FreezeHealth
    {
        get => _freezeHealth;
        set { if (SetField(ref _freezeHealth, value) && value) PinHealth(); }
    }

    /// <summary>Pins remaining Lives on every poll tick.</summary>
    public bool FreezeLives
    {
        get => _freezeLives;
        set { if (SetField(ref _freezeLives, value) && value) PinLives(); }
    }

    /// <summary>Pins the Shield Invulnerability Timer on every poll tick.</summary>
    public bool FreezeShield
    {
        get => _freezeShield;
        set { if (SetField(ref _freezeShield, value) && value) PinShield(); }
    }

    /// <summary>
    /// Pins the Giant Jump timer (<c>DGROUP:0x0156</c>) active continuously and zeroes the fall-damage
    /// counter (<c>DGROUP:0x0158</c>) on every poll tick so super jumps never expire or deal landing damage.
    /// </summary>
    public bool FreezeSuperJump
    {
        get => _freezeSuperJump;
        set
        {
            if (SetField(ref _freezeSuperJump, value) && value)
            {
                PinSuperJump();
                Restore(GodsFormat.OffGiantJumpTimer, 2, () =>
                {
                    _state.GiantJumpTimer = _pinnedSuperJump;
                    _live.GiantJumpTimer = _pinnedSuperJump;
                    OnPropertyChanged(nameof(GiantJumpTimer));
                });
                Restore(GodsFormat.OffFallTicks, 2, () =>
                {
                    _state.FallTicks = 0;
                    _live.FallTicks = 0;
                    OnPropertyChanged(nameof(FallTicks));
                });
            }
        }
    }

    /// <summary>Pins Gold / Wealth on every poll tick (free shopping at the Trader).</summary>
    public bool FreezeGold
    {
        get => _freezeGold;
        set { if (SetField(ref _freezeGold, value) && value) PinGold(); }
    }

    private void PinHealth(bool explicitly = false)
    {
        int current = _state.Health;
        _pinnedHealth = current > 0 ? current : GodsFormat.MaxHealth;
    }

    private void PinLives(bool explicitly = false)
    {
        int current = _state.Lives;
        _pinnedLives = Math.Max(1, current);
    }

    private void PinShield(bool explicitly = false)
    {
        int current = _state.ShieldTimer;
        _pinnedShield = current > 0 ? current : GodsFormat.DefaultShieldTicks;
    }

    private void PinSuperJump(bool explicitly = false)
    {
        int current = _state.GiantJumpTimer;
        _pinnedSuperJump = current > 500 ? current : GodsFormat.DefaultGiantJumpTicks;
    }

    private void PinGold(bool explicitly = false)
    {
        int current = _state.Gold;
        _pinnedGold = current > 0 ? current : GodsFormat.MaxGold;
    }

    // --- live mirror ---------------------------------------------------------

    /// <summary>Buffer refreshed by the poll loop.</summary>
    public byte[] LiveBuffer => _liveBuffer;

    /// <summary>Updates the live weapon slots read by the poll loop.</summary>
    public void UpdateLiveWeaponSlots(ReadOnlySpan<short> slots)
    {
        for (int i = 0; i < Math.Min(3, slots.Length); i++)
            _liveWeaponSlots[i] = slots[i];
        _live.SyncWeaponSlots(_liveWeaponSlots);
    }

    /// <summary>One-line summary of player vitals, gold, and score.</summary>
    public string LiveStatusLine =>
        $"Health {_live.Health}/{GodsFormat.MaxHealth}   Lives {_live.Lives}   Shield {(_live.ShieldTimer < 0 ? "Off" : _live.ShieldTimer.ToString())}   " +
        $"Giant Jump {(_live.GiantJumpTimer <= 0 ? "Off" : _live.GiantJumpTimer.ToString())}   Jump Curve {_jumpStrengthPercent}%   " +
        $"Gold {_live.Gold:N0}   Score {_live.Score:N0}   Firepower {_live.Firepower}";

    /// <summary>One-line summary of equipped weapons and carried items.</summary>
    public string LiveEquipmentLine =>
        $"Weapons: [{WeaponBook.Name(_live.WeaponSlot0)}] [{WeaponBook.Name(_live.WeaponSlot1)}] [{WeaponBook.Name(_live.WeaponSlot2)}]   " +
        $"Pocket: [{ObjectBook.Name(_live.InventorySlot0)}] [{ObjectBook.Name(_live.InventorySlot1)}] [{ObjectBook.Name(_live.InventorySlot2)}] [{ObjectBook.Name(_live.InventorySlot3)}]";

    /// <summary>One-line summary of level, world section, and coordinates.</summary>
    public string LivePositionLine =>
        $"Level {_live.LevelNumber} (World {_live.WorldSubIndex + 1})   " +
        $"Player ({_live.PlayerX}, {_live.PlayerY}) [Tile {_live.PlayerX >> 5}, {_live.PlayerY >> 4}]   " +
        $"Respawn ({_live.RespawnX}, {_live.RespawnY})   Checkpoint ({_live.CheckpointX}, {_live.CheckpointY})";

    /// <summary>Called by the poll loop after refreshing <see cref="LiveBuffer"/>.</summary>
    public void OnPolled()
    {
        _polled = true;
        ApplyFreezes();
        OnPropertyChanged(nameof(LiveStatusLine));
        OnPropertyChanged(nameof(LiveEquipmentLine));
        OnPropertyChanged(nameof(LivePositionLine));
    }

    // --- plumbing ------------------------------------------------------------

    [Flags]
    private enum Pins
    {
        None = 0,
        Health = 1,
        Lives = 2,
        Shield = 4,
        Gold = 8,
        SuperJump = 16,
        All = Health | Lives | Shield | Gold | SuperJump,
    }

    private void Flush(int dgroupOffset, byte[] bytes)
    {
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
        int i = dgroupOffset - GodsFormat.WindowStart;
        if (i >= 0 && i + length <= _liveBuffer.Length)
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
        if ((pins & Pins.Health) != 0) PinHealth(explicitly: true);
        if ((pins & Pins.Lives) != 0) PinLives(explicitly: true);
        if ((pins & Pins.Shield) != 0) PinShield(explicitly: true);
        if ((pins & Pins.Gold) != 0) PinGold(explicitly: true);
        if ((pins & Pins.SuperJump) != 0) PinSuperJump(explicitly: true);
        RefreshAll();
        _host.ReportStatus(message);
    }

    /// <summary>Copies the live buffer and weapon slots into the editable buffer.</summary>
    public bool ReloadFromGame()
    {
        if (!_polled) return false;
        Array.Copy(_liveBuffer, _buffer, _buffer.Length);
        _state.SyncWeaponSlots(_liveWeaponSlots);
        RefreshAll();
        return true;
    }

    private void ApplyFreezes()
    {
        if (_freezeHealth)
        {
            if (_live.Health != _pinnedHealth)
                Restore(GodsFormat.OffHealth, 2, () =>
                {
                    _state.Health = _pinnedHealth;
                    _live.Health = _pinnedHealth;
                    OnPropertyChanged(nameof(Health));
                });
            if (_live.AliveFlag != 1)
                Restore(GodsFormat.OffAliveFlag, 2, () =>
                {
                    _state.AliveFlag = 1;
                    _live.AliveFlag = 1;
                });
        }

        if (_freezeLives && _live.Lives != _pinnedLives)
            Restore(GodsFormat.OffLives, 2, () =>
            {
                _state.Lives = _pinnedLives;
                _live.Lives = _pinnedLives;
                OnPropertyChanged(nameof(Lives));
            });

        if (_freezeShield && _live.ShieldTimer < 500)
            Restore(GodsFormat.OffShieldTimer, 2, () =>
            {
                _state.ShieldTimer = _pinnedShield;
                _live.ShieldTimer = _pinnedShield;
                OnPropertyChanged(nameof(ShieldTimer));
            });

        if (_freezeSuperJump)
        {
            if (_live.GiantJumpTimer < 500)
                Restore(GodsFormat.OffGiantJumpTimer, 2, () =>
                {
                    _state.GiantJumpTimer = _pinnedSuperJump;
                    _live.GiantJumpTimer = _pinnedSuperJump;
                    OnPropertyChanged(nameof(GiantJumpTimer));
                });

            if (_live.FallTicks != 0)
                Restore(GodsFormat.OffFallTicks, 2, () =>
                {
                    _state.FallTicks = 0;
                    _live.FallTicks = 0;
                    OnPropertyChanged(nameof(FallTicks));
                });
        }

        if (_freezeGold && _live.Gold != _pinnedGold)
            Restore(GodsFormat.OffGold, 4, () =>
            {
                _state.Gold = _pinnedGold;
                _live.Gold = _pinnedGold;
                OnPropertyChanged(nameof(Gold));
            });
    }

    private void Restore(int dgroupOffset, int length, Action apply)
    {
        SyncFromLive(dgroupOffset, length);
        apply();
    }

    private void RefreshAll()
    {
        OnPropertyChanged(nameof(Health));
        OnPropertyChanged(nameof(Lives));
        OnPropertyChanged(nameof(ShieldTimer));
        OnPropertyChanged(nameof(FlashTimer));
        OnPropertyChanged(nameof(GiantJumpTimer));
        OnPropertyChanged(nameof(FallTicks));
        OnPropertyChanged(nameof(JumpStrengthPercent));
        OnPropertyChanged(nameof(JumpStrengthSummary));
        OnPropertyChanged(nameof(Gold));
        OnPropertyChanged(nameof(Score));
        OnPropertyChanged(nameof(Firepower));
        OnPropertyChanged(nameof(WeaponSlot0));
        OnPropertyChanged(nameof(WeaponSlot1));
        OnPropertyChanged(nameof(WeaponSlot2));
        OnPropertyChanged(nameof(InventorySlot0));
        OnPropertyChanged(nameof(InventorySlot1));
        OnPropertyChanged(nameof(InventorySlot2));
        OnPropertyChanged(nameof(InventorySlot3));
        OnPropertyChanged(nameof(PlayerX));
        OnPropertyChanged(nameof(PlayerY));
        OnPropertyChanged(nameof(RespawnX));
        OnPropertyChanged(nameof(RespawnY));
        OnPropertyChanged(nameof(CheckpointX));
        OnPropertyChanged(nameof(CheckpointY));
        OnPropertyChanged(nameof(LevelNumber));
        OnPropertyChanged(nameof(WorldSubIndex));
    }
}
