---
tags: [release, changes]
aliases: [Release notes, What changed, 0.4.28, 0.4.27, 0.4.26, 0.4.25, 0.4.24, 0.4.23, 0.4.22, 0.4.21, 0.4.20, 0.4.19, 0.4.18, 0.4.17, 0.4.16, 0.4.15, 0.4.14, 0.4.13, 0.4.12, 0.4.11, 0.4.10, 0.4.9, 0.4.8, 0.4.7, 0.4.6, 0.4.5, 0.4.4, 0.4.3, 0.4.2, 0.4.1, 0.4.0, 0.3.0]
---

# Changes

What a game author needs to know between versions. The why behind each change is in [[Decisions]], the rounds that
made them in [[LOOP]].

## 0.4.28 (December 2026)

A game built for 0.4.27 builds unchanged. Its loudest moments sound a little softer, because they are whole now.

**New**: `Game.Audio.PlayAmbience(sound, fadeSeconds, volume)`, `StopAmbience` and `Ambience`: the sound of a place, looping beside the music ([[Audio]]).

**Repaired**

- Music had a short silence at every turn of its loop. It goes round without a gap now.
- Many loud sounds at the same moment were cut off flat at full scale, which crackles. A limiter on the master keeps everything half a decibel under it ([[Audio]], "Loud moments").
- Without a screen (`--headless`) `FetchAhead` no longer reads in the background: Godot's stand-in renderer cannot take meshes from two threads and filled the log with errors ([[Content]], "Fetching ahead").

## 0.4.27 (December 2026)

A game built for 0.4.26 builds unchanged.

**New**: `Game.Content.FetchAhead(path)` and `IsFetched(path)`: files, or a whole folder, read in the background before they are needed, so the first blow, room or person does not make the game stand still
([[Content]], "Fetching ahead").

**Repaired**: with the default content folder (`res://`, a game that never calls `Content(...)`) every path came out as `res:/...` with one stroke too few, and imported files were not found.

## 0.4.26 (December 2026)

A game built for 0.4.25 builds unchanged and looks the same.

**New**: `SheetPicture.Floor`, the height of the floor under a picture. A burst behind a thing at chest height reaches below the floor and was cut off there in a straight line; now its lower part
lies on the floor ([[World]], "A picture out of a sheet").

## 0.4.25 (December 2026)

A repair. A game built for 0.4.24 builds unchanged; only a part with `"takes_shadow": false` looks different.

**Repaired**: the lighter edge of `LifelikeAndOutline` broke along the triangles of a face seen from close by, a light stripe with small stairs down a cheek. It asks how much a surface bends, and inside one triangle that is
one number. A part that takes no shadow (a face) now gets its edge from the angle it is seen at alone, thin and smooth.

## 0.4.24 (December 2026)

For the blows of the turn-based game: a thing in the hand, a stripe behind a blade, a drawn picture where it hits. A game built for 0.4.23 builds unchanged and looks the same.

**New**

| What | Where |
|---|---|
| `SheetPicture`: one picture out of a sheet, hung in the world, facing the camera, in its own light | [[World]], "A picture out of a sheet" |
| `Ribbon`: a woven stripe in the air that ages and goes; `Tie` it to a thing and it follows without a gap | [[World]], "A ribbon in the air" |
| `CharacterModel.Hand(HandSide)`: the inside of a fist, to put a thing in | [[Characters]], "A thing in the hand" |
| `CharacterModel.Hide(piece)`, `Show(piece)`, `Wears(piece)` | [[Characters]], "CharacterModel" |
| `"takes_shadow": false` on a part of a package: no shadow falls on it. For faces | [[Characters]], "The package" |

**Checks**: eleven new tests, five of them drawn: a sheet shows one picture at a time in its own colours, faces the camera until it is told not to, stands before what it is on; a
ribbon is seen where it was laid and not across a break; a tied one lies where the thing is when the picture is drawn; a face stays lit behind a wall that darkens the body.

## 0.4.23 (December 2026)

