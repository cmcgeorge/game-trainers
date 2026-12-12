namespace MoriaTrainer.Game;

/// <summary>The guest-RAM channel <see cref="PlayerTeleport"/> reads and writes through.</summary>
public interface IGuestMemory
{
    /// <summary>Reads <paramref name="count"/> bytes; returns fewer (possibly none) when the read fails.</summary>
    byte[] Read(nuint address, int count);

    /// <summary>Writes all of <paramref name="bytes"/>; false when the write fails.</summary>
    bool Write(nuint address, byte[] bytes);
}

/// <summary>Why a teleport was or was not allowed (<see cref="PlayerTeleport.Validate"/>).</summary>
public enum TeleportVerdict
{
    /// <summary>Every check passed.</summary>
    Ok,
    /// <summary>The grid is not a dungeon level (the town, a level being generated, or the wrong address).</summary>
    NotDungeon,
    /// <summary><c>char_row</c>/<c>char_col</c> read a square outside the level.</summary>
    PlayerOffGrid,
    /// <summary>The cell at (<c>char_row</c>, <c>char_col</c>) does not hold the player marker.</summary>
    PlayerCellStale,
    /// <summary>The grid holds more than one player marker.</summary>
    ExtraPlayerMarkers,
    /// <summary>The destination is outside the level's permanent wall.</summary>
    DestinationOffGrid,
    /// <summary>The destination is the square the player is on.</summary>
    SameSquare,
    /// <summary>The destination is a wall, a closed or secret door, or rubble.</summary>
    DestinationBlocked,
    /// <summary>A creature is on the destination.</summary>
    DestinationOccupied,
    /// <summary>The pinned addresses overlap each other or the grid (<see cref="PlayerTeleport.Execute"/> only).</summary>
    BadAddresses,
    /// <summary>The globals or the grid could not be read (<see cref="PlayerTeleport.Execute"/> only).</summary>
    Unreadable,
}

/// <summary>What <see cref="PlayerTeleport.Execute"/> did.</summary>
public enum TeleportOutcome
{
    /// <summary>The marker moved and both coordinates were written.</summary>
    Done,
    /// <summary>A check failed; nothing was written.</summary>
    Refused,
    /// <summary>The coordinates or the grid could not be read; nothing was written.</summary>
    ReadFailed,
    /// <summary>A write failed and everything already written was restored.</summary>
    RolledBack,
    /// <summary>A write failed and so did part of the rollback; the game state may be inconsistent.</summary>
    Inconsistent,
}

/// <summary>The result of one teleport attempt, with a message for the status line.</summary>
public sealed record TeleportResult(TeleportOutcome Outcome, TeleportVerdict Verdict, string Message);

/// <summary>
/// Moves the player the way the game's own teleport does (<c>misc3.c</c> <c>teleport</c>, <c>spells.c</c>
/// <c>teleport_to</c>), with read-validate-write. The game keeps the player in two places: the
/// <c>int16</c> globals <c>char_row</c>/<c>char_col</c>, and the cave cell holding <c>cptr == 1</c>.
/// Monsters attack the cell holding the marker (<c>creature.c</c> <c>make_move</c>) and a step moves
/// whatever <c>cptr</c> the old cell holds (<c>moria3.c</c> <c>move_char</c> → <c>moria1.c</c>
/// <c>move_rec</c>), so writing the globals alone leaves the marker behind for the rest of the level.
///
/// <para>
/// The game's teleport does, in order: <c>move_rec</c> (marker off the old cell, onto the new one); clears
/// <c>tl</c> (lamp light) on the 3 × 3 around the old cell; sets the globals; <c>check_view</c> (recentre the
/// panel, light the new square and a lit room); <c>creatures(FALSE)</c> (refresh which monsters are visible);
/// and clears <c>teleport_flag</c>. This class does the first three, which are game state that nothing else
/// repairs: a stale <c>tl</c> stays set until the next level, and <c>update_mon</c> treats it as light. The
/// rest is redrawing the game does itself on the player's next step (<c>move_char</c> calls
/// <c>get_panel</c>, <c>light_room</c> and <c>move_light</c>) or every turn (<c>creatures</c>);
/// <c>teleport_flag</c> belongs to the teleport-trap handler and is already clear while the game waits for
/// a command.
/// </para>
/// </summary>
public static class PlayerTeleport
{
    /// <summary>Bytes in each coordinate global (<c>int16</c>, <c>externs.h</c>).</summary>
    public const int CoordinateBytes = 2;

