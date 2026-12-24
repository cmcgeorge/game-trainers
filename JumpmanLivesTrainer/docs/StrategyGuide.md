# Jumpman Lives! — Strategy Guide

> **There is a newer guide.** [docs/JumpmanLives.md](../../docs/JumpmanLives.md) is this repository's current player's guide for the game.
> Where the two disagree, trust that one. This older guide is kept for reference.

## How to Play

### Starting the Game

Run `JMAN2.EXE` in DOSBox. The game auto-detects your graphics hardware (VGA > EGA > CGA). You can override with command-line switches: `JMAN2.EXE /VGA`, `/EGA`, or `/CGA`. Add `/NOSOUND` to disable audio.

The main menu offers:

| Key | Action |
|-----|--------|
| **S** | Start game |
| **C** | Configure input device (keyboard / joystick) |
| **T** | Test input |
| **P** | Set number of players (1–4) |
| **E** | Level editor (registered version) |
| **H** | High scores |
| **R** | Story |
| **L** | Help |
| **D** | Credits |
| **O** | Ordering info |
| **Esc** | Quit |

### Game Mode Selection

After pressing **S** (Start), choose a level set:

| Choice | Set | Levels | End Bonus |
|--------|-----|--------|-----------|
| 1 | Jumpman | 1–12 (shareware: 1–2) | 100/life |
| 2 | Jumpman Jr | 13–27 | 250/life |
| 3 | Original | 28–45 | 500/life |
| 4 | All | 1–45 | 750/life |
| 5 | Random | Shuffled 45 levels, endless | 0 |

### Controls

| Key | Action |
|-----|--------|
| **Left/Right arrows** | Move left/right |
| **Up/Down arrows** | Climb up/down ladders and ropes |
| **Space** | Jump (hold direction for directional jump, press alone for straight-up jump) |
| **1–8** | Set game speed (1=fastest, 8=slowest) |
| **F1** | Pause |
| **Esc** | Pause / quit (confirm with Y) |
| **D** (during pause) | Save screenshot |
| **TAB ×4** (main menu) | Enable trainer mode (21 lives instead of 7) |
| **Backspace** (trainer mode) | Skip current level; hold **S** to save first |

### Objective

On each screen, collect every bomb/pellet (the glowing dots). When all are collected, the level is complete and the remaining time bonus is added to your score. Avoid hazards — falling too far, touching enemies, or being caught in explosions costs a life.

### Scoring

| Event | Points |
|-------|--------|
| Each pellet/bomb collected | 100 |
| Level completion time bonus | 0–1500 (decreases over time) |
| End-of-game bonus per remaining life | 100/250/500/750 (varies by mode) |
| Extra life | Every 10,000 points |

### Lives

- **Normal mode**: Start with 7 lives
- **Trainer mode** (TAB ×4 at menu): Start with 21 lives
- When all lives are lost, the game ends and high scores are recorded

## How to Win

### General Strategy

1. **Learn the speed system.** Speed 1 is very fast and gives the most bonus points (less time elapses), but speed 4–5 is more manageable for tricky platforming. Experiment with different speeds on different levels.

2. **Prioritise safety over speed early.** On unfamiliar levels, use speed 5–6 to learn the layout. Switch to speed 2–3 once you know the route to maximise your time bonus.

3. **Watch the bonus counter.** The bonus starts at 1500 and drops by 100 every few seconds. On most levels, you want to finish in under 15 seconds for a good bonus. Three levels (INVASION, DRAGON SLAYER, GUNFIGHTER) have no time bonus — take your time on those.

4. **Use the straight-up jump.** Pressing Space without a direction makes Jumpman jump straight up. This is essential for reaching pellets directly above you and for dodging hazards on the same platform.

5. **Understand falling.** If you walk off a platform without a ladder, Jumpman falls. A short fall is fine, but a long fall costs a life. Use directional jumps to cross gaps.

6. **Ladders vs. ropes.** Ladders are fixed; ropes and vines can be climbed but may have hazards. Green blocks can be pushed and sometimes create paths.

