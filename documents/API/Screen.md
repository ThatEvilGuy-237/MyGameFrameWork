---
tags: [api, screen]
aliases: [Canvas, Overlay, HUD, Text, Display, Window, Pictures, Frames, TextStyle]
---

# Screen

Library `Evil.Engine.Screen` (`src/07_Screen`). It covers the window (`Game.Display`) and the **2D overlay**:
everything drawn flat on top of the 3D world, such as panels, buttons, choice boxes and text. The overlay uses
the same canvas as the 0.1.0 engine, with your [[Grouped Transforms]] `Group()`, now on top of Godot's 2D drawing.

```csharp
protected override void Draw(Canvas canvas)
{
    RectF panel = new RectF(16f, 16f, 480f, 112f);
    canvas.FillRect(panel, Color.Black.WithAlpha(0.45f));
    canvas.DrawText("Selected: pawn-red", new Vector2(30f, 60f), 16f, Color.FromHex("#FFC53D"));

    using (canvas.Group())
    {
        canvas.Translate(canvas.Size.X - 70f, 70f);
        canvas.Rotate(_view.Yaw);
        canvas.FillTriangle(new Vector2(0f, -32f), new Vector2(-9f, 0f), new Vector2(9f, 0f), Color.Red);
        canvas.DrawText("N", new RectF(-10f, -52f, 20f, 16f), 13f, Color.White, TextAlign.Center);
    }

    canvas.FillRect(attackButton, Color.FromHex("#3E63DD"));
    canvas.DrawText("Attack", attackButton, 18f, Color.White, TextAlign.Center);
}
```

## Canvas

A scene draws its overlay in `protected override void Draw(Canvas canvas)`, called once per frame after
`Update`. Scenes draw bottom first. A full scene hides the 2D below it, an overlay scene draws on top, and every
scene starts from a clean transform.

| Call | Draws |
|---|---|
| `Group()`, `Push()`/`Pop()`, `Translate`, `Rotate`, `Scale`, `Apply(Transform2D)` | groups, the same as 0.1.0 |
| `Fade(opacity)` | everything drawn after it in this group, at that opacity (see "Fading a group") |
| `FillRect(rect, color)`, `DrawRect(rect, color, thickness)` | filled and outlined rectangles |
| `DrawLine(from, to, color, thickness)` | a line |
| `DrawLine(points, color, thickness)` | one line through many points, with joins (`points` is any list or array) |
| `DrawDashedLine(from, to, color, thickness, dash)` | a dashed line: dashes `dash` pixels long (4 unless given), gaps as long; at most 4096 dashes and gaps per call, more throws |
| `FillCircle(center, radius, color)` | a circle with a smooth edge |
| `FillTriangle(a, b, c, color)`, `FillPolygon(polygon, color)` | triangles and any simple polygon, with smooth edges |
| `DrawTexture(texture, target, tint, opacity)` | a whole picture into a rectangle |
| `DrawTexture(texture, source, target, tint, opacity)` | a part of a picture (in its pixels) into a rectangle |
| `DrawFrame(texture, borders, target, edges, middle, tint, opacity)` | a frame that stretches: see "Frames" |
| `DrawText(text, topLeft, size, color)` | one line from its top-left corner |
| `DrawText(text, box, size, color, align)` | one line centred up and down in a box, aligned left, centre or right (buttons) |
| `DrawParagraph(text, box, size, color)` | text that wraps inside the box width (dialogue, choices) |
| the three text calls with a `TextStyle` last | the same, spaced, outlined, bold or slanted: see "Text style" |
| `MeasureText(text, size)`, `MeasureText(text, size, style)`, `MeasureParagraph(text, size, width)` | sizes in pixels; usable at any time |
| `TextFits(text, box, size, style)` | whether the line, with its outline, is no wider than the box and the box is at least `size` tall |
| `Ascent(size, font)` | how far the letters reach above the line they stand on: a line drawn from its top-left corner stands this much lower, so a line can be set on its foot (`topLeft.Y = foot - Ascent(size)`); measured with `canvas.Font` unless a font is given, as `TextFits` |