A game built for 0.4.22 builds unchanged. Its effects look the same in a room without fog and cleaner in one with fog.

**New**: `BodyEffect.Ward`, a seventh effect over any character: a bell of golden panes that closes with its strength. It is last in `BodyEffect.All`, so a list made from
that has one more line.

**Repaired**: in a scene with fog, the parts of an effect that only add light (rings, helixes, halos, motes, what lies on the ground) got the fog's light added over their whole
mesh, so an empty part of a ring or a bell was a thin film in the air. They take no fog now.

## 0.4.22 (December 2026)

A repair. A game built for 0.4.21 builds unchanged and looks the same.

**Repaired**: a game with Forward+ that changed `Game.Characters.Shading` while a scene's lamps shone on a character crashed when that
scene ended or the game closed. A character that changes between the lamps' layer and the key light's is taken out of sight for the change,
so every lamp lets go of it first.

**Checks**: a drawing test with a lamp and a character who changes shading, and all drawing tests run a second time on Forward+ (on the processor).

## 0.4.21 (December 2026)

For the fights of the turn-based game: what happens to somebody, you see on them. A game built for 0.4.20 builds unchanged and
looks the same.

**New**

| What | Where |
|---|---|
| `CharacterModel.Effects`: six effects over any character, each by strength from 0 to 1 (`BodyEffect.Rage`, `Dimension`, `Stun`, `Heal`, `Broken`, `Demon`), alone or together, gone without a trace at 0 | [[Characters]], "Effects" |
| `Camera.PoseToFrame(bounds, pitch, yaw)`: where `Frame` would put the camera, without moving it | [[Cameras]] |

**Changed behaviour**: none on the screen. Every drawn mesh of a character now carries where its corners are at rest (12 bytes a
corner, about 0.8 MB for a dressed hero, shared by all characters of one package).

**Checks**: seven Godot tests (the six in order, on every part and off again without a node, a material or a glow left behind,
a strength outside 0 to 1 refused, on through new clothing and another shading, two at once and one of them taken off, the rest
places of a whole and of a cut mesh), `PoseToFrame` against `Frame` for 300 boxes, and a scene in `check.sh` that draws two people under each effect on the Compatibility
renderer: every effect changes at least 2 % of the picture and after `Clear` not one pixel differs from the picture before.

## 0.4.20 (December 2026)

For the turn-based game's painted heroes, who sank into the dark rooms they walk through: the light of the room and the
drawn line together. And surfaces that say what they are made of. A package made for 0.4.19 loads and looks the same.

**New**

| What | Where |
|---|---|
| `CharacterShading.LifelikeAndOutline`: lit by the scene's lamps, with the package's line and a thin lighter edge inside it | [[Characters]], "Shading" |
| `"least_share"` in a package's outline: the line is never thinner than this share of the picture's height | [[Characters]], "The package" |
| a surface in `character.json` may say what it is made of: `"matter"` with a kind (`skin`, `cloth`, `hair`, `eye`, `wet`, `plain`), a tone, pictures and amounts | [[Characters]], "Real matters" |
| cloth can let light through (`through`) and carry embers behind it (`glow`, `glow_strength`) | [[Characters]] |

**Changed behaviour**: `CharacterShading.All` has five entries; a list that shows them gets `Lifelike and outline` at its end.

**Checks**: five Godot tests: the new shading keeps line, lamps and layer apart from the other four, a package's smallest
line reaches the shader, a matter's tone reaches it as a colour, a matter stays the same in every shading, and a word its
kind does not know is refused with the surface's name.

## 0.4.19 (December 2026)

For the turn-based game's trailer and its close looks at evidence: a lens that is sharp on one thing. A game built for
0.4.18 builds unchanged and looks the same.

**New**

| What | Where |
|---|---|
| `Camera.Focus`, a `Focus(distance, depth, softness)`: one distance sharp, the rest soft as in a real lens (Forward+ and Mobile) | [[Cameras]] |

**Checks**: two Godot tests: what the lens is set to, that it stays the same lens while the focus moves, and that a
distance that is no number is refused.

