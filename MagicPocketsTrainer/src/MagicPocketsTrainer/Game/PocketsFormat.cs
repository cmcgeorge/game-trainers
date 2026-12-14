using System.Text;

namespace MagicPocketsTrainer.Game;

/// <summary>
/// The reverse-engineered layout of <c>Magic Pockets</c>'s live data segment (<c>DGROUP</c>).
///
/// <para><c>POCKETS.EXE</c> (49,150 bytes on disk) is packed with Rob Northern Computing ProPack
/// (<c>RNC\x01</c>, Method 1) and unpacks in memory to a 448,242-byte (<c>0x6D6F2</c>) image.
/// Its entry routine at <c>0000:002D</c> sets <c>DS = ES = load_seg + 0x5DCD</c> and saves
/// <c>DS</c> at <c>DGROUP:0x8C74</c>. Only the load segment moves between DOSBox sessions, so
/// every game state variable sits at a constant <c>DGROUP</c> offset.</para>
///
/// <para>Every offset below was pinned directly from the unpacked x86 instruction stream of
/// <c>POCKETS.EXE</c> — see <c>docs/ReverseEngineering.md</c>.</para>
/// </summary>
public static class PocketsFormat
{
    /// <summary>Paragraph delta from the MZ load segment to <c>DGROUP</c> (<c>0000:002D</c>).</summary>
    public const int DgroupParagraphDelta = 0x5DCD;

    /// <summary>Byte offset where <c>DGROUP</c> begins inside the unpacked 448,242-byte image.</summary>
    public const int UnpackedDgroupLinearOffset = 0x5DCD0;

    /// <summary>Length of <c>DGROUP</c> in the unpacked image (<c>0x6D6F2 - 0x5DCD0 = 0xFA22</c> = 64,034 bytes).</summary>
    public const int DataSegmentSize = 0xFA22;

    // --- live state offsets inside DGROUP ------------------------------------

    /// <summary>
    /// Current score (<c>uint16</c> LE). Formatted by <c>0000:0A10</c> using the divisor table at
    /// <c>DGROUP:0xEDCC..0xEDD4</c> (<c>1, 10, 100, 1000, 10000</c>) into the 5-digit HUD buffer
    /// at <c>DGROUP:0xE6C4..0xE6C8</c>. [Static]
    /// </summary>
    public const int OffScore = 0x8B75;

    /// <summary>High score (<c>uint16</c> LE, updated at <c>0000:0B2F</c>). [Static]</summary>
    public const int OffHighScore = 0x8B79;

    /// <summary>
    /// Next 1,000-point bonus threshold (<c>uint16</c> LE). Advances in steps of <c>0x03E8</c> (1,000)
    /// at <c>0000:09E1</c>; triggers the 1,000-pt bonus handler (<c>0000:0A89</c>) and awards an extra
    /// life at <c>0x2710</c> (10,000 pts, <c>0000:09F9</c>). [Static]
    /// </summary>
    public const int OffNextBonusThreshold = 0x8B7F;

    /// <summary>Primary 50-point star-spawn score threshold (<c>uint16</c> LE, <c>0000:09C0</c>). [Static]</summary>
    public const int OffStarThreshold1 = 0x8B83;

    /// <summary>Secondary 50-point star-spawn score threshold (<c>uint16</c> LE, <c>0000:5175</c>). [Static]</summary>
    public const int OffStarThreshold2 = 0x8B85;

    /// <summary>
    /// Current world (<c>uint16</c> LE): <c>0</c> = attract/demo, <c>1</c> = Cave, <c>2</c> = Jungle,
    /// <c>3</c> = River, <c>4</c> = Mountain (<c>0000:00CD</c>, <c>0000:0770</c>). [Static]
    /// </summary>
    public const int OffWorld = 0x8B89;

    /// <summary>Current stage/section within the world (<c>uint16</c> LE, <c>1..9</c>, <c>0000:00D3</c>). [Static]</summary>
    public const int OffStage = 0x8B8B;

    /// <summary>Weapon charge tick countdown (<c>byte</c>, <c>0000:22E7</c>). [Static]</summary>
    public const int OffChargeCountdown = 0x8B8F;

    /// <summary>
    /// Weapon charge delay (<c>byte</c>): starts at <c>6</c>, reduced by <c>2</c> down to <c>2</c>
    /// (fastest) by power-up <c>0x18</c> at <c>0000:588F</c> and <c>0000:0AA0</c>. [Static]
    /// </summary>
    public const int OffChargeDelay = 0x8B90;

