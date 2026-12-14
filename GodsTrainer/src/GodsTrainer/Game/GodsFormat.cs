using System.Text;

namespace GodsTrainer.Game;

/// <summary>
/// Data-segment (<c>DGROUP</c>) layout and static anchors for <c>GAME.EXE</c>
/// (Gods — Renegade Software / The Bitmap Brothers, 1991, MS-DOS).
///
/// <para><c>GODS.EXE</c> is a launcher that chains <c>GAME.EXE</c> (65,529 bytes,
/// EXEPACK-compressed, unpacking to 142,064 bytes = <c>0x22AF0</c>). At entry
/// (<c>0000:0000</c>), <c>GAME.EXE</c> sets <c>DS = load_seg + 0x0DF7</c>
/// (<c>mov ax, 0x0DF7 / mov ds, ax</c> at <c>0000:0000..0004</c>) and
/// <c>SS = load_seg + 0x1D34</c>. Every global variable and static string table
/// therefore sits at a fixed offset in <c>DGROUP</c> (unpacked image offset
/// <c>0x0DF70 + dgroupOffset</c>, <c>0xF090</c> = 61,584 bytes long).</para>
///
/// <para>All offsets below were pinned directly from the unpacked 16-bit x86
/// disassembly of <c>GAME.EXE</c> and carry a <c>[Static]</c> confidence marker.</para>
/// </summary>
public static class GodsFormat
{
    // --- segment geometry ----------------------------------------------------

    /// <summary>Paragraph offset of <c>DGROUP</c> from the unpacked image base (<c>0000:0000</c>).</summary>
    public const int DgroupParagraphDelta = 0x0DF7;

    /// <summary>Byte offset of <c>DGROUP:0000</c> inside the 142,064-byte unpacked image (<c>0x0DF70</c>).</summary>
    public const int UnpackedDgroupLinearOffset = DgroupParagraphDelta * 16;

    /// <summary>Size of <c>DGROUP</c> in the unpacked image (<c>0x1D000 - 0x0DF70 = 0xF090</c> = 61,584 bytes).</summary>
    public const int DataSegmentSize = 0xF090;

    // --- DGROUP live state offsets (0x000A..0x03AA) --------------------------

    /// <summary>
    /// Viewport camera X in pixels (<c>int16</c> LE, <c>0000:04B1</c>). [Static]
    /// </summary>
    public const int OffCameraX = 0x000A;

    /// <summary>
    /// Viewport camera Y in pixels (<c>int16</c> LE, <c>0000:04B5</c>). [Static]
    /// </summary>
    public const int OffCameraY = 0x000C;

    /// <summary>
    /// Current level number (<c>byte</c>, <c>1..4</c>; <c>1</c> in the playable demo, <c>0000:2AA2</c>). [Static]
    /// </summary>
    public const int OffLevelNumber = 0x0042;

    /// <summary>
    /// Level checkpoint / start X in pixels (<c>int16</c> LE, <c>0000:0800</c>). [Static]
    /// </summary>
    public const int OffCheckpointX = 0x013C;

    /// <summary>
    /// Level checkpoint / start Y in pixels (<c>int16</c> LE, <c>0000:0804</c>). [Static]
    /// </summary>
    public const int OffCheckpointY = 0x013E;

    /// <summary>
    /// Shield / invulnerability timer (<c>int16</c> LE, <c>-1</c> = inactive, <c>&gt;= 0</c> = active shield ticks,
    /// decremented at <c>0000:083A</c> and checked on damage at <c>0000:1A5A</c>). [Static]
    /// </summary>
    public const int OffShieldTimer = 0x014A;

    /// <summary>
    /// Respawn X coordinate in pixels (<c>int16</c> LE, copied to <c>0x015C</c> on respawn at <c>0000:0808</c>). [Static]
    /// </summary>
    public const int OffRespawnX = 0x0150;

