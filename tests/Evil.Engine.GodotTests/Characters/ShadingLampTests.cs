using Evil.Engine.GodotTests.Walking;

namespace Evil.Engine.GodotTests.Characters;

internal static class ShadingLampTests
{
    [Test]
    [Draws]
    public static void ALampLetsGoOfACharacterWhoseShadingChanges()
    {
        ContentLibrary content = new ContentLibrary(new PuppetPackage().Root);
        content.Characters.Shading = CharacterShading.Lifelike;
        using (RenderedWorld view = new RenderedWorld(64, 48))
        {
            CharacterModel puppet = view.Root.Add(content.Character("puppet"));
            Lamp lamp = view.Root.Add(new Lamp(Color.White, 6f));
            lamp.Position = new Vector3(0f, 2f, 1f);
            view.Look(new Vector3(0f, 1f, 4f), new Vector3(0f, 1f, 0f));
            Check.True(view.Middle().A > 0f, "drawn once, so the lamp has met the character");
            content.Characters.Shading = CharacterShading.TwoTonesAndOutline;
            puppet.ShadeNow();
            Check.Equal(RenderLayers.Characters, new NodeSearch(puppet).Mesh("body")!.Layers, "now out of reach of the scene's lamps");
            Check.True(view.Middle().A > 0f, "drawn again; Godot reports an error when the lamp still holds on to it");
        }

        content.Close();
    }

    [Test]
    [Draws]
    public static void NoShadowFallsOnAPartThatTakesNone()
    {
        PuppetPackage package = new PuppetPackage();
        float shaded = LitBehindAWall(package);
        package.Tell("\"outline\": true, \"shadow\": \"on\", \"surfaces\": [\n    {\"name\": \"skin\"", "\"outline\": true, \"shadow\": \"on\", \"takes_shadow\": false, \"surfaces\": [\n    {\"name\": \"skin\"");
        float clear = LitBehindAWall(package);
        Check.True(shaded < 0.05f, $"a wall before the lamp darkens the skin ({shaded})");
        Check.True(clear > 0.3f, $"unless its package says that it takes no shadow ({clear})");
    }

    private static float LitBehindAWall(PuppetPackage package)
    {
        ContentLibrary content = new ContentLibrary(package.Root);
        content.Characters.Shading = CharacterShading.Lifelike;
        float lit;
        using (RenderedWorld view = new RenderedWorld(64, 48))
        {
            view.Root.Add(content.Character("puppet"));
            Lamp lamp = view.Root.Add(new Lamp(Color.White, 12f));
            lamp.Position = new Vector3(-0.75f, 0.25f, -4f);
            lamp.Intensity = 8f;
            lamp.Shadows = true;
            view.Root.Add(new Box(new Vector3(3f, 3f, 0.1f), Color.White)).Position = new Vector3(-0.75f, 0.25f, -2f);
            view.Look(new Vector3(-0.75f, 0.25f, 1f), new Vector3(-0.75f, 0.25f, 0f));
            lit = view.Middle().G;
        }

        content.Close();
        return lit;
    }
}
