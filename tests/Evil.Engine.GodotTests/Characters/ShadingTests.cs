namespace Evil.Engine.GodotTests.Characters;

internal static class ShadingTests
{
    [Test]
    public static void TheFiveShadingsComeInOrder()
    {
        Check.Equal("Flat|Two tones|Two tones and outline|Lifelike|Lifelike and outline", string.Join('|', CharacterShading.All), "names, in the order a list shows them");
        Check.True(CharacterShading.All[0] == CharacterShading.Flat, "Flat first");
        Check.True(CharacterShading.All[1] == CharacterShading.TwoTones, "then Two tones");
        Check.True(CharacterShading.All[2] == CharacterShading.TwoTonesAndOutline, "then the full drawn look");
        Check.True(CharacterShading.All[3] == CharacterShading.Lifelike, "then the one the room lights");
        Check.True(CharacterShading.All[4] == CharacterShading.LifelikeAndOutline, "then the same with the line");
        Check.Equal("Two tones", CharacterShading.TwoTones.Name, "a name of its own");
    }

    [Test]
    public static void ACharacterIsFlatUntilTheGameChoosesOtherwise()
    {
        ContentLibrary content = new ContentLibrary(new PuppetPackage().Root);
        using Stage stage = Stage.Open();
        CharacterModel puppet = stage.Root.Add(content.Character("puppet"));
        NodeSearch search = new NodeSearch(puppet);
        puppet.Wear("cap");
        Check.True(content.Characters.Shading == CharacterShading.Flat, "flat at first");
        CheckFlat(search);
        content.Close();
    }

    [Test]
    public static void TwoTonesAndOutlineIsTheDesignedLook()
    {
        ContentLibrary content = new ContentLibrary(new PuppetPackage().Root);
        using Stage stage = Stage.Open();
        CharacterModel puppet = stage.Root.Add(content.Character("puppet"));
        NodeSearch search = new NodeSearch(puppet);
        content.Characters.Shading = CharacterShading.TwoTonesAndOutline;
        puppet.ShadeNow();
        Godot.ShaderMaterial body = search.Material("body");
        Check.True(body.Shader.Code.Contains("void light()"), "lit by the key light");
        Check.Near(new Vector3(0.7f, 0.5f, 0.45f), body.GetShaderParameter("shade_color").AsVector3().ToEvil(), "the shade colour its package gives");
        Check.Near(new Vector3(0.9f, 0.7f, 0.6f), body.GetShaderParameter("lit_color").AsVector3().ToEvil(), "and the lit one");
        Godot.ShaderMaterial line = body.NextPass as Godot.ShaderMaterial ?? throw new CheckFailed("an outlined part has no line");
        Check.Near(0.003f, line.GetShaderParameter("width").AsSingle(), "as wide as its package says");
        Check.Near(0f, line.GetShaderParameter("least_share").AsSingle(), "with no smallest share when the package gives none");
        Check.True(search.Material("face").NextPass is null, "a part without a line gets none");
        Check.Equal(RenderLayers.Characters, search.Mesh("body")!.Layers, "on the layer the key light reaches");
        Check.Near(1f, search.Material("face").GetShaderParameter("paint_a_amount").AsSingle(), "the face keeps its picture");
        content.Close();
    }

    [Test]
    public static void TwoTonesHasNoLine()
    {
        ContentLibrary content = new ContentLibrary(new PuppetPackage().Root);
        using Stage stage = Stage.Open();
        CharacterModel puppet = stage.Root.Add(content.Character("puppet"));
        content.Characters.Shading = CharacterShading.TwoTones;
        puppet.ShadeNow();
        Godot.ShaderMaterial body = new NodeSearch(puppet).Material("body");
        Check.True(body.Shader.Code.Contains("void light()"), "two tones");
        Check.True(body.NextPass is null, "and no line");
        content.Close();
    }