    /// <summary>
    /// Respawn Y coordinate in pixels (<c>int16</c> LE, copied to <c>0x015E</c> on respawn at <c>0000:080C</c>). [Static]
    /// </summary>
    public const int OffRespawnY = 0x0152;

    /// <summary>
    /// Post-hit invulnerability / flash countdown (<c>uint16</c> LE, decremented at <c>0000:0844</c>). [Static]
    /// </summary>
    public const int OffFlashTimer = 0x0154;

    /// <summary>
    /// Giant Jump active timer (<c>uint16</c> LE at <c>DGROUP:0x0156</c>; <c>0</c> = normal jump,
    /// <c>&gt; 0</c> = active Giant Jump buff, set to <c>0x0154</c> = 340 ticks by Magic Potion #47 at
    /// <c>0000:59AF</c>, decremented once per tick at <c>0000:01E4..01ED</c>, and tested at <c>0000:4678</c>,
    /// <c>0000:4877</c>, <c>0000:4983</c>, and <c>0000:4AA0</c> where non-zero subtracts the upward
    /// velocity delta from <c>PlayerY</c> a second time per tick). [Static]
    /// </summary>
    public const int OffGiantJumpTimer = 0x0156;

    /// <summary>
    /// Fall distance tick counter (<c>int16</c> LE at <c>DGROUP:0x0158</c>; incremented on each falling tick
    /// at <c>0000:42D3</c>, <c>0000:4366</c>, and <c>0000:43D5</c>, and checked on landing at <c>0000:4333</c>
    /// where any value above <c>20</c> (<c>0x0014</c>) deals <c>(FallTicks - 20) &gt;&gt; 1</c> fall damage
    /// to <see cref="OffHealth"/>). [Static]
    /// </summary>
    public const int OffFallTicks = 0x0158;

    /// <summary>
    /// Player X coordinate in pixels (<c>int16</c> LE; tile column = <c>X &gt;&gt; 5</c>, <c>0000:0810</c>). [Static]
    /// </summary>
    public const int OffPlayerX = 0x015C;

    /// <summary>
    /// Player Y coordinate in pixels (<c>int16</c> LE; tile row = <c>Y &gt;&gt; 4</c>, <c>0000:0814</c>). [Static]
    /// </summary>
    public const int OffPlayerY = 0x015E;

    /// <summary>
    /// Carried inventory slots <c>0..3</c> (<c>4 × int16</c> LE at <c>0x0160..0x0167</c>;
    /// <c>-1</c> / <c>0xFFFF</c> = empty, otherwise object ID <c>0..130</c> into <c>OBJECTS.001</c>,
    /// <c>0000:081E</c>, <c>0000:672A</c>). [Static]
    /// </summary>
    public const int OffInventorySlots = 0x0160;

    /// <summary>Number of carried inventory slots (<c>4</c>, <c>int16</c> each).</summary>
    public const int InventorySlotCount = 4;

    /// <summary>
    /// Next extra-life score threshold (4 bytes packed BCD at <c>0x0168..0x016B</c>, compared against
    /// <see cref="OffScoreBcd"/> at <c>0000:0D10..0D15</c>). [Static]
    /// </summary>
    public const int OffExtraLifeBcd = 0x0168;

    /// <summary>
    /// Next bonus-gem score threshold (4 bytes packed BCD at <c>0x016C..0x016F</c>, compared against
    /// <see cref="OffScoreBcd"/> at <c>0000:0D5C..0D61</c>). [Static]
    /// </summary>
    public const int OffBonusGemBcd = 0x016C;

    /// <summary>
    /// Player health / energy (<c>int16</c> LE, <c>0..24</c> = <c>0x00..0x18</c>, where <c>24</c> is full
    /// health across 3 heart bars of 8 units; initialized to <c>0x0018</c> at <c>0000:0828</c> and clamped
    /// to <c>0x0018</c> by healing potions at <c>0000:19E2</c>). [Static]
    /// </summary>
    public const int OffHealth = 0x0174;

