---
tags: [api, world]
aliases: [SheetPicture, Ribbon, WorldObject, Shapes, Materials]
---

# World

Library `Evil.Engine.World` (`src/03_World`). Everything placed in 3D is a `WorldObject`. A scene's `World` is
one, and so are shapes, cameras and lights. Objects inside another object follow its move, turn and scale:
your [[Grouped Transforms]] idea, now as a tree.

```csharp
Sphere planet = World.Add(new Sphere(0.55f, Color.FromHex("#FFC53D")));
Torus ring = planet.Add(new Torus(0.8f, 0.95f, Color.FromHex("#E8D9A8")));
ring.Rotation = new Vector3(20f, 0f, 10f);
Sphere moon = new Sphere(0.22f, Color.White);
moon.Material = Material.Glowing(Color.White);
moon.Position = new Vector3(1.4f, 0f, 0f);
planet.Add(moon);
```

## WorldObject

| Member | What |
|---|---|
| `new WorldObject("name")` | an empty group: a place to hang other objects on |
| `Add(child)` / `Remove(child)` | put an object inside this one or take it out; one parent each, no loops |
| `Destroy()` | remove it and everything inside it; using it afterwards throws |
| `Find(name)`, `Descendants<T>()` | look inside, nearest first |
| `Position`, `Rotation` (degrees), `Orientation` (quaternion), `Scale`, `Visible` | relative to the parent |
| `Pose` | position, orientation and scale in one value (see [[Mathematics]]) |
| `WorldPosition`, `WorldPose`, `Forward`, `Right`, `Up` | where it really is and which way it faces |
| `ToWorld(local)`, `ToLocal(world)` | convert points through this object |
| `Translate(offset)`, `Rotate(axis, degrees)`, `RotateY(degrees)`, `LookAt(target)` | move and turn |

Directions follow Godot: `+Y` is up, `-Z` is forward, a positive turn around `Y` turns left.

### Your own objects

Derive from `WorldObject` (or a shape) to give a thing its game data, and build its parts in the constructor:

```csharp
internal sealed class Unit : WorldObject
{
    public Unit(string name, Color team)
        : base(name)
    {
        Capsule body = Add(new Capsule(0.35f, 1.4f, team));
        body.Position = new Vector3(0f, 0.7f, 0f);
    }

    public int Moves { get; set; } = 3;
}
```

A click on the body or on the unit itself finds the unit with `hit.Target.SelfOrAncestor<Unit>()` (see [[Input]]);
`Ancestor<Unit>()` starts at the parent, so it skips the object that was clicked.

## Shapes

| Shape | Made with |
|---|---|
| `Box` | `new Box(size, color)` |
| `Sphere` | `new Sphere(radius, color)` |
| `Floor` | `new Floor(new Vector2(width, depth), color)`, flat and facing up |
| `Cylinder` | `new Cylinder(radius, height, color)` |
| `Cone` | `new Cone(radius, height, color)` |
| `Capsule` | `new Capsule(radius, height, color)`; the height includes both round ends |
| `Torus` | `new Torus(innerRadius, outerRadius, color)`: a ring lying flat (around `Y`), the hole is `innerRadius` wide, the ring reaches `outerRadius` |
| `Prism` | `new Prism(sides, radius, height, color)`: an upright block with 3 to 64 flat sides, its middle on its `Position` as a `Box` has (an eight-sided stone on the ground is `new Prism(8, 2.1f, 0.3f, stone)` at a height of 0.15); `radius` goes from the middle to a corner, a side faces `-Z`; `Sides`, `Radius`, `Height` can change, `Shape` is its `Prism3` (see [[Mathematics]]) |

Every face of a `Prism` is flat (each side lit as one tone), its top and bottom too; a `Cylinder` is round. A
`Prism` is picked by its real shape, so a ray past one of its corners misses it.

Shapes and model parts are both `MeshObject`s: they share `CastsShadow`, `Pickable` and `LocalBounds`, and both
can be picked (see [[Input]]). Every shape also has `Color` and `Material`. Sizes are checked before anything is created, so a bad
size never leaves a half-made object behind.

