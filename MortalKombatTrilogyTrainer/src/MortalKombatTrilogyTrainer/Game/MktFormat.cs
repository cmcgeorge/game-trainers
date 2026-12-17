using System.Text;

namespace MortalKombatTrilogyTrainer.Game;

/// <summary>
/// Data-segment (<c>DGROUP</c>) layout, virtual addresses, PE offsets, and static anchors for
/// <c>MKTRILW.EXE</c> (Mortal Kombat Trilogy — Midway Games / Point of View / GT Interactive, 1997,
/// 32-bit Windows PE).
///
/// <para><c>MKTRILW.EXE</c> (1,639,936 bytes, SHA-256 <c>d62d90c421b3fe9644d190f8289e336499faa6be8b9b23e84b3adb117a1826a5</c>)
/// is a Watcom C/C++ 32-bit x86 Windows executable linked with SciTech MGL (<c>MGLFX.DLL</c>) at a fixed
/// <c>ImageBase</c> of <c>0x00400000</c> with <c>DllCharacteristics = 0x0000</c> (no ASLR). Its primary data
/// section is <c>DGROUP</c> at virtual address <c>0x00530000..0x0058A200</c> (file offset <c>0x00107000</c>,
/// <c>0x5A200</c> = 369,152 bytes).</para>
///
/// <para>All offsets below were pinned directly from the x86 disassembly and pointer descriptor tables of
/// <c>MKTRILW.EXE</c> and carry a <c>[Confirmed]</c> or <c>[Static]</c> confidence marker.</para>
/// </summary>
public static class MktFormat
{
    // --- PE & DGROUP geometry ------------------------------------------------

    /// <summary>Fixed PE image base of <c>MKTRILW.EXE</c> (<c>0x00400000</c>, no ASLR).</summary>
    public const uint ImageBase = 0x00400000;

    /// <summary>Virtual address of <c>DGROUP:0000</c> when mapped at <see cref="ImageBase"/> (<c>0x00530000</c>).</summary>
    public const uint DgroupVirtualAddress = 0x00530000;

    /// <summary>Raw file offset of <c>DGROUP:0000</c> inside <c>MKTRILW.EXE</c> (<c>0x00107000</c>).</summary>
    public const int DgroupFileOffset = 0x00107000;

    /// <summary>Size of <c>DGROUP</c> in <c>MKTRILW.EXE</c> (<c>0x0005A200</c> = 369,152 bytes).</summary>
    public const int DataSegmentSize = 0x0005A200;

    /// <summary>Converts a <c>MKTRILW.EXE</c> virtual address in <c>DGROUP</c> to a <c>DGROUP</c>-relative offset.</summary>
    public static int VaToDgroup(uint virtualAddress) => (int)(virtualAddress - DgroupVirtualAddress);

    /// <summary>Converts a <c>DGROUP</c>-relative offset to a <c>MKTRILW.EXE</c> virtual address.</summary>
    public static uint DgroupToVa(int dgroupOffset) => DgroupVirtualAddress + (uint)dgroupOffset;

    /// <summary>Converts a <c>DGROUP</c>-relative offset to a raw file offset inside <c>MKTRILW.EXE</c>.</summary>
    public static int DgroupToFileOffset(int dgroupOffset) => DgroupFileOffset + dgroupOffset;

    // --- Live match state window (VA 0x00553F64 .. 0x00554760) ---------------

    /// <summary>
    /// Round clock tens digit (<c>int16</c> LE at VA <c>0x00553F64</c>, <c>DGROUP:0x23F64</c>, <c>0..9</c>;
    /// initialized to <c>9</c> at <c>0x0046FBA7</c> and decremented when ones wraps at <c>0x004700C5</c>). [Static]
    /// </summary>
    public const int OffClockTens = 0x00023F64;

    /// <summary>
    /// Round clock ones digit (<c>int16</c> LE at VA <c>0x00553F66</c>, <c>DGROUP:0x23F66</c>, <c>0..9</c>;
    /// initialized to <c>9</c> at <c>0x0046FBB3</c> and decremented once per second at <c>0x004700AE</c>). [Static]
    /// </summary>
    public const int OffClockOnes = 0x00023F66;

