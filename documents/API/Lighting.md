---
tags: [api, lighting]
aliases: [Lights, Sun, Lamp, Spotlight, Atmosphere, Sky, Key light]
---

# Lighting

Library `Evil.Engine.Lighting` (`src/05_Lighting`). Lights are `WorldObject`s (see [[World]]), so a lamp hung
inside a torch follows the torch. The sky, ambient light and haze of a scene are its `Atmosphere`.

```csharp
protected override void Enter()
{
    Atmosphere = Atmosphere.Dusk();
    World.Add(Sun.Golden());

    Sphere flame = new Sphere(0.18f, Color.White);
    flame.Material = Material.Glowing(Color.FromHex("#FFB45E"), 2.5f);
    pillar.Add(flame);
    flame.Add(Lamp.Warm(7f));

    Spotlight spot = new Spotlight(Color.FromHex("#CFE3FF"), 14f, 24f);
    spot.Shadows = true;
    spot.Position = new Vector3(0f, 9f, 3.5f);
    World.Add(spot);
}
```

## Lights

Every light has `Color`, `Intensity` (never below 0) and `Shadows`.

| Light | What | Own settings |
|---|---|---|
| `Sun` | light from far away, the same everywhere; shadows on by default | `Direction`, `ShadowDistance`; presets `Sun.Noon()`, `Sun.Golden()`, `Sun.Moonlight()` |
| `Lamp` | a point that shines all around (torch, candle, glowing gem) | `Range`, `Falloff`; presets `Lamp.Warm(range)`, `Lamp.Cool(range)` |
| `Spotlight` | a cone of light; points down by default | `Direction`, `Range`, `Angle` (middle to edge, 0 to 180), `Softness` |

A bad spotlight angle is refused before anything is made, so nothing is left behind.

> [!warning] Eight lamps to a thing on Mobile and Compatibility
> Godot's Mobile and Compatibility renderers light each object with at most eight `Lamp`s and eight `Spotlight`s;
> the others are left out for it. Measured (0.4.15, a probe in the drawing tests): one floor 48 long under twelve
> lamps showed the light of 8 of them on Mobile and on Compatibility and of all 12 on Forward+; the same floor in
> twelve pieces showed all 12 everywhere. A street 40 long with seven lamps and three door lights is ten: cut its
> roadway and walks into pieces as long as the lamps are apart (the engine's street demo uses 6.5).

> [!note] Characters have a light of their own
> A scene's lights light the world, not the characters made in Blender (since 0.4.9). A character still throws its
> shadow on the ground in the `Sun`. Its own shading comes from the key light that the engine keeps for
> characters: `Game.Characters.Shading` and `Game.Characters.KeyLight`, see [[Characters]] ("Shading"). With the
> default `Flat` shading nothing about the scene's lights changes what a character looks like, as before. The
> scene's lights keep the game's own soft shadow filter in every shading (since 0.4.10; in 0.4.9 every directional
> light's shadow turned hard while characters were shaded). Godot shares one shadow map between the directional
> lights that throw shadows, so while characters are shaded the map is twice as large and the `Sun` keeps the
> detail it has under `Flat`. The key light is given as the camera sees it: x to the right, y up, negative z into
> the picture.

## Atmosphere

Each scene has its own, shown through its own camera: switching scenes switches the sky. A new scene starts with
`new Atmosphere()`: the game's clear colour as background and a soft ambient light, so the side of an object
away from the sun is never pitch black.

| Member | What |
|---|---|
| `Background` | `Background.ClearColor`, `Background.Solid(color)` or `Background.Gradient(top, horizon, ground)` |
| `AmbientColor`, `AmbientStrength` | the light that reaches everywhere; strength 0 is none, above 1 is allowed |
| `AmbientFromSky` | take the ambient light from a gradient sky instead; `AmbientStrength` is then the sky's share, 0 to 1 |
| `Fog` | `new Fog(color, density)` (thicker with distance, never quite all), `Fog.Between(color, from, to)` (nothing before `from`, all of the colour from `to` on), or `null` for none |
| `Glow` | 0 is off; makes glowing materials bloom |
| `ToneMapping`, `Exposure` | `Filmic` (default: softer highlights, colours a little lighter), `Aces`, or `Linear` (colours as given); overall brightness |

Presets: `Atmosphere.Studio()`, `Daylight()`, `Dusk()`, `Night()`.

### Haze between two distances

```csharp
Atmosphere night = new Atmosphere();
night.Background = Background.Solid(Color.FromHex("#0B0F1C"));
night.ToneMapping = ToneMapping.Linear;
night.Fog = Fog.Between(Color.FromHex("#0B0F1C"), 14f, 70f);
```

Everything nearer than `from` keeps its colour, everything past `to` is the fog's colour, and in between it fades
along a smooth curve (Godot's depth fog: `smoothstep`, so a quarter of the way in it is about a sixth faded and half
way it is half). Distance is counted from the camera to the point, not along the view, so the edges of the picture
fade as the middle does. Glowing things fade with the rest, so a lit window far down a street sinks into the night.
Give the fog the background's colour and far things vanish into the sky. Measured on the Compatibility renderer
(`FarThingsFadeIntoTheHazeBetweenItsTwoDistances`): a white wall 5 away is white, 30 away with the haze from 10 to 50
it is half red (#FFB9B9: 0.5 of the way in linear light), 90 away it is the fog's red. `Fog.Between` refuses a `from`
below 0 or a `to` that is not beyond `from`. A character nearer than `from` is not touched (see [[Characters]]).

> [!warning] A bright sky is a strong light
> Godot's sky light is strong and blue. With the whole sky as ambient light under a noon sun, a green floor turned
> turquoise (hue 149° to 175°) and a blue box went light blue. `Daylight()` therefore takes a tenth of the sky
> (floor 159°, still green); `Dusk()`'s sky is dark, so it takes all of it. Measured on the [[Make a Game]] scene.

> [!note] Server pictures
> Screenshots on the server use Godot's compatibility renderer. On the PC, Godot's Forward+ renderer draws the same
> scene with nicer glow, fog and shadows.