## 0.4.18 (December 2026)

For the display cases, bottles and the crystal ball of the turn-based game: a see-through colour lay over things like
grey fog. A game built for 0.4.17 builds unchanged and looks the same.

**New**

| What | Where |
|---|---|
| `Material.Glass(tint, thickness)`: glass that hides nothing and mirrors its room | [[World]] |
| `Material.Glazed`: the same clear coat over any material | [[World]] |

**Checks**: a Godot test for the coat: it only adds, has no colour, leaves the haze alone and comes off again.

## 0.4.17 (December 2026)

For the turn-based game's rooms: a museum at night with real wood, brass, velvet and brick, lit by its own lamps
(owner, 27 December: "I think we need to focus on more realistic, because it's a 3D game we have"). A game built for
0.4.16 builds unchanged and looks the same.

**New**

| What | Where |
|---|---|
| `Material.Relief`, `ReliefDepth`: a normal map, so a flat face takes the light like brick or cloth | [[World]], "A surface that looks real" |
| `Material.Finish`: one picture with shade in red, roughness in green, metal in blue, as glTF files have it | [[World]] |
| `Material.PictureMetres`: the picture laid on from the sides, one per so many metres, for walls and blocks of any size | [[World]] |
| `Material.Sheen`: the soft light along the edges of velvet | [[World]] |
| `ModelPart.Surfaces`, `ModelPart.Dress(surface, material)`: the materials of a model file by name, each dressed on its own | [[World]], "Models" |
| `Atmosphere.CornerShade`, `BouncedLight`, `Mirroring`, `Haze`: shade in corners, light thrown on by lit surfaces, reflections of what is on screen, air that lamps shine in (Forward+) | [[Lighting]], "The air of a room" |
| `RoomReflection`: what shiny things in a room mirror, taken once when it is built | [[Lighting]] |
| `Lamp.FlameSize`, `Light.Highlight`, `Light.InHaze`: soft shadow edges, how strongly a lamp glints, how much it lights the haze | [[Lighting]] |
| `CharacterShading.Lifelike`: characters lit by the scene's own lights, softly, without a drawn line | [[Characters]], "Shading" |
| `CharacterModel.Light`: a tint for one character from the place it stands in | [[Characters]] |

**Changed behaviour**: `CharacterShading.All` has four entries; a list that shows them gets `Lifelike` at its end.

**Checks**: Godot tests for every new property, a model dressed by its surfaces' names, the room reflection and a
character's tint on its body, its line and what it puts on later; a drawing test that reads a relief's light and dark
half from Godot's picture.

## 0.4.16 (November 2026)

For the turn-based game's moves: a figure that changes place in a fight walks or runs there in a clip made in
Blender, instead of popping from one spot to the next. A game built for 0.4.15 builds unchanged and looks the same.

**New**

| What | Where |
|---|---|
| `Clips.HasTravel(name)` and `Clips.Travel(name, seconds)`: a clip played once carries the character along a path the package gives (`"travel": {"step": ..., "points": [[right, forward], ...]}`), right and forward of where it started, times the package's scale | [[Characters]], "A clip that carries the character along a path" |
| `Clips.Moment`: how many seconds of the clip that plays now have played | [[Characters]] |
| `OrbitDemo --moves <package>` and `scripts/moves-shot.sh`: every clip of a package that travels, played from one spot with the character moved along its path | [[Run the Sample]] |

**Changed behaviour**: a character package with a bad travel (not starting at `[0, 0]`, points that do not cover the
clip one per frame, a step of 0 or less, a point that is not two finite numbers, a travel on a loop) is refused when
it is loaded, with the clip's name. No package had a travel before.

**Checks**: Godot tests for the path at five moments of a clip and at the package's scale, the moment while a clip
plays, `Current` once a clip played once has ended, and each refused travel; the moves demo in `check.sh` when a
package with a travel is there.

## 0.4.15 (November 2026)