    /// <summary>
    /// Global game state machine (<c>int16</c> LE at VA <c>0x0055422C</c>, <c>DGROUP:0x2422C</c>). [Static]
    /// </summary>
    public const int OffGameState = 0x0002422C;

    /// <summary>
    /// Player 1 round wins in the current match (<c>int16</c> LE at VA <c>0x00554230</c>, <c>DGROUP:0x24230</c>, <c>0..2</c>). [Static]
    /// </summary>
    public const int OffP1RoundWins = 0x00024230;

    /// <summary>
    /// Player 2 round wins in the current match (<c>int16</c> LE at VA <c>0x00554232</c>, <c>DGROUP:0x24232</c>, <c>0..2</c>). [Static]
    /// </summary>
    public const int OffP2RoundWins = 0x00024232;

    /// <summary>Stride in bytes between Player 1 (<c>0x00554234</c>) and Player 2 (<c>0x005543AC</c>) state blocks (<c>0x0178</c> = 376 bytes). [Static]</summary>
    public const int PlayerBlockStride = 0x00000178;

    /// <summary>
    /// Player 1 controller state (<c>int16</c> LE at VA <c>0x00554234</c>, <c>DGROUP:0x24234</c>:
    /// <c>0</c> = inactive, <c>1</c> = active human in game, <c>2</c> = character select, <c>3</c> = buy-in). [Static]
    /// </summary>
    public const int OffP1State = 0x00024234;

    /// <summary>
    /// Player 1 fighter object pointer (<c>uint32</c> LE at VA <c>0x0055423C</c>, <c>DGROUP:0x2423C</c>). [Static]
    /// </summary>
    public const int OffP1ObjectPtr = 0x0002423C;

    /// <summary>
    /// Player 1 character ID (<c>int16</c> LE at VA <c>0x00554248</c>, <c>DGROUP:0x24248</c>, <c>0..36</c>
    /// indexing <c>0x0057CA38</c>). [Static]
    /// </summary>
    public const int OffP1CharacterId = 0x00024248;

    /// <summary>
    /// Player 1 true health / life bar (<c>int16</c> LE at VA <c>0x0055424E</c>, <c>DGROUP:0x2424E</c>,
    /// <c>0..166</c> = <c>0x00..0xA6</c>, where <c>166</c> is 100% full health and <c>0</c> is KO;
    /// initialized to <c>0xA6</c> at <c>0x004841CA</c> and regenerated up to <c>0xA6</c> at <c>0x004833C4</c>). [Static]
    /// </summary>
    public const int OffP1Health = 0x0002424E;

    /// <summary>
    /// Player 1 run / turbo stamina meter (<c>int16</c> LE at VA <c>0x00554250</c>, <c>DGROUP:0x24250</c>,
    /// <c>0..48</c> = <c>0x00..0x30</c>, where <c>48</c> is full turbo meter; initialized to <c>0x30</c> at <c>0x004841E9</c>). [Static]
    /// </summary>
    public const int OffP1Turbo = 0x00024250;

    /// <summary>
    /// Player 1 win streak counter (<c>int16</c> LE at VA <c>0x00554254</c>, <c>DGROUP:0x24254</c>). [Static]
    /// </summary>
    public const int OffP1WinStreak = 0x00024254;

    /// <summary>
    /// Player 2 controller state (<c>int16</c> LE at VA <c>0x005543AC</c>, <c>DGROUP:0x243AC</c>). [Static]
    /// </summary>
    public const int OffP2State = OffP1State + PlayerBlockStride;

    /// <summary>
    /// Player 2 fighter object pointer (<c>uint32</c> LE at VA <c>0x005543B4</c>, <c>DGROUP:0x243B4</c>). [Static]
    /// </summary>
    public const int OffP2ObjectPtr = OffP1ObjectPtr + PlayerBlockStride;

    /// <summary>
    /// Player 2 character ID (<c>int16</c> LE at VA <c>0x005543C0</c>, <c>DGROUP:0x243C0</c>, <c>0..36</c>). [Static]
    /// </summary>
    public const int OffP2CharacterId = OffP1CharacterId + PlayerBlockStride;

