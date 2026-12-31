---
tags: [loop, plan]
aliases: [Loop, Rounds]
---

# Godot SDK loop

Owner, 2026-11-08: "we gonna be full 3D ... implement these things ourselves cleanly, well split class libs,
folders like 00_x ... use Godot as our 3D engine and the other things they support we build the wrapper for ...
camera, light, 3D object, screen". Then: "implement this into well structured code, loop every 30 min".

**Goal:** Evil Engine becomes a clean C# SDK over Godot 4.7.2. Games talk only to our API (System.Numerics and
our own types); Godot types stay inside the SDK. Mathematics and Core stay free of Godot.

**Every round:** take the next unchecked round, build it, `scripts/check.sh` green, look at the screenshots
(saved in `documents/screenshots/`, linked from the round's log line), land it (commit, merge into main, push),
tick the box and add one log line. Test only what the round touched plus one driven run. Owner rules: no code
comments, values-only builder calls, packages vetted, .NET 10, short commits without trailers.

## Layout target

```
src/00_Core/Evil.Engine.Core                no dependencies: GameTime, Color, small shared types
src/01_Mathematics/Evil.Engine.Mathematics  no dependencies: 2D + 3D math, transform stacks, polygons, rays
src/02_Platform/Evil.Engine.Platform        the Godot glue: conversions, node helpers (only internal to the SDK)
src/03_World/Evil.Engine.World              WorldObject (3D groups), shapes (Box, Sphere, Floor), models, materials
src/04_Cameras/Evil.Engine.Cameras          Camera, orbit camera for a turn-based view
src/05_Lighting/Evil.Engine.Lighting        Sun, lamps, spotlights, sky and ambient
src/06_Input/Evil.Engine.Input              keyboard, mouse, picking objects under the mouse
src/07_Screen/Evil.Engine.Screen            window, capture, 2D overlay (our Group() canvas) and text
src/08_Motion/Evil.Engine.Motion            tweens queued per object (added in R9)
src/09_Audio/Evil.Engine.Audio              sounds, music, volume groups (added in R10)
src/10_Characters/Evil.Engine.Characters    characters made in Blender: clothing, clips, colours and pictures (added in R25)
src/99_Engine/Evil.Engine                   GameBuilder, GameHost, GameContext, scenes (the composition root, always last)
samples/OrbitDemo                           Godot project: the orbit demo in 3D
tests/Evil.Engine.Tests                     pure tests (Core, Mathematics)
tests/Evil.Engine.GodotTests                tests that run inside Godot against real nodes
```

## Rounds

- [x] **R0 spike**: Godot 4.7.2 .NET on the server (`/mnt/hdd/tools/godot-4.7.2`, intake clean, SHA-512 ok),
  packages vetted (Godot.NET.Sdk, GodotSharp, Godot.SourceGenerators, GodotSharpEditor 4.7.2). A node class in a
  separate library gets `_Ready`, `_Process` and `_Input` inside Godot; 3D renders under xvfb (llvmpipe,
  compatibility renderer); viewport capture works; .NET 10 target works.
- [x] **R1 skeleton**: tag the OpenTK engine `v0.1.0`, remove its runtime, numbered layout, Core + Mathematics +
  Platform + World (WorldObject group, Box, Sphere, Plane) + Camera (basic) + Lighting (Sun) + Engine (builder,
  host, scenes with their own world); OrbitDemo renders through our API; check.sh runs Godot under xvfb.
- [x] **R2 Godot tests**: `tests/Evil.Engine.GodotTests` runs `[Test]` methods inside Godot and exits with a code;
  WorldObject and scene worlds covered; check.sh runs both suites.
- [x] **R3 World deep**: 3D math in Mathematics (Transform3D, Ray, Bounds, Quaternion helpers, LookAt), WorldObject
  `ToWorld/ToLocal`, more shapes (Cylinder, Capsule, Torus?), materials (colour, roughness, metal, texture),
  `Destroy`, names and finding.
- [x] **R4 Camera**: perspective and orthographic, field of view, near/far, `LookAt`, `OrbitCamera` (turn, tilt,
  zoom, pan, smooth) for a tactics view; screen point to world ray.
- [x] **R5 Lighting**: Sun with shadows, Lamp (point), Spotlight, Environment (sky colour, ambient, fog, glow),
  light presets.
- [x] **R6 Input**: event-based keyboard and mouse (taps never lost, same API as the 2D engine), mouse picking
  of WorldObjects through the camera ray.
- [x] **R7 Screen**: window settings applied (title, size, fullscreen, VSync), `CaptureFrame`, `CaptureAndExit`,
  2D overlay with our `Group()` canvas and text (Godot fonts), screen size changes.
- [x] **R8 Models**: textures on materials (moved here from R3, one place for file loading), load `.glb` / `.gltf` from Content at runtime, a Blender-made test model through the Blender
  MCP, model parts as WorldObjects.
- [x] **R9 Motion**: tweens for moves and turns (move to a tile over time, ease curves), pure timing in Core,
  applied each frame; waiting for a move to finish (turn-based).
- [x] **R10 Audio**: sounds and music wrappers (one-shot, loop, volume groups).
- [x] **R11 Docs and pack**: documents/ rewritten for the Godot SDK, Decisions updated, `0.2.0` packed.
- [ ] **R12 On the PC**: build and run OrbitDemo on the owner's Windows PC through the Windows lab (**ask the
  owner first**, standing rule). Waits for the owner; the loop skips it.

## Second loop: structure, readability, usability

Owner, 2026-11-08 after R11: "loop on improving the code structure and readability, also usability for people to
code with", and "do some math validators and tests to be sure you're right". Every 1 minute (session cron), one round at a time, same gate (`scripts/check.sh`, screenshots, land the
work). Readability is through names, small methods and files, never comments (house rule). Public API changes are
allowed (0.3.0) but each one gets a test and a line in Decisions.

- [x] **R13 Fresh eyes**: one agent that never saw the code writes a small turn-based game (tiled board, two teams,
  click a unit, click a tile to walk there, Space ends the turn, a HUD line) with only `documents/` and the packed
  `Evil.Engine` 0.2.0. Every place it got stuck, guessed or wished for something goes into
  `documents/Usability.md` as a numbered finding with severity; the rounds below fix them, worst first.
- [x] **R14 The sample reads like a guide**: OrbitScene (426 lines, `Update` 91 and `Enter` 85) split by concern
  (board, pawns, action bar, camera controls, sound) so a reader follows it top-down; no method over ~30 lines.
- [x] **R15 Math proven**: owner, 22:43: "also do some math validators and tests to be sure you're right". A seeded
  random property checker in `tests/Shared` (no new packages; a failure prints the seed and the input), properties
  for every type in Core and Mathematics (round trips, inverses, invariants), brute-force validators for the
  geometry (ray hits against marching, triangulation against area and point sampling), cross-checks of the 3D maths
  against Godot's own Basis, Quaternion, Transform3D and AABB inside the Godot suite, and input validators: maths
  entry points reject NaN, infinity and impossible values with a message that says what to do.
Owner, 23:20, what clean code means here: "more like C#, less like JavaScript style coding, aka object oriented,
and preferably no duplicate code; a file needs meaning, not just code here or there, and folders need meaning".
Measured before R16 in `src/`: 45 lambdas, 49 LINQ calls, 12 tuple types, 14 static classes, 4 files with several
types, and repeated code in Keyboard/Mouse, ContentLibrary's loaders, GodotKeys' table, the shapes and the tests.

- [x] **R16 Clean-code rules and checks**: the owner's rules in CLAUDE.md and an Architecture note; a duplicate
  detector (`scripts/duplicate-check.py`, exact and same-shape-with-other-names) and JS-style rules in the style
  check (lambda logic, LINQ chains, tuples as data, `switch` on strings, `Func`/`Action` parameters, several types in
  one file). check.sh runs them as a ratchet: a committed baseline per file, a count may only go down, the rounds
  below bring it to zero.