For the turn-based game's road, walked: a night street you walk through in third person and the city's map on M. A
game built for 0.4.14 builds unchanged and looks the same.

**New**

| What | Where |
|---|---|
| `Prism`: an upright block with 3 to 64 flat sides, `new Prism(8, 2.1f, 0.3f, stone)` for an eight-sided stone; a side faces `-Z`; picked by its real shape. Its maths is `Prism3` with `Ray3.Intersect(prism)` | [[World]], [[Mathematics]] |
| `Fog.Between(color, from, to)`: haze that leaves everything nearer than `from` alone and is all of its colour from `to` on (Godot's depth fog) | [[Lighting]], "Haze between two distances" |
| `Material.GlowingPicture(picture, strength)` and `Material.PictureGlows`: a picture that glows in its own colours (a lit sign at night) | [[World]], "A sign that glows, seen from both sides" |
| `Material.BothSides`: both sides of each face drawn (a sign seen from up and down the street) | [[World]] |
| `Material.Order`: the order of see-through things, a higher order on top whatever the distance (pictures lying on one another) | [[World]], "One picture over another" |
| `Clips.Metres(name)`: how far one loop of a walking clip carries the character, from its package; `Clips.Speed`: the clips' playing speed, negative backwards | [[Characters]], "Walking at the speed of the feet" |
| `Game.Scenes.SetAside()` and `IsSetAside(scene)`: the top scene leaves the stack but keeps its world; pushed again it comes back as it was (`Resume()`, not `Enter()`). A map opened and closed with M is built once | [[Scenes]], "A scene you come back to" |
| `OrbitDemo --street <package>` and `scripts/street-shot.sh`: a night street and its map built from these pieces, walked by input fed from code | [[Run the Sample]] |

**Changed behaviour**: a character package that gives `"metres"` to a clip that does not loop, or 0 or less, is
refused when it is loaded (the turn-based game's packages give it to their `walk` loops only).

**Checks**: pure tests for `Prism3` and the ray (300 seeded rays against 300 seeded prisms, each hit on the surface
with nothing of the prism before it); Godot tests for the stone's mesh, the fog's settings, the materials and the
walking clip; drawing tests that read Godot's picture for the haze, the order, both sides, the glowing picture and the
stone's faces; the street in `check.sh` when a package with a walk clip is there.

## 0.4.14 (November 2026)

For the turn-based game's tour: the game plays itself through every feature and takes its own pictures. A game built
for 0.4.13 builds unchanged, and a game that never calls `Game.Driver.TakeOver()` reads its keyboard and mouse as
before.

**New**

| What | Where |
|---|---|
| `Game.Driver` (`InputDriver`): `TakeOver()`, `MoveTo(point)`, `Press` and `Release` of a mouse button or a key, `Scroll(steps)`, `GiveBack()`, `IsDriving`. Input fed from code that the game reads as real input, seen in the next frame in the order it was fed, in the game's screen units also in a window that scales and beside a side room; while it drives, the real keyboard and mouse are set aside | [[Input]], "Feeding input from code" |
| `Game.Arguments`: what the game was started with after Godot's own arguments (`-- --tour shots`), in every scene; until now only `Main` had them, as `Arguments` | [[Scenes]] |
| `Game.Exit(code)` and `Game.ExitCode`: quit with an exit code from 0 to 125; the first code given is kept. `Game.Exit()` is `Exit(0)` | [[Scenes]] |

**Documented**: a frame saved in a window that scales has the window's size without the bars; with a side room the
picture is wider than the window's shape (1920 by 863 for the demo's 1600 by 720 in a 1920 by 1080 window). See
[[Screen]], "Screenshots".

**Checks**: the Godot suite's `Driving` tests (fed input against the same input sent as Godot events, on 300 seeded
scripts; taking over, giving back, the errors, what is under the fed pointer), and a fed run in `check.sh`
(`scripts/feed-orbit.sh`): the demo plays itself from code in a 1920 by 1080 window with a side room, its hover looks
are measured in its pictures, and it quits with the exit code it was given. How to run a game this way:
[[Testing]], "Driving a game from inside".

