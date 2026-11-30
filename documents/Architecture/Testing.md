---
tags: [architecture, testing]
aliases: [Tests, Check]
---

# Testing

Two test suites share one tiny runner (`tests/Shared`: `[Test]` on a static method, `Check.*` for asserts).
No test framework package, so nothing waits on the package approval list.

| Suite | Runs | Covers | Command |
|---|---|---|---|
| `tests/Evil.Engine.Tests` | plain .NET | Core and Mathematics (no Godot) | `dotnet tests/Evil.Engine.Tests/bin/Debug/net10.0/Evil.Engine.Tests.dll [filter]` |
| `tests/Evil.Engine.GodotTests` | inside Godot, headless | every wrapper against real Godot nodes: world objects, shapes, camera, sun, scene worlds, builder | `bash scripts/godot.sh --headless tests/Evil.Engine.GodotTests -- [filter]` |
| the same project, drawing pass | inside Godot under xvfb, Compatibility renderer | what rests on Godot's drawing, read back from the picture: how far a text outline reaches, a faded outlined word as one picture, the haze, the order of see-through things, both sides, a glowing picture, a stone's faces | `bash scripts/godot.sh tests/Evil.Engine.GodotTests -- --drawing [filter]` |

The Godot suite is a small Godot project. Its main node runs every test, prints `pass` / `FAIL` lines and quits
with exit code 0 (all passed), 1 (a test failed) or 2 (the runner broke). A planted failing test was checked to
give exit code 1.

Tests that need the scene tree open a **stage**: a fresh `WorldObject` inside the tree, freed when the test
ends. `stage.AddCamera(position)` adds a current camera looking at the origin and `Stage.ScreenMiddle` is the pixel
under it, so no test builds its own camera. The Godot suite sits in folders by library (`WorldObjects`, `Cameras`,
`Lighting`, `Input`, `Driving`, `Screen`, `Motion`, `Audio`, `Content`, `Hosting`, `Scenes`, `Maths`), and each helper is its
own type: `RecordingTarget` (a canvas target that records what was drawn as `DrawnText`, `DrawnShape`, `DrawnPicture`, `DrawnFrame` and the colours), `TestPicture` (a small picture made in memory, freed after the test), `MapAndBattle` (two
scenes on a stack with their hooks logged), `EmptyScene`, `ProbeScene`, `SkyScene`.

A test marked `[Test, Draws]` reads what Godot drew. The headless pass leaves it out (there is no renderer) and the
drawing pass runs only those. `RenderedCanvas` gives it a `Canvas` on a node inside a `SubViewport`; `Render()` draws
the viewport at once with `RenderingServer.ForceDraw` and returns its picture, so the test reads pixels without
waiting for a frame. `TextPictureTests` measures an outline's reach as the lit width of a stem across one row
(3.00 pixels for `Outline: 3f`, 6.00 in a group scaled twice), and compares a faded outlined word with a faded plain
one pixel by pixel. Each was seen to fail with its fault planted: the outline of 0.4.11 (1.5 pixels), outlined text
drawn as in 0.4.12 (53.5 of 255 off inside the letters), a sheet that forgets its group's move.

`RenderedWorld` (0.4.15) does the same for the 3D world: a `SubViewport` with a world of its own, a `Camera` and an
`Atmosphere` with no light and a black sky; `Middle()` reads the pixel in the middle and `Picture()` the whole picture.
`StreetDrawingTests` reads the haze at three distances, the order of two see-through cards, a card from behind, a
glowing picture in the dark and a stone's top under a light from above. Two things Godot does at the end of a frame
must be done or avoided in such a test, because the whole pass runs inside one frame: nodes are moved only when the
frame flushes their transforms, so `RenderedWorld` settles every node's transform before it draws (without it the
camera still stood inside the shapes and every test saw only the sky); and a material makes its shader again only at
the end of a frame, so a test gives a shape a material that is whole (`Unshaded`, `BothSides` set before) instead of
changing a shader feature of one already drawn (which drew the old, lit shader: black, without light).

A test that expects a call to fail names it: `void ZoomToNothing() => orbit.Zoom(0f);` then
`Check.Throws<ArgumentOutOfRangeException>(ZoomToNothing, "factor above 0");`, never an anonymous `() =>`.

```csharp
[Test]
public static void ChildrenFollowTheParentsTurn()
{
    using Stage stage = Stage.Open();
    WorldObject arm = stage.Root.Add(new WorldObject("arm"));
    arm.Position = new Vector3(1f, 0f, 0f);
    arm.RotateY(90f);
    WorldObject hand = arm.Add(new WorldObject("hand"));
    hand.Position = new Vector3(2f, 0f, 0f);
    Check.Near(new Vector3(1f, 0f, -2f), hand.WorldPosition);
}
```

## Property tests: proving the maths

A test with fixed numbers proves a handful of cases. The maths is also checked with **properties**: rules that must
hold for any input, tried on hundreds of seeded random inputs. A property is a class: it makes a case and checks
it, and the runner finds it by itself (`tests/Shared/PropertyOfCase.cs`, generators in `tests/Shared/Gen.cs`, no
package). The case is a named record next to it.