    /// <summary>
    /// Current weapon charge (<c>byte</c>, <c>0..31</c> = <c>0x00..0x1F</c>). Thresholds at
    /// <c>0000:230B..2328</c>: <c>&lt; 8</c> small, <c>&lt; 16</c> medium, <c>&lt; 24</c> large,
    /// <c>&gt;= 24</c> max whirlwind/ground-pound. [Static]
    /// </summary>
    public const int OffWeaponCharge = 0x8B91;

    /// <summary>
    /// Weapon charge step (<c>byte</c>): starts at <c>1</c>, increased up to <c>3</c> (fastest)
    /// by power-up <c>0x19</c> at <c>0000:58A6</c> and <c>0000:0AA5</c>. [Static]
    /// </summary>
    public const int OffChargeStep = 0x8B93;

    /// <summary>
    /// Equipped world weapon type (<c>byte</c>): <c>4</c> = Cave Whirlwind (<c>0000:0C4C</c>). [Static]
    /// </summary>
    public const int OffWeaponType = 0x8B97;

    /// <summary>
    /// Active suit / vehicle mode (<c>byte</c>, <c>0000:2038</c>, <c>0000:5826..5879</c>):
    /// <c>0x00</c> = On Foot, <c>0x01</c>/<c>0x03</c> = Bicycle, <c>0x15</c> = Space Hopper,
    /// <c>0x1A</c> = Diving Helmet, <c>0x21</c>/<c>0x41</c>/<c>0x43</c> = Super Cape Flight. [Static]
    /// </summary>
    public const int OffSuitState = 0x8B98;

    /// <summary>
    /// Player status / invulnerability timer (<c>byte</c>): set to <c>0x66</c> (102 ticks) on
    /// spawn/teleport (<c>0000:0C47</c>, <c>0000:072E</c>), ticks down to <c>0</c> (normal vulnerable);
    /// <c>0x45</c> = dying (<c>0000:4605</c>). [Static]
    /// </summary>
    public const int OffPlayerStatus = 0x8BA1;

    /// <summary>
    /// Super mode / 1,000-pt bonus trigger flag (<c>byte</c>): set to <c>1</c> by pickup <c>0x67</c>
    /// at <c>0000:58FB</c>, triggers <c>0000:0A89</c> on the next frame (<c>0000:22C0</c>). [Static]
    /// </summary>
    public const int OffSuperBonusTrigger = 0x8BA4;

    /// <summary>
    /// Pause flag (<c>byte</c>): <c>0x00</c> = running, <c>0xFF</c> = paused (toggled by <c>P</c> at <c>0000:093B</c>). [Static]
    /// </summary>
    public const int OffPauseFlag = 0x8BA5;

    /// <summary>
    /// Control mode (<c>byte</c>): <c>0xFF</c> = player control, <c>0x01</c> = autoplay attract demo,
    /// <c>0x00</c> = demo recording (<c>0000:00ED</c>, <c>0000:08D3</c>). [Static]
    /// </summary>
    public const int OffControlMode = 0x8BAA;

    /// <summary>Stage timer sub-ticks (<c>byte</c>, <c>0..49</c> at 50 Hz, <c>0000:1E50</c>). [Static]</summary>
    public const int OffTimerSubTicks = 0x8BAC;

    /// <summary>Stage timer seconds (<c>byte</c>, <c>0..59</c>, <c>0000:1E5C</c>; +15s pickup at <c>0000:56F5</c>). [Static]</summary>
    public const int OffTimerSeconds = 0x8BAD;

    /// <summary>Stage timer minutes (<c>byte</c>, <c>0..59</c>, <c>0000:1E6A</c>). [Static]</summary>
    public const int OffTimerMinutes = 0x8BAE;

    /// <summary>Toy / power-up tier (<c>byte</c>, <c>0..3</c>, incremented by item <c>0x1B</c> at <c>0000:57BD</c>). [Static]</summary>
    public const int OffPowerUpTier = 0x8BB1;

    /// <summary>
    /// Player damage / hits taken counter (<c>byte</c>): zeroed at stage init (<c>0000:0C08</c>) and
    /// full heal (<c>0000:5762</c>), incremented on enemy hit (<c>0000:263A</c>, <c>0000:45D1</c>). [Static]
    /// </summary>
    public const int OffDamageTaken = 0x8BB3;

    /// <summary>
    /// Candy / sweets charge counter (<c>uint16</c> LE, <c>0..100</c>; spawns bonus at 100 at <c>0000:4000</c>). [Static]
    /// </summary>
    public const int OffCandyCharge = 0x8BF0;

