# Jackpot — Slot Machine (Unity)

A playable 3-reel slot machine built for the Unity slot-machine assignment:
win by matching the same symbol on all three reels, with staggered spinning
reels, anticipation, a win popup, procedural sound effects, and adjustable bets.

## How to play

- **Pull the lever** — click the lever ball on the right of the machine, or press **Space**.
- **Change bet** — click the ◀ ▶ buttons (top-right) to cycle the bet: **10 → 50 → 100**.
- **Win** — all three reels stop on the same symbol. Payout = bet × symbol multiplier:

  | Symbol   | Multiplier |
  |----------|------------|
  | Cherry   | ×5         |
  | Bell     | ×10        |
  | Bar      | ×20        |
  | Seven    | ×50        |

- You start with **1000 coins**. If your balance can't cover the bet, it's automatically reset to 1000.
- If the first two reels match, the third reel spins longer (anticipation).
- On a win, a popup shows the payout and auto-hides after 2.5s (or click ✕ to close).

## Features (vs assignment requirements)

- ✅ **Winning logic** — all 3 reels equal pays out (`SlotMachineController`).
- ✅ **Smooth reel animation** — staggered left-to-right stops, decelerating symbol cycle, landed-symbol "pop", win pulse; lever pull animation.
- ✅ **Clean symbol display** — symbols normalized to equal display height (BAR included), aligned to the payline in every reel window.
- ✅ **Randomized outcomes** — one independent uniform `Random.Range` pick per reel at spin start; reels stop exactly on the picked targets.
- ✅ **Payouts** — defined per-symbol multipliers (`SlotSymbol.GetPayoutMultiplier`).
- ✅ **Bonus feature** — win popup with celebration pulse + procedural sound effects.

## Technical notes

- **Engine:** Unity 6000.6, Universal Render Pipeline (2D), New Input System only.
- **Scene:** `Assets/Scenes/Main.unity` — orthographic camera (size 5), world-space sprites sorted by Sorting Layers (`Background → Machine → Reels → Symbols → Foreground`, all Z = 0), Canvas UI (Screen Space – Overlay) for HUD/buttons/popup.
- **Sound:** generated in code (`SlotMachineSounds`) — lever click, reel-stop thock, win arpeggio via `AudioClip.Create`; no audio files required.
- **Code:** 8 scripts in `Assets/Scripts/`, namespace `SlotMachine`, event-driven (`OnBalanceChanged`, `OnSpinResult`, `OnOutOfFunds`, `Reel.OnStopped`), null-guards with clear Console errors if scene wiring is missing.

| Script | Responsibility |
|---|---|
| `SlotSymbol.cs` | Symbol enum (Cherry/Bell/Bar/Seven) + payout multipliers |
| `SlotMachineController.cs` | Balance/bet, RNG outcomes, staggered spins, anticipation, win evaluation |
| `Reel.cs` | One reel: decelerating spin cycle, stop pop, win pulse, height normalization |
| `LeverHandle.cs` | Lever click (mouse hit-test) / Space pull via New Input System (`Physics2D.OverlapPoint`) |
| `BetSelector.cs` | Cycles bet 10/50/100 (blocked mid-spin), mirrors bet text |
| `SlotMachineUI.cs` | Balance/bet/message HUD text, result-colored messages |
| `WinPopup.cs` | Win popup: scale-in animation, auto-hide, ✕ close target |
| `SlotMachineSounds.cs` | Procedural click/thock/win sounds |

## Project structure

```
Assets/
  Scenes/Main.unity        Gameplay scene
  Scripts/                 All game code (8 scripts above)
  Slot Machine/            Provided art assets (machine, symbols, buttons, popup, background)
  Prefabs/ Materials/ Sprites/ UI/   Reserved by convention (currently empty)
```

Unused provided assets (kept for reference): `Yes_No_Btn.png`, `slot_machine_Middle_box.png`,
`slot-machine1.png` (duplicate of `slot-machine4.png`), and the reference frame `4tXlXs.gif`
(Unity does not animate GIFs; game art was rebuilt from the PNGs).

## Running

Open the project in Unity 6000.6+, open `Assets/Scenes/Main.unity`, press Play.

## Thought process

- **RNG first:** outcomes are decided up front — one uniform `Random.Range` per reel in
  `SlotMachineController.TrySpin` (no fixed seed anywhere) — then each reel animates to its
  predetermined target. Animation can never change the result, and all four symbols are
  equally likely (expected win rate 1/16 per spin at uniform odds).
- **Event-driven UI:** the controller owns game state and fires events
  (`OnBalanceChanged`, `OnSpinResult`, `OnOutOfFunds`); HUD, popup, and sounds only
  subscribe. Components validate their serialized references in `Awake` and log a clear
  error instead of throwing `NullReferenceException` when miswired.
- **Sorting over Z:** all sprites sit at Z = 0; depth is expressed with Sorting Layers
  (`Background → Machine → Reels → Symbols → Foreground`) so draw order is deterministic
  regardless of hierarchy order.
- **Procedural audio:** no audio assets were provided, so clicks/thocks/jingles are
  synthesized with `AudioClip.Create` — zero repository bloat, tunable in code.
- **Reel spin tradeoff:** an early continuous sliding-strip version was reverted because
  symbols visibly popped outside the reel windows (no masking in the cabinet art). The
  shipped tick-cycle spin (decelerating 0.05s→0.30s) keeps symbols inside the windows at
  every frame, with stop-pop, win pulse, and anticipation providing the feel instead.
- **Input:** New Input System only (`Mouse.current` hit-test via `Physics2D.OverlapPoint`,
  `Keyboard.current` Space). Legacy `UnityEngine.Input` throws in this project
  configuration and is not used anywhere.

## WebGL build

A non-development WebGL build is included in `Build/WebGL/` (built with Unity
6000.6.0f1, compression **Disabled** — plain `.wasm`/`.data` files, so it runs
on any static host without Brotli/Gzip server headers).

Serve it over HTTP (opening `index.html` via `file://` won't work):

```bash
cd Build/WebGL
python3 -m http.server 8000
# then open http://localhost:8000/
```

Rebuild: open the project in Unity 6000.6.0f1, set
**Player Settings → WebGL → Publishing Settings → Compression Format: Disabled**,
then **File → Build Settings → WebGL → Build** with output `Build/WebGL/`.
