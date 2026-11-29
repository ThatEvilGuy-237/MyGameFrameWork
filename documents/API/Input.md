---
tags: [api, input]
aliases: [Keyboard, Mouse, Picking, Pick, Driver, Feeding input, InputDriver]
---

# Input

Library `Evil.Engine.Input` (`src/06_Input`). Read it in a scene's `Update` through `Game.Keyboard` and
`Game.Mouse`. Find what is under the mouse with `Pick`. Feed it from code with `Game.Driver`.

```csharp
protected override void Update(GameTime time)
{
    if (Game.Keyboard.WasPressed(Key.Space)) { TogglePause(); }
    if (Game.Mouse.Scroll != 0f) { _view.Zoom(MathF.Pow(0.85f, Game.Mouse.Scroll)); }

    Hit? hit = Pick(Game.Mouse.Position);
    if (Game.Mouse.WasPressed(MouseButton.Left) && hit?.Target.SelfOrAncestor<Unit>() is { } unit)
    {
        Select(unit);
    }
}
```

## Keyboard and mouse

| Call | True when |
|---|---|
| `IsDown(key)` / `IsDown(button)` | held now |
| `WasPressed(...)` | went down since the last update (key repeat does not count) |
| `WasReleased(...)` | came up since the last update |
| `Keyboard.IsAnyDown` | any key is held |
| `Mouse.Position`, `Delta`, `Scroll` | pointer in screen pixels, movement and wheel steps since the last update |

> [!important] Taps are never lost
> Godot's input events are recorded as they arrive and cleared after each update. A press and release inside
> one frame still shows as pressed and released. When the window loses focus, everything held is let go.

`Key` covers letters, digits, F1-F12, arrows, editing keys, Shift/Control/Alt, punctuation and the keypad. Keys
are read by their **place on the keyboard** (Godot's physical key), so WASD stays WASD on any layout. Buttons:
`Left`, `Right`, `Middle`, `Back`, `Forward`.

## Picking

`Pick(screenPoint)` (on a scene) or `Picker.Pick(camera, root, screenPoint)` sends the camera ray through the
pixel and returns the nearest `Hit(Target, Point, Distance)`, or `null`.

| Rule | Why |
|---|---|
| shapes are tested in their own space | a turned box is hit exactly, not by a loose box around it |
| spheres use the real sphere | the corners of their bounding box do not count |
| `Pickable = false` and hidden objects are skipped | rings, markers and effects do not steal clicks |
| `SelfOrAncestor<T>()` and `Tag` on any world object | a click on a pawn or its hat finds the pawn and its game data (`Ancestor<T>()` starts at the parent) |

### The tile under the mouse

For a board on the ground, ask the camera where the mouse ray meets the floor and let the board's `Grid` (see
[[Mathematics]]) say which cell that is; no tile objects need to be picked:

```csharp
Vector3? ground = Camera.PointOnGround(Game.Mouse.Position);
if (Game.Mouse.WasPressed(MouseButton.Left) && ground is Vector3 point && _board.CellAt(point) is Cell cell)
{
    IReadOnlyList<Cell> path = _board.Path(_selected, cell, _occupied);
    List<Vector3> steps = new List<Vector3>();
    foreach (Cell step in path)
    {
        steps.Add(_board.CenterOf(step));
    }

    Game.Motion.MoveAlong(_unit, steps, 0.25f);
}
```

## Feeding input from code

