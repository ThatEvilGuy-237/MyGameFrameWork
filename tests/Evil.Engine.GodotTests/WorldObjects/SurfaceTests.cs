using Evil.Engine.GodotTests.Content;
using Evil.Engine.GodotTests.Walking;

namespace Evil.Engine.GodotTests.WorldObjects;

internal static class SurfaceTests
{
    [Test]
    public static void AMaterialTakesAReliefAndAFinish()
    {
        using FilledPicture picture = new FilledPicture(new Godot.Color(0.5f, 0.5f, 1f), new Godot.Color(1f, 0.5f, 0f));
        Material oak = new Material(Color.White);
        Check.True(!oak.Native.NormalEnabled && !oak.Native.AOEnabled, "plain at first");
        oak.Relief = picture.Texture;
        oak.ReliefDepth = 0.6f;
        oak.Finish = picture.Texture;
        Check.True(oak.Native.NormalEnabled, "the relief is on");
        Check.Near(0.6f, oak.Native.NormalScale, "as deep as told");
        Check.Equal(Godot.BaseMaterial3D.TextureChannel.Red, oak.Native.AOTextureChannel, "shade from the red");
        Check.Equal(Godot.BaseMaterial3D.TextureChannel.Green, oak.Native.RoughnessTextureChannel, "roughness from the green");
        Check.Equal(Godot.BaseMaterial3D.TextureChannel.Blue, oak.Native.MetallicTextureChannel, "metal from the blue");
        Check.Near(1f, oak.Roughness, "the picture's roughness as it is");
        Check.Near(1f, oak.Metallic, "and its metal");
        oak.Roughness = 0.5f;
        Check.Near(0.5f, oak.Native.Roughness, "then a scale on it");
        oak.Relief = null;
        oak.Finish = null;
        Check.True(!oak.Native.NormalEnabled && !oak.Native.AOEnabled && oak.Native.RoughnessTexture is null, "all taken off again");
        oak.ReliefDepth = -1f;
        Check.Near(0f, oak.ReliefDepth, "never turned inside out");
    }

    [Test]
    public static void VelvetHasASheen()
    {
        Material velvet = Material.Matte(Color.Red);
        Check.Near(0f, velvet.Sheen, "none at first");
        velvet.Sheen = 0.7f;
        Check.True(velvet.Native.RimEnabled, "on");
        Check.Near(0.7f, velvet.Sheen, "as strong as told");
        velvet.Sheen = 0f;
        Check.True(!velvet.Native.RimEnabled, "off again");
    }

    [Test]
    public static void GlassAddsOnlyWhatItMirrors()
    {
        Material bottle = Material.Glass(Color.Green, 0.4f);
        Check.Near(0.4f, bottle.Color.A, "as thick as told");
        Check.True(bottle.Glazed, "with a coat over it");
        Godot.StandardMaterial3D coat = (Godot.StandardMaterial3D)bottle.Native.NextPass;
        Check.Equal(Godot.BaseMaterial3D.BlendModeEnum.Add, coat.BlendMode, "the coat only adds");
        Check.Equal(Godot.Colors.Black, coat.AlbedoColor, "and has no colour of its own");
        Check.True(coat.DisableFog, "the haze is not laid on twice");
        bottle.Glazed = false;
        Check.True(bottle.Native.NextPass is null, "the coat comes off");
        Material pane = Material.Glass(Color.White, -1f);
        Check.Near(0f, pane.Color.A, "clear glass hides nothing");
        Material tiles = Material.Matte(Color.Red);
        Check.True(!tiles.Glazed, "no coat at first");
        tiles.Glazed = true;
        Check.True(tiles.Glazed, "anything can be glazed");
    }

