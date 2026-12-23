# Lucky Sevens - Unity Slot Machine

A playable three-reel slot machine built in Unity from the supplied art pack, for the
Unity Slot Game take-home assignment.

## Game Overview

Three reels, three visible symbols per reel, one centre payline. The player picks a bet
(10, 50 or 100 credits), pulls the lever and wins when all three reels land on the same
symbol on the centre line. Each symbol pays a different multiplier of the bet, so three
sevens is the jackpot and three bars is the smallest win.

The machine is built as a proper slot rather than a random-image generator: every reel is
a fixed 60-stop strip. A spin picks a uniform stop index per reel with a cryptographically
seeded RNG, and the visible symbols are read off the strip around that index. The
probabilities in the paytable below therefore match what the reels actually do.

- Starting balance: 1000 credits. If the balance runs out the machine tops it up, so a
  reviewer can keep playing.
- Free spins are played automatically after the bell bonus triggers.

## Controls

| Action | Input |
| --- | --- |
| Spin | Click the lever, or press Space / Enter |
| Change bet | Left and right arrow buttons, or the Left / Right arrow keys |
| Exit | X button, or Escape (asks for confirmation) |
| Mute | M |

## Paytable

| Symbol | Stops per reel | Chance per reel | Payout (x bet) | RTP contribution |
| --- | --- | --- | --- | --- |
| Seven (jackpot) | 8 of 60 | 13.33% | 60x | 14.22% |
| Bell (free spins) | 10 of 60 | 16.67% | 25x | 11.57% |
| Cherry | 18 of 60 | 30.00% | 10x | 27.00% |
| Bar | 24 of 60 | 40.00% | 6x | 38.40% |
| **Centre line total** | | | | **91.20%** |

Three bells on the payline also awards 3 free spins, which lifts the measured return to
about **93.1%**. Both numbers are reproducible: the editor menu
`Slot Machine > Print Paytable and RTP` prints the table and runs a 200,000-spin Monte
Carlo against the real game model.

## Instructions to Run the WebGL Build

### In the Unity editor

1. Add this folder to Unity Hub and open it. It targets Unity 6 LTS (6000.0.64f1);
   any newer 6.x opens it with an upgrade prompt, and 2022.3 LTS works too (accept the
   package version prompt).
2. Open `Assets/Scenes/SlotMachine.unity`.
3. Press Play.

### The WebGL build

The build output lives in `Build/WebGL`. Open `Build/WebGL/index.html` through a local
web server (browsers block WebGL from `file://`):

```
python3 -m http.server 8000 --directory Build/WebGL
```

then open <http://localhost:8000>.

To rebuild it, use the menu `Slot Machine > Build WebGL`, or from a terminal:

```
Unity -batchmode -quit -projectPath . \
  -executeMethod SlotMachine.EditorTools.SlotGameTools.BuildWebGLFromCommandLine
```

WebGL compression is disabled in the build settings on purpose, so the folder works on any
plain static server without custom headers.

## Bonus Features

- **Jackpot celebration.** Three sevens triggers a fanfare, a cabinet shake and a dedicated
  jackpot popup instead of the normal win dialog.
- **Free spins.** Three bells awards 3 free spins at the current bet. They play themselves,
  and they can retrigger.
- **Pull lever.** The lever is the spin button and plays a two-frame pull animation, with a
  small rebound on the cabinet so the pull has weight.
- **Reel feel.** Each reel spins four full turns on a speed curve that ramps up, coasts and
  decelerates, then settles with a damped wobble. Reels stop one after another rather than
  together, and each stop plays a click.
- **Paytable on the cabinet.** The blank bottom panel of the supplied cabinet carries the
  payout line and the free-spin rule, so the player never has to guess what pays.
- **Win presentation.** Winning symbols on the payline are tinted and pulse, the win amount
  counts into the readout and a popup shows the symbol and multiplier.
- **Synthesised audio.** The asset pack had no sound, so the six effects (lever, reel loop,
  reel stop, win, jackpot, click) are generated WAV files committed under
  `Assets/Resources/Sounds`.

## Thought Process and Approach

**Rules first, presentation second.** Everything that decides an outcome lives in
`Assets/Scripts/Core` and has no reference to UnityEngine: the paytable, the reel strips,
the RNG, the wallet, the payline evaluator and the game model. `SlotMachineScreen` turns a
`SpinResult` into animation, sound and text. A spin is fully resolved before the first reel
moves, so no animation can change what the player is paid.

**A real reel model, not a weighted dice roll.** Each reel is a 60-stop circular strip whose
symbol counts are the paytable probabilities. The RNG only picks a stop index. This is how
physical machines work, it makes the RTP maths exact rather than approximate, and it means
the strip can be inspected and reasoned about.

**Fair randomness.** `CryptoRandomSource` seeds `System.Random` from the OS cryptographic
generator and logs the seed, so sessions never repeat and a session can be reproduced for
debugging. `SeededRandomSource` exists for the Monte Carlo report.

**Art-driven layout.** The cabinet, windows and lever positions are the art's own pixel
coordinates (816x624), scaled by one factor, so the layout matches the design document.
Sprites are created at runtime from the PNGs rather than referenced through the importer,
which keeps the project free of GUID references to art files.

**Code-driven animation.** Reel motion, popups and highlights are coroutines with explicit
easing curves (`Assets/Scripts/Animation`). There are no animation clips or tweening
packages, so the motion is all reviewable in one place.

**Defensive boot.** The scene holds a `GameRoot` with `GameBootstrap`, but the component also
boots itself through `RuntimeInitializeOnLoadMethod` if the scene reference is ever lost, so
an empty scene still runs the game.

## Project Structure

```
Assets/
  Scenes/SlotMachine.unity      Scene: camera + GameRoot
  Scripts/
    GameBootstrap.cs            Entry point: canvas, event system, wiring
    Core/                       Rules: paytable, strips, RNG, wallet, model
    Reels/ReelView.cs           One reel: masked window + scrolling strip
    Presentation/               Screen, cabinet, HUD, dialogs, sprites, fonts
    Animation/                  Easing, tween coroutines, coroutine host
    Audio/AudioManager.cs       One-shot and looping audio sources
    Editor/SlotGameTools.cs     WebGL build menu, RTP report
  Resources/
    Art/                        Supplied art, cropped and renamed
    Sounds/                     Generated WAV effects
    Fonts/                      DejaVu Sans Bold (see Docs/FONT-LICENSE.txt)
  Prefabs/ Animations/ UI/      See the README in each folder
  Sounds/                       See the README: audio is loaded from Resources/Sounds
Build/WebGL/                    WebGL build output
Docs/                           Notes and font licence
```

## Notes and Limitations

- The committed build in `Build/WebGL` was produced by the Unity editor (Unity 6 LTS with
  WebGL Build Support). The build script and menu item are included so it can be rebuilt, but
  a build is not reproducible without an activated editor.
- The provided art had no sound effects, so the audio is synthesised rather than sourced.
- The UI is built in code instead of prefabs and scenes, which keeps the layout in one
  reviewable file (`SlotMachineScreen`, `CabinetView`, `HudView`) and avoids merge conflicts
  on scene assets. `Assets/Prefabs` and `Assets/Animations` explain this in place.