- [x] **R17 Folders and files with meaning**: one type per file in every library, folders by meaning inside each
  (World: Objects, Shapes, Materials, Models; Input: Keyboard and Mouse, Picking; Screen: Window, Canvas, Capture;
  Motion: Tweens), namespaces unchanged so games do not break.
- [x] **R18 No duplicate code in the engine**: one button-state class for Keyboard and Mouse, one loader per
  content kind behind one base class in ContentLibrary, the Godot key table derived instead of typed out, the shapes'
  checks shared, MusicTrack's repeats folded. Each with its tests still green.
- [x] **R19 Object-oriented engine**: lambdas, LINQ chains and tuples in `src/` replaced by named methods and named
  types, long methods (GodotKeys.Build, MotionPlayer.Update, GameMain._Process, InputFeed, GameBuilder.Build) cut
  into named steps; static classes only where they are pure maths like `System.Math`.
- [x] **R20 Object-oriented sample and tests**: the demo's actions become classes (`MoveAction`, `AttackAction`,
  `WaitAction` : `PawnAction`) instead of a `switch` on strings; property tests become classes with named case
  records that the runner finds by itself; shared test setup (camera, stage) in one place; test folders by meaning.
- [x] **R21 An API that guides**: R13's findings: an engine line when the game starts, `Ancestor` that can include
  the object itself, a `Grid` type (cells, cell to world, neighbours, paths) proven with property tests, error
  messages that say what to do. Each change with a test.
- [x] **R22 A new game in one command**: `dotnet new evil-game` template package in the feed that writes the Make a
  Game files plus the code style checks (`.editorconfig`, `EnforceCodeStyleInBuild`); make-a-game-check builds from it.
- [x] **R23 Fresh eyes again**: a new agent, same task as R13; compare (stuck N times before, M now) and fix what is
  left.
- [x] **R24 Docs and pack 0.3.0**: API notes and Decisions for every change, `0.3.0` packed, make-a-game-check on the
  feed and checking the new start line.

## Log

- 2026-11-08 17:05 R0: spike in the session scratchpad; library-node callbacks, input and capture proven.
- 2026-11-08 17:15 R1: numbered libraries 00-05, 07, 08 over Godot; `Main : GameMain` drives scenes that own a world
  and a camera; OrbitDemo (3 nested groups, sun, shadows) renders through our API; check.sh green (27 pure tests,
  Godot frame). Open: no ambient light yet (dark sides, R5). ![[r1-orbit.png]]
- 2026-11-08 17:40 R2: `tests/Evil.Engine.GodotTests` (Godot project, headless) runs 26 tests inside Godot:
  WorldObject groups (3 levels, parent scale, LookAt), shapes, camera, sun, scene worlds (hide, overlay, pop frees,
  switch), builder; exit code 1 on a planted failure; shared runner in `tests/Shared`; check.sh runs both suites
  (27 + 26 green); the demo frame is unchanged from R1. ![[r1-orbit.png]]
- 2026-11-08 18:05 R3: 3D math without Godot (Pose, Rotations, Bounds3, Ray3) cross-checked against Godot;
  WorldObject Orientation, Pose, WorldPose, Forward/Right/Up, ToWorld/ToLocal, Destroy, Find, Descendants,
  LookAt in a turned parent; Material (shareable, Matte/Shiny/Metal/Glowing); Cylinder, Cone, Capsule, Torus.
  Found and fixed: a throwing Capsule/Torus leaked its Godot node; check.sh now fails on Godot leaks. 33 pure +
  37 Godot tests green. Textures moved to R8. ![[r3-world.png]]
- 2026-11-08 18:30 R4: Camera projection (perspective, orthographic), ScreenToRay, PointOnGround, WorldToScreen,
  CanSee; OrbitCamera (turn, tilt, zoom, pan, smooth glide, Snap) with an `OrbitLimits` settings record after a
  test showed `{ Pitch = 0, MinPitch = 0 }` depended on property order; pure `Orbit` and `Smoothing` maths. The demo
  circles with the orbit camera and a glowing ring marks where the screen middle hits the floor (it lands at
  640,358 of 1280x720). 36 pure + 45 Godot tests green. ![[r4-cameras.png]]
- 2026-11-08 19:00 R5: Light base (colour, intensity, shadows); Sun presets (Noon, Golden, Moonlight) and
  ShadowDistance; Lamp (range, falloff, Warm/Cool); Spotlight (direction, range, angle, softness); Atmosphere
  (clear/solid/gradient background, ambient incl. from sky, fog, glow, tone mapping, exposure; Studio, Daylight,
  Dusk, Night) per scene through its camera, default ambient so dark sides are gone. The leak check caught a real
  one: `new SpotLight3D { SpotAngle = Checked(angle) }` builds the light before the check runs. Dusk preset toned
  down after the first shot washed colours out. 36 pure + 53 Godot tests green. ![[r5-lighting.png]]
- 2026-11-08 19:30 R6: library 06_Input: Keyboard and Mouse fed from Godot events (taps inside a frame kept,
  repeats ignored, let go on focus loss), our `Key` list mapped to Godot physical keys (every key exactly once),
  `Picker`/`Scene.Pick` with exact local-space hits (turned box, real sphere), `Pickable`, hidden skipped,
  `WorldObject.Tag` and `Ancestor<T>()`. Demo is interactive (Space, Q/E, wheel, right-drag, hover glow, click
  select, F12). check.sh now drives it with real X11 input: the mouse sweep found both pawns, the click selected
  pawn-red, three wheel steps zoomed 13 to 8. 36 pure + 63 Godot tests green. ![[r6-input.png]]
- 2026-11-08 20:00 R7: 2D overlay: `Canvas` (groups, rects, lines, circles, triangles, polygons, text at a point,
  centred in a box, wrapping paragraphs, measuring) drawn over the 3D world through Godot's CanvasItem, scenes
  get `Draw(Canvas)`; `Game.Display` (title, full screen, VSync, resize). Found: resizing through `DisplayServer`
  shrank the X window but Godot never reported it (ScreenSize stuck at 1280x720 four seconds later); now the root
  `Window` node is driven and the game sees 1024x640 next frame. Demo HUD: info panel, compass (rotated group with
  text), Move/Attack/Wait bar with UI clicks before 3D picks. Driven check now also resizes and clicks Attack.
  Full screen cannot be shown under xvfb (no window manager). llvmpipe runs the lit demo at about 8 fps.
  36 pure + 71 Godot tests green. ![[r7-screen.png]]
- 2026-11-08 20:30 R8: `Game.Content` (Model, Texture, Font) from a content folder (`GameBuilder.Content`, default
  `res://`): Godot-imported resources when imported, straight from the file otherwise; textures and fonts loaded
  once; missing files name where they looked. `MeshObject` base for shapes and `ModelPart`s, so model parts pick
  and paint; `Model.Parts/Part/Paint`; `Material.Texture/TextureScale`; `canvas.Font` (reset per scene and frame).
  Demo: tiled floor, two Blender towers (made with the Blender 5.2.3 CLI from a committed script rather than the
  MCP, so it can be rebuilt), outpost flag repainted, Lato title. check.sh imports the demo first. Test slips caught
  on the way (array compare, drawing outside `_draw`, unfreed test nodes). 36 pure + 78 Godot tests green.
  ![[r8-models.png]]
- 2026-11-08 21:00 R9: easing curves in Core (10 curves, pure tests); new library `08_Motion` (engine moved to
  `09_Engine` so the numbers still only point down): `Game.Motion` with MoveTo, Hop, MoveAlong (faces each step),
  Face, TurnTo, Spin, ScaleTo, ColorTo, Wait, Value; one queue per object, leftover time carried over, starting
  values read when a motion's turn comes; `Tween.IsDone/Progress/Finished` (awaitable), Stop, Complete, Speed;
  destroyed targets dropped. Demo actions now act: Move walks two tiles, Attack hops in and knocks the enemy back,
  Wait spins; the bar locks while a pawn is busy. Driven check clicks Move, waits for `arrived:`, clicks Attack,
  waits for `done: attack`. 38 pure + 89 Godot tests green (motion tests passed on the first run).
  ![[r9-motion.png]]