    /// <summary>The number of cells in the grid holding the player marker (<c>cptr == 1</c>).</summary>
    public static int CountPlayerMarkers(ReadOnlySpan<byte> grid)
    {
        int n = 0;
        for (int i = CaveFormat.CptrOff; i < PlayerFormat.CaveBytes; i += PlayerFormat.CaveCellSize)
            if (grid[i] == CaveFormat.CptrPlayer) n++;
        return n;
    }

    /// <summary>
    /// Checks a teleport from (<paramref name="row"/>, <paramref name="col"/>) — the values the coordinate
    /// globals hold — to (<paramref name="destRow"/>, <paramref name="destCol"/>) against a fresh read of
    /// the grid. Accepts exactly what the game's teleport accepts on a dungeon level: a square inside the
    /// permanent wall whose terrain is open floor (<see cref="CaveFormat.IsOpenFloor"/>) and that holds no
    /// creature. It also demands that the grid is a dungeon level and that the player marker is on the
    /// globals' square and nowhere else, which is what proves both the grid and the globals are current.
    /// The town is refused: it is a 22 × 66 corner of the same array (<c>generate.c</c>
    /// <c>generate_cave</c>, <c>town_gen</c>) and fails <see cref="CaveFormat.LooksLikeDungeon"/>.
    /// </summary>
    public static TeleportVerdict Validate(ReadOnlySpan<byte> grid, int row, int col, int destRow, int destCol)
    {
        if (!CaveFormat.LooksLikeDungeon(grid)) return TeleportVerdict.NotDungeon;
        if (!CaveFormat.IsInsideDungeon(row, col)) return TeleportVerdict.PlayerOffGrid;
        if (grid[CaveFormat.CellOffset(row, col) + CaveFormat.CptrOff] != CaveFormat.CptrPlayer)
            return TeleportVerdict.PlayerCellStale;
        if (CountPlayerMarkers(grid) != 1) return TeleportVerdict.ExtraPlayerMarkers;
        if (!CaveFormat.IsInsideDungeon(destRow, destCol)) return TeleportVerdict.DestinationOffGrid;
        if (destRow == row && destCol == col) return TeleportVerdict.SameSquare;
        int dest = CaveFormat.CellOffset(destRow, destCol);
        if (!CaveFormat.IsOpenFloor(grid[dest + CaveFormat.FvalOff])) return TeleportVerdict.DestinationBlocked;
        if (grid[dest + CaveFormat.CptrOff] != CaveFormat.CptrNone) return TeleportVerdict.DestinationOccupied;
        return TeleportVerdict.Ok;
    }

