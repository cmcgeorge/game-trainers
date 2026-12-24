# Yu-Gi-Oh! Early Days Collection — Live Memory Trainer

A Windows/WPF trainer for Konami's **Yu-Gi-Oh! Early Days Collection** (Steam, 2025): fourteen Game Boy,
Game Boy Color and Game Boy Advance Yu-Gi-Oh! games running inside one 64-bit program. The trainer attaches
to `yugioh_early_days_collection.exe`, finds the emulator inside it, works out which game is loaded, and
edits that game's memory while it runs.

**Playing the game?** The player's guide (walkthrough, reference tables, tips and any built-in cheats) is [docs/YuGiOhEarlyDaysCollection.md](../docs/YuGiOhEarlyDaysCollection.md).

It is for **single-player use**. The trainer checks for a netplay session before every write and refuses to
write while one is running.

## What it does

| Tab | What you get |
|---|---|
| **Game** | The located game's single values — deck capacity, duelist level, money, life points, star chips, unlock flags — each with the value in the game now, a box to type a new one, a one-click "set what the built-in cheat sets", and a **Freeze** toggle. |
| **Cards / Trunk** | One row per card (or die): copies in the trunk, copies in the deck and side deck where the game stores them. Edit rows individually, set every entry, or set just the filtered rows. Names are shown where the trainer can read them from the cartridge. |
| **Scanner** | A value search over the *emulated* machine's RAM — at most 288 KiB, so two or three steps isolate almost anything. Results are guest addresses that stay valid for that ROM. |
| **Pinned values** | Addresses you found or typed, watched live, writable and freezable, saved per ROM so they come back next session. |
| **14 Games & Reference** | What is editable in each game, every address the trainer uses, how each one is known, the collection's own enhancement options, default controls. |

### Coverage

| Game | Builds | Trunk | Values |
|---|---|---|---|
| Duel Monsters (GB, 1998) | all six languages | 365 cards | life points |
| Duel Monsters II: Dark duel Stories (GBC, 1999) | all | 720 cards **[Live]** | deck capacity **[Live]**, life points **[Live]** |
| Monster Capsule GB (GBC, 2000) | all | — | Star Chips, six P Capsule slots |
| Dark Duel Stories (GBC, 2000) | all | 800 cards | deck capacity, life points |
| Duel Monsters 4 (GBC, 2000) | all three decks, all languages | 900 cards | deck capacity, life points |
| Dungeon Dice Monsters (GBA, 2001) | US / EU / JP | 202 dice | money, crest pool |
| The Eternal Duelist Soul (GBA, 2001) | US | 820 cards with names **[Live]** | life points |
| Duel Monsters 5 Expert 1 (GBA, 2001) | JP | 928 cards | — |
| Duel Monsters 6 Expert 2 (GBA, 2001) | JP | 1,111 cards | — |
| The Sacred Cards (GBA, 2002) | US / EU, JP | 900 cards | deck capacity, duelist level, money, life points |
| Reshef of Destruction (GBA, 2003) | US / EU, JP | 800 cards | deck capacity, duelist level, money, life points |
| Worldwide Edition (GBA, 2003) | all | 1,082 cards | Duel Points, life points |
| World Championship Tournament 2004 (GBA) | all | 1,139 cards | life points |
| Destiny Board Traveler (GBA, 2004) | US, JP | — | unlock characters / maps / link maps, life points (US) |
| 7 Trials to Glory (GBA, 2004) | all | 1,000 cards | DP, life points |

Every value carries a tag saying how it is known:

- **[Live]** — written to the running game and watched take effect on its own screen.
- **[Handler + save table]** / **[Handler]** — the address, width and value the collection's *own* built-in
  cheat writes, read out of the executable (see below); the former is also named in the ROM's own list of
  saved variables.
- **[Reported]** — from published cheat codes or RAM maps for a named build, not verified here. Check the
  number the trainer shows against the game before you write.

## How to use it