- 2026-11-08 21:30 style pass (owner): explicit types instead of `var` everywhere (559 rewritten by `dotnet format`,
  the build now fails on `var` via IDE0008); objects built with their constructor and then statements, no
  initializer blocks and no target-typed `new()` (150 rewritten; `scripts/style-check.py` runs first in check.sh and
  was proven to catch a planted block). Rules in CLAUDE.md. All suites green afterwards (38 + 89, driven run).
- 2026-11-08 22:00 R10: library `09_Audio` (engine moved to `99_Engine`, so it stays last whatever comes next):
  `Game.Audio` with Play, PlayAt (follows a world object), PlayMusic with crossfade and loop, StopMusic, StopAll,
  volume groups as Godot buses (Music, Effects, Ambience) with SetVolume/Mute/MasterVolume, StartRecording and
  SaveRecording; `Game.Content.Sound` (.wav, .ogg). Demo: music, button click, hop from the attacker, hit from the
  enemy, M mutes. Proof without speakers: the driven run records the final mix, 22.7 s at level 0.044, and
  check.sh fails on silence. Found: music and its playback leaked at quit in 4 of 6 runs (audio thread race); the
  engine now stops all audio and quits 3 frames later (6 of 6 clean), window close goes the same way, and
  check.sh fails if any demo run leaks. 38 pure + 95 Godot tests green. ![[r10-audio.png]]
- 2026-11-08 22:13 R11: documents/ rewritten for 0.2.0: Home, README, Getting Started ([[Make a Game]], [[Run the Sample]]),
  Architecture (start and quit order, the check table), every API note's examples in the code style (style-check now
  reads C# blocks in Markdown too), [[From MyGameFrameWork]] as three versions with the original calls mapped, Decisions
  25-40. `pack.sh` packs all 11 libraries. A new game made only from the Make a Game note, restored from the packed
  feed, found two bugs: Godot could not load a packaged game (no Evil DLLs next to it; the `Evil.Engine` package now
  ships `build/Evil.Engine.props` to copy them) and `Daylight()` turned the green floor turquoise (hue 149° to 175°;
  Godot ignores ambient energy for sky light, so `AmbientStrength` from the sky is now the sky's share and Daylight
  takes 0.1, floor 159°). That run is now `scripts/make-a-game-check.sh`. 38 pure + 96 Godot tests green, driven run
  green, Dusk sample unchanged. ![[make-a-game.png]]
- 2026-11-08 23:42 R14: OrbitScene split by job into 9 small classes (Scenery, SpinningShapes, Pawns, ActionBar,
  PawnActions, CameraControls, Hud, DemoSounds); the scene went from 426 to 164 lines, `Update` from 91 to 21, the
  longest method in the sample is now 30 lines (HandleKeys, one key per block). Named constants instead of bare
  numbers for speeds and button layout; the attack reads as HopAtAndBack + KnockBack. Found on the way: F12 only
  worked in the scripted run although README and Run the Sample promise a screenshot; now F12 saves
  `orbit-<time>.png` next to the game on a desktop (tested: 1280x720 saved, exit 0), git ignores them. Run the
  Sample has a file-by-file reading guide. Behaviour unchanged: every driven-run line seen, 38 + 96 tests green,
  audio 24.5 s at 0.043. ![[orbit-driven.png]]
- 2026-11-08 23:47 R13: a Sonnet agent that never saw the code built an 8x8 turn-based board game (two teams, select,
  animated path walk, Space ends the turn, HUD, Escape) from only the docs and the packed 0.2.0: it works, every
  bullet met, 5 builds, no blocker, nothing read from the source. 13 findings in [[Usability]] (3 major, 9 minor):
  fixed now the docs-only ones (screenshot calls in Screen, driving a game on the server in Testing, the usings as
  a code block with `System.Collections.Generic`, the script path, deriving from WorldObject, Torus, MoveAlong's
  path, Unshaded for exact colours, the tile-under-the-mouse recipe, an honest style note); the API and tooling
  ones went into R17 and R19. Found while checking: `Ancestor<T>()` skips the object itself. Make a Game check
  green on the edited note. ![[r13-fresh-eyes.png]]
- 2026-11-08 23:59 R15: math proven three ways. Our own seeded property checker (`tests/Shared/Property.cs` + `Gen.cs`,
  300 cases per rule, the seed and count changeable): 41 rules over Core and Mathematics (easing ends, clamps,
  order and mirror symmetry; hex round trips; angles; smoothing the same at any frame rate; rects; the transform
  stack; polygons, triangles, centroids; turns against a hand-written Rodrigues; Euler order; LookAlong; poses,
  matrices and composition; orbits), brute force for rays (walking in 1 cm steps) and polygons (sampled points),
  and 8 cross-checks against Godot's own maths. Validators refuse NaN, infinity and impossible values at every
  entry point with a message that says what to do; world objects name themselves. Found and fixed: (1) a ray
  grazing a small far sphere missed it (float cancellation; now the gap at the closest point; regression test
  fails on the old code), (2) any object scaled to zero made every click throw "Matrix determinant is zero"
  (picking now skips it; the test fails without the fix), (3) my own star property was wrong (a 3-point star with
  fat arms is convex: the engine was right). Stress: 41 rules x 20,000 cases x 5 seeds = 4.1 million inputs and
  the Godot checks at 3,000 x 2 seeds, all green. Tests 38 -> 82 pure, 96 -> 104 Godot; check.sh green, driven run
  unchanged. ![[orbit-driven.png]]
- 2026-11-09 00:06 R16: the owner's clean-code rules in CLAUDE.md and [[Clean Code]]; `scripts/clean-code-check.py` counts per
  file anonymous functions, LINQ, tuples as data, switches on strings or numbers, Func/Action, extra types per file
  and duplicated code (exact 5 lines, or 8 lines of the same shape with other names; enum lists skipped). It tests
  itself on 25 planted cases first (two of its own false alarms found that way: `MathF.Max` as LINQ, a record's
  parameters as a tuple) and runs in check.sh as a ratchet: baseline 291, a planted lambda fails the check. Found:
  the style check only read files git already tracked, so R15's new tests slipped a target-typed `new (...)` in;
  both checks now read new files too, and the test's int switch over a tuple array became a `TransformStep`
  record hierarchy (Move, Turn, Scale). 285 left, 125 in `src/`. check.sh green.
- 2026-11-09 00:09 R17: every engine file holds one type, named after it, and the bigger libraries have folders by meaning
  (Mathematics 2D/3D; World Objects/Shapes/Materials/Models; Lighting Lights/Atmosphere; Input Keyboard/Mouse/Picking;
  Screen Window/Canvas/Overlay/Capture; Motion Tweens; Engine Hosting/Content/Scenes). Split: ObjectTweens.cs (8
  tweens), Background.cs (4 records), GameOptions.cs (2), SceneStack's nested change types. Moved with `git mv` so
  history follows; namespaces unchanged, so no game breaks; unused usings left by the split removed (15, by
  `dotnet format` with IDE0005 on for that run). Found on the way: my splitter deleted `Background` when a part had
  the source's own name (caught by the build, restored from git, splitter fixed); and the clean-code ratchet keyed
  files by path, so every moved file looked new: it now keys by project and file name (self-tested). Types per file
  in `src/`: 13 -> 0; clean code 285 -> 272 (112 in `src/`). check.sh green, tests and driven run unchanged.
