namespace Evil.Engine.GodotTests.Characters;

internal static class KeyLightTests
{
    [Test]
    public static void TheKeyLightShinesOnCharactersOnlyAndOnlyWhenTheyAreShaded()
    {
        ContentLibrary content = new ContentLibrary(new PuppetPackage().Root);
        using Stage stage = Stage.Open();
        content.Characters.HangIn(stage.Root.Node);
        Godot.DirectionalLight3D light = content.Characters.Light ?? throw new CheckFailed("no key light was hung");
        Check.Equal(RenderLayers.Characters, light.LightCullMask, "it lights characters only");
        Check.Equal(RenderLayers.Characters, light.ShadowCasterMask, "only characters throw shadows in it");
        Check.True(light.ShadowEnabled, "a hat throws its shadow on a face");
        Check.True(!light.Visible, "off while characters are flat");
        content.Characters.Shading = CharacterShading.TwoTones;
        Check.True(light.Visible, "on for two tones");
        content.Characters.Shading = CharacterShading.Flat;
        Check.True(!light.Visible, "off again");
        content.Close();
        Check.True(content.Characters.Light is null && !Godot.GodotObject.IsInstanceValid(light), "freed when the content closes");
    }

    [Test]
    public static void TheKeyLightFallsTheWayItIsToldAsTheCameraSeesIt()
    {
        ContentLibrary content = new ContentLibrary(new PuppetPackage().Root);
        using Stage stage = Stage.Open();
        Camera camera = stage.AddCamera(new Vector3(6f, 2f, 0f));
        content.Characters.HangIn(stage.Root.Node);
        Check.Near(CharacterLighting.AsDesigned, content.Characters.KeyLight, "the light the characters were designed under");
        content.Characters.KeyLight = new Vector3(0f, -2f, 0f);
        Check.Near(-Vector3.UnitY, content.Characters.KeyLight, "kept as a direction");
        content.Characters.KeyLight = new Vector3(1f, 0f, -1f);
        Check.Near(Vector3.Normalize(new Vector3(1f, 0f, -1f)), Seen(camera, content.Characters.Light!), "as the camera sees it");
        void PointNowhere() => content.Characters.KeyLight = Vector3.Zero;
        Check.Throws<ArgumentException>(PointNowhere, "needs a direction with a length");
        void PointAtNothing() => content.Characters.KeyLight = new Vector3(float.NaN, -1f, 0f);
        Check.Throws<ArgumentException>(PointAtNothing, "CharacterLighting.AsDesigned");
        content.Close();
    }

    [Test]
    public static void ALightIntoThePictureLightsWhatFacesTheCamera()
    {
        ContentLibrary content = new ContentLibrary(new PuppetPackage().Root);
        using Stage stage = Stage.Open();
        Camera camera = stage.AddCamera(new Vector3(6f, 2f, 3f));
        content.Characters.HangIn(stage.Root.Node);
        Godot.DirectionalLight3D light = content.Characters.Light!;
        content.Characters.KeyLight = CharacterLighting.AsDesigned;
        Check.True(Lit(camera, light) > 0.5f, "the designed light, its z negative, lights a face turned to the camera");
        content.Characters.KeyLight = new Vector3(0f, 0f, -1f);
        Check.Near(1f, Lit(camera, light), "straight into the picture lights it fully");
        content.Characters.KeyLight = new Vector3(0.55f, -0.6f, 0.75f);
        Check.True(Lit(camera, light) < 0f, "a positive z falls toward the viewer and leaves that face in shade");
        content.Close();
    }

    [Test]
    public static void TheKeyLightsShadowIsSharpOfItsOwn()
    {
        ContentLibrary content = new ContentLibrary(new PuppetPackage().Root);
        using Stage stage = Stage.Open();
        content.Characters.HangIn(stage.Root.Node);
        Godot.DirectionalLight3D light = content.Characters.Light!;
        Check.True(light.ShadowBlur <= 0.1f, "a small blur on the key light alone gives the tones a clean edge, so the game's soft filter stays for the ground");
        Check.Near(0.01f, light.ShadowBias * light.ShadowBlur, "Godot scales a directional light's bias with its blur, so the bias is raised by the same factor (a blur of zero gave stripes of shadow acne)");
        content.Close();
    }

    [Test]
    public static void SceneLightsLeaveCharactersToTheKeyLight()
    {
        Sun sun = new Sun();
        Lamp lamp = new Lamp();
        Spotlight spot = new Spotlight(Color.White, 5f, 30f);
        Check.Equal(0u, ((Godot.Light3D)sun.Node).LightCullMask & RenderLayers.Characters, "the sun");
        Check.Equal(0u, ((Godot.Light3D)lamp.Node).LightCullMask & RenderLayers.Characters, "a lamp");
        Check.Equal(0u, ((Godot.Light3D)spot.Node).LightCullMask & RenderLayers.Characters, "a spotlight");
        Check.Equal(RenderLayers.All, ((Godot.DirectionalLight3D)sun.Node).ShadowCasterMask & RenderLayers.All, "a character still throws its shadow in the sun");
        Check.True((((Godot.Light3D)sun.Node).LightCullMask & RenderLayers.World) != 0, "and the sun lights the world");
        sun.Destroy();
        lamp.Destroy();
        spot.Destroy();
    }

    private static float Lit(Camera camera, Godot.DirectionalLight3D light)
    {
        Godot.Vector3 towardCamera = camera.Node.GlobalBasis.Orthonormalized().Z;
        Godot.Vector3 towardLight = light.GlobalBasis.Z;
        return towardCamera.Dot(towardLight);
    }

    private static Vector3 Seen(Camera camera, Godot.DirectionalLight3D light)
    {
        Godot.Basis view = camera.Node.GlobalBasis.Orthonormalized().Inverse();
        return (view * -light.GlobalBasis.Z).Normalized().ToEvil();
    }
}
