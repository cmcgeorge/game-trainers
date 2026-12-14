namespace GodsTrainer.Game;

/// <summary>
/// Typed, mutable view over the 932-byte (<see cref="GodsFormat.WindowLength"/>) primary player state
/// window starting at <see cref="GodsFormat.WindowStart"/> (<c>DGROUP:0x000A..0x03AA</c>), plus the
/// three equipped weapon slot IDs at <c>DGROUP:0xDCF6</c>, <c>0xDD88</c>, and <c>0xDE1A</c>.
///
/// <para>Every setter clamps its input and reports the exact <c>(dgroupOffset, bytes)</c> payload via
/// <see cref="FlushSlice"/> so the trainer writes only the 1–4 bytes of the edited field.</para>
/// </summary>
public sealed class GodsState
{
    /// <summary>Callback invoked when a setter modifies a slice of <c>DGROUP</c>.</summary>
    public delegate void FlushSlice(int dgroupOffset, byte[] bytes);

    private readonly byte[] _window;
    private readonly short[] _weaponSlots = { -1, -1, -1 };
    private readonly FlushSlice? _flush;

    /// <summary>Wraps a <see cref="GodsFormat.WindowLength"/>-byte buffer and optional 3-slot weapon array.</summary>
    public GodsState(byte[] window, short[]? weaponSlots = null, FlushSlice? flush = null)
    {
        ArgumentNullException.ThrowIfNull(window);
        if (window.Length < GodsFormat.WindowLength)
            throw new ArgumentException($"Buffer must be at least {GodsFormat.WindowLength} bytes.", nameof(window));

        _window = window;
        if (weaponSlots != null)
        {
            for (int i = 0; i < Math.Min(3, weaponSlots.Length); i++)
                _weaponSlots[i] = weaponSlots[i];
        }
        _flush = flush;
    }

    /// <summary>Copies the 3 equipped weapon slot IDs from a live poll without triggering writes.</summary>
    public void SyncWeaponSlots(ReadOnlySpan<short> slots)
    {
        for (int i = 0; i < Math.Min(3, slots.Length); i++)
            _weaponSlots[i] = slots[i];
    }

    private static int Rel(int dgroupOffset) => dgroupOffset - GodsFormat.WindowStart;

    private byte GetU8(int dgroupOffset) => _window[Rel(dgroupOffset)];

    private void SetU8(int dgroupOffset, int value, int min, int max)
    {
        byte v = (byte)Math.Clamp(value, min, max);
        int i = Rel(dgroupOffset);
        if (_window[i] == v) return;
        _window[i] = v;
        _flush?.Invoke(dgroupOffset, new[] { v });
    }

    private short GetI16(int dgroupOffset) => GodsFormat.ReadI16(_window, Rel(dgroupOffset));

    private void SetI16(int dgroupOffset, int value, int min, int max)
    {
        short v = (short)Math.Clamp(value, min, max);
        int i = Rel(dgroupOffset);
        if (GodsFormat.ReadI16(_window, i) == v) return;
        GodsFormat.WriteI16(_window, i, v);
        _flush?.Invoke(dgroupOffset, new[] { _window[i], _window[i + 1] });
    }

    private ushort GetU16(int dgroupOffset) => GodsFormat.ReadU16(_window, Rel(dgroupOffset));

    private void SetU16(int dgroupOffset, int value, int min, int max)
    {
        ushort v = (ushort)Math.Clamp(value, min, max);
        int i = Rel(dgroupOffset);
        if (GodsFormat.ReadU16(_window, i) == v) return;
        GodsFormat.WriteU16(_window, i, v);
        _flush?.Invoke(dgroupOffset, new[] { _window[i], _window[i + 1] });
    }

    // --- vitals, gold & score ------------------------------------------------

    /// <summary>Player health / energy (<c>DGROUP:0x0174</c>, <c>0..24</c> = 3 heart bars of 8 units).</summary>
    public int Health
    {
        get => GetI16(GodsFormat.OffHealth);
        set => SetI16(GodsFormat.OffHealth, value, 0, GodsFormat.MaxHealth);
    }

    /// <summary>Remaining lives (<c>DGROUP:0x0206</c>, <c>0..99</c>).</summary>
    public int Lives
    {
        get => GetI16(GodsFormat.OffLives);
        set => SetI16(GodsFormat.OffLives, value, 0, GodsFormat.MaxLives);
    }