- 2026-11-09 00:20 R18: no duplicate code left in `src/`. Keyboard and Mouse use one `ButtonStates<T>`; the Godot key table
  is derived from the names (two rules, five exceptions; a one-time test checked it equal to all 93 old pairs
  before the table went); content loading is one `ContentLoader` base with a loader per kind and wav/ogg as
  `SoundFormat` classes instead of a string switch, and runtime glTF files are packed into a cached `PackedScene`
  (a new test loads a model, deletes the file, loads again: two separate copies from one parse); Cylinder and Cone
  share `RoundShape`; every shape keeps one typed mesh field instead of a cast per accessor; MusicTrack's fade end
  calls Release instead of repeating it; Ray3 indexes `Vector3` instead of switching on the axis number. New tests:
  renamed keys, the two copies, and a property test that replays random button scripts against a history-based
  spec (5,000 cases green; a planted ReleaseAll bug fails it on case 1). The checker now also catches string arms
  in switch expressions and skips declarations and tables in its same-shape mode, each with self-test cases.
  Clean code 272 -> 177, `src/` 112 -> 31. 82 + 107 tests, check.sh and driven run green. ![[orbit.png]]
- 2026-11-09 00:29 R19: the engine has no clean-code findings left (`src/` 31 -> 0). MotionPlayer routes to a `TweenQueue`
  per object and `LooseTweens` (both a `TweenGroup`, after the ratchet caught the two sharing code) instead of
  lambdas over dictionaries; Model.Part loops; MusicTrack owns its player and replays through a named method;
  the triangulator is an `EarClipper` object with a `Corner` record instead of static functions passing three
  lists; Ray3's box test narrows an `Interval` per axis instead of a tuple swap; InputFeed is an object that owns
  the keyboard and mouse; the game loop, the mouse feed and GameBuilder.Build are named steps. Proof the
  refactors changed nothing: the old triangulator and ray-box code ran next to the new on 50,000 random inputs
  each with identical output (then removed), 3 new seeds x 20,000 property cases green, and two behaviour drifts
  I made were caught in review and undone (the clock summed floats; a null content root would have thrown the
  wrong error). The checker learned `ToList`/`Concat`, stopped reading `Type? Name =>` as a lambda, and got a
  long-method rule (over 30 lines; 4 left in the sample and tests). 82 + 107 tests, check.sh and the driven run
  green. ![[orbit-driven.png]]
- 2026-11-09 00:33 R20 part a (the sample): zero clean-code findings in the demo (13 -> 0). The Move/Attack/Wait `switch`
  on strings became `PawnAction` classes run by an `ActionRunner`; the hit that lands after the hop is a
  `SoundCue`; the command-line switch became one class per flag; LINQ and lambdas became loops; the 36-line key
  handler became game keys and window keys; files sit in World/, Actions/, Hud/, Camera/, Audio/, Options/ with
  their Godot `.uid` files. The driven run clicked Move and Attack through the new classes (arrived, hit sound,
  done). Run the Sample's reading guide follows the folders. R20 stays open for the tests (parts b to d).
- 2026-11-09 00:40 R20 parts b and c (the pure tests): every test is a `TestCase`; a `[Test]` method runs as a `MethodTest`,
  and a property is a class `Property<TCase>` with `Generate` and `Verify` that the runner finds by itself, instead
  of `Property.ForAll` with two lambdas and a tuple. The 39 pure properties became classes with named case records,
  in folders by meaning (Core/EaseCurves, Core/Colors, Mathematics/Angles, Bounds, GoalSmoothing, Orbits, Polygons,
  Poses, Rays, Rectangles, Transforms, Turns, Validators); folder names avoid engine type names because a namespace
  `Rotations` would hide the `Rotations` class next to it. A `Triangulation` helper object replaces three loose
  helper functions; the validator tests name every refused call (`RayFromBrokenOrigin`, `WrapNaN`, ...). The runner
  itself is an object and lost its LINQ. Proof: 83 tests green (the validators now four tests), 2 more seeds at
  20,000 cases green, a planted failing property printed FAIL with its seed and value and exit code 1. Clean code
  154 -> 87. Godot tests (part d) still use `Property.ForAll`, which goes when they move.
- 2026-11-09 00:47 R20 part d (the Godot tests and the rest): **zero clean-code findings in the whole repository** (291 at
  the start of R16). 41 `Check.Throws(() => ...)` became named local functions (`ZoomToNothing`, `ReadADestroyedHand`);
  the six Godot maths cross-checks and the button-history check are property classes with named probes; five
  copied camera setups became `stage.AddCamera` and `Stage.ScreenMiddle`; nested helper types got their own files
  (`RecordingTarget` with `DrawnText` records, `SkyScene`, `ProbeScene`, one `EmptyScene` instead of two); the scene
  stack tests share a `MapAndBattle` fixture; the 33-line music test became three tests; the motion and screen
  tests lost their tuple setups; the static `Property.ForAll` is gone; the Godot suite sits in folders by library.
  The checkers now skip files deleted but not yet unstaged (they crashed on one). One named allowance: the
  `Action` that `Check.Throws` takes. 83 + 109 tests green, check.sh and the driven run green. R20 done.
- 2026-11-09 00:56 R21: the API guides. A `Grid` in Mathematics (cells on the ground, `CellAt`, `CenterOf`, 4- or
  8-way `Neighbours`, shortest `Path` around blocked cells in the shape `MoveAlong` wants, `Reachable` for move
  range), proven by 5 properties (20,000 cases x 2 seeds), a brute-force distance table built by repeated
  relaxation, and Godot's `AStarGrid2D` agreeing on step counts over 3,000 boards; planted bugs (ignoring walls,
  no diagonals) fail them on case 1 to 3. `SelfOrAncestor<T>()` finds the clicked object or its group (the demo's
  hand loop is gone). The engine prints one start line (`Evil Engine 0.2.0: "Evil Engine orbit demo" 1280x720, first
  scene OrbitScene, content res://content`) and check.sh fails without it. Ten error messages now say what to do
  next (Destroy and IsDestroyed, using canvas.Group(), World.Add, Push a scene or Game.Exit, ...) and the tests check
  that advice. Usability findings 3 and 10 and the Ancestor note fixed. The ratchet caught my own new findings
  (a renamed `RandomGrids.Create` that read as LINQ `Any`, a 35-line oracle method) and one false alarm it now
  understands (`where T : X =>`). 91 + 112 tests, check.sh and the driven run green.
- 2026-11-09 01:07 R22: `dotnet new evil-game -n Skirmish --title "Tile Skirmish"` makes a game: project file, Main.cs, MapScene.cs,
  usings, Godot project, nuget.config, `.gitignore`, and the code style in the build (`.editorconfig` refuses `var`;
  a visible `CodeStyle.targets` refuses `new()` and initializer blocks, naming the file and what to write instead,
  because the compiler has no rule for those two). `Evil.Engine.Templates` packs with the engine; pack.sh refuses a
  template that asks for another engine version. make-a-game-check now builds from the template (private template
  and package folders), plants `var`, `new()` and an initializer block and needs each to fail, needs the start
  line, and still checks floor, title, Escape and leaks: green on a trial feed. Make a Game shows the template's
  files and check.sh fails when they drift (a planted change was caught). Found: the template engine treats MSBuild
  `Condition` attributes as its own and stripped one, so every new game failed its style check; the file is
  copy-only now. pack.sh died silently on an `ls` exit code under pipefail; fixed. ![[make-a-game.png]]
- 2026-11-09 01:23 R23: a new Sonnet agent, the same task as R13, a trial pack of `main` (old packages cleared from the
  NuGet cache, the earlier findings hidden). It used `dotnet new evil-game`, `Grid.Path`, `CellAt` with
  `PointOnGround` and `SelfOrAncestor<Unit>()` "without friction"; every bullet met. R13: 13 findings, 3 major, about
  100 lines of hand-made board code. R23: 10 findings, 0 major, the board 69 lines with paths from `Grid`. All 10
  fixed: `System` in the template's usings (and `System.Linq` out); a new [[Scenes]] note (life of a scene,
  `GameContext`, helper classes, logging); the truth about `Unshaded` and tone mapping; material ownership and camera
  defaults written down; a recipe for screen positions in scripted runs; the clean-code rules for games and the
  30-line limit; the start line printed before the first scene; `CodeStyle.targets` as a small task that lists every
  problem with file and line in one build (EVIL001, EVIL002, next to the compiler's IDE0008: the Make a Game check
  plants all three in one file and needs each at its line); `Camera.Frame(bounds, pitch, yaw)` and `Grid.Bounds`,
  proven by a Godot property test that every corner of 2,000 random boxes is in view (a planted too-close camera
  fails on case 1). 92 + 113 tests, check.sh, the driven run and make-a-game-check green. ![[r23-fresh-eyes.png]]
