# Repository & Architecture Guidelines — YuGiOhEarlyDaysCollectionTrainer

Target: **Yu-Gi-Oh! Early Days Collection** (Konami / Digital Eclipse, 2025; Steam build 18573736) — one
64-bit native Windows program (`yugioh_early_days_collection.exe`, 3,287,552 bytes, PE timestamp
`0x682F9E6A`) that embeds **SameBoy** and **mGBA** and runs fourteen GB/GBC/GBA Yu-Gi-Oh! games from an
encrypted archive (`assets.pie`). Read `docs/ReverseEngineering.md` before changing anything in `Game/` or
`Memory/`.

## Shape of the target

- **Two address spaces.** Host addresses (the Windows process, ASLR, ~1 GB) and **guest addresses** (the
  emulated machine: `$C000–$DFFF` + HRAM on a Game Boy, `0x02000000` EWRAM + `0x03000000` IWRAM on a GBA).
  Everything in `Game/` speaks guest addresses through `IGuestBus`; only `Memory/` knows about the host.
- **Many games, one process.** The player can quit to the selector and start another title without the
  process exiting. The emulator object is freed and rebuilt each time. A locate is therefore never durable:
  `EmulatorLocator.StillValid` runs on every poll and before every write, and a failed walk re-locates.
- **The layouts are the publisher's own.** The collection implements its built-in cheats as native hooks
  that poke guest RAM. `ProfileBook` is a transcription of what those handlers write (see the RE notes for
  how they were traced). Do not add an address to it from memory or by analogy with a sibling game —
  regional builds differ, and `FormatCheck` pins every handler-derived address to an immediate in the exe.

## Layers

- `Game/GameFacts.cs` — process name, build fingerprint, the two document RVAs, context/emulator offsets,
  `SameBoyLayout`, `MgbaLayout`.
- `Game/RomCatalog.cs` — the 77 ROM ids and the grammar that decodes them.
- `Game/GameProfile.cs`, `ProfileBook.cs` — per-game, per-region layout: card store, checksum blocks,
  single values, unlock flags, name table; each with an `Evidence` tag.
- `Game/CardStore.cs`, `ValueOps.cs` — read-validate-write over `IGuestBus`; `Checksums`; `CardNames`.
- `Game/PieArchive.cs` — the archive cipher. Used by `FormatCheck` only.
- `Memory/EmulatorLocator.cs` — chain A (engine globals), chain B (structural sweep), one validator.
- `Memory/LiveGuestBus.cs` — guest → host translation; asks a write-blocker before every write.
- `Memory/GuestScanner.cs` — value scanner over guest RAM regions.
- `ViewModels/` — `MainViewModel` (attach, poll, re-locate, write guard) and one view-model per tab, all
  behind `IGameHost` so the harness can drive them.

## Traps — each one was hit

1. **Game Boy card ids are zero-based; card number = offset + 1.** Traced with zero-filled memory the
   handlers skip id 0, because a deck of forty zeros "contains" card 0 forty times. It looked like an unused
   slot. Live, three copies written at offset 719 of DM2's trunk appeared as card 720. DM1 is `$CAE4`,
   365 entries; DM2 is `1:$D5A0`, 720 entries. Dark Duel Stories and DM4 really do count from 1.
2. **`0xFF` in a Game Boy trunk means "never owned", not 255 copies.** A new save is almost all `0xFF`.
   `CardStoreLayout.EmptyMarker` carries this; asking for zero copies of a never-owned card must write
   nothing (writing 0 would mark it as owned). The GBA byte stores have no marker.
3. **Game Boy life points are 3-byte packed BCD**, least significant byte first (`00 80 00` = 8000), and
   the two cells are three bytes apart. `ValueField.Bcd` handles it; a cell that does not hold decimal
   digits reads as unavailable, which is the normal state outside a duel.
4. **Uninitialised memory looks like data.** SameBoy randomises RAM at boot and the GBA games load `0xFF`
   fill from a blank cartridge. `CardStore.LooksInitialised` is the gate: a verifying checksum where the
   game has one, otherwise the deck list holding real card numbers and counts being plausible. Never
   bypass it for a "just write it" path.
5. **Checksummed blocks.** EDS (US), DM6, Worldwide Edition, WCT 2004 and 7 Trials guard their save block
   with a negated word sum. Any write inside a block — card counts, the total, Duel Points, DP — must be
   followed by `Checksums.Fix`, in declaration order (7 Trials nests). `ValueOps.Write` does this itself
   when `Checksums.Covers` says the field is inside one.
6. **The total word moves by a delta.** The handlers compute it as "sum, minus one for some games". Do not
   recompute it; add the change.
7. **`[module + 0x309410]` is not a game object.** It is the head of the engine's allocation-tracking list
   and only *looked* like a stable chain to the emulator. The real globals are `0x3063B8` (offline document)
   and `0x3063C0` (online document).
8. **One idle document is not "no game loaded".** Both documents exist from start-up; report an idle game
   only when both are found and both are idle, otherwise fall through to the sweep.
9. **Do not sweep on a timer.** The structural sweep takes 1–2 s over ~1 GB. The background re-locate
   passes `allowSweep: false` unless the session was found by the sweep in the first place.
10. **ROM headers do not identify the build.** All six language ROMs of a Game Boy title share a header,
    and DM4's netplay ROM carries the Joey deck's. The ROM id string at `context + 0x28` is authoritative.
11. **Hook addresses on the Game Boy are `bank << 16 | address`**, not file offsets.
12. **Never write during netplay.** `MainViewModel.WriteBlockReason` checks the session's online flag *and*
    probes the online document on every write. Keep it that way; do not add a write path that bypasses the
    blocker passed to `LiveGuestBus`.

## Adding a game value

1. Find the guest address: trace the relevant handler, or find it with the trainer's own Scanner.
2. Add a `ValueField` to the right profile with an honest `Evidence` and a note saying where it came from.
3. If it lies inside a checksum block nothing else is needed — the write path re-sums.
4. Add a check in `test/FormatCheck`, and run the harness with the game installed so the handler-immediate
   cross-check sees it (for `Handler`/`SaveTable` evidence).

## Build & verification

```powershell
dotnet build YuGiOhEarlyDaysCollectionTrainer.sln -c Release
dotnet run --project test/FormatCheck -c Release              # 1,278 checks with the game installed, 1,189 without
dotnet run --project test/FormatCheck -c Release -- --live    # plus a read-only attach to a running game
```

`YGO_EDC_DIR` points the harness at a non-default install (`none` forces the no-game path). To look at the
GUI without a UAC prompt, launch the built exe with `__COMPAT_LAYER=RunAsInvoker` and `--attach`: the game
runs unelevated, so an unelevated trainer can still open it.

The extracted ROMs (`.game/`) and the probe scripts (`.docs/probe/`) are git-ignored. Never commit them.