```csharp
internal sealed record PosePoint(Pose Pose, Vector3 Point);

internal sealed class ToLocalUndoesToWorld : Property<PosePoint>
{
    protected override PosePoint Generate(Random random) =>
        new PosePoint(Gen.Placement(random, false), Gen.Point3(random, 20f));

    protected override void Verify(PosePoint sample)
    {
        Check.Near(sample.Point, sample.Pose.ToLocal(sample.Pose.ToWorld(sample.Point)), "there and back", 1e-3f);
    }
}
```

The pure suite keeps them in folders by meaning (`Core/EaseCurves`, `Core/Colors`, `Mathematics/Angles`,
`Bounds`, `GoalSmoothing`, `Orbits`, `Polygons`, `Poses`, `Rays`, `Rectangles`, `Transforms`, `Turns`,
`Validators`). A folder never takes the name of an engine type (`Turns`, not `Rotations`): C# would let the folder's
namespace hide the type in every test next to it. Plain example tests stay `[Test]` methods; both kinds run as a
`TestCase`.

Each property gets 300 cases with a seed made from its class name, so a run is the same every time. A failure prints the
case, the seed and the input. To search harder, change the seed or the count:

```bash
EVIL_PROPERTY_SEED=4 EVIL_PROPERTY_CASES=20000 dotnet tests/Evil.Engine.Tests/bin/Debug/net10.0/Evil.Engine.Tests.dll Properties
```

Three kinds of checks, each answering "how do we know it is right" a different way:

| Kind | Example | Where |
|---|---|---|
| rules that must hold | to world and back is the same point; two half steps of smoothing are one full step; the triangles of a polygon cover its area once | `tests/Evil.Engine.Tests/Core`, `.../Mathematics` |
| brute force | walking along a ray in 1 cm steps finds the box where `Intersect` says it is; points sampled in a polygon agree with its triangles (a `Triangulation` helper that measures them) | the same folders |
| a second opinion | our Euler turns, LookAlong, poses, nested objects, bounds and ray hits against Godot's own Basis, Transform3D, Aabb, Plane and sphere code | `tests/Evil.Engine.GodotTests/MathAgainstGodotTests.cs` |

What they found in R15: a ray grazing a small sphere far away missed it (`IntersectSphere` subtracted two numbers
near 2500 to get one near 0.0004, and floats lose that; it now measures the gap at the closest point), any
object scaled to zero made every click throw (Godot cannot invert its transform; picking now skips it), and one of
our own properties was wrong (a 3-point star with fat arms is convex).

## The gate

`scripts/check.sh` runs, in order:

| Step | Fails when |
|---|---|
| code style | `scripts/style-check.py` finds `var`, an initializer block or a target-typed `new()`, in code (new files too) or in a doc's C# example |
| clean code | `scripts/clean-code-check.py` finds a file worse than its baseline: more lambdas, LINQ, tuples, value switches, delegates, types per file or duplicates (see [[Clean Code]]); it also fails if its own self-test fails |
| build | any warning, including IDE0008 (`var`) |
| pure suite | a test fails |
| Godot suite | a test fails, or Godot reports a leaked object at exit |
| Godot drawing tests | a `[Draws]` test fails, or the pass reports an error or a leaked object |
| import | Godot cannot import the demo's content |
| frame 90 | no frame is captured, or the demo leaks at exit |
| the overlay's art | the art scene (`OrbitDemo --art`) reports an error or leaks, no frame is captured, a smooth shape has fewer than two blended pixels where its edge crosses a row, or a line shows where parts of one colour meet (`scripts/edge-check.py`), or outlined text does not fade as one: the outlined `12` at 0.5 differs from the plain `12` at 0.5 inside its letters by more than 1 of 255, or a pixel of its outline or of the `Halo`'s is brighter than one outline (`scripts/text-fade-check.py`) |
| character shading | (when the Postman package is there) the shading scene reports an error or leaks, or the face's tones do not match the package for a shading (`scripts/shading-check.py`) |
| driven run | a step of `scripts/drive-orbit.sh` is not seen in the demo's log, the recorded game audio is silent (`scripts/audio-level.py`), or the demo leaks |
| fed run | the demo fed from code (`scripts/feed-orbit.sh`, "Driving a game from inside") does not quit with the exit code it was given, a step is not seen in its log, a picture is not 1920 wide, a hover look is not where the game drew its button (`scripts/hover-check.py`), or it reports an error or a leak |

The steps print what they measured: test counts, the audio level, and where the screenshots went. Open the screenshot: a green run with a
wrong picture is not done.

## Driving a game on the server

`scripts/godot.sh <project>` makes its own virtual screen with `xvfb-run`, unless `DISPLAY` is already set: then it
uses that one. So start the screen yourself and run everything inside it:

```bash
xvfb-run -a -s "-screen 0 1600x900x24" bash my-drive.sh
```

and in `my-drive.sh`, start the game in the background, find its window by title, focus it, then send input and
take pictures of the window alone (the virtual screen is bigger than the window):