7. **Save every 5 levels.** The game prompts you to save every 5th level (unless in trainer mode). Always save — restarting from a save is far better than restarting from level 1.

8. **Use trainer mode to practice.** Press TAB 4 times at the main menu for 21 lives. This is built into the game — not a cheat — and lets you learn levels without the pressure of running out of lives. You can also skip levels with Backspace in trainer mode.

### Level-Specific Tips

#### Jumpman Set (Levels 1–12)

| # | Name | Tips |
|---|------|------|
| 1 | NOTHING TO IT | A gentle introduction. Collect all pellets, use ladders. No time pressure. |
| 2 | ROBOTS | Robots chase you along platforms. Keep moving and collect pellets quickly. Jump over robots when they approach. |
| 3 | INVASION | No time bonus — take it slow. Multiple enemies; plan your route to avoid them. |
| 4 | JUMPING BLOCKS | Platforms appear and disappear. Time your jumps carefully. |
| 5 | GRAND PUZZLE I | First puzzle level. Explore to find the pellet order; some paths are one-way. |
| 6 | BOMBS AWAY | Bombs fall from above. Watch for shadows/indicators and keep moving. |
| 7 | DRAGON SLAYER | No time bonus. A dragon hazard patrols; learn its pattern and collect pellets when it is far away. |
| 8 | VAMPIRE | A vampire chases you. Keep your distance and use ladders to break line of sight. |
| 9 | HAILSTONES | Hail falls from above in patterns. Learn the gaps and time your movements. |
| 10 | FIGURIT | Figure out the correct path through the level. Some platforms are deceptive. |
| 11 | GUNFIGHTER | No time bonus. A shooter fires at you; use cover and time your runs. |
| 12 | FOLLOW THE LEADER | An enemy follows your path. Vary your route to avoid being cornered. |

#### Jumpman Jr Set (Levels 13–27)

| # | Name | Tips |
|---|------|------|
| 13 | EASY DOES IT | Straightforward platforming. Good warm-up for the Jr set. |
| 14 | VINE MADNESS | Climb vines to reach pellets. Some vines have gaps — jump between them. |
| 15 | HOPPING HEIGHTS | Vertical level. Work your way up using platforms and jumps. |
| 16 | FIRE! FIRE! | Fire spreads across platforms. Move fast and stay ahead of the flames. |
| 17 | HOTFOOT | The floor is dangerous in places. Watch where you step. |
| 18 | BUILDER | Build platforms to reach pellets. Plan your construction carefully. |
| 19 | LADDER CHALLENGE | Ladders are the only way up. Some are hidden or appear only after actions. |
| 20 | HERETHEREEVERYWHERE | Teleporters move you around the screen. Map them out mentally. |
| 21 | A LADDER PLEASE | Limited ladders. Use them wisely and don't get stranded. |
| 22 | PYRIMID | Pyramid structure. Work from bottom to top, collecting as you go. |
| 23 | ROUND ABOUT | Circular layout. The level wraps around — use this to your advantage. |
| 24 | IN BIG TROUBLE | Many hazards. Patience and careful timing are essential. |
| 25 | JUNGLE | Dense environment with vines and hazards. Climb carefully. |
| 26 | THE ROOST | Enemies gather in one area. Draw them away before collecting pellets. |
| 27 | GRAND PUZZLE II | Complex puzzle. Multiple paths, some dead ends. Explore systematically. |

#### Original Set (Levels 28–45)