    /// <summary>
    /// Player 2 true health / life bar (<c>int16</c> LE at VA <c>0x005543C6</c>, <c>DGROUP:0x243C6</c>,
    /// <c>0..166</c> = <c>0x00..0xA6</c>; initialized to <c>0xA6</c> at <c>0x004841D3</c>). [Static]
    /// </summary>
    public const int OffP2Health = OffP1Health + PlayerBlockStride;

    /// <summary>
    /// Player 2 run / turbo stamina meter (<c>int16</c> LE at VA <c>0x005543C8</c>, <c>DGROUP:0x243C8</c>,
    /// <c>0..48</c> = <c>0x00..0x30</c>; initialized to <c>0x30</c> at <c>0x00484201</c>). [Static]
    /// </summary>
    public const int OffP2Turbo = OffP1Turbo + PlayerBlockStride;

    /// <summary>
    /// Player 2 win streak counter (<c>int16</c> LE at VA <c>0x005543CC</c>, <c>DGROUP:0x243CC</c>). [Static]
    /// </summary>
    public const int OffP2WinStreak = OffP1WinStreak + PlayerBlockStride;

    // --- Game Konfigure & Secret Konfigure options ---------------------------

    /// <summary>
    /// Blood Disable flag (<c>int16</c> LE at VA <c>0x0055453E</c>, <c>DGROUP:0x2453E</c>:
    /// <c>0</c> = Blood ON, <c>1</c> = Blood OFF / No Blood; bound to Game Konfigure row 1 at <c>0x0057D048</c>). [Confirmed]
    /// </summary>
    public const int OffNoBlood = 0x0002453E;

    /// <summary>
    /// Current Kombat Zone / stage background ID (<c>int16</c> LE at VA <c>0x00554550</c>, <c>DGROUP:0x24550</c>,
    /// <c>0..29</c> indexing the 30 stage names at <c>0x0057EEA8</c>). [Static]
    /// </summary>
    public const int OffCurrentStage = 0x00024550;

    /// <summary>
    /// Active arcade ladder difficulty mirror (<c>int16</c> LE at VA <c>0x00554552</c>, <c>DGROUP:0x24552</c>, <c>0..4</c>). [Static]
    /// </summary>
    public const int OffDifficultyActive = 0x00024552;

    /// <summary>
    /// Game Konfigure Difficulty setting (<c>int16</c> LE at VA <c>0x00554554</c>, <c>DGROUP:0x24554</c>:
    /// <c>0</c> = Very Easy, <c>1</c> = Easy, <c>2</c> = Medium, <c>3</c> = Hard, <c>4</c> = Very Hard;
    /// bound to Game Konfigure row 0 at <c>0x0057D03C</c>). [Confirmed]
    /// </summary>
    public const int OffDifficulty = 0x00024554;

    /// <summary>
    /// Player 1 HUD animated health bar (<c>int16</c> LE at VA <c>0x005546EE</c>, <c>DGROUP:0x246EE</c>). [Static]
    /// </summary>
    public const int OffP1HudHealth = 0x000246EE;

    /// <summary>
    /// Player 2 HUD animated health bar (<c>int16</c> LE at VA <c>0x005546F0</c>, <c>DGROUP:0x246F0</c>). [Static]
    /// </summary>
    public const int OffP2HudHealth = 0x000246F0;

    /// <summary>
    /// Player 1 HUD animated turbo bar (<c>int16</c> LE at VA <c>0x005546F2</c>, <c>DGROUP:0x246F2</c>). [Static]
    /// </summary>
    public const int OffP1HudTurbo = 0x000246F2;

    /// <summary>
    /// Player 2 HUD animated turbo bar (<c>int16</c> LE at VA <c>0x005546F4</c>, <c>DGROUP:0x246F4</c>). [Static]
    /// </summary>
    public const int OffP2HudTurbo = 0x000246F4;

    /// <summary>
    /// 1 Button Fatalities cheat flag (<c>int16</c> LE at VA <c>0x00554718</c>, <c>DGROUP:0x24718</c>:
    /// <c>0</c> = OFF, <c>1</c> = ON; bound to Secret Konfigure row 0 at <c>0x0057D321</c> and set by
    /// <c>/f_1butt</c> command-line argument). [Confirmed]
    /// </summary>
    public const int OffOneButtonFatalities = 0x00024718;