    /// <summary>
    /// Next shot projectile type (<c>uint16</c> LE): <c>0x17</c> small, <c>0x18</c> medium,
    /// <c>0x19</c> large, <c>0x1A</c> max whirlwind (<c>0000:230B..2328</c>). [Static]
    /// </summary>
    public const int OffNextShotSize = 0x8BF2;

    /// <summary>
    /// Gold stars collected toward the end-of-stage bonus (<c>uint16</c> LE, <c>0..6</c>, incremented
    /// by item <c>0x14</c> at <c>0000:5795</c>). [Static]
    /// </summary>
    public const int OffStarsCollected = 0x8BFE;

    /// <summary>
    /// Smart Bomb / special weapon charges (<c>byte</c>, set to <c>4</c> at <c>0000:0A90</c>, +5 by
    /// item <c>0x1A</c> at <c>0000:57E4</c>). [Static]
    /// </summary>
    public const int OffSmartBombs = 0x8C02;

    /// <summary>
    /// Held pocket special item (<c>byte</c>, <c>0000:402E..4076</c>):
    /// <c>0x00</c> = Empty, <c>0x0E</c> = Bubblegum, <c>0x1B</c> = Teleport,
    /// <c>0x1D</c> = Snowstorm, <c>0x27</c> = Laser, <c>0x40</c> = Smart Bomb. [Static]
    /// </summary>
    public const int OffPocketItem = 0x8C03;

    /// <summary>
    /// Teleport charges (<c>byte</c>, incremented by item <c>0x1F</c> at <c>0000:5805</c>, consumed at <c>0000:4065</c>). [Static]
    /// </summary>
    public const int OffTeleportCharges = 0x8C09;

    /// <summary>
    /// Remaining lives (<c>byte</c>, initialized at <c>0000:0B5F..0B64</c>, decremented on death at
    /// <c>0000:4635</c>, incremented by extra-life pickup <c>0x66</c> at <c>0000:58D2</c> and 10,000-pt
    /// bonus at <c>0000:09FE</c>, rendered to HUD at <c>0000:4733</c>). [Static]
    /// </summary>
    public const int OffLives = 0x8C0A;

    /// <summary>
    /// Golden chalices / trophies collected (<c>byte</c>, incremented by pickup <c>0x56</c> at <c>0000:56E4</c>). [Static]
    /// </summary>
    public const int OffChalices = 0x8C0D;

    /// <summary>Start of the contiguous scalar state window polled each tick.</summary>
    public const int WindowStart = OffScore;

    /// <summary>Length of the contiguous scalar state window (<c>0x8C0D + 1 - 0x8B75 = 0x99</c> = 153 bytes).</summary>
    public const int WindowLength = OffChalices + 1 - WindowStart;

    // --- caps & constants ----------------------------------------------------

    /// <summary>Maximum weapon charge value (<c>0x1F</c> = 31, <c>0000:22FE</c>).</summary>
    public const int MaxWeaponCharge = 0x1F;

    /// <summary>Minimum weapon charge delay (fastest charge speed, <c>0000:5895</c>).</summary>
    public const int FastestChargeDelay = 2;

    /// <summary>Default weapon charge delay at stage start (<c>0000:0C42</c>).</summary>
    public const int DefaultChargeDelay = 6;

    /// <summary>Maximum weapon charge step per tick (<c>0000:58AC</c>).</summary>
    public const int FastestChargeStep = 3;

    /// <summary>Default weapon charge step at stage start (<c>0000:0C47</c>).</summary>
    public const int DefaultChargeStep = 1;

    /// <summary>Spawn/teleport invulnerability timer value (<c>0x66</c> = 102 ticks, <c>0000:0C47</c>).</summary>
    public const int InvulnerableTicks = 0x66;

    /// <summary>Maximum stars displayed on the HUD (<c>0000:5795</c>).</summary>
    public const int MaxStars = 6;

    /// <summary>Maximum power-up tier (<c>0000:57BD</c>).</summary>
    public const int MaxPowerUpTier = 3;

    /// <summary>Candy charge threshold that triggers a bonus spawn (<c>0000:4000</c>).</summary>
    public const int MaxCandyCharge = 100;

    /// <summary>Generous lives cap (single-digit HUD glyph plus reserve).</summary>
    public const int MaxLives = 9;

    /// <summary>Hard ceiling for a byte counter.</summary>
    public const int ByteCeiling = byte.MaxValue;