    [Test]
    public static void ShadingChangesMidClipWithClothingAndBackToFlatLeavesNothing()
    {
        ContentLibrary content = new ContentLibrary(new PuppetPackage().Root);
        using Stage stage = Stage.Open();
        CharacterModel puppet = stage.Root.Add(content.Character("puppet"));
        NodeSearch search = new NodeSearch(puppet);
        Godot.AnimationPlayer player = search.First<Godot.AnimationPlayer>();
        puppet.WearOutfit("dressed");
        puppet.Clips.Play("stand", 0.7f);
        int nodes = search.Count<Godot.Node>();
        content.Characters.Shading = CharacterShading.TwoTonesAndOutline;
        puppet.ShadeNow();
        Check.Equal("stand", puppet.Clips.Current, "the clip plays on");
        Check.Near(0.7f, (float)player.CurrentAnimationPosition, "from where it was");
        Check.True(search.Material("hat").NextPass is Godot.ShaderMaterial, "the hat gets its line");
        Check.Equal(0, puppet.SkinTriangles, "the covered skin stays hidden");
        puppet.Wear("cap");
        Godot.MeshInstance3D cap = search.Mesh("hat")!;
        Check.True(cap.Visible && cap.CastShadow == Godot.GeometryInstance3D.ShadowCastingSetting.ShadowsOnly, "a part made to throw a shadow throws it, unseen");
        Check.True(cap.GetSurfaceOverrideMaterial(0) is null, "and gets no paint and no line");
        content.Characters.Shading = CharacterShading.Flat;
        puppet.ShadeNow();
        CheckFlat(search);
        Check.Equal(nodes, search.Count<Godot.Node>(), "no node added or left behind");
        content.Close();
    }

    [Test]
    public static void AFallenCharacterHeldStillCanBeShaded()
    {
        ContentLibrary content = new ContentLibrary(new PuppetPackage().Root);
        using Stage stage = Stage.Open();
        CharacterModel puppet = stage.Root.Add(content.Character("puppet"));
        Godot.AnimationPlayer player = new NodeSearch(puppet).First<Godot.AnimationPlayer>();
        puppet.Clips.Hold("stand", 0f);
        content.Characters.Shading = CharacterShading.TwoTonesAndOutline;
        puppet.ShadeNow();
        Check.True(puppet.Clips.Current is null && !player.IsPlaying(), "still held");
        Check.Near(0f, (float)player.CurrentAnimationPosition, "on its first moment");
        Check.True(new NodeSearch(puppet).Material("body").NextPass is not null, "and shaded");
        content.Close();
    }

    [Test]
    public static void ACharacterLoadedLaterTakesTheShadingThatIsSet()
    {
        ContentLibrary content = new ContentLibrary(new PuppetPackage().Root);
        using Stage stage = Stage.Open();
        content.Characters.Shading = CharacterShading.TwoTones;
        CharacterModel puppet = stage.Root.Add(content.Character("puppet"));
        Check.True(new NodeSearch(puppet).Material("body").Shader.Code.Contains("void light()"), "two tones from the start");
        void ShadeWithNothing() => content.Characters.Shading = null!;
        Check.Throws<ArgumentNullException>(ShadeWithNothing, "value");
        content.Close();
    }

    private static void CheckFlat(NodeSearch search)
    {
        Godot.ShaderMaterial body = search.Material("body");
        Check.True(body.Shader.Code.Contains("unshaded"), "plain colours, no light");
        Check.True(body.NextPass is null, "no line");
        Check.Equal(RenderLayers.World, search.Mesh("body")!.Layers, "on the world's layer");
        Godot.MeshInstance3D? shadowOnly = search.Mesh("hat");
        if (shadowOnly is not null && shadowOnly.GetSurfaceOverrideMaterial(0) is null)
        {
            Check.True(!shadowOnly.Visible, "a part made to throw a shadow is not drawn");
        }
    }
}