    /// <summary>
    /// Gold / treasure wealth (<c>uint32</c> LE as low word at <c>0x0176</c> and high word at <c>0x0178</c>,
    /// clamped to <c>0x0007A120</c> = <c>500,000</c> at <c>0000:0BA6..0BBD</c>, rendered as 6 decimal digits
    /// at HUD row Y=17 at <c>0000:0BC9</c>, and spent in the Shop at <c>0000:65A0</c>/<c>0000:66B7</c>). [Static]
    /// </summary>
    public const int OffGold = 0x0176;

    /// <summary>
    /// Player alive flag (<c>int16</c> LE: <c>1</c> = alive, <c>0</c> or <c>-1</c> = dead/dying, <c>0000:082E</c>). [Static]
    /// </summary>
    public const int OffAliveFlag = 0x017C;

    /// <summary>
    /// Total equipped weapon firepower (<c>uint16</c> LE, summed across the 3 weapon slots at <c>0000:8AC1</c>). [Static]
    /// </summary>
    public const int OffFirepower = 0x019C;

    /// <summary>
    /// Remaining lives (<c>int16</c> LE, initialized to <c>3</c> at <c>0000:07F2</c>, decremented on death at
    /// <c>0000:091E</c>, capped at <c>99</c> for HUD display at <c>0000:0B1E</c>). [Static]
    /// </summary>
    public const int OffLives = 0x0206;

    /// <summary>
    /// Jump arc phase byte offset (<c>byte</c> at <c>DGROUP:0x034A</c>, <c>0x00..0x2C</c>, incremented by <c>2</c>
    /// each jump tick to index <see cref="OffJumpVelocityTable"/> at <c>0000:466C</c>, <c>0000:486B</c>,
    /// <c>0000:4977</c>, and <c>0000:4A94</c>). [Static]
    /// </summary>
    public const int OffJumpPhase = 0x034A;

    /// <summary>
    /// Current world / section sub-index within the level (<c>byte</c>, <c>0..2</c>, <c>0000:2AC4</c>). [Static]
    /// </summary>
    public const int OffWorldSubIndex = 0x034F;

    /// <summary>
    /// Currently highlighted inventory slot cursor (<c>byte</c>, <c>0..3</c>, <c>0000:0D9E</c>). [Static]
    /// </summary>
    public const int OffSelectedSlot = 0x0358;

    /// <summary>
    /// Player animation / physics state machine (<c>byte</c> at <c>DGROUP:0x0369</c>; <c>0x00..0x01</c> = standing/walking,
    /// <c>0x08..0x09</c> = jumping, <c>0x0A..0x0C</c> = falling, <c>0x0D..0x0E</c> = climbing/crouching,
    /// <c>0x10..0x11</c> = landing). [Static]
    /// </summary>
    public const int OffPlayerState = 0x0369;

    /// <summary>
    /// Player Score (4 bytes packed little-endian BCD at <c>0x03A7..0x03AA</c>, 8 decimal digits
    /// <c>0..99,999,999</c>; incremented via <c>adc al, ... / daa</c> at <c>0000:0CAB..0CDF</c>,
    /// rendered at HUD row Y=5 at <c>0000:0C2A..0CA7</c>, and compared against <see cref="OffExtraLifeBcd"/>
    /// at <c>0000:0D10</c>). [Static]
    /// </summary>
    public const int OffScoreBcd = 0x03A7;

    /// <summary>Start of the primary player state window (<c>0x000A</c>).</summary>
    public const int WindowStart = OffCameraX;

    /// <summary>Length of the primary player state window (<c>0x03AA + 4 - 0x000A = 0x03A4</c> = 932 bytes).</summary>
    public const int WindowLength = OffScoreBcd + 4 - WindowStart;

    // --- Jump velocity curve table & equipped weapon slots -------------------