    /// <summary>Hard ceiling for the 16-bit score counter (<c>65,535</c>).</summary>
    public const int ScoreCeiling = ushort.MaxValue;

    /// <summary>"Max" target for score that stays cleanly within the 5-digit HUD display.</summary>
    public const int MaxDisplayScore = 60_000;

    // --- anchors in DGROUP ---------------------------------------------------

    /// <summary>A static byte sequence inside <c>DGROUP</c> together with its offset.</summary>
    public sealed record Anchor(string Name, byte[] Bytes, int DgroupOffset);

    private static byte[] Ascii(string s) => Encoding.ASCII.GetBytes(s);

    /// <summary>
    /// Primary anchor: the asset filename table at <c>DGROUP:0x8CAB</c> (<c>"data\soundbnk.pin\0data\player.pin"</c>).
    /// Sits 156 bytes after the end of the live state window, in the same 4 KB page. [Static]
    /// </summary>
    public static readonly Anchor PrimaryAnchor =
        new("asset filename table", Ascii("data\\soundbnk.pin\0data\\player.pin"), 0x8CAB);

    /// <summary>
    /// Corroborating literals in <c>DGROUP</c> at fixed distances from <see cref="PrimaryAnchor"/>. [Static]
    /// </summary>
    public static readonly Anchor[] Validators =
    {
        new("sound error literal", Ascii("Error - Sound card not installed."), 0x8D4A),
        new("disk fault literal", Ascii("Error - Disk fault."), 0x8D6F),
        new("keyboard scancode table", Ascii("_@1234567890____QWERTYUIOP__|_ASDFGHJKL"), 0xED6A),
        new("level asset table", Ascii("data\\level0.pin\0data\\new1.pin"), 0xF912),
    };

    /// <summary>Minimum corroborating validators required to accept a candidate <c>DGROUP</c>.</summary>
    public const int MinValidators = 2;

    // --- little-endian accessors & helpers -----------------------------------

    /// <summary>Reads the byte at <paramref name="off"/>.</summary>
    public static byte ReadU8(byte[] b, int off) => b[off];

    /// <summary>Reads the little-endian 16-bit unsigned integer at <paramref name="off"/>.</summary>
    public static ushort ReadU16(byte[] b, int off) => (ushort)(b[off] | (b[off + 1] << 8));

    /// <summary>Writes the little-endian 16-bit unsigned integer at <paramref name="off"/>.</summary>
    public static void WriteU16(byte[] b, int off, ushort v)
    {
        b[off] = (byte)v;
        b[off + 1] = (byte)(v >> 8);
    }

    /// <summary>Composes minutes and seconds into total stage seconds.</summary>
    public static int ComposeTimerSeconds(int minutes, int seconds) =>
        Math.Clamp(minutes, 0, 59) * 60 + Math.Clamp(seconds, 0, 59);

    /// <summary>Splits total seconds (<c>0..3599</c>) into <c>(Minutes, Seconds)</c>.</summary>
    public static (byte Minutes, byte Seconds) SplitTimerSeconds(int totalSeconds)
    {
        int clamped = Math.Clamp(totalSeconds, 0, 59 * 60 + 59);
        return ((byte)(clamped / 60), (byte)(clamped % 60));
    }

    /// <summary>
    /// Validates whether a <see cref="WindowLength"/>-byte read starting at <see cref="WindowStart"/>
    /// looks like a live or freshly initialized <c>Magic Pockets</c> state block.
    /// </summary>
    public static bool LooksLikeLiveState(byte[] window)
    {
        if (window == null || window.Length < WindowLength) return false;

        int Rel(int dgroupOffset) => dgroupOffset - WindowStart;

        ushort world = ReadU16(window, Rel(OffWorld));
        ushort stage = ReadU16(window, Rel(OffStage));
        if (world > 4) return false;
        if (stage > 9) return false;

        byte charge = window[Rel(OffWeaponCharge)];
        if (charge > MaxWeaponCharge) return false;

        byte delay = window[Rel(OffChargeDelay)];
        if (delay > 10) return false;

        byte step = window[Rel(OffChargeStep)];
        if (step > 10) return false;

        byte sec = window[Rel(OffTimerSeconds)];
        byte min = window[Rel(OffTimerMinutes)];
        if (sec > 59 || min > 59) return false;

        byte control = window[Rel(OffControlMode)];
        if (control != 0x00 && control != 0x01 && control != 0xFF) return false;

        return true;
    }
}