- 2026-11-09 01:27 R24: **Evil Engine 0.3.0 released.** Version and template bumped together; a [[Changes]] note for game
  authors (new: the template, `Grid`, `Camera.Frame`, `SelfOrAncestor`, `RoundShape`, the start line, the
  [[Scenes]] note; changed: refused NaN and impossible values, the skew and zero-scale refusals, the zero-scale pick
  and small-sphere fixes, models parsed once, errors that say what to do; unchanged: every namespace and public type);
  Home, README, the history note and the registry updated. check.sh green at 0.3.0 (92 + 113 tests, the driven run,
  zero clean-code findings). Packed 12 packages from main b65b868 into the feed; make-a-game-check on the real feed
  green (dotnet new, the three planted style problems at their lines, `Evil Engine 0.3.0` start line, green floor,
  title, Escape, no leaks). The template is installed on the server (`dotnet new evil-game` works now). Tags
  `v0.2.0` (574e6cc) and `v0.3.0` (b65b868) pushed. ![[make-a-game.png]]

The second loop is done: R13 to R24 all ticked. Left: R12 (the owner's PC, waits for the owner's OK).

## After the loops

- 2026-11-19 R25: **Characters made in Blender (0.4.0).** The owner: the 3D models go into the turn-based game;
  "Blender is designer and code is the using", different clothing files are fine, the animation and the rig are
  built in Blender. New library `10_Characters` ([[Characters]]): `Game.Content.Character(folder)` reads a package
  (a `character.json` written by the export step, a body file with rig and clips, one file per clothing piece,
  pictures) and gives a `CharacterModel` that wears pieces and outfits on its own rig, plays its clips and shows
  the faces they name. What Godot lacks is ours: the toon shader (two tones picked by one light, rim, inside
  colour, two painted layers), the outline pass, binding clothing by bone name, skin patches hidden under
  clothing, and `KeyLight`, a light for characters only. Found on the way: the outline's one-pixel floor blew up
  to metres inside shadow maps and shaded whole characters, so the outline now leaves shadow maps alone. 11 new
  Godot tests on a small character built in code (124 in all); zero style and clean-code findings.
  ![[r25-characters.png]]
- 2026-11-19 R26: **No shading for now (0.4.1).** The owner, while R25 was being finished: "Don't add any shading,
  just load model, shading is for later." The toon shader, the outline pass and `KeyLight` are out; a character is
  drawn in the plain colours and pictures of its package, the same on all three renderers (compared side by side).
  Packages, clothing, clips, faces and `Wash` are as in 0.4.0. 123 Godot tests. The shading is at tag `v0.4.0`.
  ![[r25-characters.png]]
- 2026-11-19 R27: **Only what Blender made (0.4.2).** The owner on the picture above: "the strong man, for example,
  is grayed out for no reason. I just want the original models we made in Blender load in, that's all. Not any
  extra effects." The grey was `Wash`, shown off on him. `Wash` is out of the API, the shader and the tests; nothing
  in code changes a character's colours now. Measured on the new picture: the leotard is `#BF3438` on screen and
  `#BE3438` in Blender's own picture, the skin `#F9E4D4` in both. 122 Godot tests. ![[r27-characters.png]]
- 2026-11-19 R28: **A clip must be as long as its description says (0.4.3).** The owner, with the game on the PC:
  "continue on the animations loading part". Adding a second clip to two packages showed that every clip of every
  package was two keys long, 0.03 s, under descriptions of 1.4 to 8 s: the export made each strip one frame long.
  The engine had loaded them without a word, and a pose change through the quarter-second cross-fade had passed
  for an animation. `CharacterClips` now refuses a clip whose length in the body file is not the described one,
  naming both. The export is fixed and its own check measures the same. The gate's leak check then caught that a
  refused character left its nodes behind: a refused character or clothing piece now frees what it had loaded,
  and a failed `Wear` leaves the character as it was. 124 Godot tests.
- 2026-11-19 R29: **A picture that scales with its window (0.4.4).** The owner, with the game maximised on the PC:
  "it broke ui position". The game's screen is laid out for 1280 by 720; in a bigger window the 3D world grew and
  the plates, the panel and the command ring stayed where they were. `WindowSettings.ScalesWithWindow` keeps the
  size a game was made for and scales the finished picture to the window, with bars at the sides for another
  shape. Off by default, so the demo and its resize check are as before. 125 Godot tests.
- 2026-11-19 R30: **Smoothing, and room for a side panel (0.4.5).** The owner: "it feels a bit pixelated ... can we
  improve that and make different settings for that", and a debug menu "on the right side" that "shifts the view
  to the left so that the screen is still correct". `Game.Graphics` has three settings (`Edges`, `Picture`,
  `RenderScale`); the picture above the table in [[Screen]] shows nine combinations on small figures.
  `Display.SideRoom` widens the picture's canvas and shifts each scene's lens, so a game's screen keeps its size
  and its positions while a panel stands beside it. Godot's own click ray ignores a shifted lens (a test showed a
  click 27 units off), so the camera works the ray out itself then. 128 Godot tests. ![[r30-smoothing.png]]
- 2026-11-19 R31: **A clip from a moment, and a clip held still (0.4.6).** In the turn-based game four heroes from
  one package breathed and blinked in step, and a fallen fighter swayed where it lay. `Clips.Play(name, from)`
  starts a clip some seconds in; `Clips.Hold(name, at)` shows one moment and stays there. 129 Godot tests.
- 2026-11-28 R32: **Art on the overlay (0.4.7).** The turn-based game's owner wants its screens to have art and
  style, not flat shapes; three art directions are drawn and all three need the same from the engine, which drew
  only flat shapes and text, with stair-stepped circles. The canvas draws pictures (`DrawTexture`, whole or a part,
  tint, opacity) and frames whose corners keep their size (`DrawFrame`, stretched or repeated); filled circles,
  triangles and polygons get a soft edge one screen pixel wide that stays one pixel in scaled groups (Godot's own
  smoothing blurred a scaled icon, measured); lines through many points and dashed lines; a `TextStyle` with
  spacing, outline, bold and slant; sharp text in scaled groups; `TextFits`; `Fade` for a group; 2D multisampling as
  `Graphics.OverlayEdges` (not on the Compatibility renderer); pictures through their mipmaps. Found on the way:
  Godot's nine-patch left a line at every repeat once the picture had mipmaps, so the engine cuts frames itself.
  `OrbitDemo --art` draws all of it in every check, and `scripts/edge-check.py` counts the blended pixels on the
  smooth shapes. Left out: clipping, blend modes, shaders, gradients, and a true group opacity (each needs a second
  canvas). 98 pure and 153 Godot tests. ![[overlay-art.png]]
