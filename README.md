Coses que ha comentat el professor a tenir en compte:
Recomana fer una build almenys setmanal.
Això és perquè hi ha bugs que a l'editor no es veuen o no es donen i en canvi al fer la build sí que es donen.

L'entrega és exactament igual, però s'haurà d'afegir la documentació que conta molt i també la build per Windows.

El professor ha comentat que el joc tot i que ser sobre rails, valorarà molt bé que hi hagi "curves" (potser girs que facin canviar el sentit en 90 graus).
---

## Step 1: playable core (generated with Claude)

### How to open
Open the project in **Unity 6000.5.0f1**, then open `Assets/Scenes/Menu.unity` and press Play.
The build list is **Menu → Game → Credits** (`SampleScene` stays in the project but is disabled in the build).

### Controls
| Input | Action |
|---|---|
| W A S D | Move the ship inside the rail area |
| Mouse | Aim (green reticle) |
| Left click (hold) | Lasers |
| Right click | Bomb (explodes at the reticle, also clears enemy shots) |
| Space, or Q / E | Barrel roll (short invulnerability) |
| Esc | Pause (Resume / Main Menu) |
| 0 / 1 / 2 / 3 | Jump to start / checkpoint 1 / checkpoint 2 / boss |
| F1 | Toggle invincibility (debug, handy for the demo video) |

### How the code is organised
- `Assets/Scripts/StarfoxVJ/Logic/`: plain C# rules with no MonoBehaviours, so they can be unit tested:
  `ShipStats` (shield, lives, bombs, laser level), `CheckpointTracker`, `RailPath` (straights + 90° curves),
  `BarrelRoll`, `Health`, `LevelLayout` (rail shape, speed, checkpoints, debug key distances).
- `Assets/Scripts/StarfoxVJ/Runtime/`: the game. Each scene only holds one `Bootstrap` object; it keeps
  the asset references (ship model, material, skybox, music, asteroids) and builds the screen from code.
  `GameManager` runs the Game scene, `LevelBuilder` lays out the level from a fixed seed (always the same),
  `PlayerShip`, `ShipCamera`, `Turret`, `Boss`, `Hud`, `MenuScreen`, `CreditsScreen`, `Sfx`.
- Art is placeholder: coloured primitives plus the existing ship/asteroid models. To swap art, assign
  assets on the `Bootstrap` object or edit the builders in `GameAssets` / `LevelBuilder`.
- Sound effects are synthesised in code (`Sfx.cs`); replace any clip with an imported one later.
- Game title and author names for the menu/credits are in `GameInfo.cs`.

### Tests
Window → General → **Test Runner**:
- **EditMode**: 27 unit tests for the logic classes.
- **PlayMode**: loads Menu, Credits and Game, checks the rail moves, the 0–3 jump keys work, and that
  the game runs for a few seconds with no errors.

## Step 2: level content

- **Level**: about 7.6 km of rail with seven curves, roughly 4.5 minutes of flight plus the boss fight.
  Three zones with their own colours (green city, desert canyon, industrial base), one per checkpoint section.
  The level script lives in `Logic/LevelEvents.cs`: a repeating "beat" of encounters, chasers at fixed
  points, and a laser upgrade after each checkpoint (upgrades are lost when you die). Always the same layout.
- **Enemies** (three behaviours):
  - `Turret`: ground cannon that aims and fires leading shots while it is in front of you.
  - `Fighter`: squadrons of five in V formation that fly down the rail at you, weaving and shooting.
  - `Chaser`: an ace that overtakes you from behind, strafes in front of you firing bursts, and escapes after 14 s.
  - `Boss` at the end (from step 1).
- **Pickups** (dropped by enemies, and supply rings also float in the lane):
  - Supply Ring: +30 shield. Laser upgrade: single → twin → hyper. Bomb: +1 bomb.
- **Obstacles to dodge**: `SlidingWall` (a tall wall sliding across the lane), `SpinningBar` (a beam rotating
  around the rail), plus static towers (fly around) and low blocks (fly over).
- **HUD**: hit counter (enemies destroyed), also shown on the Game Over / Mission Complete panels.
- **Tests**: 38 EditMode tests (level length, enemy/pickup/obstacle coverage, no hazards at checkpoints,
  determinism…) and a new PlayMode test that checks enemies, obstacles and pickups appear in the game.
