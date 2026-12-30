---
tags: [getting-started, how-to, testing]
aliases: [Sample, OrbitDemo, Check]
---

# Run the Sample

`samples/OrbitDemo` uses every part of the engine: groups orbiting groups, Blender towers, a tiled floor, dusk
lighting, picking, motion, a HUD with text and buttons, music and sound effects.

## On a desktop

Open `samples/OrbitDemo` in Godot 4.7.2 (.NET) and press play.

| Input | Does |
|---|---|
| hover and click a pawn | glows, then selected: a ring at its feet and the spotlight on it |
| Move / Attack / Wait | walk two tiles, hop at the other pawn, or spin; the bar locks while it plays |
| Space | pause the spinning and the camera's slow turn |
| Q / E, right-drag, wheel | turn, orbit and zoom the camera |
| M | mute the music |
| F10 / F11 | small window / full screen |
| F12 | screenshot next to the game |
| Escape | quit |

## Read the code

The demo is split by job, one class per file, in folders by meaning. Start at `OrbitScene.cs`: `Enter` builds the
parts, `Update` runs them in order, `Draw` paints the overlay.

| File | Does |
|---|---|
| `Main.cs` | the game's one Godot line: window, content folder, first scene |
| `OrbitScene.cs` | the scene: builds the parts, handles keys, decides what a click means |
| `World/` | `Scenery` (sun, tiled floor, Blender towers, torch pillars), `SpinningShapes` (a planet in the blue box's group, a ring and a moon in the planet's), `Pawns` (hover glow, the selection ring and the spotlight that follows it) |
| `Actions/` | `PawnAction` and its three kinds, `MoveAction`, `AttackAction`, `WaitAction`; `ActionRunner` runs one at a time and says when it is done. A new action is a new class, not a new `case` |
| `Hud/` | `ActionBar` (one button per action: layout, hover, drawing), `Hud` (the panel and the compass) and `SidePanel` (the side room's panel and its button, shown in a fed run) |
| `Camera/` | `CameraControls`: the orbit camera's drift, Q/E, wheel zoom, right-drag |
| `Audio/` | `DemoSounds` (loaded once) and `SoundCues`: a sound that plays later, like the hit landing after the hop |
| `Options/` | the command-line switches the checks use, one class per flag (`--capture`, `--frame`, `--drive`, `--record-audio`, `--art`, `--shading`, `--feed`, `--exit-code`, `--street`, `--moves`) |
| `Feeding/` | the run started with `--feed <folder>`: the demo plays itself through `Game.Driver` in a window of 1920 by 1080 that scales, with a side room of 320. `FedRun` takes over the input and plays its steps in order with a pause of 10 frames after each: Space, point at the blue pawn, a picture, click, point at `Attack`, a picture, click, point at the side room's button, a picture, Escape (which quits with the code given by `--exit-code`). `FedStage` says where a named pawn or button is; `PointAt`, `Click`, `TapKey` and `Shoot` are the steps. `scripts/feed-orbit.sh <folder> <log> [--card]` runs and checks it |
| `Characters/` | `ShadingScene`, started with `--shading <content folder>`: the turn-based game's Postman twice (front, and turned to three-quarter; one without gloves), held on the first moment of its standing clip; for each of `CharacterShading.All` it frames both figures, the face and the bare hand and saves a picture of each next to the `--capture` file, then quits. `scripts/shading-shot.sh <sheet.png> [--card]` runs it, checks the tones and lays the nine pictures out on one sheet; `--card` draws on the graphics card with Forward+ (take it first: `evil-gpu take game`). `EffectsScene`, started with `--effects <content folder>`: the Postman and the strongman under each of `BodyEffect.All`, then with `Effects.Clear()`; `scripts/effects-shot.sh <sheet.png> [--card]` runs and checks it |
| `Moves/` | a character carried by its clips, started with `--moves <character package with clips that travel> --capture <file.png>`: `MovesScene` plays every clip whose package gives it a travel, one after another from the same spot, and saves a picture of each half way; `Mover` moves the root along `Clips.Travel(Current, Moment)`, turned by the character's facing, and says how far the last frame was from the path's end. `scripts/moves-shot.sh <folder>` runs and checks it |
| `Street/` | a night street walked in third person and its map on M, started with `--street <character package with a walk clip> --capture <file.png>`, made only of the engine's pieces: `StreetScene` (the street, the hero, the camera behind, the label held over a sign), `Walker` (W and S walk at the speed the package gives the feet, `Clips.Speed = -1` for a step back, A and D turn), `ChaseCamera` (4.4 behind, 2.3 up, eased with `Smoothing.Toward`), `NightAir` (`Fog.Between`), `SignLabel` (`WorldToScreen`, `CanSee`, held inside the screen); `Scenery/` (`NightStreet`: roadway, walks, `HouseRow` and `HouseFront` with lit windows, `ElevatedRailway`, `StreetLamps`, `StreetDoor`; `GroundPicture`: a pool of light lying on the ground in an `Order`; `SignBoard`: `Material.GlowingPicture` with `BothSides`); `Map/` (`MapScene` pushed over the street on M and popped on M, `MapPlace` with its eight-sided `Prism`, `MapPlaces` in rows, `MapPath`, `MapCity`; the place under the pointer found with `Pick` and `SelfOrAncestor<MapPlace>()`); `Walk/` (`StreetWalk`: the run fed from code across both scenes: W held 80 frames, a picture, M, the pointer onto a place, a picture, M, a picture). `scripts/street-shot.sh <folder> [--software|--card]` runs and checks it |
| `Art/` | `ArtScene`, started with `--art`: one panel per kind of overlay drawing (pictures, frames, smooth and hard edges, lines, styled text, fading a group), with the pictures from `content/ui/` (made by `make_ui.py`) |

## On the server

```bash
./scripts/check.sh
```

| Step | Passes when |
|---|---|
| code style | `scripts/style-check.py` finds no `var`, no initializer block, no target-typed `new()` (code and doc examples) |
| build | everything builds with warnings as errors and explicit types enforced |
| pure tests | Core and Mathematics, without Godot |
| Godot tests | every wrapper against real Godot nodes, headless; no Godot leaks at exit |
| Godot drawing tests | the tests that read Godot's picture (an outline's reach, a faded outlined word), with the Compatibility renderer under xvfb; no errors or leaks |
| the same on Forward+ | the drawing tests once more with the renderer a game uses, on the processor (software Vulkan; `scripts/drawing-forward.sh`): some faults of Godot show only there. Without software Vulkan the step says it is skipped |
| import | Godot imports the demo's models, textures, fonts and sounds |
| frame 90 | the demo renders under xvfb, `documents/screenshots/orbit.png` is saved, no leaks |
| the overlay's art | `--art` renders the art scene, `documents/screenshots/overlay-art.png` is saved, no errors or leaks; `scripts/edge-check.py` counts blended pixels where three hard (0.4.6) and three smooth (0.4.8) shapes cross a row, and fails if a smooth one has fewer than two; it also fails on any off-colour pixel where parts of one colour meet (two halves on an upright line, two triangles on a slant), hard or smooth; `scripts/text-fade-check.py` fails if the outlined `12` at 0.5 is not the plain `12` at 0.5 inside its letters, or if its outline or the `Halo`'s has a brighter spot |
| character shading | when an unpainted Postman package is there (`MyGameFrameWork-data/plain-people/characters`, a link to the packages as the character project exports them; `EVIL_SHADING_CONTENT` names another content folder with `characters/postman`; the game's own Postman is painted, so his face has no two tones to count): `--shading` runs all five shadings, no errors or leaks; `scripts/shading-check.py` counts the face's pixels in the package's skin tones and line colour (within 3 of 255): `Flat` has the lit tone and hardly any shade tone or line, `Two tones` both tones and no line, `Two tones and outline` both tones and the line. Without the package the step says it is skipped |
| effects over a character | when the turn-based game's Postman and strongman are there (`EVIL_EFFECTS_CONTENT` names another content folder): `--effects` lays each of the seven effects over both, one picture each; `scripts/effects-check.py` fails when an effect changes less than 2 % of the picture, when two look alike, or when one pixel differs from the first picture after `Effects.Clear()`; no errors or leaks. Without the packages the step says it is skipped |
| clips that carry a character | when a character package with a travel is there (`EVIL_MOVES_PACKAGE`, by default the turn-based game's exported Angus): `--moves` plays each clip that travels, every one logged with how far it carried the character and how far its last frame was from the path's end (at most a twentieth of the way), a picture of each half way; no errors or leaks. Without the package the step says it is skipped |
| the street and its map | when a character package with a walk clip is there (`EVIL_WALK_PACKAGE`, by default the turn-based game's exported Postman): `--street` walks the night street and opens the map, every step logged (the walk's metres a loop and speed, the sign's place, the map's build time, the place under the pointer, back on the street where the hero stood), three pictures 1920 by 1080; `scripts/street-check.py` finds the sign's own red glowing round its middle, the paper label over it, and the place under the pointer lit beside one of its row; no errors or leaks. Without the package the step says it is skipped |
| driven run | real X11 keys and mouse: pause, find a pawn, select it, zoom, resize to 1024x640, Move, Attack, mute; every step logged; the recorded game audio is not silent; no leaks |
| fed run | the demo plays itself from code (`--feed`): every step logged, the start arguments read from `Game.Arguments`, exit code 3 from `--exit-code 3`, three pictures 1920 wide, and `scripts/hover-check.py` finds the hover blue on `Attack` and on the side room's button where the game drew them, and not on `Attack` once the pointer left; `documents/screenshots/orbit-fed.png` is saved; no errors or leaks |

Open the screenshots after a green run. A green run with a wrong picture is not done.

![[r10-audio.png]]