Sizes are in pixels and coordinates are screen pixels with `(0, 0)` at the top-left, the same as
`Game.ScreenSize` and `Game.Mouse.Position`. Drawing outside `Draw` throws. A forgotten `Pop()` stops the game
with the scene's name. Text uses Godot's built-in font unless you set `canvas.Font` to a font from `Game.Content.Font(path)` (see
[[Content]]); it resets to the built-in font for every scene and every frame. `MeasureText` takes an optional font.

## Pictures

A picture is a `Texture` from `Game.Content.Texture(path)` (see [[Content]]), the same one a 3D material takes.

```csharp
Texture crest = Game.Content.Texture("ui/crest.png");
canvas.DrawTexture(crest, new RectF(40f, 40f, 96f, 96f));
canvas.DrawTexture(crest, new RectF(0f, 0f, 128f, 128f), new RectF(160f, 40f, 48f, 48f));
canvas.DrawTexture(icons, slot, button, Color.FromHex("#E5484D"), 0.8f);
```

The second rectangle is where it goes on the screen; with three rectangles the first is the part of the picture to
take, in the picture's own pixels (a sheet of icons). `tint` multiplies every pixel's colour (white leaves it as
it is, so a white icon takes any colour) and `opacity` goes from 0 to 1; both are optional, and
`canvas.DrawTexture(crest, box, opacity: 0.5f)` names just one. A group turns and scales a picture like anything
else.

A picture drawn smaller than it was made stays clean when it has mipmaps, its own smaller copies: the overlay
always draws with them. Godot makes them when it imports the picture with `mipmaps/generate=true` (see [[Content]]);
a picture read straight from a file has none and flickers when shrunk a lot.

