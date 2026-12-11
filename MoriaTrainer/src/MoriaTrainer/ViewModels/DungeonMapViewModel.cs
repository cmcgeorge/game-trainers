using System.Windows.Input;
using MoriaTrainer.Game;

namespace MoriaTrainer.ViewModels;

/// <summary>
/// Backs the Map Reveal tab. Locates the <c>cave[66][198]</c> grid in DOSBox guest RAM and applies the
/// game's own magic mapping to the whole level. The cell layout is <see cref="CaveFormat"/>
/// (<c>source/types.h</c> <c>cave_type</c>: <c>cptr</c>, <c>tptr</c>, <c>fval</c> at byte 2, then the
/// <c>lr/fm/pl/tl</c> bits in byte 3).
///
/// <para>
/// Locate: slides over every readable region for a 52,272-byte window whose border cells are all
/// <c>BOUNDARY_WALL</c> (15) and whose interior holds only floor (1..4) or granite/magma/quartz (12..14) —
/// the shape <c>generate.c</c> leaves after <c>cave_gen</c> (<see cref="CaveFormat.LooksLikeDungeon"/>).
/// </para>
///
/// <para>
/// Reveal: re-reads the grid and refuses unless it still looks like a dungeon level, then for each cell
/// <see cref="CaveFormat.RevealBits"/> names, re-reads that cell's <c>fval</c> and flag byte, skips it if the
/// terrain changed, and writes back the flag byte with only the <c>pl</c>/<c>fm</c> bits OR-ed in. No other
/// byte or bit is written.
/// </para>
///
/// <para>
/// The cave array is regenerated on every level change; Reset and Locate Cave again after a staircase.
/// The Teleport tab shares the located grid (<see cref="CaveBase"/>) and re-validates it before every write.
/// </para>
/// </summary>
public sealed class DungeonMapViewModel : ObservableObject, IDisposable
{
    private ProcessMemory? _mem;
    private CancellationTokenSource? _cts;

    /// <summary>Per-region read cap mirrors <c>MemorySearcher.MaxRegionBytes</c> (256 MB).</summary>
    private const long MaxRegionBytes = 256L * 1024 * 1024;

    // --- state --------------------------------------------------------------
    public bool IsAttached => _mem is { IsOpen: true };

    private bool _isSearching;
    public bool IsSearching { get => _isSearching; private set { if (SetField(ref _isSearching, value)) RaiseCommands(); } }

    private bool _isLocated;
    public bool IsLocated
    {
        get => _isLocated;
        private set { if (SetField(ref _isLocated, value)) { OnPropertyChanged(nameof(CaveBase)); RaiseCommands(); } }
    }

    private nuint? _caveBase;

    /// <summary>The located <c>cave[0][0]</c>, or null. Shared with the Teleport tab.</summary>
    public nuint? CaveBase => _isLocated ? _caveBase : null;

    private string _status =
        "Attach on the Character tab, then click Locate Cave to find the dungeon grid in memory.";
    public string Status { get => _status; set => SetField(ref _status, value); }

    private string _caveAddressHex = "(not found)";
    public string CaveAddressHex { get => _caveAddressHex; private set => SetField(ref _caveAddressHex, value); }

    // --- commands -----------------------------------------------------------
    public ICommand LocateCaveCommand { get; }
    public ICommand RevealMapCommand { get; }
    public ICommand ResetCommand { get; }

    public DungeonMapViewModel()
    {
        LocateCaveCommand = new RelayCommand(_ => _ = LocateCaveAsync(), _ => IsAttached && !IsSearching && !IsLocated);
        RevealMapCommand  = new RelayCommand(_ => _ = RevealMapAsync(),  _ => IsAttached && IsLocated && !IsSearching);
        ResetCommand      = new RelayCommand(_ => Reset(), _ => IsLocated);
    }

    // --- attach/detach ------------------------------------------------------
    public void OnAttached(ProcessMemory mem)
    {
        _mem = mem;
        OnPropertyChanged(nameof(IsAttached));
        RaiseCommands();
        Status = "Attached. Make sure you are inside a dungeon level (not the town), then click Locate Cave.";
    }

    public void OnDetached()
    {
        _cts?.Cancel();
        _mem = null;
        _caveBase = null;
        IsLocated = false;
        IsSearching = false;
        CaveAddressHex = "(not found)";
        OnPropertyChanged(nameof(IsAttached));
        RaiseCommands();
        Status = "Detached.";
    }

    // --- locate cave[] ------------------------------------------------------

    /// <summary>
    /// Scans memory for a <see cref="PlayerFormat.CaveBytes"/>-byte region shaped like a dungeon level
    /// (<see cref="CaveFormat.LooksLikeDungeon"/>).
    /// </summary>
    private async Task LocateCaveAsync()
    {
        if (_mem is not { IsOpen: true } mem) return;

        IsSearching = true;
        Status = "Scanning for the cave[] outer wall signature… (may take a few seconds)";
        _cts?.Dispose();
        _cts = new CancellationTokenSource();
        var ct = _cts.Token;

        nuint? found = null;
        try
        {
            found = await Task.Run(() => FindCaveBase(mem, ct), ct);
        }
        catch (OperationCanceledException) { Status = "Cancelled."; return; }
        catch (Exception ex) { Status = "Scan error: " + ex.Message; return; }
        finally { IsSearching = false; }

        // Staleness guard: if the user detached and re-attached while the scan ran, discard.
        if (mem != _mem) return;

        if (found == null)
        {
            Status = "cave[] not found. Make sure you are in a dungeon level (not the town) and the level is " +
                     "fully loaded. Walk around so the game draws the initial area, then try again.";
            return;
        }

        _caveBase = found;
        IsLocated = true;
        CaveAddressHex = $"0x{(ulong)found.Value:X}";
        Status = $"cave[] located at {CaveAddressHex} ({PlayerFormat.CaveBytes:N0} bytes). " +
                 "Click Reveal Map to magic-map the whole level (walls and objects; press 'm' in-game to view the map).";
    }

