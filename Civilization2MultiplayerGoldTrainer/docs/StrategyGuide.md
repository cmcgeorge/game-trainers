# Civilization II Multiplayer Gold Edition — strategy guide

A short guide to playing the game well, and to using the trainer without wrecking the game you are
trying to enjoy. The full reference — every unit, building, wonder and advance, generated from this
build's own rule files — is in the repository's player guide,
[`docs/Civilization2MultiplayerGold.md`](../../docs/Civilization2MultiplayerGold.md); this file does
not repeat those tables.

---

## 1. What decides a game of Civilization II

Three things, in this order.

1. **How many cities you have by A.D. 1.** A city works its own square for nothing and supports its
   first units for nothing. Ten small cities out-produce three large ones for most of the game.
2. **How soon you leave Despotism.** Under Despotism any square that would give three or more of
   anything gives one less. Monarchy (Ceremonial Burial, Alphabet, Code of Laws) removes that.
3. **Trade.** Under a Republic or Democracy every square that already produces trade produces one more.
   That, not conquest, is what puts you a dozen advances ahead.

## 2. The opening

- Found the capital on turn one. A turn spent looking for a better square is a turn of everything lost.
- Warriors, then Settlers, then Settlers again. Send each new Settlers three or four squares off, to a
  river or the coast.
- Research Bronze Working (Phalanx, Colossus, Currency), Alphabet, Ceremonial Burial, Code of Laws,
  Monarchy; then Pottery, Writing, Currency and Trade.
- Have a revolution the turn Monarchy arrives.

## 3. Governments at a glance

| | Good for | Costs you |
|---|---|---|
| Despotism | Nothing | One less from every good square; rates capped at 60% |
| Monarchy | The whole early game | Rates capped at 70% |
| Communism | A large empire at war — no corruption at all | Rates capped at 80% |
| Fundamentalism | War — no citizen is ever unhappy, ten free units a city | Half your science |
| Republic | Trade and science | Unhappiness for each unit beyond the first away from home |
| Democracy | The most trade, no corruption, no bribery | Two unhappy citizens per unit away from home; the Senate |

## 4. Wonders worth the shields

Effects are the game's own Civilopedia text (this edition's Pyramids are **not** the classic game's).

- **Pyramids** — counts as a Granary in every city. Faster growth everywhere, from Masonry.
- **Hanging Gardens** — an extra happy citizen in every city, until Railroad.
- **Great Library** — any advance two rivals already have. Insurance if you fall behind, until
  Electricity.
- **Marco Polo's Embassy** — an embassy with everyone: your intelligence report on each rival is always complete.
- **Michelangelo's Chapel** — a Cathedral in every city. The single biggest happiness wonder.
- **Leonardo's Workshop** — every obsolete unit upgraded for nothing, until Automobile.
- **Sun Tzu's War Academy** — every new ground unit a veteran.
- **King Richard's Crusade** — a shield on every square of *one* city: your wonder city.
- **Adam Smith's Trading Co.** — pays the upkeep of every 1-gold building.
- **Statue of Liberty** — change government with no Anarchy, to any government.
- **Hoover Dam**, **Women's Suffrage** — a power plant and a Police Station in every city.

Build them with Caravans: gather several in the city and spend them the turn the advance arrives. And
remember that switching a city's production from one wonder to another loses nothing, while switching
from a wonder to a unit loses half.

## 5. War

- Attack strength against defence strength decides each round; firepower and hit points decide how many
  rounds a unit survives.
- A veteran fights half as strong again. A fortified unit defends half as strong again. City Walls
  triple defence against ground units. Terrain multiplies it (hills ×2, mountains ×3).
- So: attack with veterans, against units that are *not* behind walls on a hill — or bring Catapults, then Cannon, then Artillery, then Howitzers.
- Under a Republic or Democracy keep the war short, or keep the army in cities and in fortresses within
  three squares of one.

## 6. Using the trainer well

The trainer can do in one click what takes the game's own Cheat menu a dialog per item, and it does not
set the game's cheat marker. That makes it easy to remove every interesting decision. Some ways to use
it that leave a game behind:

**To learn the game.** Tick **Reveal the whole map** for a turn to see where the rivals are and how
they have built, then untick it. Give yourself 2,000 gold and play on, and see what the gold was
actually worth.

**To skip the slow start.** Open a new game, give your capital a Granary and a Temple, set its size to
4, and close the trainer. That is roughly thirty turns.

**To play a harder game.** Untick *My civ only* and give a rival ten advances, or a wonder. Deity with a
head start for the other side is a different game.

**To fix a mistake rather than reload.** A city fallen into disorder because you forgot the tax rate; a
unit you moved by accident. **Restore movement** and a size edit are kinder than losing an hour.

**To test a question.** "Is the Colossus worth it here?" Tick it for the city, look at the trade on the
city screen, untick it again. The game recomputes a city whenever its screen opens.

Things to know before you click:

- **Buildings cost upkeep.** *Add every building* costs a city dozens of gold a turn. When the treasury
  runs dry the game sells buildings. Freeze the treasury, or add only what you would have built.
- **Growth costs happiness.** A city set to size 20 with one Temple is in disorder next turn. Raise size
  and happiness together.
- **The treasury stops at 30,000.** The game cuts anything larger back at the end of the turn.
- **Granting every advance ends the research game.** It also expires, at a stroke, every wonder that
  has an expiry advance — ten of the twenty-eight. Granting the five you are missing is usually what you
  wanted.
- **The movement hold needs *Always wait at end of turn*** (Game Options, Ctrl+O), or the turn ends when
  your last unit stops.
- **A map change needs a redraw.** Press C in the game.

## 7. The trainer and the game's own Cheat menu

| You want to | Trainer | Game's Cheat menu (Ctrl+K) |
|---|---|---|
| Set a treasury | Civilizations tab | Change Money |
| Hold a treasury | **Freeze $** | — |
| Grant advances | tick boxes, or all at once | Edit Technologies, one dialog |
| Change government | Government column | Force Government |
| Fill production, every city, every turn | **Keep my cities' production complete** | — |
| Add buildings and wonders | tick boxes | Edit City may cover some of this; it was not examined |
| Heal and refresh all units, or hold them | Units tab | — |
| Create a unit | — | **Create Unit** (Shift+F1) |
| Move a unit anywhere | — | — |
| Change terrain | — | Change Terrain At Cursor |
| See the whole map | World tab | Reveal Map |
| Edit a saved game without running it | **Open save file** | — |
| Keep the score clean | nothing sets the marker; the World tab can clear it | sets it |

The two are complementary. Use the game's own menu to create units and reshape terrain — it does the
bookkeeping those need — and the trainer for everything that is a number, a flag, or a standing hold.