    /// <summary>
    /// Match Timer Enable setting (<c>int16</c> LE at VA <c>0x0055473A</c>, <c>DGROUP:0x2473A</c>:
    /// <c>0</c> = DISABLED, <c>1</c> = ENABLED; bound to Game Konfigure row 2 at <c>0x0057D054</c> and
    /// checked before ticking clock at <c>0x0047007D</c>). [Confirmed]
    /// </summary>
    public const int OffTimerEnabled = 0x0002473A;

    /// <summary>
    /// Aggressor Mode Enable setting (<c>int16</c> LE at VA <c>0x0055473C</c>, <c>DGROUP:0x2473C</c>:
    /// <c>0</c> = OFF, <c>1</c> = ON; bound to Game Konfigure row 3 at <c>0x0057D060</c> and checked at <c>0x004D971D</c>). [Confirmed]
    /// </summary>
    public const int OffAggressorEnabled = 0x0002473C;

    /// <summary>
    /// Player 1 Combos setting (<c>int16</c> LE at VA <c>0x0055473E</c>, <c>DGROUP:0x2473E</c>:
    /// <c>0</c> = OFF, <c>1</c> = ON, <c>2</c> = AUTO; bound to Game Konfigure row 4 at <c>0x0057D06C</c>). [Confirmed]
    /// </summary>
    public const int OffCombosP1 = 0x0002473E;

    /// <summary>
    /// Player 2 Combos setting (<c>int16</c> LE at VA <c>0x00554740</c>, <c>DGROUP:0x24740</c>:
    /// <c>0</c> = OFF, <c>1</c> = ON, <c>2</c> = AUTO; bound to Game Konfigure row 5 at <c>0x0057D078</c>). [Confirmed]
    /// </summary>
    public const int OffCombosP2 = 0x00024740;

    /// <summary>
    /// Normal Boss Damage cheat flag (<c>int16</c> LE at VA <c>0x00554744</c>, <c>DGROUP:0x24744</c>:
    /// <c>0</c> = OFF, <c>1</c> = ON; bound to Secret Konfigure row 2 at <c>0x0057D339</c> and checked at <c>0x004C8581</c>
    /// to bypass boss damage scaling). [Confirmed]
    /// </summary>
    public const int OffNormalBossDamage = 0x00024744;

    /// <summary>
    /// Instant Aggressor cheat flag (<c>int16</c> LE at VA <c>0x00554746</c>, <c>DGROUP:0x24746</c>:
    /// <c>0</c> = OFF, <c>1</c> = ON; bound to Secret Konfigure row 1 at <c>0x0057D32D</c> and checked at <c>0x004D974D</c>
    /// to fill aggressor immediately to <c>0xCC</c>). [Confirmed]
    /// </summary>
    public const int OffInstantAggressor = 0x00024746;

    /// <summary>
    /// Low Damage cheat flag (<c>int16</c> LE at VA <c>0x00554748</c>, <c>DGROUP:0x24748</c>:
    /// <c>0</c> = OFF, <c>1</c> = ON; bound to Secret Konfigure row 3 at <c>0x0057D345</c> and checked at <c>0x004C8457</c>
    /// to cap hit damage at <c>2</c>). [Confirmed]
    /// </summary>
    public const int OffLowDamage = 0x00024748;

    /// <summary>
    /// Health Recovery cheat flag (<c>int16</c> LE at VA <c>0x0055474A</c>, <c>DGROUP:0x2474A</c>:
    /// <c>0</c> = OFF, <c>1</c> = ON; bound to Secret Konfigure row 4 at <c>0x0057D351</c> and checked at <c>0x004833A7</c>
    /// to regenerate health up to <c>0xA6</c>). [Confirmed]
    /// </summary>
    public const int OffHealthRecovery = 0x0002474A;

    /// <summary>
    /// Level Select / Kombat Zone Select cheat flag (<c>int16</c> LE at VA <c>0x0055474C</c>, <c>DGROUP:0x2474C</c>:
    /// <c>0</c> = OFF, <c>1</c> = ON). [Static]
    /// </summary>
    public const int OffLevelSelect = 0x0002474C;