    private static nuint? FindCaveBase(ProcessMemory mem, CancellationToken ct)
    {
        int caveBytes = PlayerFormat.CaveBytes;    // 52,272
        int cellSize  = PlayerFormat.CaveCellSize; // 4
        int cols      = PlayerFormat.CaveCols;     // 198
        int fvalOff   = CaveFormat.FvalOff;        // 2
        byte boundary = CaveFormat.FvalBoundaryWall; // 15

        foreach (var region in mem.EnumerateRegions())
        {
            ct.ThrowIfCancellationRequested();
            if (region.Size < (nuint)caveBytes) continue;

            long want = (long)Math.Min(region.Size, (nuint)MaxRegionBytes);
            byte[] data = mem.Read(region.Base, (int)want);
            if (data.Length < caveBytes) continue;

            // Slide over the region byte-by-byte (no alignment assumption on the array base).
            for (int offset = 0; offset + caveBytes <= data.Length; offset++)
            {
                ct.ThrowIfCancellationRequested();

                // Fast pre-filter: the whole top row must be BOUNDARY_WALL.
                if (data[offset + fvalOff] != boundary) continue;
                bool rowOk = true;
                for (int c = 1; c < cols; c++)
                {
                    if (data[offset + c * cellSize + fvalOff] != boundary) { rowOk = false; break; }
                }
                if (!rowOk) continue;

                // Full check: every border cell is boundary wall, every interior cell is valid terrain.
                if (CaveFormat.LooksLikeDungeon(data.AsSpan(offset, caveBytes)))
                    return region.Base + (nuint)offset;
            }
        }
        return null;
    }

    // --- reveal map ---------------------------------------------------------
    private async Task RevealMapAsync()
    {
        if (_mem is not { IsOpen: true } mem || _caveBase is not { } caveBase) return;

        IsSearching = true;
        Status = "Revealing map (magic-mapping the whole level)…";
        _cts?.Dispose();
        _cts = new CancellationTokenSource();
        var ct = _cts.Token;

        int written = 0;
        try
        {
            written = await Task.Run(() => RevealAll(mem, caveBase, ct), ct);
        }
        catch (OperationCanceledException) { Status = "Cancelled."; return; }
        catch (Exception ex) { Status = "Write error: " + ex.Message; return; }
        finally { IsSearching = false; }

        if (mem != _mem) return;

        if (written < 0)
        {
            Status = "The grid no longer looks like a dungeon level (new level or town). Nothing was written. Reset and Locate Cave again.";
            return;
        }
        Status = $"Map revealed ({written:N0} cells marked). Press 'm' in-game to see the full level. " +
                 "After descending a staircase, Reset and Locate Cave again.";
    }

    /// <summary>Returns the number of cells updated, or -1 when the grid is no longer a dungeon level.</summary>
    private static int RevealAll(ProcessMemory mem, nuint caveBase, CancellationToken ct)
    {
        // Read-validate-write: the grid must still be a dungeon level (not regenerated, not the town).
        byte[] grid = mem.Read(caveBase, PlayerFormat.CaveBytes);
        if (!CaveFormat.LooksLikeDungeon(grid)) return -1;

        int written = 0;
        foreach (var (cell, bits) in CaveFormat.RevealBits(grid))
        {
            ct.ThrowIfCancellationRequested();
            int cellOff = cell * PlayerFormat.CaveCellSize;
            nuint cellAddr = caveBase + (nuint)cellOff;

            // Re-read fval and the flag byte immediately before writing: skip the cell if its terrain
            // changed, and OR into the current flags so lr/tl and anything the game set meanwhile survive.
            var now = mem.Read(cellAddr + CaveFormat.FvalOff, 2);
            if (now.Length < 2 || now[0] != grid[cellOff + CaveFormat.FvalOff]) continue;
            byte updated = (byte)(now[1] | bits);
            if (updated == now[1]) continue;
            if (mem.Write(cellAddr + CaveFormat.FlagsOff, new[] { updated })) written++;
        }
        return written;
    }

    // --- reset --------------------------------------------------------------
    private void Reset()
    {
        _caveBase = null;
        IsLocated = false;
        CaveAddressHex = "(not found)";
        Status = "Reset. Move to a new dungeon level if needed, then Locate Cave again.";
    }

    private void RaiseCommands()
    {
        (LocateCaveCommand as RelayCommand)?.RaiseCanExecuteChanged();
        (RevealMapCommand  as RelayCommand)?.RaiseCanExecuteChanged();
        (ResetCommand      as RelayCommand)?.RaiseCanExecuteChanged();
    }

    public void Dispose()
    {
        _cts?.Cancel();
        _cts?.Dispose();
    }
}