- 2026-11-28 R33: **Parts that meet without a line (0.4.8).** The review of 0.4.7 found that every smooth shape faded
  to half on its own outline, so two parts of one colour that meet (two triangles making a square, the turn-based
  game's sword blade, guard and grip) left a thin line of the background between them. Each shape is now solid up
  to its outline and its band lies one screen pixel outside it. The band is worked out per side on the screen, so
  it is one pixel on every side in a group that scales one way more than the other (an oval from `Scale(6f, 1f)`
  had a band 2.45 px across and 0.41 px down), and a circle counts its sides by its longest axis. A frame that would
  need more than 16,384 parts and a dashed line of more than 4,096 dashes now throw instead of freezing the game
  for a second. `TextFits` counts the outline and no longer asks for the font's line gap. The art scene has a
  fourth pair (a shield in two halves, one half in two triangles) and `edge-check.py` fails on any off-colour pixel
  where the parts meet; run on the 0.4.7 band it fails, on the new one it passes. Not fixable this way: a shape of
  another colour laid edge on edge over a shape still lets up to a quarter of the lower colour show along that
  line (documented in [[Screen]] with the remedy). 100 pure and 157 Godot tests. ![[overlay-art.png]]
- 2026-11-28 R34: **Shading as a choice (0.4.9).** The owner: "now apply shading and add under debug shadings that
  light might grow but add fitting shading". The fitting shading is the one the characters were designed with in
  Blender: two tones per surface picked by one clear light, and a dark line. `Game.Characters.Shading` takes
  `CharacterShading.Flat` (the default, the look of 0.4.2 to 0.4.8), `TwoTones` or `TwoTonesAndOutline`, in the
  order of `CharacterShading.All`, for every character at once; each character follows on its next frame, mid-clip,
  dressed or held still, and back to `Flat` leaves no node, line or layer behind. The shader, the line and the key
  light of 0.4.0 are back, with four changes found on the way: Blender's renders put the light at the camera's upper
  left, so the key light now turns with the camera (`KeyLight` as the camera sees it, `AsDesigned` at first); in
  0.4.0 a scene's `Sun` also lifted the tones, so scene lights now leave the character layer to the key light (a
  test scene first showed the cull mask does not stop a shadow on the ground); the line opened at hard edges (192
  split corners on the cap, 290 on the satchel), so it goes out along the average normal, kept in the tangent;
  and Godot's default shadow bias lost most of the cap peak's shadow on Forward+ while Compatibility showed it, so
  the bias is smaller and the edge hard while shaded. Measured on Forward+: every tone of the Postman's face, coat,
  scarf, cap and line is the package's colour exactly (Mobile within 2, Compatibility within 3). Found, not
  fixed: the package's cap peak throws a shadow that Blender's does not (the export joins it into a casting part),
  and painted pictures are paler on Compatibility in every shading. `OrbitDemo --shading` and
  `scripts/shading-shot.sh` show the Postman in all three; check.sh checks the tones. 100 pure and 169 Godot
  tests. ![[r34-shading.png]]
- 2026-11-28 R35: **The ground keeps its soft shadows (0.4.10).** The review of 0.4.9 found that shaded characters
  turned every directional light's shadow hard, so the turn-based game's grey platform, which starts in the shaded
  look, showed its figures' shadows as steps of about 8 screen pixels. The key light now keeps its own edge clean (blur
  0.1, bias raised tenfold: Godot scales the bias with the blur, a blur of zero striped the coat with acne, and too
  much bias lost the satchel flap's small shadow) and the scene's lights keep the game's soft filter. The ground was
  still softer than under `Flat`: Godot splits one directional shadow map side by side between the lights that throw
  shadows, so the `Sun` had half the width. While characters are shaded the map is now twice the game's size (back
  under `Flat` and when the content closes). Measured on the demo, ground pixels more than 5 of 255 off `Flat`: 2,365
  in 0.4.9, 3,115 with the blur alone, 1,238 now, all on the soft edge (the doubled map is twice as fine one way, so
  not pixel for pixel). Also: the key light's docs and error said "z into the picture"; it is negative z, and a test
  checks that the designed light lights a face turned to the camera. The packages were exported again the same day
  with the peaks and brims in parts that throw no shadow, so the shade over the eyes is gone; `shading-check.py`
  wants 6,000 shade pixels on the face instead of 10,000 (Flat has 1,762), because the 10,000 counted that shadow.
  100 pure and 171 Godot tests. ![[r35-shading.png]]
- 2026-11-28 R36: **Pictures on the floor, mirrored paper, letters on their foot (0.4.11).** For the turn-based
  game's screen art (its `doc/art/ui/build.md`, "fix the feet part"). `Material.ClearParts` leaves a texture's clear
  parts out, so the chalk ring lies on the floor in the scene and the legs standing on it hide the part behind them
  (it was drawn over the feet on the overlay). From the gang's turn the rings faded to a faint line, because one level
  of the smaller copies is chosen by the steepest direction; the texture of every `Material` (shapes and model parts
  painted with one) is now filtered anisotropically and the ring keeps its speckled line. `FrameFill.Mirror` turns every second copy of a repeated part over: the game's page
  picture has soft blotches and repeated it showed a checkerboard of seams on a large page; mirrored, neighbours meet
  where they match. Godot turns a region over when its rectangle has a negative width and draws it from the
  rectangle's position on (a negative source width draws nothing; tried on Compatibility). `Canvas.Ascent` says how
  far letters reach above their foot, so the game sets lines on the foot its drawings give. 100 pure and 174 Godot
  tests.
- 2026-11-29 R37: **The text outline reaches as far as it says (0.4.12).** For the turn-based game's floating numbers
  (its `doc/art/ui/build.md` section 5.5: "a Page outline 3 wide"). `TextStyle.Outline` promised the pixels the
  outline reaches round each letter, but Godot's outline size is a stroke that reaches a quarter of it, and the engine
  gave it twice the reach: the art frame's `Outline: 3f` showed 1.5 pixels, the game's numbers 2 of 4.5. Godot now
  gets four times the reach; the art frame's `Outlined` measures 3 pixels. Its words are twice as thick as before, and
  the see-through `Halo` shows where two letters' outlines overlap (each letter's outline is drawn on its own).
  100 pure and 174 Godot tests.
- 2026-11-29 R38: **Outlined text fades as one (0.4.13).** The review of 0.4.11 and 0.4.12: Godot draws each
  letter's outline on its own, half of it under the letter, so the art frame's see-through `Halo` was stronger where
  two letters' outlines met (#9C8651 for one, #D0AC62 for two) and the turn-based game's floating numbers showed
  their cream outline through the faded red digits. Outlined text that is see-through in any way is now drawn on a
  sheet of its own, a Godot canvas group, and laid on once by a shader that colours the letters where the letters
  are and the outline only around them ([[Decisions]] 92). Godot's own group shader would fade a word with an
  opaque outline, but a see-through outline needs a group inside the group, which Godot does not draw (a grey box,
  tried on both renderers), so the outline goes onto the sheet in pure red and the letters in pure green. A canvas
  item's children come after its own commands, so the overlay now draws everything through the `RenderingServer`,
  onto a new item after each sheet, in call order; the art frame came out the same pixel for pixel except the
  `Halo`. `text-fade-check.py` measures the art frame's new `Fade 0.5` pair (`12` plain and outlined): inside the
  letters the two differ by at most 1 of 255 and no outline pixel is brighter than one outline, on Compatibility,
  Mobile and Forward+ on the card, in a window scaled to 1080p and with the overlay's multisampling; drawn the 0.4.12
  way it fails (54 of 255 inside, 20 bright pixels where `1` and `2` meet, 276 in the `Halo`). A drawing pass for
  the Godot tests ([[Decisions]] 93): `[Draws]` tests run with the Compatibility renderer and read the picture;
  the outline reaches 3.00 pixels for `Outline: 3f` and 6.00 in a group scaled twice. The art frame has a mirrored
  frame. The review's documents points: [[World]] says a see-through material throws no shadow whatever
  `CastsShadow` says (measured on Mobile and Compatibility), writes no depth and is drawn after the solid things,
  farthest centre first; the anisotropic filter is on every `Material`'s texture, not every texture (also in
  [[Decisions]] 89 and R36 above). check.sh also fails on Godot's "RIDs were leaked" warning now. 100 pure, 176 Godot
  and 3 drawing tests. ![[overlay-art.png]]
