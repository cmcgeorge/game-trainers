namespace YuGiOhEarlyDaysCollectionTrainer.Game;

/// <summary>
/// Facts about the host program — Konami's <i>Yu-Gi-Oh! Early Days Collection</i> (Steam app 3013550), a
/// 64-bit Digital Eclipse "Bakesale" engine build (<c>yugioh_early_days_collection.exe</c>) that embeds two
/// emulator cores: SameBoy for the Game Boy / Game Boy Color titles and mGBA for the Game Boy Advance ones.
///
/// <para>Everything here was read out of the shipped executable (PE timestamp 2025-05-22) and then confirmed
/// against the running process; see <c>docs/ReverseEngineering.md</c>. The image sets <c>DYNAMICBASE</c>, so
/// every address below is an RVA to be added to the module base the OS reports — nothing is absolute.</para>
/// </summary>
public static class GameFacts
{
    public const string ProcessName = "yugioh_early_days_collection";
    public const string ExecutableName = "yugioh_early_days_collection.exe";
    public const string ArchiveName = "assets.pie";
    public const string WindowTitle = "Yu-Gi-Oh! Early Days Collection";
    public const int SteamAppId = 3013550;

    /// <summary>Substrings that mark a process as the likely target in the attach list.</summary>
    public static readonly string[] ProcessHints = ["yugioh_early_days", "early_days_collection"];

    // ---- Build fingerprint (Steam build 18573736) -------------------------------------------------

    /// <summary>PE <c>TimeDateStamp</c> of the build the RVAs below were recovered from.</summary>
    public const uint KnownTimeDateStamp = 0x682F9E6A;

    /// <summary>PE <c>SizeOfImage</c> of that build.</summary>
    public const uint KnownSizeOfImage = 0x0033B000;

    /// <summary>On-disk size of that build's executable.</summary>
    public const long KnownFileSize = 3_287_552;

    public const string KnownSha256 = "d4894093ef00a2d33dfec39a3d2d803aa16da4d3eef3acf1859c2bf06f988419";

    // ---- Engine globals ------------------------------------------------------------------------

    /// <summary>
    /// RVA of the <c>.data</c> global holding the <b>offline</b> gameplay UI document (<c>emu_offline</c>).
    /// [Live] <c>[module + 0x3063B8] → +0x50 → +0x00</c> reached the emulator object in a live session.
    /// </summary>
    public const uint OfflineDocumentRva = 0x003063B8;

    /// <summary>
    /// RVA of the global holding the <b>online</b> gameplay document (<c>emu_online</c>). Its context carries
    /// a null emulator pointer unless a netplay session is running, which is what the trainer keys its
    /// "no writes while online" rule on.
    /// </summary>
    public const uint OnlineDocumentRva = 0x003063C0;

    /// <summary>Document field holding the gameplay context object.</summary>
    public const int DocumentContextOffset = 0x50;

    // ---- Gameplay context (the object every enhancement hook receives in RCX) ----------------------

    /// <summary>Context field: pointer to the emulator object, null when no ROM is loaded.</summary>
    public const int ContextEmulatorOffset = 0x000;

    /// <summary>Context field: pointer to the NUL-terminated ROM id, e.g. <c>gba_ygo_dm5_us</c>.</summary>
    public const int ContextRomIdOffset = 0x028;

    /// <summary>Context field: pointer to the per-game options document.</summary>
    public const int ContextOptionsOffset = 0x198;

    /// <summary>Context field: back-pointer to the owning UI document — the structural check the locator leans on.</summary>
    public const int ContextDocumentOffset = 0x2D0;

    // ---- Emulator object -------------------------------------------------------------------------

    /// <summary>The emulator object opens with its core's name as an inline string.</summary>
    public const int EmulatorNameOffset = 0x000;
    public const int EmulatorNameLength = 16;
    public const string SameBoyName = "sameboy";
    public const string MgbaName = "mgba";

    /// <summary>Guest bus callbacks: read 8/16/32 at +0x178/+0x180/+0x188, write 8/16/32 at +0x190/+0x198/+0x1A0.</summary>
    public const int EmulatorRead8Offset = 0x178;
    public const int EmulatorWrite8Offset = 0x190;