| # | Name | Tips |
|---|------|------|
| 28 | LOOK OUT BELOW | Hazards drop from above. Keep moving and watch the top of the screen. |
| 29 | JUMP AND RUN | Fast-paced level with minimal ladders. Jumping is the primary movement. |
| 30 | NOW YOU SEE IT... | Platforms appear and disappear. Memorise the pattern. |
| 31 | SREDDAL | Ladders in unusual configurations. Plan your climbing route. |
| 32 | A BIT OF ROPING.. | Rope-swinging level. Time your jumps between ropes. |
| 33 | FIGURITS REVENGE | Sequel to FIGURIT. Harder platforming puzzles. |
| 34 | WALLS | Walls block your path. Find openings and use jumps to get over them. |
| 35 | THE PIT | A deep pit with pellets along the walls. Descend and ascend carefully. |
| 36 | HELLSTONES | Hailstones with increased frequency and irregular patterns. |
| 37 | ZIG ZAG | Zigzag platform layout. Directional jumps are essential. |
| 38 | THE TREE | Tree-like structure with branches. Explore each branch for pellets. |
| 39 | FREEZE | Time-sensitive level. Some platforms freeze temporarily. |
| 40 | TARZAN | Vine-swinging level with long gaps. Build momentum on vines. |
| 41 | HURRICANE | Wind effects push you in directions. Compensate for the drift. |
| 42 | GOING DOWN? | Descent-focused. Many downward paths; some are one-way. |
| 43 | HATCHLINGS | Creatures hatch and chase you. Collect pellets before they multiply. |
| 44 | ROLL ME OVER | Rolling hazards. Time your movements between rolls. |
| 45 | GRAND PUZZLE III | The ultimate puzzle. Combines elements from earlier puzzle levels. |

### Multiplayer

Up to 4 players can play, alternating turns. Each player has independent lives and score. When a player loses a life, the next player gets their turn. The game continues until all players are out of lives or all levels are completed.

## Level Maps

The levels are compiled into the executable as external object files (`scr##d.obj` for data, `scr##t.obj` for task logic). The level layouts are not stored in a directly readable format — they are binary sprite/dot arrays rendered by the game's `GenDraw` procedure.

Each level screen is 320×168 pixels (the playable area, with a status bar at the bottom). The coordinate system has (0,0) at the top-left. The player sprite is 32×32 pixels.

### Level List (all 45, in play order)

| Level | Screen | Title | Bonus | Set |
|-------|--------|-------|-------|-----|
| 1 | SC27 | NOTHING TO IT | 1500 | Jumpman |
| 2 | SC02 | ROBOTS | 1500 | Jumpman |
| 3 | SC06 | INVASION | 0 | Jumpman |
| 4 | SC04 | JUMPING BLOCKS | 1500 | Jumpman |
| 5 | SC07 | GRAND PUZZLE I | 1500 | Jumpman |
| 6 | SC03 | BOMBS AWAY | 1500 | Jumpman |
| 7 | SC12 | DRAGON SLAYER | 0 | Jumpman |
| 8 | SC05 | VAMPIRE | 1500 | Jumpman |
| 9 | SC11 | HAILSTONES | 1500 | Jumpman |
| 10 | SC18 | FIGURIT | 1500 | Jumpman |
| 11 | SC23 | GUNFIGHTER | 0 | Jumpman |
| 12 | SC21 | FOLLOW THE LEADER | 1500 | Jumpman |
| 13 | SC01 | EASY DOES IT | 1500 | Jumpman Jr |
| 14 | SC41 | VINE MADNESS | 1500 | Jumpman Jr |
| 15 | SC43 | HOPPING HEIGHTS | 1500 | Jumpman Jr |
| 16 | SC28 | FIRE! FIRE! | 1500 | Jumpman Jr |
| 17 | SC10 | HOTFOOT | 1500 | Jumpman Jr |
| 18 | SC08 | BUILDER | 1500 | Jumpman Jr |
| 19 | SC17 | LADDER CHALLENGE | 1500 | Jumpman Jr |
| 20 | SC34 | HERETHEREEVERYWHERE | 1500 | Jumpman Jr |
| 21 | SC38 | A LADDER PLEASE | 1500 | Jumpman Jr |
| 22 | SC44 | PYRIMID | 1500 | Jumpman Jr |
| 23 | SC14 | ROUND ABOUT | 1500 | Jumpman Jr |
| 24 | SC39 | IN BIG TROUBLE | 1500 | Jumpman Jr |
| 25 | SC22 | JUNGLE | 1500 | Jumpman Jr |
| 26 | SC15 | THE ROOST | 1500 | Jumpman Jr |
| 27 | SC13 | GRAND PUZZLE II | 1500 | Jumpman Jr |
| 28 | SC09 | LOOK OUT BELOW | 1500 | Original |
| 29 | SC19 | JUMP AND RUN | 1500 | Original |
| 30 | SC24 | NOW YOU SEE IT... | 1500 | Original |
| 31 | SC29 | SREDDAL | 1500 | Original |
| 32 | SC37 | A BIT OF ROPING.. | 1500 | Original |
| 33 | SC31 | FIGURITS REVENGE | 1500 | Original |
| 34 | SC32 | WALLS | 1500 | Original |
| 35 | SC40 | THE PIT | 1500 | Original |
| 36 | SC30 | HELLSTONES | 1500 | Original |
| 37 | SC33 | ZIG ZAG | 1500 | Original |
| 38 | SC42 | THE TREE | 1500 | Original |
| 39 | SC20 | FREEZE | 1500 | Original |
| 40 | SC45 | TARZAN | 1500 | Original |
| 41 | SC36 | HURRICANE | 1500 | Original |
| 42 | SC25 | GOING DOWN? | 1500 | Original |
| 43 | SC35 | HATCHLINGS | 1500 | Original |
| 44 | SC16 | ROLL ME OVER | 1500 | Original |
| 45 | SC26 | GRAND PUZZLE III | 1500 | Original |