`Cylinder` and `Cone` are both a `RoundShape`: a round mesh with a `Height`; a cylinder's `Radius` sets both
ends, a cone's only the bottom.

## Materials

Every shape made with a colour gets a material of its own, so changing one shape's material changes only that
shape. A `Material` can also be shared on purpose: give ten pillars the same `stone` and recolour them all at once.

| Member | What |
|---|---|
| `Color` | base colour; an alpha below 1 makes it see-through (see "See-through materials" below) |
| `Roughness`, `Metallic` | 0 to 1 |
| `Glow`, `GlowStrength` | light the object gives off itself |
| `Unshaded` | ignore lights (flat colour), good for board tiles and markers. The atmosphere's tone mapping still shifts it; for exactly the colour you gave, also set `Atmosphere.ToneMapping = ToneMapping.Linear` |
| `Material.Matte`, `Shiny`, `Metal`, `Glowing` | ready-made starting points |
| `Texture`, `TextureScale` | an image on the surface (see [[Content]]); scale above 1 tiles it |
| `ClearParts` | the texture's clear parts are left out, so what lies under it shows through (a chalk ring on a floor); off by default, when a picture's alpha is ignored as before. It makes the material see-through, as a `Color` with alpha does (below) |
| `PictureGlows` | the glow takes the texture's colours: each pixel glows in its own colour times `Glow`, at `GlowStrength`. Off by default, when the glow is one colour all over (since 0.4.15) |
| `BothSides` | both sides of each face are drawn, so a picture standing in the world is seen from in front and from behind (from behind it is mirrored). Off by default: only the front (since 0.4.15) |
| `Relief`, `ReliefDepth` | a normal map (green up, as OpenGL and Blender have it): every point of a flat face leans its own way, so brick, cloth and wood take the light. `ReliefDepth` 1 is as the picture says (since 0.4.17) |
| `Finish` | one picture for how the surface shines: shade in its red, roughness in its green, metal in its blue, as glTF files have it. Setting it puts `Roughness` and `Metallic` at 1; after that they scale what the picture says (since 0.4.17) |
| `PictureMetres` | the pictures are laid on from the sides, one per so many metres, whatever the size of the block or wall: no stretching and nothing to work out. 0 at first: as the shape wraps them (since 0.4.17) |
| `Sheen` | light along the edges of a thing seen from the side, 0 to 1: velvet, plush (since 0.4.17) |
| `Material.Glass(tint, thickness)` | glass: `thickness` (0 to 1) is how much of the tint lies over what is behind it, 0 for a clear pane, and the coat below is on (since 0.4.18) |
| `Glazed` | a clear coat over any material: only what it mirrors is added on top (lamps, a `RoomReflection`), more toward the edges, as on glass, varnish or a glazed tile. Off at first (since 0.4.18) |
| `Order` | the order in which see-through things are drawn, -128 to 127, 0 by default: a higher order is drawn later, so it lies on top, whatever the distance (since 0.4.15; see "One picture over another") |
| `Material.GlowingPicture(picture, strength)` | a picture that lights itself: no colour of its own (black), its clear parts left out, its own colours glowing at `strength` (1 by default). Lamps and the `Sun` do not change it; haze does (since 0.4.15) |

The texture of every `Material` is filtered anisotropically (since 0.4.11), so shapes and model parts painted with
a `Material` keep their thin lines when seen at a low angle, such as a ring lying on the floor seen from a fight
camera, instead of fading into their smaller copies. A model's own materials from its file, the characters' pictures
and the overlay keep their own filtering.

### A surface that looks real

```csharp
Material brick = new Material(Color.FromHex("#B8A8A4"));
brick.Texture = Game.Content.Texture("surfaces/brick-colour.webp");
brick.Relief = Game.Content.Texture("surfaces/brick-relief.webp");
brick.Finish = Game.Content.Texture("surfaces/brick-finish.webp");
brick.PictureMetres = 2.2f;

Box house = World.Add(new Box(new Vector3(7f, 12f, 8f), Color.White));
house.Material = brick;
```