1. Start the collection, pick a game in **PLAY GAMES** and get it to its own main menu (create or load a save).
2. Run the trainer (`.\Run.ps1`), pick the `yugioh_early_days_collection` process, click **Attach & Locate**.
   Or start it with `--attach` to skip the click.
3. Edit. If you quit to the selector and start a different game, the trainer notices and follows.

Things worth knowing:

- **Load a save first.** Before a game has created or loaded its save, the save area is boot-time garbage.
  The trainer recognises that (checksum, deck list, or implausible counts) and refuses to write.
- **Life points redraw on change.** After writing them the on-screen number catches up at the next damage,
  recovery or screen change.
- **Edits reach the save file when the game saves.** For the checksummed GBA titles the trainer rewrites the
  checksum, so the save loads again.
- **Card counts are capped at 9** (99 for dice) — the most the collection's own "unlock all cards" option
  writes, and three times what any deck can use.
- **Life points on the Game Boy titles are BCD** and only meaningful during a duel; outside one the trainer
  shows a dash.
- The collection's own **Enhancements** menu (Backspace on the game selector) does the bulk unlocks too, but
  only when a save is loaded. The trainer works on the running game.

## How it works

The collection is a Digital Eclipse "Bakesale" engine build that embeds **SameBoy** (GB/GBC) and **mGBA**
(GBA). Three findings make the trainer possible:

1. **The game publishes its own cheat addresses.** Its built-in enhancements are native hooks: a table in
   the executable pairs each of 77 ROM ids with guest program-counter addresses and x64 handlers that poke
   guest RAM. Running those handlers under a CPU emulator against a mock game object logs exactly which
   guest addresses the shipped program writes, per game and per region.
2. **Two engine globals lead to the emulator.** `[module + 0x3063B8]` is the offline gameplay document and
   `[module + 0x3063C0]` the online one; `document + 0x50` is the gameplay context, whose first field is the
   emulator object and whose `+0x28` is the ROM id string. A structural sweep is the fallback for a build
   whose globals have moved.
3. **Guest RAM is a handful of host pointers.** SameBoy's struct is inline in the emulator object (work RAM
   pointer at `+0x84F8`, HRAM inline at `+0x80E1`); mGBA's board holds EWRAM, IWRAM and ROM pointers at
   `+0x28 / +0x30 / +0x38`.

Full detail, including the `assets.pie` cipher and the dead ends, is in
[docs/ReverseEngineering.md](docs/ReverseEngineering.md).

## Limits

- Card **names** are read for The Eternal Duelist Soul (US) only. The other games show card numbers (the
  Game Boy titles, Sacred Cards and Reshef number their cards the way the game does) or internal indexes.
- Two games were written to and checked on screen (The Eternal Duelist Soul, Duel Monsters II) and a third
  read back sensible new-game values (The Sacred Cards: capacity 1600, level 72, money 500). The rest rest on
  the collection's own handlers; nothing was guessed, but nothing was play-tested either.
- No save-file editor: the `.bsav` files in `%APPDATA%\Yu-Gi-Oh! Early Days Collection\` are the emulators'
  battery saves and the trainer leaves them to the game.
- The collection's code-hook enhancements (Dark Stage characters, "unlock card usage", Destiny Board) are
  not values in RAM and stay in the collection's own menu.
- Built against Steam build 18573736 (PE timestamp `0x682F9E6A`). On another build the trainer says so and
  falls back to the structural sweep; the per-game RAM layouts belong to the ROMs and do not change.

## Building and testing

```powershell
.\Run.ps1                 # build Release and launch (UAC prompt)
.\Run.ps1 -NoRun -Test    # build and run the verification harness
dotnet run --project test/FormatCheck -c Release -- --live   # also attach, read-only, to a running game
```

`FormatCheck` runs 1,189 checks with nothing but this repository, 1,278 with the game installed (it
cross-checks every handler-derived address against the executable and reads the ROMs out of `assets.pie`),
and a few more with `--live`.