- 2026-11-29 R39: **Input fed from code, start arguments, exit codes (0.4.14).** The turn-based game's owner wants the
  game to play itself through every feature and take the pictures ("test sean that kina auto plays and makes those
  screenshots to show all features"; its `doc/design/tour.md`), and the tour must point and click so the game cannot
  tell it from a player: hover looks, previews and the hand as for a person. A game could only be driven from outside
  with xdotool. `Game.Driver` now feeds the pointer, mouse buttons, keys and wheel from code: queued, played when the
  next frame begins through the same calls Godot's events use, in the game's screen units also in a scaled window
  beside a side room; while it drives, the real keyboard and mouse are set aside ([[Decisions]] 94 and 95). A game
  reads its start arguments in any scene (`Game.Arguments`) and quits with a code (`Game.Exit(code)`, 0 to 125, the
  first kept; [[Decisions]] 96). A property test sends 300 seeded scripts both as Godot events and through the driver
  and finds them read the same after every frame; a fed move planted as a jump without movement fails it. The demo
  plays itself with `--feed` in a 1920 by 1080 window with a side room (`scripts/feed-orbit.sh`, in check.sh): the
  pawn glows under the fed pointer, the click selects it, `Attack` and the side room's button light where the game
  drew them (88 % and 91 % of their boxes in the picture, 0 % once the pointer left), Escape quits with the code it was
  given; the same on the graphics card with Mobile, the turn-based game's renderer. Found on the way: the first
  pointer on the red pawn's middle lit nothing, because the planet's ring passes in front of it there (seen in the
  picture), so the run points at the blue pawn's lower body; and a frame saved beside a side room is 1920 by 863, the
  picture without its bars ([[Screen]]). 100 pure, 185 Godot and 3 drawing
  tests. ![[orbit-fed.png]]
- 2026-11-30 R40: **The walked street and its map (0.4.15).** The turn-based game's road is walked (owner, 29 November:
  "3 d ... in a random citty pace ... map that shows all doors ... with like M button ... then literally walk to one of
  the doors"; its `doc/art/ui/road.md` sections 2.1 and 2.2, `frame-7-walking.png` and `frame-8-the-map.png`). Every
  need of the street and the map was checked against the engine; most were there (keys held and pressed, fed from
  code; a camera placed and aimed every frame and eased with `Smoothing.Toward`; boxes and flat rectangles; glowing
  colours; pictures with clear parts lying on the ground; scene lights that leave characters alone; two clips that
  cross; `WorldToScreen`, `CanSee` and `Pick`; the overlay over the 3D view). Added: `Prism`, a block with flat sides
  for the map's eight-sided stones, picked by its real shape through the pure `Prism3` ([[Decisions]] 97);
  `Fog.Between(color, from, to)`, Godot's depth fog, for the haze from 14 to 70 (98); `Material.GlowingPicture` and
  `PictureGlows` for signs that glow in their own colours: Godot adds the glow colour to the picture unless told to
  multiply, and the first test turned a green sign white (99); `Material.BothSides`; `Material.Order` for pictures lying
  on one another, with the hazard that a see-through thing drawn later lies over one in front of it, so standing signs
  take the highest order (100); `Clips.Metres(name)` from the packages' new `"metres"` (the character project exported
  the four heroes' walks on 29 November: the Postman 4.899 m a loop of 2.8 s) and `Clips.Speed` for a step back (101,
  102); `Scenes.SetAside()`: the map is built once and comes back as it was, instead of 134 to 223 ms of building on every
  M (103). Found on the way: Godot moves a node only when the frame flushes its transforms, so a drawing test that places a camera inside
  `_Ready` saw only the sky until it settles the transforms itself; and Godot makes a material's shader again only at
  the end of a frame, so a test changes no shader feature of a material already drawn; Mobile and Compatibility light
  one thing with eight lamps at most (a floor under twelve lamps: 8 lit, in twelve pieces: 12; Forward+ 12), so the
  street's roadway is cut into pieces ([[Lighting]]); with the art note's map camera (33 up, 44 back, 33 degrees) the
  ground seen runs from 19.5 nearer to 44.9 farther than the point looked at, so the start and row 1 fall below the
  picture when it looks at the middle of seven rows. Tried and left out: Godot's debanding against rings in the lamp
  light on dark fronts on the Mobile renderer; it adds its noise (713 against 32 colour changes along three rows) but
  the rings are steps made inside the Mobile renderer's own picture, before the filter, and stay. Measured and left as it is: hundreds of separate solids
  (600 cost about 24 ms a frame more on this server's software renderer with nothing else, an upper bound that
  includes the rasterizing). `OrbitDemo --street`
  builds a night street (296 solids and pictures, seven lamps, three doors, the El) and its map (521, three dressed
  Postmen) from these pieces only and walks them from code; `scripts/street-shot.sh` checks the walk's speed, the
  sign's own red, the label over it, the place under the pointer and that the map was built once; in `check.sh` when
  a package with a walk clip is there. Pictures from software Vulkan with the
  Mobile renderer (the graphics card was held for modeling). 104 pure, 195 Godot and 8 drawing tests.
  ![[r40-street.png]] ![[r40-map.png]]
- 2026-11-30 R41: **Clips that carry a character along a path (0.4.16).** The turn-based game's moves (owner, 30
  November: "When going to guard they teleport and teleport back, or swap teleports, but it should be actually a swap
  animation"; its `doc/design/moves.md` section 3): stepping in to guard, stepping back and swapping become clips
  baked in place in Blender, with the path the feet took written beside them in the package. Added: a clip's
  `"travel"` (`{"step": s, "points": [[right, forward], ...]}`, one point per frame from `[0, 0]`, the file's metres),
  read into `Clips.HasTravel(name)` and `Clips.Travel(name, seconds)` (times the package's scale, straight lines
  between the points) ([[Decisions]] 104); a bad travel (not from `[0, 0]`, points that do not cover the clip, a step of
  0, a point that is not two finite numbers, a travel on a loop) refuses the package with the clip's name, as a wrong
  length does; `Clips.Moment`, the seconds of `Current` that have played, so a root follows the very moment the bones
  are at, and `Current` is `null` once a clip played once has ended (105). Found on the way: `JsonElement.GetSingle`
  of `1e39` gives infinity rather than failing, so the reader checks each point is finite itself; and Godot drops what
  is left of a frame when a queued clip takes over (a step of 1.2 s over a clip of 1.0 s with a loop queued lands at
  0, not 0.2, into the loop). `OrbitDemo --moves <package>` plays every clip of a package that travels and moves the
  character along it; `scripts/moves-shot.sh` checks that each move carried it and that the last frame was within a
  twentieth of the way from the path's end; in `check.sh` when a package with a travel is there (none is exported
  yet: tried on a copy of the Postman's package with a made-up travel on `guard-enter` and `guard-exit`, 1.544 each,
  the last frame 0.007 and 0.003 short). `check.sh` was green up to the driven demo, which missed the pawn once while
  the server's load stood at 20 (another session baking clips) and passed when run again alone, as did the fed run. 104
  pure, 198 Godot and 8 drawing tests.
- 2026-12-28 R42: **Real surfaces, the air of a room, lifelike characters (0.4.17).** The turn-based game became a murder
  mystery you walk through, and its owner asked for a more realistic look (27 December). Checked against the engine: a
  material had a colour and one picture, a model file's materials could only be painted over as one, and the scene's lamps
  never reached a character. Added: `Material.Relief`, `ReliefDepth`, `Finish`, `PictureMetres` and `Sheen` ([[Decisions]]
  106, 107); `ModelPart.Surfaces` and `Dress` (108); `Atmosphere.CornerShade`, `BouncedLight`, `Mirroring` and `Haze`,
  `RoomReflection` (110), `Lamp.FlameSize`, `Light.Highlight` and `InHaze`; `CharacterShading.Lifelike` (109) and
  `CharacterModel.Light`. Tuned in the game on trial packages before the release: the first lifelike shader tinted the
  dark side all the way to the package's shade colour, which turned skin and white sleeves lilac under warm lamps, so it
  goes a third of the way; its highlight looked like plastic at 0.12 and is 0.05. Found on the way: a material already
  given to a thing takes a relief set on it only from the next frame, so a drawing test sets it first. The rooms run on
  Forward+ (the new air does nothing on Mobile, without an error), so the game's tour on the server now runs on it too.
  104 pure, 207 Godot and 9 drawing tests.