    [Test]
    public static void APictureCanBeLaidInMetres()
    {
        Material brick = new Material(Color.White);
        Check.Near(0f, brick.PictureMetres, "wrapped by the shape at first");
        brick.PictureMetres = 2f;
        Check.True(brick.Native.Uv1Triplanar, "laid on from the sides");
        Check.Near(new Vector3(0.5f, 0.5f, 0.5f), brick.Native.Uv1Scale.ToEvil(), "one picture per two metres");
        Check.Near(2f, brick.PictureMetres, "reads back");
        brick.PictureMetres = 0f;
        Check.True(!brick.Native.Uv1Triplanar, "wrapped by the shape again");
        Check.Near(Vector2.One, brick.TextureScale, "once over");
    }

    [Test]
    public static void AModelsSurfacesAreDressedByName()
    {
        string root = Directory.CreateTempSubdirectory("surfaces").FullName;
        new ModelFile(Path.Combine(root, "stool.glb")).Write(Stool());
        ContentLibrary content = new ContentLibrary(root);
        using Stage stage = Stage.Open();
        Model stool = stage.Root.Add(content.Model("stool.glb"));
        ModelPart part = stool.Parts[0];
        Check.Equal("oak|velvet", string.Join('|', part.Surfaces), "the names its file gives them");
        Material velvet = Material.Matte(Color.Red);
        part.Dress("velvet", velvet);
        Check.True(part.Instance.GetSurfaceOverrideMaterial(0) is null, "the oak stays as its file has it");
        Check.True(part.Instance.GetSurfaceOverrideMaterial(1) == velvet.Native, "the seat is velvet");
        part.Dress("velvet", null);
        Check.True(part.Instance.GetSurfaceOverrideMaterial(1) is null, "undressed again");
        void DressABrassFoot() => part.Dress("brass", velvet);
        Check.Throws<ArgumentException>(DressABrassFoot, "It has: oak, velvet");
        content.Close();
        Directory.Delete(root, true);
    }

    [Test]
    [Draws]
    public static void AReliefTurnsAFlatFaceToTheLight()
    {
        using RenderedWorld view = new RenderedWorld(64, 48);
        using FilledPicture picture = new FilledPicture(new Godot.Color(0.1f, 0.5f, 0.8f), new Godot.Color(0.9f, 0.5f, 0.8f));
        Sun fromTheRight = view.Root.Add(new Sun(new Vector3(-1f, -0.6f, 0f)));
        fromTheRight.Shadows = false;
        Material waves = Material.Matte(Color.White);
        waves.Relief = picture.Texture;
        Floor floor = view.Root.Add(new Floor(Vector2.One, Color.White));
        floor.Material = waves;
        view.Look(new Vector3(-0.25f, 3f, 0.1f), new Vector3(-0.25f, 0f, 0f));
        float away = view.Middle().G;
        view.Look(new Vector3(0.25f, 3f, 0.1f), new Vector3(0.25f, 0f, 0f));
        float toward = view.Middle().G;
        Check.True(toward > away + 0.2f, $"the half that leans to the light is brighter ({toward:0.00} against {away:0.00})");
    }

    private static Godot.Node3D Stool()
    {
        Godot.Node3D root = new Godot.Node3D();
        Godot.ArrayMesh mesh = new Godot.ArrayMesh();
        AddFace(mesh, "oak", 0f);
        AddFace(mesh, "velvet", 1f);
        Godot.MeshInstance3D node = new Godot.MeshInstance3D();
        node.Name = "stool";
        node.Mesh = mesh;
        root.AddChild(node);
        node.Owner = root;
        return root;
    }

    private static void AddFace(Godot.ArrayMesh mesh, string material, float height)
    {
        using Godot.SurfaceTool tool = new Godot.SurfaceTool();
        Godot.StandardMaterial3D paint = new Godot.StandardMaterial3D();
        paint.ResourceName = material;
        tool.Begin(Godot.Mesh.PrimitiveType.Triangles);
        tool.SetMaterial(paint);
        tool.SetNormal(Godot.Vector3.Up);
        tool.AddVertex(new Godot.Vector3(0f, height, 0f));
        tool.AddVertex(new Godot.Vector3(1f, height, 0f));
        tool.AddVertex(new Godot.Vector3(0f, height, 1f));
        tool.Commit(mesh);
    }
}