    /// <summary>Shield invulnerability timer (<c>DGROUP:0x014A</c>, <c>-1</c> = inactive, <c>0..32767</c> ticks).</summary>
    public int ShieldTimer
    {
        get => GetI16(GodsFormat.OffShieldTimer);
        set => SetI16(GodsFormat.OffShieldTimer, value, -1, short.MaxValue);
    }

    /// <summary>Post-hit flash invulnerability timer (<c>DGROUP:0x0154</c>, <c>0..65535</c> ticks).</summary>
    public int FlashTimer
    {
        get => GetU16(GodsFormat.OffFlashTimer);
        set => SetU16(GodsFormat.OffFlashTimer, value, 0, ushort.MaxValue);
    }

    /// <summary>
    /// Giant Jump active timer (<c>DGROUP:0x0156</c>, <c>0</c> = normal jump, <c>&gt; 0</c> = active 2× Giant Jump buff;
    /// Magic Potion #47 sets <c>0x0154</c> = 340 ticks at <c>0000:59AF</c>).
    /// </summary>
    public int GiantJumpTimer
    {
        get => GetU16(GodsFormat.OffGiantJumpTimer);
        set => SetU16(GodsFormat.OffGiantJumpTimer, value, 0, ushort.MaxValue);
    }

    /// <summary>
    /// Fall distance tick counter (<c>DGROUP:0x0158</c>, <c>int16</c> LE; landing with <c>&gt; 20</c> ticks deals
    /// <c>(FallTicks - 20) &gt;&gt; 1</c> fall damage at <c>0000:4333</c>).
    /// </summary>
    public int FallTicks
    {
        get => GetI16(GodsFormat.OffFallTicks);
        set => SetI16(GodsFormat.OffFallTicks, value, 0, short.MaxValue);
    }

    /// <summary>Jump arc phase byte offset (<c>DGROUP:0x034A</c>, <c>0..46</c>, even byte offset into <c>DGROUP:0xD908</c>).</summary>
    public int JumpPhase
    {
        get => GetU8(GodsFormat.OffJumpPhase);
        set => SetU8(GodsFormat.OffJumpPhase, value, 0, 0x2E);
    }

    /// <summary>Player animation / physics state (<c>DGROUP:0x0369</c>, <c>0x08..0x09</c> = jumping, <c>0x0A..0x0C</c> = falling).</summary>
    public int PlayerState
    {
        get => GetU8(GodsFormat.OffPlayerState);
        set => SetU8(GodsFormat.OffPlayerState, value, 0, byte.MaxValue);
    }

    /// <summary>Player alive flag (<c>DGROUP:0x017C</c>, <c>1</c> = alive, <c>0</c>/<c>-1</c> = dead).</summary>
    public int AliveFlag
    {
        get => GetI16(GodsFormat.OffAliveFlag);
        set => SetI16(GodsFormat.OffAliveFlag, value, -1, 1);
    }

    /// <summary>Gold / treasure wealth (<c>DGROUP:0x0176..0x0179</c>, <c>uint32</c> LE, <c>0..500,000</c>).</summary>
    public int Gold
    {
        get => (int)Math.Min(GodsFormat.ReadU32(_window, Rel(GodsFormat.OffGold)), (uint)int.MaxValue);
        set
        {
            uint v = (uint)Math.Clamp(value, 0, GodsFormat.MaxGold);
            int i = Rel(GodsFormat.OffGold);
            if (GodsFormat.ReadU32(_window, i) == v) return;
            GodsFormat.WriteU32(_window, i, v);
            _flush?.Invoke(GodsFormat.OffGold, new[] { _window[i], _window[i + 1], _window[i + 2], _window[i + 3] });
        }
    }

    /// <summary>Player Score (<c>DGROUP:0x03A7..0x03AA</c>, 4-byte packed BCD, <c>0..99,999,999</c>).</summary>
    public int Score
    {
        get => GodsFormat.ReadBcd32(_window, Rel(GodsFormat.OffScoreBcd));
        set
        {
            int clamped = Math.Clamp(value, 0, GodsFormat.MaxScore);
            int i = Rel(GodsFormat.OffScoreBcd);
            if (GodsFormat.ReadBcd32(_window, i) == clamped) return;
            GodsFormat.WriteBcd32(_window, i, clamped);
            _flush?.Invoke(GodsFormat.OffScoreBcd, new[] { _window[i], _window[i + 1], _window[i + 2], _window[i + 3] });
        }
    }