### Screen Layout

```
┌──────────────────────────────────────┐
│                                      │
│         PLAYABLE AREA                │
│         (320 × 168 pixels)           │
│                                      │
│                                      │
│                                      │
├──────────────────────────────────────┤
│  JUMPMEN = 07    LEVEL 01           │  ← Row 23 (y=184)
│  SCORE  0012500  PLAYER 1            │  ← Row 24 (y=192)
│  RUN SPEED 05    BONUS  001500       │  ← Row 24 (y=192)
└──────────────────────────────────────┘
```

- **JUMPMEN**: Remaining lives (2-digit display)
- **LEVEL**: Current level number (2-digit display)
- **RUN SPEED**: Current speed setting (2-digit display, 1–8)
- **PLAYER**: Current player number (1–4)
- **SCORE**: 7-digit score display
- **BONUS**: 7-digit remaining time bonus

### Movement Physics

- **Walking**: 4 pixels per tick horizontally (`x := x + 4*(right*2-1)`)
- **Jumping (directional)**: Uses `jp2` trajectory table — 24 steps of combined X/Y movement
- **Jumping (straight up)**: Uses `jp1` trajectory table — 21 steps of Y-only movement
- **Climbing**: 2 pixels per tick vertically on ladders
- **Falling**: 2 pixels per tick until landing
- **Screen bounds**: X must stay in range -5 to 309 (else `res := 0`, no movement)
- **Floor**: Y = `SCBOT` (8*21+4 = 172) is the bottom of the play area

## Using the Trainer

The trainer attaches to the DOSBox process and automatically locates the game's data segment — no manual value searching required.

### What the Trainer Can Do

- **Edit lives**: Set lives to any value (1–99)
- **Edit score**: Set score directly
- **Edit bonus**: Refill the time bonus to 1500
- **Edit speed**: Change game speed (1–8)
- **Edit level**: Jump to any level (1–45)
- **Enable trainer mode**: Toggle the built-in 21-lives mode without pressing TAB
- **Freeze lives**: Keep lives from decreasing
- **Freeze bonus**: Keep the time bonus from counting down
- **Max everything**: Set lives and bonus to maximum and enable trainer mode in one click

### Quick Start

1. Start Jumpman Lives! in DOSBox
2. Run the trainer and pick the DOSBox process
3. Click **Attach** — the trainer finds the game automatically
4. Use the fields and buttons on the **Live** tab to edit game state