Colour, relief and finish are the three pictures free libraries give for a surface. Import the relief as a normal map
and all three compressed for the graphics card (`compress/mode=2` in the file's `.import`): a picture of 1024 takes about
1 MB there instead of 5.6. `Color` tints the picture; a grey one (velvet, painted metal) can be dyed any colour that way.

### See-through materials

A material is see-through when its `Color` has an alpha below 1 or `ClearParts` is on. Godot then blends it, and
that changes three things:

- **It throws no shadow, whatever `CastsShadow` says** (`CastsShadow` still reads `true`). Measured on Mobile and
  Compatibility: a blended card beside a solid one, both with `CastsShadow` on, and only the solid one threw a
  shadow. It does take the shadows that fall on it.
- **It writes no depth**, so it never hides what is drawn after it.
- **It is drawn after the solid things, farthest centre first**: by the distance from the camera to the middle of
  each piece's bounds. Pictures lying on each other round one centre (a ring and its glow on the same spot of the
  floor) are ordered by their lift: seen from above, the higher one is nearer and lies on top. Pictures with other
  centres (a ring and a stripe across it) are ordered by where their centres are, not by their lift, and the order
  can change as the camera turns.

### A picture lying on the floor

```csharp
Material chalk = new Material(Color.White);
chalk.Texture = Game.Content.Texture("ui/floor/chalk-ring.png");
chalk.ClearParts = true;
Floor ring = World.Add(new Floor(Vector2.One, Color.White));
ring.Material = chalk;
ring.Position = feet + new Vector3(0f, 0.008f, 0f);
ring.Scale = new Vector3(1.3f, 1f, 1.3f);
```

