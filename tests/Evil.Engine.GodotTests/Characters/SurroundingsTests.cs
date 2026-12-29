namespace Evil.Engine.GodotTests.Characters;

internal static class SurroundingsTests
{
    private const string Surroundings = "surroundings";

    [Test]
    public static void ACharacterStandsInTheLightOfItsPlace()
    {
        ContentLibrary content = new ContentLibrary(new PuppetPackage().Root);
        using Stage stage = Stage.Open();
        CharacterModel puppet = stage.Root.Add(content.Character("puppet"));
        CharacterModel other = stage.Root.Add(content.Character("puppet"));
        NodeSearch search = new NodeSearch(puppet);
        content.Characters.Shading = CharacterShading.TwoTonesAndOutline;
        puppet.ShadeNow();
        Check.Equal(Color.White, puppet.Light, "as designed at first");
        Color lamplight = new Color(0.8f, 0.6f, 0.4f);
        puppet.Light = lamplight;
        puppet.WearOutfit("dressed");
        Check.Equal(lamplight, Seen(search.Material("body")), "the body");
        Check.Equal(lamplight, Seen(search.Material("hat")), "what it puts on after");
        Check.Equal(lamplight, Seen((Godot.ShaderMaterial)search.Material("body").NextPass), "the line round it");
        content.Characters.Shading = CharacterShading.Flat;
        puppet.ShadeNow();
        Check.Equal(lamplight, Seen(search.Material("body")), "in every shading");
        Check.Equal(Color.White, other.Light, "and nobody else");
        content.Close();
    }

    [Test]
    public static void LifelikeStandsInTheScenesOwnLight()
    {
        ContentLibrary content = new ContentLibrary(new PuppetPackage().Root);
        content.Characters.Shading = CharacterShading.Lifelike;
        using Stage stage = Stage.Open();
        NodeSearch search = new NodeSearch(stage.Root.Add(content.Character("puppet")));
        Check.True(search.Material("body").Shader.Code.Contains("LIGHT_COLOR"), "lit in the colour of each lamp");
        Check.True(search.Material("body").NextPass is null, "without a drawn line");
        Check.Equal(RenderLayers.World, search.Mesh("body")!.Layers, "on the layer the scene's lights reach");
        content.Close();
    }

    [Test]
    public static void LifelikeAndOutlineKeepsTheLineInTheScenesOwnLight()
    {
        PuppetPackage package = new PuppetPackage();
        package.Tell("\"width\": 0.003", "\"width\": 0.003, \"least_share\": 0.002");
        ContentLibrary content = new ContentLibrary(package.Root);
        content.Characters.Shading = CharacterShading.LifelikeAndOutline;
        using Stage stage = Stage.Open();
        NodeSearch search = new NodeSearch(stage.Root.Add(content.Character("puppet")));
        Godot.ShaderMaterial body = search.Material("body");
        Check.True(body.Shader.Code.Contains("#define LIGHT_EDGE"), "lit by the lamps, with the lighter edge");
        Check.Equal(RenderLayers.World, search.Mesh("body")!.Layers, "on the layer the scene's lights reach");
        Godot.ShaderMaterial line = body.NextPass as Godot.ShaderMaterial ?? throw new CheckFailed("an outlined part has no line");
        Check.Near(0.003f, line.GetShaderParameter("width").AsSingle(), "as wide as its package says");
        Check.Near(0.002f, line.GetShaderParameter("least_share").AsSingle(), "and never thinner than its package says");
        Check.True(search.Material("face").NextPass is null, "a part without a line gets none");
        content.Close();
    }

    private static Color Seen(Godot.ShaderMaterial material) => material.GetShaderParameter(Surroundings).AsColor().ToEvil();
}