    /// <summary>Total equipped weapon firepower (<c>DGROUP:0x019C</c>, <c>uint16</c> LE).</summary>
    public int Firepower
    {
        get => GetU16(GodsFormat.OffFirepower);
        set => SetU16(GodsFormat.OffFirepower, value, 0, ushort.MaxValue);
    }

    // --- position & stage ----------------------------------------------------

    /// <summary>Player X in pixels (<c>DGROUP:0x015C</c>, <c>int16</c> LE).</summary>
    public int PlayerX
    {
        get => GetI16(GodsFormat.OffPlayerX);
        set => SetI16(GodsFormat.OffPlayerX, value, 0, short.MaxValue);
    }

    /// <summary>Player Y in pixels (<c>DGROUP:0x015E</c>, <c>int16</c> LE).</summary>
    public int PlayerY
    {
        get => GetI16(GodsFormat.OffPlayerY);
        set => SetI16(GodsFormat.OffPlayerY, value, 0, short.MaxValue);
    }

    /// <summary>Respawn X in pixels (<c>DGROUP:0x0150</c>, <c>int16</c> LE).</summary>
    public int RespawnX
    {
        get => GetI16(GodsFormat.OffRespawnX);
        set => SetI16(GodsFormat.OffRespawnX, value, 0, short.MaxValue);
    }

    /// <summary>Respawn Y in pixels (<c>DGROUP:0x0152</c>, <c>int16</c> LE).</summary>
    public int RespawnY
    {
        get => GetI16(GodsFormat.OffRespawnY);
        set => SetI16(GodsFormat.OffRespawnY, value, 0, short.MaxValue);
    }

    /// <summary>Checkpoint X in pixels (<c>DGROUP:0x013C</c>, <c>int16</c> LE).</summary>
    public int CheckpointX
    {
        get => GetI16(GodsFormat.OffCheckpointX);
        set => SetI16(GodsFormat.OffCheckpointX, value, 0, short.MaxValue);
    }

    /// <summary>Checkpoint Y in pixels (<c>DGROUP:0x013E</c>, <c>int16</c> LE).</summary>
    public int CheckpointY
    {
        get => GetI16(GodsFormat.OffCheckpointY);
        set => SetI16(GodsFormat.OffCheckpointY, value, 0, short.MaxValue);
    }

    /// <summary>Current level number (<c>DGROUP:0x0042</c>, <c>1..4</c>).</summary>
    public int LevelNumber
    {
        get => GetU8(GodsFormat.OffLevelNumber);
        set => SetU8(GodsFormat.OffLevelNumber, value, 1, 4);
    }

    /// <summary>Current world section sub-index (<c>DGROUP:0x034F</c>, <c>0..2</c> = World 1..3).</summary>
    public int WorldSubIndex
    {
        get => GetU8(GodsFormat.OffWorldSubIndex);
        set => SetU8(GodsFormat.OffWorldSubIndex, value, 0, 2);
    }

    // --- carried inventory slots (0..3) --------------------------------------

    /// <summary>Carried inventory slot 0 (<c>DGROUP:0x0160</c>, <c>-1</c> = Empty, <c>0..130</c> = Object ID).</summary>
    public short InventorySlot0
    {
        get => GetI16(GodsFormat.OffInventorySlots);
        set => SetI16(GodsFormat.OffInventorySlots, value, -1, 130);
    }

    /// <summary>Carried inventory slot 1 (<c>DGROUP:0x0162</c>, <c>-1</c> = Empty, <c>0..130</c> = Object ID).</summary>
    public short InventorySlot1
    {
        get => GetI16(GodsFormat.OffInventorySlots + 2);
        set => SetI16(GodsFormat.OffInventorySlots + 2, value, -1, 130);
    }

    /// <summary>Carried inventory slot 2 (<c>DGROUP:0x0164</c>, <c>-1</c> = Empty, <c>0..130</c> = Object ID).</summary>
    public short InventorySlot2
    {
        get => GetI16(GodsFormat.OffInventorySlots + 4);
        set => SetI16(GodsFormat.OffInventorySlots + 4, value, -1, 130);
    }