Lift it a hair above the ground so the two never fight over the same depth. Being see-through, it throws no
shadow (`CastsShadow` has no effect on it) and writes no depth. It is drawn after the solid things, so legs standing
on it hide the part behind them, and it takes the shadows that fall on it as the ground does. `Color` with an alpha
below 1 fades the whole picture (0.45 for a faint ring). Two pictures laid round one centre (a ring and its glow)
lie in the order of their lift; pictures with other centres are ordered by their centres (see "See-through
materials").

### A sign that glows, seen from both sides

```csharp
Material lit = Material.GlowingPicture(Game.Content.Texture("ui/signs/fight-lit.png"), 1.4f);
lit.BothSides = true;
lit.Order = 5;
Floor sign = World.Add(new Floor(new Vector2(1.5f, 1.5f), Color.White));
sign.Material = lit;
sign.Rotation = new Vector3(90f, 0f, 0f);
sign.Position = new Vector3(5.9f, 3.35f, -12.5f);
```

A `Floor` turned by 90 degrees around `X` stands up and faces `+Z`, the picture upright. Glowing, it shows its own
colours in the dark: the drawing test `AGlowingPictureShowsItsOwnColoursInTheDark` draws a half green, half clear
picture in a world without light and finds the green at full strength and the world behind where the picture is clear.
With `Atmosphere.Glow` above 0 its bright parts bloom. Seen from behind, a picture with `BothSides` is mirrored: hang
two back to back when it must read the right way from both sides.

### One picture over another

See-through things are drawn after the solid ones, farthest middle first (above). `Order` comes before that: every
see-through thing with a higher order is drawn after every one with a lower order, wherever they are. A soft pool of
light lying on the ground and a lit path or a chalk ring lying over it keep their order whatever the camera does:

```csharp
pool.Material.Order = 0;
ring.Material.Order = 1;
```

> [!warning] The order is for every see-through thing in view
> A see-through thing writes no depth, so one drawn later is laid over it even where it is farther away. A sign
> standing in front of a pool of light with order 3 has the pool drawn over it unless its own order is 3 or more:
> give standing pictures (signs, labels in the world) the highest order of the scene, and the pictures lying on the
> ground the lower ones. Measured in `ASeeThroughThingWithAHigherOrderLiesOnTop`: two cards lying on one height, the
> one whose middle is nearer on top at the same order, the farther one on top once its order is higher.

![[r40-street.png]]

The engine's street demo (`OrbitDemo --street`, software Vulkan with the Mobile renderer): fronts, lit windows, the
El and its ties as `Box`es, pools of light lying on the ground in their order, glowing signs with `BothSides` seen down
the street, haze from 14 to 70, the hero walking at the speed of his feet, the label held over the sign with
`WorldToScreen`.

A change to `Unshaded`, `BothSides`, `ClearParts`, `PictureGlows` or to having a texture or not shows from the next
frame on: Godot makes the material's shader again at the end of the frame. Colours, `Glow`, `GlowStrength`,
`Roughness`, `Metallic` and `Order` change at once.

### A picture out of a sheet

A splash, a spark, a stamp that hits: many pictures on one sheet, one of them shown at a time. `SheetPicture` hangs in
the world, faces the camera by itself and shows its own colours in the dark (since 0.4.24).

```csharp
SheetPicture burst = World.Add(new SheetPicture(Game.Content.Texture("strokes/cut.png"), 4, 3, new Vector2(2.3f, 2.3f)));
burst.Position = chest;
burst.Turn = 38f;
burst.Toward = 0.6f;
burst.Shown = 0;
```

| Member | What |
|---|---|
| `Shown`, `Pictures` | which picture of the sheet, from 0; how many there are. The game counts: twelve pictures at 24 a second is half a second |
| `Turn` | degrees round the line of sight |
| `Toward` | how many metres nearer to the camera it is drawn, at the same size and place on the screen: a burst on a chest stands before the chest |
| `Floor` | the height of the floor under it, `null` by default. A picture that is larger than the room above the floor is cut off by it in a straight line; told where the floor is, its lower part lies on the floor, and everything that stands there still stands before it (since 0.4.26) |
| `Strength` | its light, 1 as painted; above 1 it blooms where `Atmosphere.Glow` is on |
| `There` | 1 all of it, 0 nothing |
| `FacesCamera` | off for a picture that lies on a floor or hangs on a wall; then its `Rotation` counts |
| `Order` | as `Material.Order` |

> [!important] The sheet holds light, not paint
> Red, green and blue in the file are what the picture **adds**, already multiplied by how much of it is there; the
> fourth channel is only how much it **hides**. So one sheet can hold a black edge (hides, adds nothing), a white core
> (both) and a glow round it (adds, hides nothing). Import it with `process/fix_alpha_border=false`, or Godot
> repaints the light in the places that hide nothing.

### A ribbon in the air

A blade leaves a stripe, a thrown letter a thread. `Ribbon` is woven from cuts, each a near and a far edge; it is
smooth between them, fades with age and is gone after its seconds (since 0.4.24).

```csharp
Ribbon stripe = World.Add(new Ribbon(Game.Content.Texture("strokes/weave-tartan.png"), 0.3f));
stripe.Metres = 1.3f;
stripe.Tie(hero.Hand(HandSide.Right), new Vector3(0f, 0.24f, 0f), new Vector3(0f, 0.86f, 0f));
```

`Tie` lets the ribbon lay its own cuts, one a picture, where the thing really is when the picture is drawn; `Untie`
lets go. `Lay(near, far)` lays a cut by hand, `Break()` starts a new stroke, `IsGone` says when nothing is left. Call
`Update(seconds)` every frame: that is its age, so a game that stands still for a blink keeps its ribbons standing too.

> [!note] Why a ribbon is tied and not laid by the game
> A clip moves a hand after the game's `Update` and the hand's place is final only when the picture is about to be
> drawn. A game that reads the hand in `Update` gets the place of the picture before: at 24 pictures a second the
> stripe ended half a metre behind the sword (seen in the turn-based game's tour).

## Models

`Game.Content.Model(path)` gives a `Model`: a `WorldObject` whose meshes are `ModelPart`s and whose empty nodes are
groups, under the names they had in Blender.

| Member | What |
|---|---|
| `Parts`, `Part(name)` | every mesh in the model, or one by name |
| `part.Material` | paint one part; `null` goes back to the model's own material |
| `Paint(material)` | paint every part at once |
| `part.Surfaces`, `part.Dress(surface, material)` | the names of the part's materials in its file, and another material for the ones of that name; `null` goes back to the file's own; a name the part does not have is refused with the names it has. `part.Material` goes over all of them (since 0.4.17) |
| `Find(name)`, `Descendants<T>()`, `SelfOrAncestor<T>()`, `Ancestor<T>()` | the same tree tools as any world object |
| `Source` | where it was loaded from |
