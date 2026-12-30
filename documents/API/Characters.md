---
tags: [api, characters]
aliases: [CharacterModel, HandSide, Clothing, Clips, CharacterShading, CharacterLighting, Shading, Key light, Outline, BodyEffect, BodyEffects, Effects]
---

# Characters

Library `Evil.Engine.Characters` (`src/10_Characters`). A character is designed in Blender: its body, rig, clothing,
colours and animations. The engine loads what was designed and uses it. It never shapes, colours or
animates a character itself.

```csharp
CharacterModel detective = World.Add(Game.Content.Character("characters/young-man"));
detective.WearOutfit("detective");
detective.Scale = new Vector3(0.5f, 0.5f, 0.5f);
detective.Clips.Play("guard-enter");
detective.Clips.Then("guard");
```

![[r27-characters.png]]

Seven looks from four packages, three stances from the clips (guarding, standing, sheltered). Every colour is the
package's own.

> [!note] Only what Blender made
> The owner: "I just want the original models we made in Blender load in, that's all. Not any extra effects."
> A character is drawn in the colours and pictures of its package. No scene light, fog or code tints it: `Wash`,
> which faded a character toward a colour, is gone since 0.4.2. A game that wants a character to look different asks
> for it in Blender.
>
> Since 0.4.9 a game chooses how much of the designed look it shows (owner, 2026-11-28: "now apply shading"): the
> plain colours (`Flat`, the default), or the two tones and the outline the character was designed with. Both come
> from the package; the engine adds no colour of its own.
>
> Since 0.4.21 there are effects too, because the owner asked for them in newer words (2026-12-29: "it could be also a
> character effect. For example, someone put you in dimension space, or they stun you, or they get healed, or they get
> the boost of rage"). They lie **over** the model while something happens to somebody and leave nothing behind: the
> model itself stays as Blender made it, and a game that asks for no effect sees none.

## CharacterModel

A `WorldObject` like any other: `Position`, `Rotation`, `Scale`, `Visible`, `Destroy()`. It faces `-Z`, as
everything in the engine does, whichever way it faced in Blender. Each `Game.Content.Character(...)` call gives a
character of its own; two from one package share the files, not the clothing or the clip.

| Member | What |
|---|---|
| `Height` | how tall it stands in metres at scale 1, to size it for the game |
| `Clothing`, `Outfits` | the names its package brings |
| `Wear(piece)` | puts one piece on. A piece has a slot (`head`, `outer`, `feet`, ...): a second piece for the same slot takes the first one off |
| `WearOutfit(outfit)` | puts on every piece of a named outfit |
| `TakeOff(piece)`, `Worn`, `Wears(piece)` | takes a piece off; what it wears now |
| `Hide(piece)`, `Show(piece)` | out of sight and back, still worn: a sword that comes out of its scabbard (since 0.4.24) |
| `Hand(side)` | the hand as a `WorldObject` to put a thing in, see below (since 0.4.24) |
| `Clips` | the animations on its rig, see below |
| `Effects` | what has come over it: rage, a stun, a rift under its feet, see "Effects" below (since 0.4.21) |
| `Source` | where it was loaded from |

A piece that cannot be put on (its file lacks a part, or hangs on a bone the rig does not have) is refused with
the name of what is wrong, and the character stays as it was.

Clothing is not a paint job and not part of the body. Each piece is its own file, skinned to the same bones, and
`Wear` hangs it on the character's own rig, so it moves with every clip. A piece also says which skin it covers
and which shapes it needs (a hat presses the hair): the engine hides that skin and sets those shapes while the
piece is worn, and undoes both when it comes off.

### A thing in the hand

```csharp
WorldObject letter = hero.Hand(HandSide.Right).Add(envelope);
```

`Hand` gives the inside of the closed fist, in every clip where the hand is: up (`+Y`) comes out at the thumb, forward (`-Z`) goes on along the fingers.
A torch stands up in it, a pistol points where the fist points. The place is worked out from the wrist and the first joints of the index and the little finger, so it fits every
rig with those names; a rig without the hand is refused with the name of the bone it lacks.

A thing that belongs to the character (a sword, a pistol) is better made in Blender as a piece of clothing on the
hand's bone: it is lit, drawn and outlined like the rest. `Wear` it, `Hide` it until it is needed.

## Clips

| Member | What |
|---|---|
| `Names`, `Has(name)` | the clips of this character |
| `Play(name)` | crosses over to a clip and drops anything that was waiting. A clip loops when its package says so; otherwise it stops on its last pose |
| `Play(name, from)` | the same, starting that many seconds into the clip: several characters with the same standing loop need not move in step |
| `Hold(name, at)` | shows one moment of a clip and stays there, until `Play` runs a clip again: someone who must lie still |
| `Then(name)` | plays this clip when the current one ends: `Play("guard-enter")`, `Then("guard")` |
| `Current` | the clip that plays, `null` when none does: a clip played once with nothing waiting after it leaves it `null` when it ends (it keeps its last pose), and so does `Hold` |
| `Moment` | how many seconds of `Current` have played, 0 when none plays: the root of a character carried by a clip follows `Travel(Current, Moment)` (since 0.4.16) |
| `Seconds(name)`, `Loops(name)` | what the package says about a clip |
| `Metres(name)` | how far one loop of a walking clip carries the character, at scale 1 (the package's `"metres"` times its `"scale"`, as `Height` is); 0 for a clip that does not walk (since 0.4.15) |
| `HasTravel(name)`, `Travel(name, seconds)` | whether a clip played once carries the character along a path, and where it has carried it at that moment of the clip: right and forward of where it started, in metres at scale 1 (the package's `"travel"` times its `"scale"`), along straight lines between the package's points; nothing for a clip without a travel (since 0.4.16) |
| `Blend` | seconds to cross from one clip into the next, 0.25 at first |
| `Speed` | how fast the clips play: 1 as made, 0.5 at half speed, 0 stands still, -1 backwards (a walk played for a step back). For every clip of this character (since 0.4.15) |

### Walking at the speed of the feet

A walking clip is a walk on the spot: the game moves the character. The package says how far one loop carries it
(`"walk": {"seconds": 2.8, "loops": true, "metres": 4.899}`, measured by the export on the balls of the feet while
they are down), so the game moves it as fast as its feet go and they do not slide:

```csharp
CharacterModel hero = World.Add(Game.Content.Character("characters/postman"));
float speed = hero.Clips.Metres("walk") / hero.Clips.Seconds("walk") * hero.Scale.Y;
hero.Clips.Play("walk");
hero.Position += hero.Forward * (speed * time.DeltaSeconds);
```

Standing still again is `hero.Clips.Play("stand")`: the two loops cross in `Blend` seconds. A step back is the walk
with `Clips.Speed = -1f` and the character moved the other way at the same speed; set `Speed` back to 1 for the next
clip. Only a loop carries a character: a package that gives `"metres"` to a clip that does not loop, or 0 or less,
is refused when it is loaded, with the clip's name. The turn-based game's four heroes have a `walk` since their packages were exported
again on 2026-11-29 (in `turn-based-game-data/packages`, not yet in the game's content): the Postman 4.899 m a loop of
2.8 s (1.75 m/s), Angus 4.319 m in 3.2 s at scale 1.06, Albright the same at 0.95, Beatrice 2.184 m in 2.8 s at 0.9.

### A clip that carries the character along a path

A clip played once can move the character somewhere: three running steps to stand in front of a friend, quick steps
back to its own place. It is baked in place in Blender, footsteps and all, and the path its feet took goes into the
package beside it, one point per frame, right and forward of where the character stood, in the file's metres:

```json
"guard-in-left": {"seconds": 1.5, "loops": false, "travel": {"step": 0.0333, "points": [[0.0, 0.0], [-0.01, 0.0], ...]}}
```

The game moves the character's root along it, turned the way the character faces, so the feet stay where they step:

```csharp
Vector3 start = hero.Position;
hero.Clips.Play("guard-in-left");

if (hero.Clips.Current == "guard-in-left")
{
    Vector2 path = hero.Clips.Travel("guard-in-left", hero.Clips.Moment) * hero.Scale.Y;
    hero.Position = start + (hero.Right * path.X) + (hero.Forward * path.Y);
}
```

When the clip has ended, `Current` is no longer its name (`null`, or the clip `Then` queued) and the character stands
at the path's end, `Travel(name, Seconds(name))`. A game that wants it on an exact spot spreads the last few
centimetres over the path. Only a clip played once carries a character along a path; a package whose travel does not
start at `[0, 0]`, does not have a point for every frame (its points times `step` must cover the clip's seconds, to a
twentieth of a second), has a step of 0 or less, a point that is not two finite numbers, or a travel on a loop, is
refused when it is loaded, with the clip's name. `OrbitDemo --moves <package>` plays every clip of a package that
travels and moves the character along it.

A clip moves the bones and the shapes of the face. It also names the face to show at each moment (a blink, a
frown): the engine swaps the eye and face pictures at those moments.

A clip must be as long in the body file as its description says, to a twentieth of a second. If it is not, the
character is refused when it is loaded, with the clip's name and both lengths. The first packages of the
turn-based game held one pose per clip (0.03 s) under a description of 8 s, and loaded without a word: a figure
changed pose and never moved. Since 0.4.3 that cannot load.

## Shading

```csharp
Game.Characters.Shading = CharacterShading.TwoTonesAndOutline;
Game.Characters.KeyLight = new Vector3(0.55f, -0.6f, -0.75f);
```

![[r35-shading.png]]

The Postman of the turn-based game in each shading, made by the engine (`scripts/shading-shot.sh`, Forward+ on the
graphics card): both figures, the face, a bare hand on the bag. Under the cap only a thin shade lies on the
forehead, as in Blender: the peak throws no shadow, the shorter slab under it does (the package since 2026-11-28,
see "The package" below).

| Member | What |
|---|---|
| `Game.Characters.Shading` | the shading of every character, at once: one of `CharacterShading.All`. Characters already in the world change on the next frame, in the middle of a clip, dressed or held still; nothing is loaded again |
| `CharacterShading.Flat` | the package's plain colours and pictures, no light, no line. The default, so a game that does not ask looks as before |
| `CharacterShading.TwoTones` | each surface in its lit colour where the key light falls on it and its shade colour where it does not or where a shadow lies; the rim and the pictures as the package says |
| `CharacterShading.TwoTonesAndOutline` | the same with the package's dark line around every part the package outlines: the full designed look |
| `CharacterShading.Lifelike` | the scene's own lights light the character: soft from light to dark, in each lamp's colour, with the shadows that fall on it and no drawn line. The key light is off. For a scene with real-looking surfaces, where a drawn figure would look pasted in; a scene without lights shows it dark (since 0.4.17) |
| `CharacterShading.LifelikeAndOutline` | the same light, with the package's dark line around every part the package outlines, a thin lighter edge in the surface's own colour just inside it, and a little light of its own, so a figure stands clear of a dark room or a wall of its own colour (since 0.4.20) |
| `CharacterShading.All` | the five in that order, for a list a player chooses from; `Name` is what to show ("Flat", "Two tones", "Two tones and outline", "Lifelike", "Lifelike and outline") |
| `character.Light` | a tint over one character, its line and all it wears, from the place it stands in: every colour is multiplied by it. White at first. For the drawn shadings, whose colours do not follow the scene's lamps (since 0.4.17) |
| `Game.Characters.KeyLight` | the way the key light falls, **as the camera sees it**: x to the right, y up, **negative z into the picture** (a positive z falls toward the viewer and lights the characters from behind). It turns with the camera, as the light did in Blender. `CharacterLighting.AsDesigned` (0.55, -0.6, -0.75), the start value, is the light the characters were designed under: from the viewer's upper left |

The two tones are exactly the package's: measured on the Postman's face, the skin is `#F9E4D4` lit and `#DDB8B6` in
shade, the coat `#293354` and `#1B233B`, the scarf `#C0392F` and `#8C2720`, the outline `#3F2738`, each the package's
colour to the last digit on Forward+ (within 2 of 255 on Mobile, within 3 on Compatibility, as for `Flat`).

The key light is the engine's own: it lights characters only, and only characters throw shadows in it, so a hat
shades a face and an arm shades a coat, while the ground stays as the scene's `Sun` lights it. The scene's lights
(`Sun`, `Lamp`, `Spotlight`) do not light characters, except under `Lifelike` and `LifelikeAndOutline`; a character still throws its shadow on the
ground in the `Sun`. The key light's own shadow has a clean edge: its blur is a tenth of Godot's (the soft filter breaks the edge
between two tones into dots), with its bias raised by the same factor (Godot scales a directional light's bias with
its blur; a blur of zero gave stripes of shadow acne), so a satchel's flap still throws its small shadow. Every other light keeps the game's soft filter. Godot shares
one shadow map between the directional lights that throw shadows, so while characters are shaded the engine makes
that map twice as large: the scene's `Sun` keeps the shadow detail it has under `Flat` (as wide, and finer the other
way), and the ground's shadows look as they do under `Flat`. That costs graphics memory (8192 by 8192 at 16 bits,
128 MB, for Godot's default size) and goes back to the game's size under `Flat`.

Parts that exist only to throw a shadow (a slab under a cap's peak, a shape under the jaw) throw it in the key light
and are never drawn; with `Flat` they do nothing.

## Effects

```csharp
hero.Effects[BodyEffect.Rage] = 0.75f;
hero.Effects[BodyEffect.Heal] = 0.9f;
hero.Effects[BodyEffect.Rage] = 0f;
hero.Effects.Clear();
```

![[r47-effects.png]]

The Postman and the strongman under each effect at three quarters of its strength, drawn by the engine
(`scripts/effects-shot.sh`). Nothing about an effect is in the package: it is worked out from the body, so it fits every
character, whatever they wear and however they stand.

| Effect | What it looks like |
|---|---|
| `BodyEffect.Rage` | the body in black, red and white-hot, drawn flames that climb off it, sparks, a scorched floor |
| `BodyEffect.Dimension` | a hole into a starry nowhere opens behind and under the character, who becomes a window into it |
| `BodyEffect.Stun` | stars circle the head and the colour begins to drain; from a third on sparks crawl over the body and two ghosts of it sway to the sides |
| `BodyEffect.Heal` | two strands of light wind up round the body, a circle on the floor, crosses that rise, a band of light that passes over |
| `BodyEffect.Broken` | the body cracks like porcelain over something that glows, and pieces of it come loose |
| `BodyEffect.Demon` | the character's own shadow stands up behind it, horned, with claws over its shoulders and eyes that look at you |
| `BodyEffect.Ward` (since 0.4.23) | a bell of golden panes round the character, a circle drawn on the floor, a little gold on the edges of the body. Its strength is how far it has closed: at a third it stands to the hips, at two thirds to the chest, at 1 it is shut over the head |

| Member | What |
|---|---|
| `Effects[effect]` | how strong it is, from 0 (not there) to 1 (all of it). Setting it puts the effect on, changes it or takes it off, at once: a game that wants it to grow sets it a little higher every frame. Anything that is not a number from 0 to 1 is refused with the effect's name |
| `Effects.Shown` | the effects that are on, in the order they came |
| `Effects.Clear()` | takes every effect off |
| `BodyEffect.All` | the seven in the order of the table, for a list to choose from; `Name` is what to show |

- **Several at once** lie over each other: rage, a demon and the other side colour the body, a stun lies over those, cracks
  over a stun, and light over everything.
- **An effect follows the character**: its clip, its place and its size, new clothing, another shading, a body that lies on the
  floor. It stands upright round somebody who lies down.
- **It is in the world, not on the screen**: a wall or a friend in front hides it, it lights the room a little in its own
  colour (a lamp of its own without shadows), and any number of characters can have one.
- **It throws no shadow and costs nothing while it is off.** On, it draws the character two to seven times more; the first time
  each effect is used Godot has to prepare its shaders, so a game that minds a hitch shows them once while it loads.
- Made for Forward+ with `ToneMapping.Filmic` and some `Glow`, which the bright parts bloom in. On the Compatibility renderer
  they work and come out darker.

## The package

`Game.Content.Character("characters/young-man")` names a folder:

```
young-man/
  character.json     what Blender says about this character
  body.glb           rig, skin, head, hair, eyes, and the clips
  clothing/*.glb     one file per piece, on the same bones
  pictures/*.png     what is painted on face, eyes, skin and cloth
```

`character.json` is written by the export step, never by hand. It lists, per mesh, each surface's colours, its
inside colour and its painted pictures; per piece its slot, the skin it hides and the shapes it sets;
the outfits; the clips with their faces; the outline's colour and width in metres, and if the package wants it a
`"least_share"`: the line is never thinner than that share of the picture's height, however far away the character stands
(0.0019 is two pixels of 1080), so it stays thin up close and does not vanish across a room. A file in a format this engine does not
read, a part the model file does not have, a bone the rig does not have, a clip that is not as long as described:
each is refused when the character is loaded, with the name of what is wrong.

The packages of the turn-based game are made by `character/game-export.sh` in the character design research
project, from the Blender files of the saved models.

> [!note] What throws a shadow is the package's word
> In Blender a cap's peak or a hat's brim throws no shadow; a shorter slab under it (`cap-shade`, `bowler-shade`,
> `brim-shade`) throws the shadow on the face. Until 2026-11-28 the export joined the peak or brim into the casting
> part (`cap`, `bowler`, `brim`), so in 0.4.9 the whole peak shaded the faces of every hat wearer down to the eyes.
> The export now keeps such pieces in a part of their own with `"shadow": "off"` (`cap-unshadowed`), and the
> packages of the turn-based game were exported again. The engine draws what the package says.
>
> Since 0.4.24 a part can also say `"takes_shadow": false`: under `Lifelike` and `LifelikeAndOutline` no shadow falls on it. The faces say so. A lamp's shadow map has steps
> of about a centimetre, and the edge of a hat or a scarf cut a face in two with a row of small stairs as soon as the camera came near. A face keeps its light and its dark side
> and the shadow that is painted under the hair; as in drawn anime, nothing else is thrown on it. A part that does not say it takes shadows as before.
> Since 0.4.25 such a part also has a lighter edge of its own under `LifelikeAndOutline`: thin, at the outline only, and smooth (the edge of the other parts follows how much they bend, which on a cheek broke along the triangles).

### Real matters

Since 0.4.20 a surface can say what it is made of instead of naming its drawn colours:

```json
{"name": "coat", "matter": {"kind": "cloth", "tone": [1, 1, 1],
  "pictures": {"colour": "coat-colour", "relief": "coat-relief", "grain": "grain-twill"},
  "amounts": {"roughness": 0.85, "fuzz": 0.35, "grain_repeats": 88}}}
```

| Kind | For | Pictures | Amounts |
|---|---|---|---|
| `skin` | faces, hands | `colour`, `relief`, `finish`, `grain` | `roughness`, `shine`, `through` (light that goes in and comes out red), `relief_depth`, `grain_repeats`, `grain_depth` |
| `cloth` | everything woven or knitted; seen from both sides | `colour`, `relief`, `grain`, `grain_light`, `glow` | `roughness`, `shine`, `fuzz` (the light edge of wool), `through`, `glow_strength`, `relief_depth`, `grain_repeats`, `grain_depth`, `grain_strength` |
| `hair` | ribbons with single hairs painted on them; the corners' colour is the colour of the lock | `colour` with an alpha | `cut`, `roughness`, `shine`, `gleam` |
| `eye`, `wet` | the eyeball, and the clear wet shell over it | `colour` | `roughness`, `shine` |
| `plain` | leather, wax, metal | `colour`, `relief` | `roughness`, `shine`, `metal`, `relief_depth` |

`tone` is a colour as on the screen and is multiplied with the picture. A matter is lit by the scene's own lamps in every
`CharacterShading`, has no drawn line, and takes `character.Light` like any other surface. A word its kind does not know
is refused when the character is loaded, with the surface's name. One character can mix matters and drawn surfaces.

## What Godot does not do, and how the engine does it

| Godot has no | The engine |
|---|---|
| clothing on another file's rig | binds each piece to the character's bones by name |
| skin hidden under clothing | every skin triangle carries a patch number; the engine draws the skin without the patches the worn pieces cover |
| material for a colour with painted layers | a small shader of its own: one colour, an inside colour, two painted layers with their weights; no light in it (`Flat`) |
| material that carries Blender's two tones | a second shader: the lit or the shade colour, chosen by the key light and its shadows, with the rim, the inside colour, and the painted layers with their shade tints |
| outline | a second pass that draws the part a little larger, back faces only, never thinner than one pixel and never into a shadow map. It goes out along the average normal of the corners that meet at a point, as Blender's line does, so it stays closed where a cap or a bag has hard edges |
| light for characters only | the key light, on a layer of its own, turned with the camera |
| soft light on a drawn figure | a third shader (`Lifelike`): each lamp's light wrapped a little round the form, its darker side tinted a third of the way to the package's shade colour, a weak wide highlight. `LifelikeAndOutline` is the same file with its lighter edge switched on; only surfaces that really curve get the edge, or a flat side seen from beside would light up whole |
| face pictures that follow an animation | reads the clip's faces and swaps the pictures |
| a place on the body that stays the same while bones move it | every corner of every drawn mesh carries where it is at rest, so cracks, sparks and bands of light stay on the cloth they began on (Godot moves the corners before a shader sees them) |
| effects over a character | extra skins hung over each mesh (`MaterialOverlay`): one that repaints the body from what the room's light made of it, and larger ones behind it for flames, rings and shadows; and a small stand of things round the body (sparks, a circle on the floor, stars) that follows its hips and head |

A pixel of a surface is a colour its package names (with `Flat` its lit colour, with two tones its lit or its
shade colour), whatever the scene's light, fog or time of day. Measured on the strongman in the first picture: the leotard is `#BF3438` on screen and `#BE3438` in Blender's own picture of
him, the skin `#F9E4D4` in both. A scene that changes the whole picture afterwards (a tone mapping other than
`Linear`, glow, fog) still changes a character with it, so a scene that must show the colours as made uses none of
those. The colours come out the same on Godot's three renderers (Forward+, Mobile, Compatibility); compared side by
side. The painted pictures do not: on Compatibility they come out paler (the eyes' irises, in every shading, seen in
0.4.9 next to Forward+). The cause is not found yet (a picture's colours read undecoded is the first guess); the
server's checks run on Compatibility, the game on the PC runs Forward+. A character still throws its shadow on the ground in the scene's `Sun`. Parts that exist only to throw a
shadow onto the character itself are not drawn.

Not built: showing an expression on demand (the packages carry them, only clips use
them), physics on hair or cloth (the turn-based game works its hanging cloth out beforehand and keeps it in bones), a key light fixed in the world (it always turns with the
camera), a shading per character.