    /// <summary>
    /// Versus Screen Enable setting (<c>int16</c> LE at VA <c>0x0055474E</c>, <c>DGROUP:0x2474E</c>:
    /// <c>0</c> = OFF, <c>1</c> = ON; bound to Game Konfigure row 6 at <c>0x0057D084</c>). [Confirmed]
    /// </summary>
    public const int OffVersusScreen = 0x0002474E;

    /// <summary>
    /// Buy-In Screen Enable setting (<c>int16</c> LE at VA <c>0x00554750</c>, <c>DGROUP:0x24750</c>:
    /// <c>0</c> = OFF, <c>1</c> = ON; bound to Game Konfigure row 7 at <c>0x0057D090</c>). [Confirmed]
    /// </summary>
    public const int OffBuyInScreen = 0x00024750;

    /// <summary>
    /// Remaining credits / continues (<c>int16</c> LE at VA <c>0x00554754</c>, <c>DGROUP:0x24754</c>;
    /// decremented on continue at <c>0x0046F9D8</c>). [Static]
    /// </summary>
    public const int OffCredits = 0x00024754;

    /// <summary>
    /// Free Play / Unlimited Continues flag (<c>int16</c> LE at VA <c>0x00554758</c>, <c>DGROUP:0x24758</c>:
    /// <c>0</c> = OFF, <c>1</c> = ON; checked at <c>0x0046F9DF</c>). [Static]
    /// </summary>
    public const int OffFreePlay = 0x00024758;

    /// <summary>
    /// Player 1 Aggressor meter (<c>int16</c> LE at VA <c>0x0055475A</c>, <c>DGROUP:0x2475A</c>,
    /// <c>0..204</c> = <c>0x00..0xCC</c>, where <c>204</c> triggers active Aggressor mode; updated at <c>0x004D9710..004D9782</c>). [Static]
    /// </summary>
    public const int OffP1Aggressor = 0x0002475A;

    /// <summary>
    /// Player 2 Aggressor meter (<c>int16</c> LE at VA <c>0x0055475C</c>, <c>DGROUP:0x2475C</c>,
    /// <c>0..204</c> = <c>0x00..0xCC</c>; updated at <c>0x004D9710..004D9782</c>). [Static]
    /// </summary>
    public const int OffP2Aggressor = 0x0002475C;

    /// <summary>Start of the polled gameplay &amp; konfigure window in <c>DGROUP</c> (<c>0x00023F64</c>, VA <c>0x00553F64</c>).</summary>
    public const int WindowStart = OffClockTens;

    /// <summary>Length of the polled gameplay &amp; konfigure window (<c>0x00024760 - 0x00023F64 = 0x07FC</c> = 2,044 bytes).</summary>
    public const int WindowLength = (OffP2Aggressor + 4) - WindowStart;

    // --- Static reference tables in DGROUP -----------------------------------

    /// <summary>
    /// DGROUP offset of the 37-entry character ending pointer table (<c>0x00044C1E</c>, VA <c>0x00574C1E</c>). [Confirmed]
    /// </summary>
    public const int OffCharacterEndingTable = 0x00044C1E;

    /// <summary>
    /// DGROUP offset of the 37-entry character internal name pointer table (<c>0x0004CA38</c>, VA <c>0x0057CA38</c>). [Confirmed]
    /// </summary>
    public const int OffCharacterNameTable = 0x0004CA38;

    /// <summary>
    /// DGROUP offset of the 8-entry Game Konfigure descriptor table (<c>0x0004D03C</c>, VA <c>0x0057D03C</c>,
    /// 8 × 12-byte <c>(uint32 varVa, uint32 choicesTableVa, uint32 labelVa)</c> records). [Confirmed]
    /// </summary>
    public const int OffGameKonfigureTable = 0x0004D03C;

    /// <summary>
    /// DGROUP offset of the 5-entry Secret Konfigure descriptor table (<c>0x0004D321</c>, VA <c>0x0057D321</c>,
    /// 5 × 12-byte <c>(uint32 varVa, uint32 choicesTableVa, uint32 labelVa)</c> records). [Confirmed]
    /// </summary>
    public const int OffSecretKonfigureTable = 0x0004D321;

