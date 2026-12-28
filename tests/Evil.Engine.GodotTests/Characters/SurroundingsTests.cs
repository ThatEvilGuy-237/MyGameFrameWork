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

    private static Color Seen(Godot.ShaderMaterial material) => material.GetShaderParameter(Surroundings).AsColor().ToEvil();
}