- 2026-12-28 R43: **Glass (0.4.18).** In the murder mystery the player looks at a dagger through a display case and at a wax
  hand under a glass bell; both lay under a grey veil, because a `Color` with an alpha covers what is behind it evenly
  and its glints fade with it. Added: `Material.Glazed`, a second pass that is black and only adds, so nothing but the
  lamps' glints and the `RoomReflection` shows, more toward the edges, and `Material.Glass(tint, thickness)` with that
  coat on ([[Decisions]] 111). The coat leaves the haze out, which would otherwise be laid on twice. 104 pure, 208 Godot
  and 9 drawing tests.
- 2026-12-28 R44: **A lens that is sharp on one thing (0.4.19).** For the turn-based game's trailer, rendered by the game
  itself: a face or a dagger sharp with the room soft behind it. Added: `Camera.Focus` with a `Focus(distance, depth,
  softness)` in metres ([[Decisions]] 112), over Godot's practical camera attributes with the blur growing as in a lens
  (its negative transition). It does nothing on the Compatibility renderer, which the engine's drawing tests use, so its
  picture is checked in the game. 104 pure, 210 Godot and 9 drawing tests.
- 2026-12-28 R46: **The line back in the lamplight, and real matters (0.4.20).** The owner chose painted anime heroes for the
  turn-based game and asked for an outline that is a bit visible, "so that they dont mold in to background". Added:
  `LifelikeAndOutline` ([[Decisions]] 115) and a smallest width for the line ([[Decisions]] 116), looked at in six rooms
  of the game, front, back and up close. Also in: the matters of R45, with the tone as a colour (gloves had come out nearly
  white, [[Decisions]] 114) and cloth that lets light through. The game went back from real people to drawn ones the same
  day, so no package uses a matter yet. 104 pure, 214 Godot
  and 9 drawing tests.
- 2026-12-30 R47: **What comes over somebody, you see (0.4.21).** The owner's six effects from the dashboard (rage, the other
  side, a stun, a Mend, broken, a demon) for the fights of the turn-based game. Added: `CharacterModel.Effects` with six
  `BodyEffect`s by strength ([[Decisions]] 117 to 119). The maths is the dashboard's; what it did on the finished picture is done
  here with skins over the body: a repaint that reads the lit picture behind it, larger skins pushed behind the body for flames,
  rings and the demon's own shape, two ghosts that each lie one deep (the stencil), and a small stand of quads and tubes that
  follows hips and head. Found on the way: a skin's corners are moved by the bones before a shader sees them, so every drawn mesh
  now carries its rest places (`DrawnMeshes`, once `LineNormals`); `pow` of a negative number is nothing on some drivers and tore
  the demon's face in two on the processor's Vulkan, so squares are multiplied; a name the game already had (`CharacterEffect`)
  made the engine's type `BodyEffect`. Looked at on seven bodies from a floating dust sheet to a cape, from behind, lying down, two
  effects at once, at low strengths, and on both renderers. 104 pure, 220 Godot and 9 drawing tests.
  Before it was packed the first fights were looked at on the card: a light stun already ran with sparks and hid the other side under it, so sparks
  and ghosts now start at a third and a light one is stars only. And the fight's own camera hid an enemy behind a hero in half of
  its shots: `Camera.PoseToFrame` says where `Frame` would stand, so a game can try places first. The shading check had been
  reading the game's Postman, who is painted since 29 December and has no two tones left to count: it reads the unpainted people now.
- 2026-12-30 R48: **A crash at the end of a game that had changed its shading (0.4.22).** The turn-based game's whole tour ended with a segmentation
  fault after its last picture. The last chapter tries every shading in Debug; on Forward+ Godot keeps a lamp and a mesh paired when the mesh
  goes to another render layer, and the lamp then lets go of something that is no longer there ([[Decisions]] 120). A drawing test brought it out in
  eight seconds on software Vulkan (two messages and exit 139), and not at all on Compatibility, where the check had always looked: the
  drawing tests now run on both. 104 pure, 220 Godot and 10 drawing tests, twice.
- 2026-12-30 R49: **A ward (0.4.23).** The game's looks each mean one rule, and being protected had none. The seventh effect is a bell of golden panes as in an old lantern, on a mesh of its own (64 by 40), with
  two families of lines that cross into diamonds, a glint that wanders from pane to pane, and an open edge where it has not closed yet. The first picture was three times too bright: at full strength the brim was
  a white bar and the face lay behind a net; now the panes that face the camera keep a third of their light.
  Two faults showed only on the card, in the game's rooms. Black blobs with a white glow: `1 - abs(dot(normal, view))` can come out a hair below zero, `pow` of that is no number, and
  one such pixel is spread by the glow over a hundred. The dot is held at 1 now. And a film in the air above the open bell: a material that only adds light still gets the fog's
  light added, also where it draws nothing; every such shader of the seven effects has `fog_disabled` now.
- 2026-12-30 R50: **What a blow needs (0.4.24).** Every hero of the game gets blows of their own: a letter that flies, a sword that leaves a stripe of tartan, a page of an anatomy book where a bullet
  hits. For that the engine had no hand to put a thing in, no stripe and no drawn picture in the world. `Hand(side)` works the inside of a fist out from three bones, so it fits every rig;
  `SheetPicture` shows one picture of a sheet; `Ribbon` is woven from cuts with a smooth curve between them (at 24 pictures a second a sword's arc is four cuts, and straight pieces between
  them were a folding ruler). The first ribbon was laid by the game and ended half a metre behind the sword: the clip moves the hand after the game's `Update`. Now a ribbon is tied to the hand and laid just
  before the picture is drawn. And because the camera goes to a face before every blow, the faces were seen at a size they never had: a hat's shadow lay across a cheek in small stairs. A face takes no thrown shadow
  any more; the package says which part is a face. The tests also found that a shape with a wrong size left a node behind, because it was checked after the node was made; the values are checked first now.
  **And 0.4.25 an hour later:** with the thrown shadows gone there was still a light stripe with stairs on the postman's cheek. It was our own lighter edge: it is drawn where a surface bends, the bend is the change of the normal from
  pixel to pixel, and inside a triangle that change is one number, so the stripe followed the mesh. A face takes its edge from the angle alone now. A third stain, brown and hard, was not the engine's at all: the game's paint had the shade of
  his scarf on his jaw.
- 2026-12-30 R51: **A picture that lies on the floor (0.4.26).** The game's blows are real things now, and behind each stands one drawn burst of ink for a blink. It hangs at chest height and is larger than a person, so the
  floor cut it off in a straight line, which in a still looks like a fault. A card cannot be bent out of the way, but it can say how deep each of its dots lies: a dot below the floor takes the depth of the place where the look
  through it meets the floor, a centimetre above. So the lower part lies on the floor, and whoever stands there still stands before it. One drawing test, on both renderers.
- 2026-12-30 R52: **Reading before it is needed (0.4.27).** Pictures of a fight cannot show that it stutters. A clock in the game did: the first time a blow was used the game stood still for 75 to 300 milliseconds, because its 3D
  thing and the painted skins came off the disk in the middle of it; every later time 2 to 4. Godot can load in a thread, and whoever asks for the file while it is still being read simply joins; so `FetchAhead` only has to remember
  what it asked for, keep it, and let go of it at the end, also when the game closes in the middle. The game asks for two folders on its title screen, and the first blow takes 1.4 to 12 milliseconds. The test for it found that the default
  content folder had never worked for imported files: `res://` lost a stroke when it was joined to a path, and nobody had used the default.
- 2026-12-31 R53: **What a film can hear (0.4.28).** The game was filmed from its title to its last page, and for the first time somebody listened to it. Three things of the engine came out. At 39 places in six minutes the loudest hits were
  cut off flat, because sounds add up and nothing held them: the master has a limiter now that sees a peak coming, and its test plays eight hits at four times their volume, records them and asks for a peak under full scale (without the
  limiter it reads 1.00). Music was started again when it had ended, which left a silence of a frame or two at every seam: a loop is now a copy of the sound that goes round by itself, so the sound in the library still plays once. And a place had
  no way to sound like itself while music played: `PlayAmbience` is a second lane that works like the first. Without a screen `FetchAhead` no longer reads in threads; the log of a headless run of the game went from hundreds of errors to none.
