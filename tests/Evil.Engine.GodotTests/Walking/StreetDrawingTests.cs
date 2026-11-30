namespace Evil.Engine.GodotTests.Walking;

internal static class StreetDrawingTests
{
    [Test]
    [Draws]
    public static void FarThingsFadeIntoTheHazeBetweenItsTwoDistances()
    {
        using RenderedWorld view = new RenderedWorld(64, 48);
        view.Air.Fog = Fog.Between(Color.Red, 10f, 50f);
        Box wall = view.Root.Add(new Box(Vector3.One, Color.White));
        wall.Material = Plain(Color.White, false);
        view.Look(new Vector3(0f, 0f, 0.5f), new Vector3(0f, 0f, -10f));
        Check.Near(1f, Seen(view, wall, 5f).G, "5 away, before the haze begins: as it is", 0.03f);
        float middle = Seen(view, wall, 30f).G;
        Check.True(middle > 0.25f && middle < 0.85f, $"30 away, halfway: partly faded (green {middle:0.00})");
        Check.Near(0f, Seen(view, wall, 90f).G, "90 away, past the far distance: the haze's colour", 0.03f);
        Check.Near(1f, Seen(view, wall, 90f).R, "red, the haze's colour", 0.03f);
    }

    [Test]
    [Draws]
    public static void ASeeThroughThingWithAHigherOrderLiesOnTop()
    {
        using RenderedWorld view = new RenderedWorld(64, 48);
        Floor near = Lay(view, new Vector3(0f, 0f, 0.6f), Color.Red);
        Floor far = Lay(view, new Vector3(0f, 0f, -0.6f), Color.Blue);
        view.Look(new Vector3(0f, 6f, 4f), Vector3.Zero);
        Check.True(view.Middle().R > 0.9f, "the same order: the one whose middle is nearer the camera lies on top");
        far.Material.Order = 1;
        Check.True(view.Middle().B > 0.9f, "a higher order lies on top, whatever the distance");
        near.Material.Order = 2;
        Check.True(view.Middle().R > 0.9f, "and the order can change at any time");
    }

    [Test]
    [Draws]
    public static void APictureSeenFromBehindShowsWhenItHasBothSides()
    {
        using RenderedWorld view = new RenderedWorld(64, 48);
        Floor card = view.Root.Add(new Floor(Vector2.One, Color.Green));
        card.Material = Plain(Color.Green, false);
        view.Look(new Vector3(0f, -3f, 1f), Vector3.Zero);
        Check.Near(0f, view.Middle().G, "from behind, one side shows nothing", 0.03f);
        card.Material = Plain(Color.Green, true);
        Check.Near(1f, view.Middle().G, "both sides: seen from behind too", 0.03f);
    }

    [Test]
    [Draws]
    public static void AGlowingPictureShowsItsOwnColoursInTheDark()
    {
        using RenderedWorld view = new RenderedWorld(64, 48);
        using FilledPicture picture = new FilledPicture(new Godot.Color(0f, 0f, 0f, 0f), new Godot.Color(0f, 1f, 0f, 1f));
        Floor sign = view.Root.Add(new Floor(Vector2.One, Color.White));
        sign.Material = Material.GlowingPicture(picture.Texture);
        view.Look(new Vector3(0.25f, 3f, 1f), new Vector3(0.25f, 0f, 0f));
        Godot.Color lit = view.Middle();
        Check.True(lit.G > 0.95f && lit.R < 0.05f, $"no light in the world, and the picture's green glows ({lit})");
        view.Look(new Vector3(-0.25f, 3f, 1f), new Vector3(-0.25f, 0f, 0f));
        Check.True(view.Middle().G < 0.05f, "its clear part shows what lies behind it");
    }

    [Test]
    [Draws]
    public static void AStoneShowsItsTopToTheLightAbove()
    {
        using RenderedWorld view = new RenderedWorld(64, 48);
        view.Air.Background = Background.Solid(Color.Blue);
        Sun above = view.Root.Add(new Sun(-Vector3.UnitY));
        above.Shadows = false;
        Prism stone = view.Root.Add(new Prism(8, 2f, 0.4f, Color.White));
        stone.Material.Roughness = 1f;
        view.Look(new Vector3(0f, 6f, 3f), new Vector3(0f, 0.2f, 0f));
        Godot.Color top = view.Middle();
        Check.True(top.G > 0.3f, $"the top faces up and the camera: lit, so it is drawn the right way round ({top})");
        view.Look(new Vector3(0f, 0f, 6f), Vector3.Zero);
        Godot.Color side = view.Middle();
        Check.True(side.G < 0.1f && side.B < 0.1f, $"a side faces the camera, not the light: dark, and the stone is there, not the sky ({side})");
    }

    private static Godot.Color Seen(RenderedWorld view, Box wall, float distance)
    {
        wall.Position = new Vector3(0f, 0f, -distance);
        wall.Scale = new Vector3(distance, distance, 0.1f);
        return view.Middle();
    }

    private static Floor Lay(RenderedWorld view, Vector3 middle, Color color)
    {
        Floor card = view.Root.Add(new Floor(new Vector2(2f, 2f), color));
        card.Material = Plain(color.WithAlpha(0.99f), false);
        card.Position = middle;
        return card;
    }

    private static Material Plain(Color color, bool bothSides)
    {
        Material plain = new Material(color);
        plain.Unshaded = true;
        plain.BothSides = bothSides;
        return plain;
    }
}