    /// <summary>Carried inventory slot 3 (<c>DGROUP:0x0166</c>, <c>-1</c> = Empty, <c>0..130</c> = Object ID).</summary>
    public short InventorySlot3
    {
        get => GetI16(GodsFormat.OffInventorySlots + 6);
        set => SetI16(GodsFormat.OffInventorySlots + 6, value, -1, 130);
    }

    // --- equipped weapon slots (0..2 at 0xDCF6, 0xDD88, 0xDE1A) --------------

    private void SetWeaponSlot(int slotIndex, int dgroupOffset, short value)
    {
        short v = (short)Math.Clamp((int)value, -1, 10);
        if (_weaponSlots[slotIndex] == v) return;
        _weaponSlots[slotIndex] = v;
        _flush?.Invoke(dgroupOffset, new[] { (byte)v, (byte)(v >> 8) });
    }

    /// <summary>Primary equipped weapon ID (<c>DGROUP:0xDCF6</c>, <c>-1</c> = Empty, <c>0..10</c> = Weapon ID).</summary>
    public short WeaponSlot0
    {
        get => _weaponSlots[0];
        set => SetWeaponSlot(0, GodsFormat.OffWeaponSlot0, value);
    }

    /// <summary>Secondary equipped weapon ID (<c>DGROUP:0xDD88</c>, <c>-1</c> = Empty, <c>0..10</c> = Weapon ID).</summary>
    public short WeaponSlot1
    {
        get => _weaponSlots[1];
        set => SetWeaponSlot(1, GodsFormat.OffWeaponSlot1, value);
    }

    /// <summary>Tertiary equipped weapon ID (<c>DGROUP:0xDE1A</c>, <c>-1</c> = Empty, <c>0..10</c> = Weapon ID).</summary>
    public short WeaponSlot2
    {
        get => _weaponSlots[2];
        set => SetWeaponSlot(2, GodsFormat.OffWeaponSlot2, value);
    }

    // --- bulk actions --------------------------------------------------------

    /// <summary>Restores health to 24/24, sets alive flag to 1, grants shield invulnerability, and tops lives up to 99.</summary>
    public void FullHealAndShield()
    {
        Health = GodsFormat.MaxHealth;
        AliveFlag = 1;
        ShieldTimer = GodsFormat.DefaultShieldTicks;
        FlashTimer = GodsFormat.DefaultFlashTicks;
        FallTicks = 0;
        if (Lives < 9) Lives = 9;
    }

    /// <summary>Activates the 2× Giant Jump buff (<c>DGROUP:0x0156 = 3000</c>) and resets the fall-damage counter (<c>DGROUP:0x0158 = 0</c>).</summary>
    public void ActivateSuperJump()
    {
        GiantJumpTimer = GodsFormat.DefaultGiantJumpTicks;
        FallTicks = 0;
    }

    /// <summary>Sets Gold to the engine maximum (500,000).</summary>
    public void MaxWealth()
    {
        Gold = GodsFormat.MaxGold;
    }

    /// <summary>Equips Lightning Bolt (4), Hunter (8), and Magic Axe (9) across the three weapon slots.</summary>
    public void EquipBestWeapons()
    {
        WeaponSlot0 = 4; // Lightning Bolt
        WeaponSlot1 = 8; // Hunter (Homing)
        WeaponSlot2 = 9; // Magic Axe (Through Walls)
        Firepower = 900;
    }

    /// <summary>Maximizes health, shield, Giant Jump, 99 lives, 500,000 gold, and equips the best 3-weapon loadout.</summary>
    public void MaxEverything()
    {
        FullHealAndShield();
        ActivateSuperJump();
        Lives = GodsFormat.MaxLives;
        MaxWealth();
        EquipBestWeapons();
    }

    /// <summary>Saves the current player X/Y into both the respawn and checkpoint coordinates.</summary>
    public void SetCheckpointHere()
    {
        int x = PlayerX;
        int y = PlayerY;
        RespawnX = x;
        RespawnY = y;
        CheckpointX = x;
        CheckpointY = y;
    }

    /// <summary>Teleports the player back to the current respawn X/Y.</summary>
    public void TeleportToRespawn()
    {
        PlayerX = RespawnX;
        PlayerY = RespawnY;
    }
}
