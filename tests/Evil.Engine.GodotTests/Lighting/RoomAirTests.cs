namespace Evil.Engine.GodotTests.Lighting;

internal static class RoomAirTests
{
    [Test]
    public static void ARoomsAirHasShadeBounceMirrorAndHaze()
    {
        Atmosphere air = new Atmosphere();
        Check.True(air.CornerShade is null && air.Haze is null && air.BouncedLight == 0f && !air.Mirroring, "all off at first");
        air.CornerShade = new CornerShade(2.5f, 0.8f, 0.4f);
        air.BouncedLight = 0.7f;
        air.Mirroring = true;
        air.Haze = new Haze(Color.Red, 0.02f, 24f);
        Check.True(air.Native.SsaoEnabled && air.Native.SsilEnabled && air.Native.SsrEnabled && air.Native.VolumetricFogEnabled, "all on");
        Check.Near(2.5f, air.Native.SsaoIntensity, "shade strength");
        Check.Near(0.8f, air.Native.SsaoRadius, "shade reach");
        Check.Near(0.4f, air.Native.SsaoLightAffect, "its share in lamp light");
        Check.Near(0.7f, air.BouncedLight, "bounce");
        Check.Near(0.02f, air.Native.VolumetricFogDensity, "haze density");
        Check.Near(24f, air.Native.VolumetricFogLength, "haze reach");
        air.CornerShade = null;
        air.BouncedLight = 0f;
        air.Mirroring = false;
        air.Haze = null;
        Check.True(!air.Native.SsaoEnabled && !air.Native.SsilEnabled && !air.Native.SsrEnabled && !air.Native.VolumetricFogEnabled, "all off again");
        void ShadeWithoutANumber() => _ = new CornerShade(float.NaN, 1f, 0f);
        Check.Throws<ArgumentException>(ShadeWithoutANumber, "finite");
    }

    [Test]
    public static void ALampHasAFlameAndAShareInTheHaze()
    {
        Lamp lamp = new Lamp(Color.White, 5f);
        lamp.FlameSize = 0.12f;
        lamp.Highlight = 0.8f;
        lamp.InHaze = 3f;
        Check.Near(0.12f, lamp.FlameSize, "flame");
        Check.Near(0.8f, lamp.Highlight, "highlight");
        Check.Near(3f, lamp.InHaze, "haze");
        lamp.FlameSize = -1f;
        lamp.Highlight = -1f;
        lamp.InHaze = -1f;
        Check.True(lamp.FlameSize == 0f && lamp.Highlight == 0f && lamp.InHaze == 0f, "none below 0");
        lamp.Destroy();
    }

    [Test]
    public static void ARoomReflectionKnowsItsRoom()
    {
        RoomReflection mirror = new RoomReflection(new Vector3(10f, 4f, 8f));
        Godot.ReflectionProbe probe = (Godot.ReflectionProbe)mirror.Node;
        Check.Near(new Vector3(10f, 4f, 8f), mirror.Size, "size");
        Check.True(probe.Interior && probe.BoxProjection, "a closed room, its walls where they are");
        Check.Equal(RenderLayers.AllButCharacters, probe.CullMask, "without the characters, who walk away again");
        Check.True(mirror.LightsTheRoom, "its walls light it");
        mirror.LightsTheRoom = false;
        mirror.Strength = 0.4f;
        Check.True(!mirror.LightsTheRoom, "or not");
        Check.Near(0.4f, mirror.Strength, "strength");
        void MakeItFlat() => mirror.Size = new Vector3(10f, 0f, 8f);
        Check.Throws<ArgumentOutOfRangeException>(MakeItFlat, "each above 0");
        mirror.Destroy();
    }
}