    /// <summary>
    /// Reads the coordinate globals and the grid, validates (<see cref="Validate"/>), then writes, one byte
    /// or one <c>int16</c> at a time: the old cell's <c>cptr</c> to 0, the destination's <c>cptr</c> to 1,
    /// <c>char_col</c>, <c>char_row</c>. Lifting the old marker first means a failure can leave at most one
    /// marker, never two. When a write fails, what was written is undone in reverse order, and the old
    /// marker is put back only once the new one is gone. After the move the <c>tl</c> bit is cleared on the
    /// 3 × 3 around the old cell (each flag byte re-read, only that bit cleared); a failure there is reported
    /// but does not undo the move.
    /// </summary>
    public static TeleportResult Execute(IGuestMemory mem, nuint caveBase, nuint rowAddress, nuint colAddress,
                                         int destRow, int destCol)
    {
        // --- addresses must not overlap each other or the grid ------------------
        if (Overlaps(rowAddress, CoordinateBytes, colAddress, CoordinateBytes))
            return Refused(TeleportVerdict.BadAddresses, "char_row and char_col are pinned to overlapping addresses. " +
                           "Reset and scan each axis separately. Nothing was written.");
        if (Overlaps(rowAddress, CoordinateBytes, caveBase, PlayerFormat.CaveBytes) ||
            Overlaps(colAddress, CoordinateBytes, caveBase, PlayerFormat.CaveBytes))
            return Refused(TeleportVerdict.BadAddresses, "A pinned coordinate lies inside the cave grid, so it cannot be " +
                           "char_row/char_col. Re-pin it. Nothing was written.");

        // --- read ---------------------------------------------------------------
        byte[] rowBytes = mem.Read(rowAddress, CoordinateBytes);
        byte[] colBytes = mem.Read(colAddress, CoordinateBytes);
        if (rowBytes.Length < CoordinateBytes || colBytes.Length < CoordinateBytes)
            return new(TeleportOutcome.ReadFailed, TeleportVerdict.Unreadable,
                       "Could not read char_row/char_col. The addresses may have gone stale — re-pin them. Nothing was written.");
        int row = BitConverter.ToInt16(rowBytes, 0);
        int col = BitConverter.ToInt16(colBytes, 0);

        byte[] grid = mem.Read(caveBase, PlayerFormat.CaveBytes);
        if (grid.Length < PlayerFormat.CaveBytes)
            return new(TeleportOutcome.ReadFailed, TeleportVerdict.Unreadable,
                       "Could not read the cave grid. Locate Cave again. Nothing was written.");

        // --- validate -----------------------------------------------------------
        var verdict = Validate(grid, row, col, destRow, destCol);
        if (verdict != TeleportVerdict.Ok) return Refused(verdict, Explain(verdict, grid, row, col, destRow, destCol));

        // --- write --------------------------------------------------------------
        nuint oldCptr = caveBase + (nuint)(CaveFormat.CellOffset(row, col) + CaveFormat.CptrOff);
        nuint newCptr = caveBase + (nuint)(CaveFormat.CellOffset(destRow, destCol) + CaveFormat.CptrOff);
        byte[] none = { CaveFormat.CptrNone }, player = { CaveFormat.CptrPlayer };

        if (!mem.Write(oldCptr, none))
            return new(TeleportOutcome.RolledBack, verdict,
                       "Could not write the cave grid. Nothing was changed. Locate Cave again.");
        if (!mem.Write(newCptr, player))
            return mem.Write(oldCptr, player)
                ? new(TeleportOutcome.RolledBack, verdict,
                      "Could not write the destination cell; the player marker was put back. Nothing else was changed.")
                : new(TeleportOutcome.Inconsistent, verdict,
                      $"Could not write the destination cell, and putting the player marker back on row {row}, col {col} " +
                      "also failed. A save keeps the grid as it is; change level to rebuild it.");
        if (!mem.Write(colAddress, Int16(destCol)))
            return Undo(colWritten: false);
        if (!mem.Write(rowAddress, Int16(destRow)))
            return Undo(colWritten: true);

        // --- the game's own tl clean-up round the old cell (non-fatal) ----------------
        int lampFailures = 0;
        for (int r = row - 1; r <= row + 1; r++)
        {
            for (int c = col - 1; c <= col + 1; c++)
            {
                nuint flags = caveBase + (nuint)(CaveFormat.CellOffset(r, c) + CaveFormat.FlagsOff);
                byte[] now = mem.Read(flags, 1);
                if (now.Length < 1) { lampFailures++; continue; }
                if ((now[0] & CaveFormat.FlagTl) == 0) continue;
                if (!mem.Write(flags, new[] { (byte)(now[0] & ~CaveFormat.FlagTl) })) lampFailures++;
            }
        }

        string done = $"Teleported from row {row}, col {col} to row {destRow}, col {destCol}: moved the player marker " +
                      "in the cave grid and wrote char_row/char_col, as the game's own teleport does. The screen catches " +
                      "up on your next step (the view recentres and your lamp lights the new square then).";
        if (lampFailures > 0)
            done += $" {lampFailures} lamp-light (tl) bit(s) round the old square could not be cleared: those squares stay lit " +
                    "until the next level, so a monster standing on one stays visible.";
        return new(TeleportOutcome.Done, verdict, done);

        TeleportResult Undo(bool colWritten)
        {
            bool ok = !colWritten || mem.Write(colAddress, Int16(col));
            bool newCleared = mem.Write(newCptr, none);
            // Put the old marker back only once the new one is gone, so a failed rollback cannot leave two.
            bool oldRestored = newCleared && mem.Write(oldCptr, player);
            return ok && newCleared && oldRestored
                ? new(TeleportOutcome.RolledBack, verdict,
                      "Could not write the coordinate globals; the player marker and coordinates were restored. " +
                      "The addresses may have gone stale — re-pin them.")
                : new(TeleportOutcome.Inconsistent, verdict,
                      "Could not write the coordinate globals, and restoring the previous state also failed " +
                      $"(was row {row}, col {col}; target row {destRow}, col {destCol}). A save keeps the grid as it is; change level to rebuild it.");
        }
    }