    /// <summary>
    /// DGROUP offset of the 30-entry Kombat Zone / Stage name string block (<c>0x0004EEA8</c>, VA <c>0x0057EEA8</c>). [Confirmed]
    /// </summary>
    public const int OffStageNamesBlock = 0x0004EEA8;

    // --- Caps & gameplay constants -------------------------------------------

    /// <summary>Maximum fighter health (<c>166</c> = <c>0xA6</c>, 100% life bar at <c>0x004841CA</c> and <c>0x004833C4</c>).</summary>
    public const int MaxHealth = 0x00A6;

    /// <summary>One-hit-kill health value (<c>1</c> HP remaining).</summary>
    public const int OneHitHealth = 1;

    /// <summary>Maximum run / turbo stamina meter (<c>48</c> = <c>0x30</c> at <c>0x004841E9</c>).</summary>
    public const int MaxTurbo = 0x0030;

    /// <summary>Maximum Aggressor meter (<c>204</c> = <c>0xCC</c>, triggers active Aggressor mode at <c>0x004D974D</c>).</summary>
    public const int MaxAggressor = 0x00CC;

    /// <summary>Maximum round clock digit (<c>9</c>, giving 99 seconds when tens=9 and ones=9).</summary>
    public const int MaxClockDigit = 9;

    /// <summary>Maximum round wins in a match (<c>2</c>).</summary>
    public const int MaxRoundWins = 2;

    /// <summary>Maximum character ID in the 37-entry roster table (<c>36</c> = Classic Kano).</summary>
    public const int MaxCharacterId = 36;

    /// <summary>Maximum Kombat Zone / stage index (<c>29</c> = Star Bridge, 30 stages total).</summary>
    public const int MaxStageId = 29;

    /// <summary>Maximum arcade difficulty index (<c>4</c> = Very Hard).</summary>
    public const int MaxDifficulty = 4;

    /// <summary>Maximum combo mode index (<c>2</c> = Auto).</summary>
    public const int MaxComboMode = 2;

    /// <summary>Default credits count when topping up continues (<c>99</c>).</summary>
    public const int DefaultMaxCredits = 99;

    // --- Static DGROUP anchors & validators ----------------------------------

    /// <summary>A byte-sequence anchor at a known offset inside <c>DGROUP</c>.</summary>
    public readonly record struct AnchorSpec(int DgroupOffset, byte[] Bytes, string Description);

    /// <summary>
    /// Primary <c>DGROUP</c> anchor: the Game Konfigure option label block at <c>DGROUP:0x4D17D</c>
    /// (VA <c>0x0057D17D</c>: <c>"DIFFICULTY:\0BLOOD:\0TIMER:\0AGGRESSOR:\0"</c>, 37 bytes). [Confirmed]
    /// </summary>
    public static readonly AnchorSpec PrimaryAnchor = new(
        0x0004D17D,
        Encoding.ASCII.GetBytes("DIFFICULTY:\0BLOOD:\0TIMER:\0AGGRESSOR:\0"),
        "Game Konfigure option labels (DGROUP:0x4D17D)");

    /// <summary>
    /// Corroborating <c>DGROUP</c> literals verified before accepting a candidate <c>DGROUP:0000</c> base. [Confirmed]
    /// </summary>
    public static readonly AnchorSpec[] Validators =
    {
        new(
            0x0004CAEC,
            Encoding.ASCII.GetBytes("\0STRYKER\0SINDEL\0SEKTOR\0CYRAX\0KUNG LAO\0KABAL\0"),
            "Character internal name table strings (DGROUP:0x4CAEC)"),
        new(
            0x0004D2B0,
            Encoding.ASCII.GetBytes("1 BUTTON FATALITIES:\0INSTANT AGGRESSOR:\0NORMAL BOSS DAMAGE:\0"),
            "Secret Konfigure cheat labels (DGROUP:0x4D2B0)"),
        new(
            0x0004EF24,
            Encoding.ASCII.GetBytes("KOMBAT ZONE: THE SUBWAY\0KOMBAT ZONE: THE STREET\0"),
            "Kombat Zone stage name block (DGROUP:0x4EF24)"),
    };