    /// <summary>
    /// Base of the 23-word signed jump velocity curve table in <c>DGROUP</c> (<c>0xD908..0xD935</c>,
    /// 23 × <c>int16</c> LE = 46 bytes; indexed by <see cref="OffJumpPhase"/> at <c>0000:4669</c>,
    /// <c>0000:4868</c>, <c>0000:4974</c>, and <c>0000:4A91</c>). Indices <c>0..3</c> are take-off windup
    /// (<c>0</c>), indices <c>4..13</c> are the 9 upward ascent ticks (<c>6, 6, 5, 4, 4, 3, 2, 1, 1, 0</c>,
    /// summing to 32 pixels = 2 tiles normal or 64 pixels = 4 tiles with Giant Jump), and indices <c>14..22</c>
    /// are the 9 descent ticks (<c>-1, -1, -2, -3, -4, -4, -5, -6, -6</c>). [Static]
    /// </summary>
    public const int OffJumpVelocityTable = 0xD908;

    /// <summary>Number of 16-bit signed words in <see cref="OffJumpVelocityTable"/> (<c>23</c>).</summary>
    public const int JumpVelocityWordCount = 23;

    /// <summary>Byte length of <see cref="OffJumpVelocityTable"/> (<c>23 × 2 = 46</c> bytes).</summary>
    public const int JumpVelocityTableByteLength = JumpVelocityWordCount * 2;

    /// <summary>Default 23 signed 16-bit words at <c>DGROUP:0xD908</c> in unpacked <c>GAME.EXE</c>. [Static]</summary>
    public static readonly IReadOnlyList<short> DefaultJumpVelocityWords = new short[]
    {
        0, 0, 0, 0,
        6, 6, 5, 4, 4, 3, 2, 1, 1, 0,
        -1, -1, -2, -3, -4, -4, -5, -6, -6,
    };

    /// <summary>
    /// Builds the 46-byte (<see cref="JumpVelocityTableByteLength"/>) jump velocity curve table for
    /// <c>DGROUP:0xD908</c>, scaling the positive upward ascent steps (<c>indices 4..12</c>) by
    /// <paramref name="ascentPercent"/> (<c>100</c> = stock 32 px ascent; <c>150</c> = 1.5× / 48 px;
    /// <c>200</c> = 2× / 64 px; <c>300</c> = 3× / 96 px) using cumulative rounding so the total pixel
    /// ascent equals <c>(32 * ascentPercent + 50) / 100</c>, while keeping the descent steps
    /// (<c>indices 14..22</c>) at stock values so landing collision checks remain smooth.
    /// </summary>
    public static byte[] BuildJumpVelocityCurveBytes(int ascentPercent = 100)
    {
        int clampedPct = Math.Clamp(ascentPercent, MinJumpStrengthPercent, MaxJumpStrengthPercent);
        var bytes = new byte[JumpVelocityTableByteLength];
        int cumBase = 0;
        int prevScaledCum = 0;
        for (int i = 0; i < JumpVelocityWordCount; i++)
        {
            short baseVal = DefaultJumpVelocityWords[i];
            short scaled;
            if (baseVal > 0)
            {
                cumBase += baseVal;
                int nextScaledCum = (cumBase * clampedPct + 50) / 100;
                scaled = (short)Math.Clamp(nextScaledCum - prevScaledCum, 1, 24);
                prevScaledCum += scaled;
            }
            else
            {
                scaled = baseVal;
            }
            WriteI16(bytes, i * 2, scaled);
        }
        return bytes;
    }

    /// <summary>
    /// Computes the total upward vertical ascent in pixels for a given <paramref name="ascentPercent"/>
    /// and whether the 2× <see cref="OffGiantJumpTimer"/> buff is active.
    /// </summary>
    public static int ComputeJumpAscentPixels(int ascentPercent, bool giantJumpActive)
    {
        byte[] curve = BuildJumpVelocityCurveBytes(ascentPercent);
        int sum = 0;
        for (int i = 0; i < JumpVelocityWordCount; i++)
        {
            short v = ReadI16(curve, i * 2);
            if (v > 0) sum += v;
        }
        return giantJumpActive ? sum * 2 : sum;
    }

