# Mortal Kombat Trilogy — Strategy & Reference Guide

> **There is a newer guide.** [docs/MortalKombatTrilogy.md](../../docs/MortalKombatTrilogy.md) is this repository's current player's guide for the game.
> Where the two disagree, trust that one. This older guide is kept for reference.

*Midway Games / Point of View / Avalanche Software, 1996–1997 (GOG Windows release `MKTRILW.EXE`)*

## 1. Combat Fundamentals & Meters

- **Health Bar (`0..166` = `0x00..0xA6`)**: Every fighter — including bosses — starts each round with 166 health units. Standard punches deal 7–11 units, uppercuts deal 38–43 units (~23–26%), and multi-hit chain combos scale down per consecutive strike to prevent 100% non-infinite strings.
- **Run / Turbo Stamina (`0..48` = `0x00..0x30`)**: Holding **Run (RN)** while pressing Forward dashes toward the opponent at the cost of Turbo stamina. Jabbing with Low Punch (`LP`) while canceling recovery with taps of Run (**Run Jabs**) locks opponents in blockstun and builds the Aggressor bar rapidly.
- **Aggressor Meter (`0..204` = `0x00..0xCC`)**: Unique to *Mortal Kombat Trilogy*, the **"AGGRESSOR"** bar at the bottom of the screen fills whenever a fighter lands or blocks attacks (twice as fast when blocking). When it reaches `204` (`0xCC`), the fighter flashes with a motion trail, gaining increased movement speed and ~25% bonus attack damage until the meter drains.

---

## 2. Secret Characters & Boss Selection

### 2.1 Classic MK1 / MK2 Fighters (IDs 33–36)

On the Character Select screen, highlight one of the four fighters below, hold **Select** (or the mapped Select/Back key), and press any attack button to flip the portrait to its classic iteration:

| Base Portrait | Classic Transformation | Fighter ID | Key Moves |
|---|---|---:|---|
| **Kano (MK3)** (`#0`) | **Classic Kano (MK1)** | `36` | Knife Throw (`Hold BL, B, F`), Cannonball (`Hold LK 3s`), Heart Rip (`B, D, F + LP`) |
| **Jax (MK3)** (`#2`) | **Classic Jax (MK2)** | `34` | Energy Wave (`F, D, B + HK`), Gotcha Grab (`F, F + LP`), Arm Rip (`BL, BL, BL, BL + LP`) |
| **Kung Lao (MK3)** (`#9`) | **Classic Kung Lao (MK2)** | `33` | Torpedo (`B, B, F`), Hat Throw (`B, F + LP`), Hat Decapitation (`Hold LP, B, F`) |
| **Raiden (MK2)** (`#28`) | **Classic Raiden (MK1)** | `35` | Lightning (`D, F + LP`), Torpedo (`B, B, F`), Head Explosion (`F, B, B, B + HP`) |

### 2.2 Chameleon (`ID 27`)

- **How to Play**: Highlight **any male ninja** (Classic Sub-Zero, Scorpion, Noob Saibot, Human Smoke, Reptile, Rain, or Ermac), then hold **Back + High Punch + Low Punch + Block + Run** until the match begins.
- **How He Works**: Chameleon cycles through all seven male ninja palettes every few seconds. Check his health-bar name or tint color to know which moveset is currently active:
  - **Yellow** = Scorpion · **Blue** = Classic Sub-Zero · **Green** = Reptile · **Red** = Ermac · **Grey** = Human Smoke · **Purple** = Rain · **Black** = Noob Saibot.

### 2.3 Bosses (`IDs 24, 25, 30, 32`)

In the trainer, you can select **Motaro (`24`)**, **Shao Kahn (`25`)**, **Kintaro (`30`)**, or **Goro (`32`)** directly from the Player 1 or Player 2 Character dropdown (`DGROUP:0x24248` / `0x243C0`), and toggle **Normal Boss Damage (`DGROUP:0x24744`)** when fighting against them so projectiles hit Motaro and bosses take full damage.

---

## 3. 1-Button Fatalities (`DGROUP:0x24718`)

When **1-Button Fatalities** is enabled (via the Secret Konfigure menu or the trainer's checkbox), pressing a single button during *"Finish Him / Her!"* performs the corresponding finisher regardless of distance:

| Button | Finisher Triggered |
|---|---|
| **High Punch (`HP`)** | **Fatality 1** |
| **Low Punch (`LP`)** | **Fatality 2** |
| **Run (`RN`)** | **Brutality** |
| **High Kick (`HK`)** | **Animality** *(requires Mercy on Round 3 normally, bypassed by 1-Button cheat)* |
| **Low Kick (`LK`)** | **Babality** |
| **Block (`BL`)** | **Friendship** |

---

## 4. Shao Kahn's Lost Treasures (`12 Monoliths`)

After beating a Destiny Tower (Novice, Warrior, Master, or 8-Player Tournament), choose one of the 12 symbols on Shao Kahn's Lost Treasures screen (Novice unlocks slots 1–5, Warrior 1–8, Master 1–10, and 8-Player Tournament all 12):

| Slot | Icon | Reward |
|---:|---|---|
| **1** | Dragon | **Tournament Outcome** — Character's arcade ending biography |
| **2** | MK | **Galaga Mini-Game** — 2D space-invader shooter |
| **3** | Yin-Yang | **Secret Fight: Ermac** |
| **4** | `3` | **Secret Fight: Noob Saibot** |
| **5** | Question `?` | **Random Prize** |
| **6** | Lightning | **Fatality Demonstration 1** |
| **7** | Goro | **Secret Fight: Classic Sub-Zero & Classic Smoke** |
| **8** | Raiden | **Mega Endurance Match** |
| **9** | Shao Kahn | **Fatality Demonstration 2** |
| **10** | Skull | **Past Mortal Kombat II Champions** |
| **11** | Pit | **Supreme Demonstration** — Shows every Fatality, Animality, Friendship, and Babality in sequence |
| **12** | Trophy | **Ultra Endurance Match** — Fight Chameleon and secret bosses back-to-back |