    /// <summary>Minimum number of <see cref="Validators"/> required to accept a <c>DGROUP</c> candidate (<c>2</c> of <c>3</c>).</summary>
    public const int MinValidators = 2;

    // --- Validation & binary helpers -----------------------------------------

    /// <summary>
    /// Checks whether a <see cref="WindowLength"/>-byte slice from <c>DGROUP:0x23F64..0x24760</c>
    /// holds plausible live <c>Mortal Kombat Trilogy</c> state.
    /// </summary>
    public static bool LooksLikeLiveState(ReadOnlySpan<byte> window)
    {
        if (window.Length < WindowLength) return false;

        short clkTens = ReadI16(window, OffClockTens - WindowStart);
        short clkOnes = ReadI16(window, OffClockOnes - WindowStart);
        if (clkTens < 0 || clkTens > 99) return false;
        if (clkOnes < 0 || clkOnes > 99) return false;

        short p1Health = ReadI16(window, OffP1Health - WindowStart);
        short p2Health = ReadI16(window, OffP2Health - WindowStart);
        if (p1Health < -100 || p1Health > 1000) return false;
        if (p2Health < -100 || p2Health > 1000) return false;

        short diff = ReadI16(window, OffDifficulty - WindowStart);
        if (diff < 0 || diff > 10) return false;

        short noBlood = ReadI16(window, OffNoBlood - WindowStart);
        if (noBlood < 0 || noBlood > 1) return false;

        short timerEn = ReadI16(window, OffTimerEnabled - WindowStart);
        if (timerEn < 0 || timerEn > 1) return false;

        short aggEn = ReadI16(window, OffAggressorEnabled - WindowStart);
        if (aggEn < 0 || aggEn > 1) return false;

        short stage = ReadI16(window, OffCurrentStage - WindowStart);
        if (stage < -1 || stage > 60) return false;

        return true;
    }

    /// <summary>Reads a signed 16-bit little-endian integer from <paramref name="buf"/> at <paramref name="offset"/>.</summary>
    public static short ReadI16(ReadOnlySpan<byte> buf, int offset) =>
        (short)(buf[offset] | (buf[offset + 1] << 8));

    /// <summary>Writes a signed 16-bit little-endian integer into <paramref name="buf"/> at <paramref name="offset"/>.</summary>
    public static void WriteI16(Span<byte> buf, int offset, short value)
    {
        buf[offset] = (byte)(value & 0xFF);
        buf[offset + 1] = (byte)((value >> 8) & 0xFF);
    }

    /// <summary>Reads an unsigned 16-bit little-endian integer from <paramref name="buf"/> at <paramref name="offset"/>.</summary>
    public static ushort ReadU16(ReadOnlySpan<byte> buf, int offset) =>
        (ushort)(buf[offset] | (buf[offset + 1] << 8));

    /// <summary>Writes an unsigned 16-bit little-endian integer into <paramref name="buf"/> at <paramref name="offset"/>.</summary>
    public static void WriteU16(Span<byte> buf, int offset, ushort value)
    {
        buf[offset] = (byte)(value & 0xFF);
        buf[offset + 1] = (byte)((value >> 8) & 0xFF);
    }

    /// <summary>Reads an unsigned 32-bit little-endian integer from <paramref name="buf"/> at <paramref name="offset"/>.</summary>
    public static uint ReadU32(ReadOnlySpan<byte> buf, int offset) =>
        (uint)(buf[offset]
             | (buf[offset + 1] << 8)
             | (buf[offset + 2] << 16)
             | (buf[offset + 3] << 24));

    /// <summary>Writes an unsigned 32-bit little-endian integer into <paramref name="buf"/> at <paramref name="offset"/>.</summary>
    public static void WriteU32(Span<byte> buf, int offset, uint value)
    {
        buf[offset] = (byte)(value & 0xFF);
        buf[offset + 1] = (byte)((value >> 8) & 0xFF);
        buf[offset + 2] = (byte)((value >> 16) & 0xFF);
        buf[offset + 3] = (byte)((value >> 24) & 0xFF);
    }
}