    /// <summary>
    /// SameBoy keeps its whole <c>GB_gameboy_t</c> inline at this offset; mGBA keeps a pointer to its
    /// <c>mCore</c> here instead.
    /// </summary>
    public const int EmulatorCoreOffset = 0x1D8;

    /// <summary>Longest ROM id the catalogue contains, with room to spare.</summary>
    public const int MaxRomIdLength = 48;
}

/// <summary>
/// Offsets into SameBoy's <c>GB_gameboy_t</c> as built into the collection (struct version 13), each read out
/// of the core's own bus handlers: <c>read_ram</c>/<c>read_banked_ram</c> name the RAM pointer and the bank
/// byte, <c>read_rom</c> the ROM pointer, <c>read_high_memory</c> the inline HRAM.
/// </summary>
public static class SameBoyLayout
{
    /// <summary><c>'SAME'</c> — the save-state magic that opens the struct's header section.</summary>
    public const uint Magic = 0x53414D45;
    public const int MagicOffset = 0x0004;
    public const int VersionOffset = 0x0008;

    /// <summary>Selected CGB WRAM bank (1..7) for 0xD000–0xDFFF; always 1 on a monochrome Game Boy.</summary>
    public const int CgbRamBankOffset = 0x0020;

    /// <summary>WRAM size in bytes: 0x2000 in DMG mode, 0x8000 in CGB mode.</summary>
    public const int RamSizeOffset = 0x8038;

    /// <summary>Cartridge RAM size in bytes.</summary>
    public const int CartRamSizeOffset = 0x8088;

    /// <summary>Inline HRAM (0xFF80–0xFFFE): <c>gb + 0x80E1 + (address − 0xFF80)</c>.</summary>
    public const int HramOffset = 0x80E1;
    public const int HramLength = 0x7F;

    public const int RomPointerOffset = 0x84D0;
    public const int RomSizeOffset = 0x84D8;
    public const int RamPointerOffset = 0x84F8;
    public const int VramPointerOffset = 0x8500;
    public const int CartRamPointerOffset = 0x8508;

    public const int DmgRamSize = 0x2000;
    public const int CgbRamSize = 0x8000;

    /// <summary>The first four bytes of the boot logo every licensed cartridge carries at ROM 0x104.</summary>
    public static readonly byte[] CartridgeLogoPrefix = [0xCE, 0xED, 0x66, 0x66];
    public const int CartridgeLogoOffset = 0x104;
    public const int CartridgeTitleOffset = 0x134;
}

/// <summary>
/// Offsets into mGBA's <c>mCore</c> and <c>struct GBA</c> as built into the collection. [Live] The three RAM
/// pointers were read from a running <i>Eternal Duelist Soul</i> session and the ROM pointer resolved to a
/// header reading <c>YU-GI-OH!EDS / AY5E</c>.
/// </summary>
public static class MgbaLayout
{
    /// <summary><c>mCore.cpu</c>.</summary>
    public const int CoreCpuOffset = 0x00;

    /// <summary><c>mCore.board</c> — the <c>struct GBA</c>.</summary>
    public const int CoreBoardOffset = 0x08;

    /// <summary><c>GBA.cpu</c>; equal to <c>mCore.cpu</c>, which the locator uses as a cross-check.</summary>
    public const int BoardCpuOffset = 0x18;

    /// <summary><c>GBA.memory.wram</c> — the 256 KiB EWRAM at guest 0x02000000.</summary>
    public const int BoardEwramOffset = 0x28;

    /// <summary><c>GBA.memory.iwram</c> — the 32 KiB IWRAM at guest 0x03000000.</summary>
    public const int BoardIwramOffset = 0x30;

    /// <summary><c>GBA.memory.rom</c> — the cartridge image at guest 0x08000000.</summary>
    public const int BoardRomOffset = 0x38;

    public const uint EwramBase = 0x02000000;
    public const int EwramSize = 0x40000;
    public const uint IwramBase = 0x03000000;
    public const int IwramSize = 0x8000;
    public const uint RomBase = 0x08000000;

    /// <summary>Cartridge header: 12-byte title, 4-byte game code, then the fixed byte 0x96 at 0xB2.</summary>
    public const int HeaderTitleOffset = 0xA0;
    public const int HeaderCodeOffset = 0xAC;
    public const int HeaderFixedOffset = 0xB2;
    public const byte HeaderFixedValue = 0x96;
}