## 0.4.13 (November 2026)

From the review of 0.4.11 and 0.4.12. A game built for 0.4.12 builds unchanged.

**Changed behaviour**

| What | Before (0.4.12) | Now |
|---|---|---|
| outlined text that is see-through: faded with `Fade`, or with a letter or outline colour below alpha 1 | each letter's outline drawn and faded on its own: the outline showed through faded letters and was stronger where two letters' outlines met | drawn as one picture and laid on once ([[Screen]], "Fading a group"): the letters' colour inside the letters, the outline's colour only round them, an even band. Floating numbers that fade out keep clean digits; a see-through letter colour shows what is under the text, not the outline. Each such text costs Godot one more pass |
| how the overlay is drawn | Godot's `CanvasItem` draw calls on one node | the same calls through Godot's `RenderingServer`, onto the node's own canvas item and, after see-through outlined text, onto further items in call order. The art frame is the same pixel for pixel apart from that text |

**Fixed in the documents**

| What | Where |
|---|---|
| a see-through material (`ClearParts`, or a `Color` with alpha) throws no shadow whatever `CastsShadow` says, writes no depth, and is drawn after the solid things, farthest centre first, so pictures lying on each other round one centre are ordered by their lift | [[World]] |
| the anisotropic filter of 0.4.11 is on the texture of every `Material`, not on every texture | [[World]], [[Decisions]] 89 |
| overlapping outlines were "darker" in the text style table; they were stronger (lighter on a dark panel), and are gone now | [[Screen]] |

**Checks**: tests that read Godot's picture run in a pass of their own (`[Draws]`, [[Testing]]): how far an outline
reaches, a faded outlined word as one picture. The art frame has a mirrored frame and a faded pair that
`scripts/text-fade-check.py` measures.

## 0.4.12 (November 2026)

A fix the turn-based game's floating numbers need. A game built for 0.4.11 builds unchanged.

**Changed behaviour**

| What | Before (0.4.11) | Now |
|---|---|---|
| `TextStyle.Outline` | reached half as far as it says (`Outline: 3f` gave about 1.5 pixels round each letter) | reaches as far as it says: `Outline: 3f` is 3 pixels round each letter, also in a group that scales the text. A game that liked the thinner line halves its `Outline` |

## 0.4.11 (November 2026)

Three small things the turn-based game's screen art needs. A game built for 0.4.10 builds unchanged.

**New**

| What | Where |
|---|---|
| `Material.ClearParts`: a texture's clear parts are left out, so a picture with alpha (a chalk ring) lies on a floor and the floor shows through | [[World]] |
| `FrameFill.Mirror`: a part repeated at its own size with every second copy turned over, so paper with blotches shows no seam at each repeat | [[Screen]] |
| `Canvas.Ascent(size, font)`: how far letters reach above their foot, to set a line on its foot (`y = foot - Ascent`) | [[Screen]] |

**Changed behaviour**