    /// <summary>
    /// Base of the 3 equipped weapon slot records in <c>DGROUP</c> (<c>0xDCF6</c>, stride <c>0x92</c> = 146 bytes:
    /// slot 0 at <c>0xDCF6</c>, slot 1 at <c>0xDD88</c>, slot 2 at <c>0xDE1A</c>). The first <c>int16</c> LE at
    /// <c>+0x00</c> holds the weapon index (<c>-1</c> = empty, <c>0..10</c> = weapon ID into <c>WEAPONS.001</c>,
    /// <c>0000:89DC..8AD5</c>). [Static]
    /// </summary>
    public const int OffWeaponSlotsBase = 0xDCF6;

    /// <summary>Stride of each equipped weapon slot structure (<c>0x92</c> = 146 bytes).</summary>
    public const int WeaponSlotStride = 0x0092;

    /// <summary>Number of active weapon slots (<c>3</c>: Primary, Secondary, Tertiary / Familiar).</summary>
    public const int WeaponSlotCount = 3;

    /// <summary>DGROUP offset of weapon slot 0 (<c>0xDCF6</c>).</summary>
    public const int OffWeaponSlot0 = OffWeaponSlotsBase;

    /// <summary>DGROUP offset of weapon slot 1 (<c>0xDD88</c>).</summary>
    public const int OffWeaponSlot1 = OffWeaponSlotsBase + WeaponSlotStride;

    /// <summary>DGROUP offset of weapon slot 2 (<c>0xDE1A</c>).</summary>
    public const int OffWeaponSlot2 = OffWeaponSlotsBase + 2 * WeaponSlotStride;

    /// <summary>
    /// Base of the 11-entry <c>WEAPONS.001</c> table loaded in <c>DGROUP</c> (<c>0xE29C</c>,
    /// 11 × 80-byte records = 880 bytes, byte-swapped from Atari ST big-endian on load at <c>0000:2D92..2DA7</c>). [Static]
    /// </summary>
    public const int OffWeaponTable = 0xE29C;

    // --- caps & constants ----------------------------------------------------

    /// <summary>Maximum player health (<c>24</c> = <c>0x18</c>, 3 hearts × 8 units, <c>0000:0828</c>).</summary>
    public const int MaxHealth = 24;

    /// <summary>Maximum gold enforced by the engine (<c>500,000</c> = <c>0x0007A120</c>, <c>0000:0BA6..0BBD</c>).</summary>
    public const int MaxGold = 500_000;

    /// <summary>Maximum lives displayed on the 2-digit HUD counter (<c>99</c>, <c>0000:0B1E</c>).</summary>
    public const int MaxLives = 99;

    /// <summary>Generous shield invulnerability timer (~60 seconds at 50 Hz).</summary>
    public const int DefaultShieldTicks = 3000;

    /// <summary>Generous post-hit flash invulnerability timer.</summary>
    public const int DefaultFlashTicks = 500;

    /// <summary>Stock Giant Jump potion timer (<c>0x0154</c> = 340 ticks at <c>0000:59AF</c>).</summary>
    public const int StockGiantJumpTicks = 0x0154;

    /// <summary>Generous Giant Jump timer for trainer freezes (~60 seconds at 50 Hz).</summary>
    public const int DefaultGiantJumpTicks = 3000;

    /// <summary>Fall distance threshold above which landing deals damage (<c>0x0014</c> = 20 ticks at <c>0000:4333</c>).</summary>
    public const int FallDamageThresholdTicks = 20;

    /// <summary>Minimum jump velocity curve scale percentage (<c>50%</c> = 0.5× ascent).</summary>
    public const int MinJumpStrengthPercent = 50;

    /// <summary>Default stock jump velocity curve scale percentage (<c>100%</c> = 1.0× ascent).</summary>
    public const int DefaultJumpStrengthPercent = 100;

    /// <summary>Maximum jump velocity curve scale percentage (<c>400%</c> = 4.0× ascent).</summary>
    public const int MaxJumpStrengthPercent = 400;