    /// <summary>The refusal message for a failed <see cref="Validate"/>.</summary>
    public static string Explain(TeleportVerdict verdict, ReadOnlySpan<byte> grid, int row, int col, int destRow, int destCol)
    {
        const string nothing = " Nothing was written.";
        int dest = CaveFormat.CellOffset(destRow, destCol);
        return verdict switch
        {
            TeleportVerdict.Ok => "",
            TeleportVerdict.NotDungeon =>
                "The cave grid does not look like a dungeon level (you are in the town, a level is being generated, " +
                "or the grid address is wrong). Teleport works on dungeon levels only: the town uses only a " +
                $"{CaveFormat.TownRows} × {CaveFormat.TownCols} corner of the grid." + nothing,
            TeleportVerdict.PlayerOffGrid =>
                $"The pinned globals read row {row}, col {col}, which is not inside the level. Re-pin char_row/char_col." + nothing,
            TeleportVerdict.PlayerCellStale =>
                $"The cave cell at row {row}, col {col} does not hold the player" + MarkerHint(grid) +
                ". The pinned globals or the grid are stale (or row and col are swapped) — re-pin them, or Locate Cave again." + nothing,
            TeleportVerdict.ExtraPlayerMarkers =>
                $"The grid holds {CountPlayerMarkers(grid)} player markers (cptr 1) instead of one, so it cannot be trusted. " +
                "A save keeps the grid as it is; changing level rebuilds it." + nothing,
            TeleportVerdict.DestinationOffGrid =>
                $"Row {destRow}, col {destCol} is outside the level: rows 1..{PlayerFormat.CaveRows - 2} and cols " +
                $"1..{PlayerFormat.CaveCols - 2} are inside the permanent wall." + nothing,
            TeleportVerdict.SameSquare => $"You are already on row {row}, col {col}." + nothing,
            TeleportVerdict.DestinationBlocked =>
                $"Row {destRow}, col {destCol} is {CaveFormat.DescribeFval(grid[dest + CaveFormat.FvalOff])}. The game only " +
                "teleports onto dark, lit or corridor floor (open doors count as corridor floor)." + nothing,
            TeleportVerdict.DestinationOccupied =>
                $"A creature (m_list index {grid[dest + CaveFormat.CptrOff]}) is on row {destRow}, col {destCol}." + nothing,
            _ => verdict.ToString() + "." + nothing,
        };
    }

    // --- helpers ------------------------------------------------------------------
    private static string MarkerHint(ReadOnlySpan<byte> grid)
    {
        int found = -1, count = 0;
        for (int i = 0; i < PlayerFormat.CaveRows * PlayerFormat.CaveCols; i++)
        {
            if (grid[i * PlayerFormat.CaveCellSize + CaveFormat.CptrOff] != CaveFormat.CptrPlayer) continue;
            found = i;
            count++;
        }
        return count == 1
            ? $" (the player marker is on row {found / PlayerFormat.CaveCols}, col {found % PlayerFormat.CaveCols})"
            : count == 0 ? " (the grid holds no player marker)" : $" (the grid holds {count} player markers)";
    }

    private static TeleportResult Refused(TeleportVerdict verdict, string message) =>
        new(TeleportOutcome.Refused, verdict, message);

    private static bool Overlaps(nuint a, int aLength, nuint b, int bLength) =>
        a < b + (nuint)bLength && b < a + (nuint)aLength;

    private static byte[] Int16(int value) => new[] { (byte)value, (byte)(value >> 8) };
}
