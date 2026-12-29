namespace Evil.Engine.GodotTests.Characters;

internal static class MatterTests
{
    private const string Drawn = "\"lit\": [0.9, 0.7, 0.6], \"shade\": [0.7, 0.5, 0.45], \"threshold\": 0.5, \"paints\": []";
    private const string Cloth = "\"matter\": {\"kind\": \"cloth\", \"tone\": [0.34, 0.23, 0.17], \"pictures\": {}, \"amounts\": {\"roughness\": 0.7, \"through\": 0.4}}";
    private const string Misspelt = "\"matter\": {\"kind\": \"cloth\", \"tone\": [0.34, 0.23, 0.17], \"pictures\": {}, \"amounts\": {\"fuz\": 0.7}}";

    [Test]
    public static void AMatterTakesItsToneAsAColour()
    {
        PuppetPackage package = new PuppetPackage();
        package.Tell(Drawn, Cloth);
        ContentLibrary content = new ContentLibrary(package.Root);
        using Stage stage = Stage.Open();
        NodeSearch search = new NodeSearch(stage.Root.Add(content.Character("puppet")));
        Godot.Variant tone = search.Material("body").GetShaderParameter("tone");
        Check.Equal(Godot.Variant.Type.Color, tone.VariantType, "a bare vector would skip the turn from the screen's numbers to light");
        Check.Equal(new Color(0.34f, 0.23f, 0.17f), tone.AsColor().ToEvil(), "as the package says");
        Check.Near(0.4f, search.Material("body").GetShaderParameter("through").AsSingle(), "how much light comes through");
        content.Close();
    }

    [Test]
    public static void AMatterStaysWhatItIsInEveryShading()
    {
        PuppetPackage package = new PuppetPackage();
        package.Tell(Drawn, Cloth);
        ContentLibrary content = new ContentLibrary(package.Root);
        using Stage stage = Stage.Open();
        CharacterModel puppet = stage.Root.Add(content.Character("puppet"));
        NodeSearch search = new NodeSearch(puppet);
        Godot.Shader cloth = search.Material("body").Shader;
        foreach (CharacterShading shading in CharacterShading.All)
        {
            content.Characters.Shading = shading;
            puppet.ShadeNow();
            Check.True(ReferenceEquals(cloth, search.Material("body").Shader), $"cloth in {shading}");
        }

        content.Close();
    }

    [Test]
    public static void AMatterRefusesAWordItDoesNotKnow() => new PuppetPackage().Refuses(Drawn, Misspelt, "the surface 'skin' gives 'fuz', which cloth does not have");
}
