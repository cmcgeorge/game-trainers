# Yu-Gi-Oh! Early Days Collection — Strategy & Trainer Guide

*Konami / Digital Eclipse, 2025 (Steam). Fourteen Game Boy, Game Boy Color and Game Boy Advance games.*

The full player's guide — the games, the menus, the built-in Enhancements, save locations — is
[`docs/YuGiOhEarlyDaysCollection.md`](../../docs/YuGiOhEarlyDaysCollection.md) at the repository root. This
page is about playing *with the trainer*: what each number is, what is worth changing, and what to leave alone.

## 1. Before you touch anything

1. Start the game you want and reach **its own** main menu, so that it has created or loaded a save.
2. Attach. Check the line under the game's name: it should name the game and version you are playing.
3. On the **Cards / Trunk** tab the summary line should say how many cards you own — and, for the newer GBA
   games, "Save checksum verifies". If it says "Not editable yet", the game has not loaded a save.

The trainer writes to the running game's memory. Nothing is permanent until the game saves; if a change
looks wrong, rewind (R) or reload a save state and it is gone.

## 2. The numbers, family by family

### Game Boy rule set — Duel Monsters, DM II, Dark Duel Stories, DM 4

| Value | What it does | Sensible use |
|---|---|---|
| **Trunk copies** | Cards available to put in the deck. A card shown as "never owned" is drawn as dashes in the game. | Give yourself 1–3 of the cards you want to try. Three is the most a deck takes. |
| **Deck capacity** | The ceiling on the total cost of your 40 cards. A new DM II game has 400. | Raise it to fit the deck you actually want; 9999 removes the constraint entirely. |
| **Life points** | Three-byte BCD, live only during a duel; both sides start at 8000. | Freeze yours to practise against a hard opponent. The panel redraws on the next change. |

The trainer does not edit the deck itself: build it in the game, where the rules are checked.

### Expert rule set — Eternal Duelist Soul, DM 6, Worldwide Edition, WCT 2004, 7 Trials

| Value | What it does | Sensible use |
|---|---|---|
| **Trunk copies** | Cards in the trunk. The **In deck** and **Side deck** columns show copies already in use. | Three copies is the legal maximum; more only pads the trunk. |
| **Duel Points / DP** | Currency (Worldwide Edition, 7 Trials). | Buy packs the normal way — it keeps the game's own unlock logic intact. |
| **Life points** | 16-bit, both sides start at 8000. | As above. |

These games checksum their save. The trainer keeps the checksum right, but that is also the reason it will
not write until the block verifies — do not try to force it from the Pinned tab.

### Role-playing games — The Sacred Cards, Reshef of Destruction

| Value | What it does | New game |
|---|---|---|
| **Deck capacity** | Total cost your deck may have. | 1600 (Sacred Cards) |
| **Duelist level** | The highest-cost single card you may use. | 72 (Sacred Cards) |
| **Money** | Buys cards at the shop. | 500 (Sacred Cards) |

Raising duelist level is what makes strong cards usable at all; raising capacity is what lets you run several.
Change level first. In *Reshef*, money and capacity are the grind the game is built around — a modest boost
keeps it a game.

### Board games

- **Monster Capsule GB** — Star Chips and six P Capsule slots, each 0–99.
- **Dungeon Dice Monsters** — money (0–65,535), 202 dice at up to 99 each, and the five crest pools during a duel.
- **Destiny Board Traveler** — one-click unlocks for characters, maps and link-map types.

## 3. Finding something the trainer does not list

Guest RAM is tiny, so the Scanner converges fast:

1. Note a number on screen (say, 1,250 in money). **New scan for value**.
2. Change it in the game — spend 100. Type 1150, **Equal to value**.
3. One or two candidates remain. Select one, give it a label, **Pin the selected result**.
4. On the Pinned tab, write to it and watch the game. If nothing changes, it was a display copy: try the other.

Hints: Game Boy Advance values are 16- or 32-bit; Game Boy values are often BCD, so a displayed 8000 is
stored as `0x8000` (search 32768) or as bytes `00 80`. If a search for the number finds nothing, use **New
scan, value unknown** and narrow with **Decreased** / **Increased**.

Pins are saved per ROM, so the work is done once per game version.

## 4. What not to do

- **Do not use it online.** The trainer refuses to write during a netplay session; do not look for a way round that.
- **Do not edit at a title screen.** Nothing is loaded there, and the trainer will tell you so.
- **Do not set every card to 9 and then wonder why the game is dull.** The built-in Enhancements menu does
  that too, and the collection warns it cannot be reverted. Per-card edits are what a trainer adds.
- **Keep a backup.** Copy your `.bsav` out of `%APPDATA%\Yu-Gi-Oh! Early Days Collection\` before an
  experiment, with the collection closed.
