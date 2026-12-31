---
tags: [api, content]
aliases: [Models, Textures, Fonts, Loading]
---

# Content

`Game.Content` loads models, characters, textures, fonts and sounds. Paths are relative to the content folder set with
`GameBuilder.Content(...)`. The default is the game project itself (`res://`).

```csharp
GameBuilder.Create(window).Content("res://content").Start(new MapScene()).Build();

Model tower = World.Add(Game.Content.Model("models/tower.glb"));
tower.Part("Flag")!.Material = Material.Matte(Color.FromHex("#E5484D"));

floor.Material.Texture = Game.Content.Texture("textures/tiles.png");
floor.Material.TextureScale = new Vector2(12f, 12f);

_title = Game.Content.Font("fonts/Lato-Bold.ttf");
```

| Call | Gives | Files |
|---|---|---|
| `Model(path)` | a new `Model` each call (see [[World]]) | `.glb`, `.gltf` |
| `Character(path)` | a new `CharacterModel` each call (see [[Characters]]) | a folder with `character.json` |
| `Texture(path)` | a shared `Texture`, loaded once, for a material or the overlay (`canvas.DrawTexture`, `canvas.DrawFrame`, see [[Screen]]) | `.png`, `.jpg`, `.webp`, ... |
| `Font(path)` | a shared `Font`, loaded once (see [[Screen]]) | `.ttf`, `.otf` |
| `Sound(path)` | a shared `Sound`, loaded once (see [[Audio]]) | `.wav`, `.ogg` |

## Two ways in, one call

| The file is... | It is loaded... | Works in an exported game |
|---|---|---|
| inside the Godot project and imported by Godot | as Godot's imported resource | yes |
| anywhere else (an absolute path, a mod folder) | straight from the file at run time | yes, if the file is there |

A file that is missing, or that is not what was asked for, throws and names both the path you gave and where
it looked: `Content: 'models/nope.glb' was not found (looked at /games/x/models/nope.glb)`.

> [!important] Import before running on a fresh checkout
> Godot imports project assets in its editor. `scripts/check.sh` runs `godot --headless --import` on the demo
> first, and the `*.import` files next to each asset are committed. On the PC, opening the project in the
> editor does the same.

## Fetching ahead

The first call for a file reads it from disk while the game stands still: a model with its pictures took 75 to 300
milliseconds on a slow machine, which shows as a stutter in the middle of a blow. Ask for it earlier and it is read in the
background (since 0.4.27):

```csharp
protected override void Enter()
{
    Game.Content.FetchAhead("pieces");
    Game.Content.FetchAhead("ui/map.png");
}
```

| Call | What |
|---|---|
| `FetchAhead(path)` | a file, or every file straight inside a folder, is read in the background and kept for as long as the game runs. Asking again costs nothing. `Model`, `Texture`, `Font` and `Sound` are called as before; whoever asks before it is there waits for the rest of it |
| `IsFetched(path)` | whether all of it is there |

Only what Godot has imported can be fetched ahead; a file read straight from disk is read when it is asked for. Without a
screen (`--headless`) nothing is read in the background, because Godot's stand-in renderer cannot take meshes from two
threads: `FetchAhead` does nothing there, `IsFetched` says yes, and files are read when they are asked for (since 0.4.28). A path that
is neither a file nor a folder with files is refused.

## Pictures for the overlay

Import pictures that the overlay shows smaller than they were made with mipmaps, so they stay clean: in the
picture's `.import` file (or the project's `importer_defaults`) set `mipmaps/generate=true` and keep
`compress/mode=0` (lossless; compression smears fine lines). The overlay always draws through mipmaps when a picture
has them. A picture read straight from a file has none: it shows, but flickers when shrunk a lot.

```csharp
Texture frame = Game.Content.Texture("ui/frame.png");
canvas.DrawFrame(frame, new FrameBorders(24f), panel);
```

## Making the demo's content

| File | Made by |
|---|---|
| `content/models/tower.glb` | `blender -b --factory-startup --python content/models/make_tower.py -- tower.glb` (Blender 5.2.3 on the server); parts Base, Body, Rampart, Roof, Pole, Flag |
| `content/textures/tiles.png` | `python3 content/textures/make_tiles.py tiles.png` |
| `content/ui/emblem.png`, `content/ui/frame.png` | `python3 content/ui/make_ui.py emblem emblem.png` and `... frame frame.png`; imported with mipmaps |
| `content/fonts/Lato-Bold.ttf` | Lato by Łukasz Dziedzic, SIL Open Font License 1.1 (`OFL.txt` beside it) |

![[r8-models.png]]