| What | Before (0.4.10) | Now |
|---|---|---|
| filtering of the texture of a `Material` (shapes and model parts painted with one) | with its smaller copies, the same in every direction, so a thin line seen at a low angle faded | anisotropic (Godot's level, 4x by default): a ring lying on the floor keeps its line from a fight camera. A model's own materials, the characters' pictures and the overlay keep their own filtering |

## 0.4.10 (November 2026)

A fix for 0.4.9's shading, from its review. A game built for 0.4.9 builds unchanged.

**Changed behaviour**

| What | Before (0.4.9) | Now |
|---|---|---|
| shadows of the scene's directional lights (the ground's shadows under the `Sun`) while characters are shaded | hard edges, in steps of about 8 screen pixels | the game's own soft filter, as under `Flat` |
| the key light's own shadow | hard through the global filter | a clean edge of its own (blur 0.1, bias raised to match) |
| the directional shadow map while characters are shaded | the game's size, split between `Sun` and key light | twice the game's size, so the `Sun` keeps the detail it has under `Flat` (128 MB of graphics memory at Godot's default size); the game's size again under `Flat` and when the content closes |

**Fixed**

| What | Where |
|---|---|
| `Game.Characters.KeyLight` was documented, and refused in its error message, as "z into the picture"; into the picture is negative z, as `AsDesigned` (0.55, -0.6, -0.75) shows. A test now checks that a light with a negative z lights a face turned to the camera | [[Characters]] |

The packages of the turn-based game were exported again on the same day: a cap's peak and a hat's brim throw no
shadow, as in Blender (a part of their own with `"shadow": "off"`), so the broad shade over the eyes is gone.

## 0.4.9 (November 2026)

Shading for characters, as a choice. A game built for 0.4.8 builds unchanged and looks the same: the default is
`Flat`, the look of 0.4.2 to 0.4.8.

**New**

| What | Where |
|---|---|
| `Game.Characters` (`CharacterLighting`): `Shading` and `KeyLight` for every character at once | [[Characters]] |
| `CharacterShading.Flat`, `TwoTones`, `TwoTonesAndOutline`, `CharacterShading.All` (in that order) and `Name` | [[Characters]] |
| `CharacterLighting.AsDesigned`: the key light the characters were designed under, the start value | [[Characters]] |
| `OrbitDemo --shading <content folder>` and `scripts/shading-shot.sh`: the same character in the three shadings, checked against its package's tones | [[Run the Sample]] |

**Changed behaviour**

| What | Before (0.4.8) | Now |
|---|---|---|
| `Sun`, `Lamp`, `Spotlight` | lit every layer | light everything but characters; characters still throw their shadows in them. Characters were unshaded before, so nothing shows this unless a game shades them |
| the outlined parts of a character | loaded as they are | get a second normal per corner for the line (the average where corners meet); the shading normals and the look under `Flat` are unchanged |
| shadows of directional lights | the project's soft filter | hard edges while characters are shaded, the project's filter again under `Flat` |

The two-tone shader, the line and the key light are the ones of 0.4.0 (tag `v0.4.0`), with four changes: the key
light turns with the camera; only the key light picks the tones (in 0.4.0 a scene's `Sun` added to them); the line
stays closed at hard edges; and the shadow bias is smaller, because with Godot's default most of a thin cap peak's shadow
was lost on Forward+ while Compatibility showed it.

## 0.4.8 (November 2026)

A fix for 0.4.7's smooth edges. A game built for 0.4.7 builds unchanged.

**Changed behaviour**

| What | Before (0.4.7) | Now |
|---|---|---|
| `FillCircle`, `FillTriangle`, `FillPolygon` with smooth edges | faded to half on the outline, so parts of one colour that meet showed a thin line between them | solid up to the outline, with a band one screen pixel outside it: parts that meet join without a line; each shape reaches half a pixel further than in 0.4.7 |
| the same in a group that scales one way more than the other | a band wider one way than the other (2.45 px and 0.41 px under `Scale(6f, 1f)`), too few sides on a long oval | one screen pixel on every side; a circle's sides follow its longest axis |
| `DrawFrame` with `Repeat` or `RepeatWhole` | any number of parts (a 1 px middle over 2000x2000 took a second) | more than 16,384 parts throws, naming the count |
| `DrawDashedLine` | any number of dashes | more than 4,096 dashes and gaps throws |
| `TextFits` | the font's whole line height had to fit, the outline was not counted | the width with the outline on both sides, and a box at least `size` plus twice the outline tall |

A shape of one colour laid edge on edge over a shape of another colour still shows up to a quarter of the lower
colour along that one line; [[Screen]] ("Smooth edges") says how to draw such icons.

## 0.4.7 (November 2026)

Art on the overlay. Every call of 0.4.6 is still there and does what it did; a game built for 0.4.6 builds unchanged.

**New**

| What | Where |
|---|---|
| `canvas.DrawTexture(texture, target, tint, opacity)` and `DrawTexture(texture, source, target, tint, opacity)`: a picture, or a part of one, into a rectangle | [[Screen]] |
| `canvas.DrawFrame(texture, borders, target, edges, middle, tint, opacity)` with `FrameBorders` and `FrameFill` (`Stretch`, `Repeat`, `RepeatWhole`): a frame whose corners keep their size | [[Screen]] |
| `canvas.DrawLine(points, color, thickness)`: one line through many points; `canvas.DrawDashedLine(from, to, color, thickness, dash)` | [[Screen]] |
| `TextStyle` (`Spacing`, `Outline`, `OutlineColor`, `Bold`, `Slant`) for `DrawText`, `DrawParagraph`, `MeasureText`; `canvas.TextFits(text, box, size, style, font)` | [[Screen]] |
| `canvas.Fade(opacity)` and `canvas.Opacity`: everything drawn after it in the group, at that opacity | [[Screen]] |
| `canvas.SmoothEdges`: `false` draws filled shapes hard-edged, as before | [[Screen]] |
| `Game.Graphics.OverlayEdges` and `GraphicsSettings(..., OverlayEdges)`: 2D multisampling (Forward+ and Mobile only) | [[Screen]] |

**Changed behaviour**

| What | Before (0.4.6) | Now |
|---|---|---|
| `FillCircle`, `FillTriangle`, `FillPolygon` | stair-stepped edges | a smooth edge one screen pixel wide, also inside scaled groups |
| text inside a group that scales it | stretched, soft | drawn for its size, sharp |
| pictures on the overlay shown smaller | (no pictures) | drawn through their mipmaps |

The shapes cover the same area as before; their edge is now half a pixel in and half a pixel out instead of a
step. `canvas.SmoothEdges = false` gives the old edge back. (0.4.8 moves the band outside the outline: parts that
met showed a line.)

## 0.4.6 (November 2026)

**New**

| What | Where |
|---|---|
| `CharacterClips.Play(name, from)`: a clip started some seconds in | [[Characters]] |
| `CharacterClips.Hold(name, at)`: one moment of a clip, held still | [[Characters]] |

## 0.4.5 (November 2026)

**New**

| What | Where |
|---|---|
| `Game.Graphics` and `GameBuilder.Graphics(new GraphicsSettings(...))`: smoothing of edges (`Edges`), of the finished picture (`Picture`) and the size the world is drawn at (`RenderScale`) | [[Screen]] |
| `Game.Display.SideRoom`: a strip kept free at the right of the window for a panel; the picture moves over and every scene's camera with it | [[Screen]] |

**Unchanged for games**: everything is off until a game asks. `Camera.Projection`, `FieldOfView`, `Near` and
`OrthographicSize` read and write as before.

## 0.4.4 (November 2026)

**New**

| What | Where |
|---|---|
| `WindowSettings(..., ScalesWithWindow: true)`: the game keeps the size it was laid out for, and the picture is scaled to the window (bars at the sides for a window of another shape) | [[Screen]] |

Off by default: a window that does not ask for it behaves as before, and `Game.ScreenSize` follows it.

## 0.4.3 (November 2026)

**Changed behaviour**

| What | Before | Now |
|---|---|---|
| a character whose clip is shorter or longer in its body file than its description says | loaded, and played what the file held | refused when it is loaded: the clip's name, its length in the file, the length described |
| a character or a clothing piece that is refused | left its loaded nodes behind | leaves nothing behind |
| `Wear` of a piece that is refused | had already taken off what was in its slot | the character stays as it was |

The turn-based game's first packages held one pose per clip: an export fault that nothing measured. A package that
loaded before and is refused now has that fault; export it again. Everything else is as in 0.4.2.

## 0.4.2 (November 2026)

**Removed**

| What | Instead |
|---|---|
| `CharacterModel.Wash(colour, amount)` | nothing: a character shows what its package holds. A different look is made in Blender |

The owner saw a character greyed by `Wash` and asked for the models as made in Blender, "not any extra effects".
Everything else is as in 0.4.1.

## 0.4.1 (November 2026)

**Changed behaviour**

| What | Before (0.4.0) | Now |
|---|---|---|
| how a character is drawn | two tones picked by a `KeyLight`, with an outline | the plain colours and pictures of its package, no light and shade, no outline |
| `KeyLight` | a light for characters only | gone: nothing lights a character |
| parts that only throw a shadow onto the character | threw it | not drawn |

The owner asked for the models to be loaded first and shading later. Everything else from 0.4.0 stays: packages,
clothing, clips, faces, `Wash`. The shading of 0.4.0 is at tag `v0.4.0`.

## 0.4.0 (November 2026)

**New**

| What | Where |
|---|---|
| `Game.Content.Character(folder)`: a character made in Blender, loaded with its rig, its look and its clips | [[Characters]], [[Content]] |
| `CharacterModel`: `Wear`, `WearOutfit`, `TakeOff` (clothing as separate files on the character's own rig, the covered skin hidden), `Wash`, `Height` | [[Characters]] |
| `CharacterClips`: `Play`, `Then`, `Current`, `Blend`; a clip also shows the faces it names | [[Characters]] |
| `KeyLight`: the light that decides which side of a character is lit, and falls on characters only | [[Characters]] |
| a twelfth library and package, `Evil.Engine.Characters` | [[Architecture Overview]] |

**Unchanged for games**: every namespace and every public type from 0.3.0. A game that shows no characters only
changes its version number.

**For the engine's own code**: 92 plain and 124 Godot tests; the character tests build their own small character
in code, so the engine carries no art.

## 0.3.0 (November 2026)

**New**

| What | Where |
|---|---|
| `dotnet new evil-game`: a new game in one command, with the code style in its build | [[Make a Game]] |
| `Grid` and `Cell`: a board on the ground, cell under a point, neighbours, shortest `Path` around blocked cells, `Reachable` for move range, `Bounds` | [[Mathematics]] |
| `Camera.Frame(bounds, pitch, yaw)`: the whole box in view in one call | [[Cameras]] |
| `SelfOrAncestor<T>()`: the clicked object or the nearest group around it of that type | [[World]], [[Input]] |
| `RoundShape`: the base of `Cylinder` and `Cone` (`Height`) | [[World]] |
| one start line from the engine, before the first scene: `Evil Engine 0.3.0: "title" WxH, first scene X, content ...` | [[Scenes]] |
| a [[Scenes]] note: a scene's life, `Game`, helper classes, logging | [[Scenes]] |

**Changed behaviour**

| What | Before | Now |
|---|---|---|
| NaN, infinity and impossible values (zero-length directions, negative radius or distance, time going back) in maths, motion, picking and world transforms | passed on silently, things vanished | refused where they enter, with the value, the object's name and what to do |
| `Pose.ToWorld(pose)` with an unevenly scaled parent and a turned child | a wrong (skewed) result | refused: use `WorldObject.ToWorld` for points |
| `Pose.ToLocal` with a zero scale | infinity | refused |
| picking while any object is scaled to zero | every click threw | that object is skipped |
| a ray grazing a small sphere far away | could miss | hit (the gap is measured at the closest point) |
| a model loaded from a `.glb` file outside the Godot project | parsed on every `Model(...)` call | parsed once, a fresh copy per call |
| error messages | said what went wrong | also say what to do next |

**Unchanged for games**: every namespace and every public type from 0.2.0. The libraries now keep their files in
folders by meaning (see [[Architecture Overview]]), which a game does not see.

**For the engine's own code**: the clean-code rules and their check ([[Clean Code]]); 92 plain and 113 Godot tests,
about a third of them property tests that try hundreds of random inputs each ([[Testing]]).

## 0.2.0 (November 2026)

The engine moved to Godot 4.7.2 for a full 3D game: eleven numbered libraries, world objects in groups, shapes,
materials, textures and models, cameras and the orbit camera, lights and atmosphere, input and picking, the screen
and its 2D overlay, motion and audio. See [[From MyGameFrameWork]].