    /// <summary>Maximum 8-digit BCD score (<c>99,999,999</c>).</summary>
    public const int MaxScore = 99_999_999;

    /// <summary>Empty slot sentinel for inventory and weapon slots (<c>-1</c>).</summary>
    public const short EmptySlot = -1;

    // --- anchors in DGROUP ---------------------------------------------------

    /// <summary>A static byte sequence inside <c>DGROUP</c> together with its offset.</summary>
    public sealed record Anchor(string Name, byte[] Bytes, int DgroupOffset);

    private static byte[] Ascii(string s) => Encoding.ASCII.GetBytes(s);

    /// <summary>
    /// Primary anchor: the main menu string block at <c>DGROUP:0xEB63</c>
    /// (<c>"BEGIN QUEST\0ENTER PASSWORD\0EXIT TO DOS\0TOP TEN GODS\0"</c>). [Static]
    /// </summary>
    public static readonly Anchor PrimaryAnchor =
        new("main menu table", Ascii("BEGIN QUEST\0ENTER PASSWORD\0EXIT TO DOS\0TOP TEN GODS\0"), 0xEB63);

    /// <summary>
    /// Corroborating literals in <c>DGROUP</c> at fixed distances from <see cref="PrimaryAnchor"/>. [Static]
    /// </summary>
    public static readonly Anchor[] Validators =
    {
        new("asset wildcard table", Ascii("always\0\0shop.pi1\0lev?*.map\0level?.spr\0\0objects.00?\0weapons.00?\0"), 0xE9DE),
        new("font & loading banner", new byte[]
        {
            (byte)'a', (byte)'b', (byte)'c', (byte)'d', (byte)'e', (byte)'f', (byte)'g', (byte)'h', (byte)'i', (byte)'j',
            (byte)'k', (byte)'l', (byte)'m', (byte)'n', (byte)'o', (byte)'p', (byte)'q', (byte)'r', (byte)'s', (byte)'t',
            (byte)'u', (byte)'v', (byte)'w', (byte)'x', (byte)'y', (byte)'z', (byte)'.', (byte)' ', (byte)'0', (byte)'1',
            (byte)'2', (byte)'3', (byte)'4', (byte)'5', (byte)'6', (byte)'7', (byte)'8', (byte)'9', 0x08, 0xFF,
            (byte)'L', (byte)'O', (byte)'A', (byte)'D', (byte)'I', (byte)'N', (byte)'G', (byte)' ',
            (byte)'L', (byte)'E', (byte)'V', (byte)'E', (byte)'L', (byte)' ', (byte)' ', 0x00,
        }, 0xEBCA),
        new("shop inventory full message", Ascii("\x11 Inventory Full - You cannot buy that \x11\0"), 0xEC3B),
    };

    /// <summary>Minimum corroborating validators required to accept a candidate <c>DGROUP</c>.</summary>
    public const int MinValidators = 2;

    // --- little-endian & BCD accessors ---------------------------------------

    /// <summary>Reads the byte at <paramref name="off"/>.</summary>
    public static byte ReadU8(byte[] b, int off) => b[off];

    /// <summary>Reads the little-endian 16-bit unsigned integer at <paramref name="off"/>.</summary>
    public static ushort ReadU16(byte[] b, int off) => (ushort)(b[off] | (b[off + 1] << 8));

    /// <summary>Reads the little-endian 16-bit signed integer at <paramref name="off"/>.</summary>
    public static short ReadI16(byte[] b, int off) => (short)(b[off] | (b[off + 1] << 8));

    /// <summary>Writes the little-endian 16-bit unsigned integer at <paramref name="off"/>.</summary>
    public static void WriteU16(byte[] b, int off, ushort v)
    {
        b[off] = (byte)v;
        b[off + 1] = (byte)(v >> 8);
    }