> [!warning] A sheet of icons with mipmaps
> The smaller copies blend neighbouring pixels, so on a mipmapped sheet the cells bleed into each other when a cell
> is drawn at a size that is not a half, a quarter, an eighth of its own (the review of 0.4.7 measured four solid
> 32 px cells drawn at 11 px: the green cell's edge came out 18,237,0). Leave a gap of clear or repeated edge pixels between the cells,
> at least as wide as the number of times the sheet is halved (8 px for a sheet shown down to an eighth), or import
> a sheet whose cells are always shown at their own size without mipmaps. Pictures on the overlay are always
> filtered smoothly; there is no crisp, pixel-art filter yet.

## Frames

A frame is one picture cut in nine: four corners, four edges and a middle. `DrawFrame` draws it into any rectangle;
the corners keep their size, the edges and the middle fill the rest.

```csharp
Texture parchment = Game.Content.Texture("ui/parchment.png");
FrameBorders borders = new FrameBorders(24f);
canvas.DrawFrame(parchment, borders, new RectF(20f, 500f, 600f, 180f));
canvas.DrawFrame(parchment, new FrameBorders(24f, 16f, 24f, 16f), plate, FrameFill.RepeatWhole, FrameFill.Repeat);
```

`FrameBorders` are in the picture's pixels: one size for all four, or left, top, right and bottom. They must fit
inside the picture, or the call says which picture and its size. `edges` and `middle` say how each part fills:

| `FrameFill` | The part |
|---|---|
| `Stretch` (default) | is stretched to fit |
| `Repeat` | is repeated at its own size; the last copy is cut |
| `RepeatWhole` | is repeated a whole number of times, each copy stretched a little to fit (beads, ornaments) |
| `Mirror` | is repeated at its own size with every second copy turned over, so each copy meets the next where they match: paper or cloth whose blotches would show a seam at every repeat |

A frame smaller than its borders squashes its corners to fit. The engine cuts the frame into parts itself and draws
each part on its own, so repeats meet without a line (Godot's own nine-patch wraps the picture inside one part,
and with mipmaps that left a line at every repeat). Make the edge parts of the picture plain along their length if
they will be stretched.

One call draws at most 16,384 parts. A frame that needs more (the review of 0.4.7 measured 1.1 seconds for one call
repeating a 1 pixel middle over 2000x2000) throws and says how many it needed: repeat a larger part of the picture, or stretch it. A full
1920x1080 frame of 16 px parts needs about 8,200.

## Smooth edges

Filled circles, triangles and polygons have a smooth edge: the shape is filled up to its outline, and a band one
screen pixel wide just outside it fades from the colour to clear. The band is one screen pixel on every side inside
a group that scales (an icon drawn at unit size and scaled by 40), also when it scales one way more than the other
(an oval made from a circle with `Scale(6f, 1f)`), and in a window that scales up
([[Screen#A game laid out for one size]]). A circle gets its number of sides from its longest axis on the screen. Up
to 0.4.6 the shapes were stair-stepped. Rectangles and lines are as before (lines were already smooth).

Parts of one colour that meet, like a sword's blade, guard and grip, or a shape cut into triangles, join without a
line: each part is solid up to its outline, and the band of one falls on the other (0.4.7 faded each shape half a
pixel inside its outline, which left a thin line where two parts met; fixed in 0.4.8).

> [!warning] A shape laid exactly on another shape's edge
> When a shape of one colour is laid on top of a shape of another colour so that their outlines run along the same
> line (a cream shield face with a red half drawn over its right side, edge on edge), the lower shape's band shows
> through the upper one's along that line: up to a quarter of the lower colour, one pixel wide. Each shape is
> smoothed on its own, so the engine cannot know the two edges are one. Draw only what shows (the cream left half,
> not a cream face and a red half on it), or draw those parts with `SmoothEdges = false`. Shapes whose edges only
> touch, or that are of the same colour, do not have this.

`canvas.SmoothEdges = false` draws the shapes after it the old way, hard-edged, for a pixel-art look; it starts
`true` again for every scene and every frame.

![[overlay-art.png]]

The engine's own picture of all of it (`OrbitDemo --art`, made by every `scripts/check.sh`): pictures, a frame at
three sizes, repeated and mirrored (the wood's grain turns into chevrons where every second copy is turned over), the
same shapes hard (0.4.6) and smooth (0.4.8, with parts that meet), a dashed line and a line through 24
points, styled text with a faded pair (`12` plain and outlined at 0.5), a card faded three ways. `edge-check.py` and
`text-fade-check.py` measure it.

## Text style

A `TextStyle` is one small value given to `DrawText`, `DrawParagraph`, `MeasureText` and `TextFits`:

```csharp
TextStyle title = new TextStyle(Spacing: 3, Outline: 2f, OutlineColor: Color.FromHex("#3A1010"));
canvas.Font = _display;
canvas.DrawText("Albright", new Vector2(40f, 30f), 32f, Color.White, title);
canvas.DrawText("Attack", button, 18f, Color.White, TextAlign.Center, new TextStyle(Bold: true));
```

| Member | What |
|---|---|
| `Spacing` | extra pixels between letters (negative is tighter), 0 by default |
| `Outline` | how far an outline reaches out round each letter, in pixels; 0 is none (up to 0.4.11 it reached half that) |
| `OutlineColor` | its colour, black unless given; a light colour at part opacity reads as a halo, even all round (up to 0.4.12 each letter's outline was drawn on its own, so the band was stronger where two letters' outlines overlapped) |
| `Bold` | thicker letters, made from the font (Godot's embolden) |
| `Slant` | letters leaning right, made from the font (about 11 degrees) |

The outline lies only outside the letters, and outlined text that is see-through in any way (a faded group, a
letter colour or an outline colour with alpha) is drawn as one picture: see "Fading a group".

Bold and slant work on any font, the built-in one too; a font with a real bold or italic file looks better, through
`Game.Content.Font`. `default(TextStyle)` is plain, and the calls without a style are the plain ones.

Text inside a group that scales it is drawn for its size on the screen, so a 10 pixel label scaled 3 times is as
sharp as 30 pixel text (it was stretched and soft before).

### Text that does not fit

`DrawText(text, box, ...)` cuts a line that is wider than its box, without a sign. Ask first:

```csharp
string shown = canvas.TextFits(name, plate, 18f) ? name : shortName;
canvas.DrawText(shown, plate, 18f, Color.White, TextAlign.Center);
```

`TextFits` measures with `canvas.Font` unless a font is given (`MeasureText` uses the built-in font unless given
one). It is true when the line's width plus its outline on both sides fits the box's width, and the box is at least
`size` plus twice the outline tall. It does not ask for the font's whole line height (the review of 0.4.7 measured 26 px for
18 px text in the built-in font), because `DrawText(text, box, ...)` centres the line and shows it whole in a box as tall as the
letters. A slanted style leans its last letter a little past the measured width at the top.

## Fading a group

`canvas.Fade(opacity)` multiplies the opacity of everything drawn after it in the same group: shapes, lines, text,
outlines, pictures and frames. Groups inside multiply again, and the opacity comes back when the group ends.

```csharp
using (canvas.Group())
{
    canvas.Fade(0.4f);
    canvas.DrawFrame(parchment, borders, card);
    canvas.DrawText("Fallen", card, 18f, Color.White, TextAlign.Center);
}
```

Each part is faded on its own, so where two faded parts overlap the one below shows through the one above (the
frame shows through the faded emblem and its number). Fading a finished card as one flat picture is left out
([[Decisions]] 74).

**Outlined text fades as one** (since 0.4.13). Godot draws each letter's outline on its own, half of its width
under the letter. Faded part by part, the outline showed through the faded letters and was stronger where the
outlines of two letters met (the turn-based game's floating numbers, the art frame's `Halo`). So outlined text that
is see-through in any way, by `Fade`, by its colour's alpha or by its outline colour's alpha, is drawn on a sheet of
its own: Godot draws its outline and its letters there in full, and the sheet is laid on the overlay once, with the
letters' colour where the letters are and the outline's colour only around them, both at their opacity
([[Decisions]] 92). Measured on the art frame's `Fade 0.5` pair on Mobile, Forward+ and Compatibility: inside the
letters the outlined `12` is the plain `12` at 0.5 within 1 of 255, and no pixel of its outline is brighter than one
outline at 0.5. Opaque outlined text, and text without an outline, are drawn as before. Each see-through outlined
text costs Godot one more pass: the sheet is drawn aside and then laid on.

> [!tip] Clicks on the overlay first
> Test the mouse against your button rectangles before picking in 3D, so a click on "Attack" never also selects
> the pawn behind it. The demo does this in `Update`.

## Display (`Game.Display`)

| Member | What |
|---|---|
| `Title` | the window title |
| `Fullscreen` | on and off at run time |
| `VSync` | wait for the screen's refresh |
| `Resize(width, height)` | a new window size (leaves full screen first) |

The display drives Godot's root `Window` node. Changing the size through the lower-level `DisplayServer`
shrank the OS window, but Godot never told the game, so `Game.ScreenSize` stayed at the old size. With the root
`Window` the game sees the new size on the next frame.

### A game laid out for one size

By default the overlay is in window pixels and `Game.ScreenSize` follows the window: a game that lays its screen
out from `canvas.Size` fits any window. A game whose screen is laid out for one size asks for the picture to be
scaled instead:

```csharp
GameBuilder.Create(new WindowSettings("Turn-Based Game", 1280, 720, ScalesWithWindow: true))
```

Then `Game.ScreenSize` stays 1280 by 720 whatever the window does. The overlay is drawn at that size and scaled
to the window, the 3D world is drawn at the window's own sharpness, and a window of another shape gets bars at
its sides. Mouse positions, `Camera.WorldToScreen` and `Camera.ScreenToRay` are all in the same 1280 by 720, so
no game code changes. The turn-based game's screen was built for 1280 by 720 and fell apart in a maximised
window until it asked for this.

### Room beside the picture

`Game.Display.SideRoom = 320f` keeps a strip of that width free at the right of the window, for a panel of
tools. The game's picture moves over and gets smaller to make the room: `Game.ScreenSize` is still 1280 by 720,
every scene's camera still looks at the middle of that, clicks and `WorldToScreen` still agree, and the overlay
may draw the panel from `canvas.Size.X` to `canvas.Size.X + SideRoom`. Set it back to 0 and the picture fills
the window again. It needs a window that scales (`ScalesWithWindow`); a camera a game adds itself is not moved.

## Graphics (`Game.Graphics`)

How smooth the 3D world is drawn. A game gives its first choice to the builder and may change it while it runs:

```csharp
GameBuilder.Create(window).Graphics(new GraphicsSettings(EdgeSmoothing.X4, PictureSmoothing.Off, 1.5f, EdgeSmoothing.X4))
Game.Graphics.Edges = EdgeSmoothing.X8;
```

| Member | What |
|---|---|
| `Edges` | smooths the outlines of shapes with more samples per pixel: `Off`, `X2`, `X4`, `X8`. The classic cure for stair-steps |
| `Picture` | smooths the finished picture: `Off`, `Fxaa` (cheap, softens everything a little), `Smaa` (keeps more detail) |
| `RenderScale` | draws the world at this share of the window's size and scales it to fit: 1 as it is, 1.5 and 2 bigger and scaled down, which smooths edges and fine drawn lines alike; below 1 is faster and coarser. From 0.25 to 2 |
| `OverlayEdges` | more samples per pixel for the 2D overlay: `Off`, `X2`, `X4`, `X8` |

All off and a scale of 1 unless the game says otherwise. The first three leave the overlay alone.

`OverlayEdges` (`new GraphicsSettings(OverlayEdges: EdgeSmoothing.X4)`) is Godot's 2D multisampling. Its limits:

- It works with the Forward+ and Mobile renderers (the game on the PC). The Compatibility renderer, which the
  server's checks and screenshots use, does not have it: Godot prints "2D MSAA is not yet supported for GLES3" once
  and draws as before. Judge it on the PC.
- It smooths the outlines of what is drawn, not the inside of pictures and not text (text is smoothed by the font).
- It costs: every overlay pixel is drawn 2, 4 or 8 times. `X2` or `X4` is plenty.
- The overlay's shapes already have smooth edges without it ("Smooth edges" above); it mostly helps rectangles
  that are turned and the hard shapes drawn with `SmoothEdges = false`.

![[r30-smoothing.png]]

Three characters about 85 pixels tall, enlarged three times, with nine settings (edges, picture, scale).
Without smoothing the outlines step and thin stripes break up; `X4` cleans the outlines; a scale of 1.5 or 2
also cleans what is drawn on the cloth; `Fxaa` blurs faces at this size.

## Screenshots

| Call | What |
|---|---|
| `Game.CaptureFrame(path)` | saves the next drawn frame as a `.png`, 3D world and overlay together |
| `GameBuilder.CaptureAndExit(path, frame)` | saves frame number `frame` and quits: a picture of a game nobody plays |

`CaptureAndExit` takes one picture. For pictures along the way, call `CaptureFrame` from your own key (the demo saves
on F12) or from a game that plays itself (see "Driving a game from inside" in [[Testing]]), or capture the window
from outside: see "Driving a game on the server" in [[Testing]].

In a window that scales, the picture is the game's picture at the window's size, without the bars beside or above it:
the demo's 1280 by 720 with a side room of 320 (1600 by 720 in all) in a 1920 by 1080 window saves frames of 1920 by
863 (measured on Compatibility and on Mobile).

> [!note] Checked on the server
> The driven check presses F10 (resize to 1024x640), waits for the demo to report `screen: 1024x640`, then clicks
> "Attack" at the button position the new layout logged. Full screen (F11) cannot be shown on the server: the
> virtual screen has no window manager to grant it. Try it on the PC.

![[r7-screen.png]]