`Game.Driver` plays the player: it moves the pointer, presses and releases mouse buttons and keys, and turns the
wheel, so a game or a test can play itself and take its own pictures (the turn-based game's tour). The game cannot
tell it from a person: `Mouse.Position`, `Delta`, `Scroll`, `IsDown`, `WasPressed`, `WasReleased` and the keyboard
answer as they do for a real mouse and keyboard, so `Pick(Game.Mouse.Position)` finds what is under the fed pointer
and every hover look the game draws shows.

```csharp
Game.Driver.TakeOver();
Game.Driver.MoveTo(new Vector2(640f, 360f));
Game.Driver.Press(MouseButton.Left);
Game.Driver.Release(MouseButton.Left);
Game.Driver.Press(Key.Escape);
Game.Driver.Release(Key.Escape);
Game.Driver.GiveBack();
```

| Call | What |
|---|---|
| `TakeOver()` | from now on the game reads only the driver; what the real keyboard and mouse held is let go when the next frame begins (it shows as released then). Called again, it does nothing |
| `MoveTo(point)` | the pointer goes to a place in the game's screen units: the units of `Game.Mouse.Position`, `Camera.WorldToScreen` and the overlay, also in a window that scales and beside a `SideRoom` (a point in the side room has an `X` above `Game.ScreenSize.X`) ([[Screen]]) |
| `Press(button)`, `Release(button)` | a mouse button goes down or up where the pointer is |
| `Press(key)`, `Release(key)` | a key goes down or up; never a repeat |
| `Scroll(steps)` | wheel steps, up positive, as `Mouse.Scroll` reads them |
| `GiveBack()` | what was fed is played, everything the driver held is let go, and from the next frame the real keyboard and mouse are read again; the pointer stays where the driver left it until the real one moves. Called again, it does nothing |
| `IsDriving` | true from `TakeOver()` to `GiveBack()` |

Fed input arrives where Godot's own events arrive: what is fed during a frame is seen in the next frame's `Update`,
in the order it was fed. A move is seen one frame after `MoveTo`; a press and a release fed in the same frame are
one quick tap (`WasPressed` and `WasReleased` both true, `IsDown` false), as a real tap inside one frame is. To let
the game show its hover look before a click, feed the move, wait a few frames, then press; to hold a button or a key,
release it a frame or more after the press.

> [!warning] While the driver drives, the real devices are set aside
> Real keys and pointer moves are not read, and the window losing its focus lets go of nothing the driver holds, so a
> brushed mouse cannot spoil a run that takes pictures. Closing the window still closes the game. Feeding before
> `TakeOver()` or after `GiveBack()` throws and names the call, as does a point that is not finite, a wheel step that
> is not finite, or a value that is not a `Key` or a `MouseButton`.

A game that never calls `TakeOver()` reads its real keyboard and mouse exactly as before. Running a whole game this
way, with its start arguments and an exit code: [[Testing]], "Driving a game from inside".

## Proven with real input

`scripts/check.sh` runs `scripts/drive-orbit.sh` in a virtual screen: it presses Space, sweeps the real mouse
until the demo reports a pawn under it, clicks it, scrolls three times and presses F12. The check fails unless
the demo logged `spinning: False`, `selected: pawn-...` and `zoom:`.

![[orbit-driven.png]]

## Proven from code

`scripts/check.sh` also runs `scripts/feed-orbit.sh`: the demo started with `-- --feed <folder> --exit-code 3` takes
over the input and plays itself in a 1920 by 1080 window with a side room of 320 (its 1280 by 720 picture and the side
room scaled by 1.2, as the turn-based game's Debug column is): Space, the pointer onto the blue pawn's lower body, a
click, the pointer onto `Attack`, a click, the pointer onto a button in the side room, Escape. The check fails unless
the demo logged `spinning: False`, `hover: pawn-blue`, `selected: pawn-blue`, `action: Attack` and `side: hovered`,
quit with exit code 3, and its pictures show the hover look where the game drew the button: `scripts/hover-check.py`
finds the button's blue on 88 % of `Attack` under the pointer, 91 % of the side button under the pointer, and 0 % of
`Attack` once the pointer has left (measured on the Compatibility renderer and on the graphics card with Mobile).
With `--card` the script runs the demo on the graphics card with the Mobile renderer, as the turn-based game runs
(take the card first: `evil-gpu take engine`).

![[orbit-fed.png]]

The three pictures: the pointer on the blue pawn (it glows), `Attack` lit under the pointer with the pawn selected,
the side room's button lit while `Attack` is plain again. The arrow is the demo's own drawing at `Game.Mouse.Position`:
a frame saved by `CaptureFrame` holds no system pointer.
