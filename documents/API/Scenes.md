---
tags: [api, scenes, game]
aliases: [Scene, GameContext, Game, Scene stack]
---

# Scenes

Library `Evil.Engine` (`src/99_Engine`, folders `Scenes/` and `Hosting/`). A game is a stack of scenes. Each scene
owns its own `World`, `Camera` and `Atmosphere`, and reaches the rest of the engine through `Game`.

## A scene's life

| Override | Called |
|---|---|
| `Enter()` | once, when the scene comes onto the stack: build the world here |
| `Update(GameTime time)` | every frame while it is the top scene; `time.DeltaSeconds` is the frame, `TotalSeconds` the game so far |
| `Draw(Canvas canvas)` | every frame after the updates: the 2D overlay (see [[Screen]]) |
| `Pause()`, `Resume()` | a full scene was pushed on top of it, and popped off again |
| `Exit()` | once, when it leaves the stack; its world is freed after this |

`IsOverlay => true` makes a scene a layer on top: the scene below keeps being shown and its camera stays on screen
(a menu over the battle). A full scene hides the one below and pauses it.

## What a scene can use

| Member | What |
|---|---|
| `Game` | the game: see the next table |
| `World` | the scene's own `WorldObject`: `World.Add(...)` puts things in it (see [[World]]) |
| `Camera` | the scene's camera, already in its world and on screen (see [[Cameras]]) |
| `Atmosphere` | the scene's sky, ambient light and fog (see [[Lighting]]) |
| `Pick(screenPoint)` | the nearest world object under a pixel (see [[Input]]) |

These are `protected`: they belong to the scene. They throw a clear error when used before `Enter` or after
`Exit`, because then the scene has no world.

## `Game`: the game context

| Member | What |
|---|---|
| `Keyboard`, `Mouse` | input, read in `Update` (see [[Input]]) |
| `Driver` | input fed from code: pointer, buttons, keys and wheel, read by the game as real input (see [[Input]]) |
| `Motion` | moves, hops and turns, queued per object (see [[Motion]]) |
| `Audio` | sounds, music and volume groups (see [[Audio]]) |
| `Content` | models, textures, fonts and sounds from the content folder (see [[Content]]) |
| `Characters` | the shading of every character and the way their key light falls (see [[Characters]]) |
| `Display` | window title, size, full screen (see [[Screen]]) |
| `Scenes` | the stack: `Push(scene)`, `Pop()`, `Switch(scene)`, `SetAside()`, `IsSetAside(scene)`, `Current`; changes happen after the frame's updates (see "A scene you come back to") |
| `Time`, `ScreenSize` | this frame's time and the screen size in pixels |
| `Arguments` | what the game was started with after Godot's own arguments: `godot --path game -- --tour shots` gives `--tour` and `shots`; empty when none were given. `Main` reads the same list as `Arguments` in `CreateGame`, before the first scene |
| `Exit()`, `Exit(code)` | quit after this frame, with exit code 0 or the code given (0 to 125, anything else throws); the first code given is kept, so a later `Exit()` does not turn a failure into success. Frames asked for with `CaptureFrame` are saved first. `ExitCode` says which code the game will quit with |
| `CaptureFrame(path)` | saves the next frame as a picture (see [[Screen]]) |

## A scene you come back to

A street you walk and its map on M are two 3D scenes, each with its own world, camera and haze. Push the map over
the street and the street stays built under it (paused, hidden). Close the map with `SetAside()` instead of `Pop()`
and the map stays built too: pushed again, it comes back as it was, with `Resume()` and not `Enter()`.

```csharp
internal sealed class StreetScene(RoadWalk road) : Scene
{
    private MapScene? _map;

    protected override void Update(GameTime time)
    {
        if (Game.Keyboard.WasPressed(Key.M))
        {
            _map ??= new MapScene(road);
            Game.Scenes.Push(_map);
        }
    }
}

internal sealed class MapScene(RoadWalk road) : Scene
{
    protected override void Update(GameTime time)
    {
        if (Game.Keyboard.WasPressed(Key.M))
        {
            Game.Scenes.SetAside();
        }
    }
}
```

| Call | What |
|---|---|
| `SetAside()` | the top scene leaves the stack like `Pop()`, and the one below gets `Resume()`; but the top scene keeps its world, hidden, and gets `Pause()`, not `Exit()` |
| `Push(scene)` of a scene set aside | it comes back on top as it was: the same world, shown, its own camera on screen, `Resume()`. The one it covers gets `Pause()` |
| `IsSetAside(scene)` | it is kept off the stack, waiting to come back |

![[r40-map.png]]

The street demo's map: eight-sided `Prism` stones in rows, signs leaning back to the camera, lit paths from the start,
the party on the start stone, the El along the left. The place under the pointer is found with `Pick` and
`SelfOrAncestor<MapPlace>()` and lit; its label is held over its sign.

A scene set aside belongs to the scene it was set aside from: when that one leaves the stack (`Pop()` or `Switch`),
the one set aside ends with it (`Exit()`, its world freed), and so do all at the end of the game. `SetAside()` with
one scene on the stack throws: there is nothing to come back to. The engine's street demo (`OrbitDemo --street`)
builds its map once and opens it twice: measured on the server, the map with 521 solids and pictures and three
dressed characters took 134 to 223 ms to build (several frames), and showing it again builds nothing.

## Helper classes

Split a scene into classes with one job each, and hand them what they need when the scene builds them in
`Enter`: a game piece gets `World`, a rules class gets `Game.Motion`, a click handler gets `Camera` and `World`.

```csharp
protected override void Enter()
{
    _board = new BoardView(World, Grid.Centered(8, 8, 1f));
    _turns = new TurnOrder(Game.Motion);
    _clicks = new ClickReader(Camera, World);
    Camera.Frame(_board.Grid.Bounds, 55f);
}
```

A helper that picks without the scene's `Pick` uses `Picker.Pick(camera, world, screenPoint)`, which is what `Pick`
calls. The demo is split this way: see "Read the code" in [[Run the Sample]].

## Logging

`Console.WriteLine` is the log: on the server it lands in the file `godot.sh`'s output goes to, on a desktop in
Godot's output panel. The engine writes one line itself, before the first scene enters:
`Evil Engine 0.3.0: "My Game" 1280x720, first scene MapScene, content res://content`.