    /// <summary>Writes the little-endian 16-bit signed integer at <paramref name="off"/>.</summary>
    public static void WriteI16(byte[] b, int off, short v) => WriteU16(b, off, (ushort)v);

    /// <summary>Reads the little-endian 32-bit unsigned integer at <paramref name="off"/>.</summary>
    public static uint ReadU32(byte[] b, int off) =>
        (uint)(b[off] | (b[off + 1] << 8) | (b[off + 2] << 16) | (b[off + 3] << 24));

    /// <summary>Writes the little-endian 32-bit unsigned integer at <paramref name="off"/>.</summary>
    public static void WriteU32(byte[] b, int off, uint v)
    {
        b[off] = (byte)v;
        b[off + 1] = (byte)(v >> 8);
        b[off + 2] = (byte)(v >> 16);
        b[off + 3] = (byte)(v >> 24);
    }

    /// <summary>
    /// Decodes a 4-byte little-endian packed BCD integer (<c>0..99,999,999</c>) at <paramref name="off"/>,
    /// matching the HUD renderer at <c>0000:0C2A..0CA7</c> and <c>daa</c> adder at <c>0000:0CAB..0CDF</c>.
    /// </summary>
    public static int ReadBcd32(byte[] b, int off)
    {
        int result = 0;
        for (int i = 3; i >= 0; i--)
        {
            byte v = b[off + i];
            int hi = (v >> 4) & 0x0F;
            int lo = v & 0x0F;
            if (hi > 9) hi = 9;
            if (lo > 9) lo = 9;
            result = result * 100 + hi * 10 + lo;
        }
        return result;
    }

    /// <summary>
    /// Encodes an integer (<c>0..99,999,999</c>) as 4-byte little-endian packed BCD at <paramref name="off"/>.
    /// </summary>
    public static void WriteBcd32(byte[] b, int off, int value)
    {
        int clamped = Math.Clamp(value, 0, MaxScore);
        for (int i = 0; i < 4; i++)
        {
            int pair = clamped % 100;
            clamped /= 100;
            int hi = pair / 10;
            int lo = pair % 10;
            b[off + i] = (byte)((hi << 4) | lo);
        }
    }

    /// <summary>Returns <c>true</c> if all 8 nibbles in the 4-byte BCD field at <paramref name="off"/> are decimal digits (<c>0..9</c>).</summary>
    public static bool IsValidBcd32(byte[] b, int off)
    {
        for (int i = 0; i < 4; i++)
        {
            byte v = b[off + i];
            if (((v >> 4) & 0x0F) > 9 || (v & 0x0F) > 9)
                return false;
        }
        return true;
    }

    /// <summary>
    /// Validates whether a <see cref="WindowLength"/>-byte read starting at <see cref="WindowStart"/>
    /// looks like a live or freshly initialized <c>Gods</c> <c>DGROUP</c> state block.
    /// </summary>
    public static bool LooksLikeLiveState(byte[] window)
    {
        if (window == null || window.Length < WindowLength) return false;

        int Rel(int dgroupOffset) => dgroupOffset - WindowStart;

        byte level = window[Rel(OffLevelNumber)];
        if (level > 4) return false;

        short health = ReadI16(window, Rel(OffHealth));
        if (health < 0 || health > MaxHealth) return false;

        uint gold = ReadU32(window, Rel(OffGold));
        if (gold > MaxGold) return false;

        short lives = ReadI16(window, Rel(OffLives));
        if (lives < 0 || lives > MaxLives) return false;

        short alive = ReadI16(window, Rel(OffAliveFlag));
        if (alive < -1 || alive > 1) return false;

        byte selectedSlot = window[Rel(OffSelectedSlot)];
        if (selectedSlot > 3) return false;

        for (int i = 0; i < InventorySlotCount; i++)
        {
            short item = ReadI16(window, Rel(OffInventorySlots + i * 2));
            if (item < -1 || item > 131) return false;
        }

        if (!IsValidBcd32(window, Rel(OffScoreBcd)))
            return false;

        return true;
    }
}
