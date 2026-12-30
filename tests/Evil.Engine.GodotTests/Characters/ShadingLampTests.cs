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
}