```bash
bash /mnt/hdd/projects/MyGameFrameWork/scripts/godot.sh . > game.log 2>&1 &
window="$(xdotool search --name "My Game" | head -n 1)"
xdotool windowfocus "$window"
xdotool mousemove --window "$window" 640 360 click 1
import -window "$window" -depth 8 shot.png
xdotool key Escape
```

To click a particular unit or tile, let the game say where it is: print positions with `Camera.WorldToScreen`
(for example `Console.WriteLine($"screen: unit Red 1 {(int)spot.X} {(int)spot.Y}")` in `Enter`), and let the
script read them from the log; `Console.WriteLine` output lands in the file you sent the game's output to.

Wait for the window in a loop before using it: Godot takes a few seconds to open it. `godot.sh` stops any run after
300 seconds and caps it at 2 GB of memory. `scripts/make-a-game-check.sh` and `scripts/drive-orbit.sh` are full
examples.

## Driving a game from inside

A game can also play itself. `Game.Driver` ([[Input]], "Feeding input from code") moves the pointer and presses
buttons and keys from code, and the game reads them as real input, so its hover looks, previews and clicks happen as
they do for a person. Nothing outside the game is needed: no xdotool, no window to find and focus, and no positions
read back from a log, because the game knows where its own buttons and units are. It saves its pictures with
`Game.CaptureFrame` and ends with `Game.Exit(code)`.

| Need | Call |
|---|---|
| start it | a flag after Godot's own arguments: `godot --path game -- --tour shots`, read in a scene from `Game.Arguments` (`["--tour", "shots"]`) |
| take the input | `Game.Driver.TakeOver()`: the real keyboard and mouse are set aside, so a run gives the same pictures every time |
| point, click, press | `Game.Driver.MoveTo(Camera.WorldToScreen(unit.WorldPosition))` or the centre of a button's rectangle, then `Press(MouseButton.Left)` and, a frame later, `Release(MouseButton.Left)`; `Press(Key.Escape)`, `Release(Key.Escape)` |
| wait | count frames in `Update`: fed input is seen in the next frame, the hover look is drawn in that frame |
| a picture | `Game.CaptureFrame(path)`: the next drawn frame, at the window's size |
| end | `Game.Exit()` when every step was done, `Game.Exit(1)` (up to 125) with a line that says which step could not be done; a script reads the code |

```csharp
internal sealed class PointAt(string name) : FedStep
{
    public override bool Advance(FedStage stage)
    {
        Vector2 spot = stage.SpotOf(name);
        stage.Driver.MoveTo(spot);
        Console.WriteLine($"fed: pointer to {name} at {(int)spot.X},{(int)spot.Y}");
        return true;
    }
}
```

That is one of the demo's steps, one class per kind of step: `samples/OrbitDemo/Feeding/` holds `FedRun`
(the steps in order, a pause of 10 frames after each), `PointAt`, `Click`, `TapKey`, `Shoot` and `FedStage` (what the
steps may use: the driver, where a named pawn or button is, saving a picture). Run it with
`bash scripts/feed-orbit.sh <folder> <log>`; it runs the demo in a virtual screen of 1920 by 1080 (`xvfb-run -a`, a
display of its own), checks the log, the exit code and the pictures, and lays the three pictures side by side in
`<folder>/orbit-fed.png`. With `--card` it draws on the graphics card with the Mobile renderer, the one the turn-based
game uses (`evil-gpu take engine` first, `evil-gpu release engine` after).

The engine's own tests of the driver are in the Godot suite's `Driving` folder: a property test sends 300 seeded
scripts of moves, presses, releases, wheel steps and frame ends both as Godot events and through the driver, and
checks after every frame that the pointer, its movement, the wheel and every button and key read the same; others
check when fed input arrives, taking over and giving back, a driver that never takes over, the errors, and that
`Picker.Pick` finds what is under the fed pointer. A fed move planted as a jump without movement (`Mouse.Place`) was
seen to fail two of them.

## After a pack

`scripts/make-a-game-check.sh [feed]` makes a new game the way [[Make a Game]] says: it installs
`Evil.Engine.Templates` from the feed into a private template folder, runs `dotnet new evil-game`, restores the
packages into a private package folder and builds with warnings as errors. Then it plants `var`, `new()` and an
initializer block in turn, and each must stop the build with the right message. It runs the game under xvfb and
fails when the 11 Evil.Engine libraries are not next to the game, when the start line is missing, when Escape does not
close it, on any Godot error or leak, when the floor is not green, or when the title is missing from the corner.
Its first runs found three bugs no other check could: Godot did not find the engine's DLLs in a packaged game,
`Daylight()` turned the green floor turquoise ([[Decisions]] 39 and 40), and the template engine stripped an MSBuild
`Condition` from `CodeStyle.targets`, so every new game failed its own style check (it is copied untouched now).

`check.sh` also checks that the [[Make a Game]] note still shows the template's `Main.cs`, `MapScene.cs` and project
file as they are (`scripts/make-a-game.py`).
