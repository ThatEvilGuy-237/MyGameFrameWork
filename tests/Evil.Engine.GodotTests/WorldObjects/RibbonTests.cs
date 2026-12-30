using Evil.Engine.GodotTests.Walking;

namespace Evil.Engine.GodotTests.WorldObjects;

internal static class RibbonTests
{
    private static readonly Godot.Color Green = new Godot.Color(0f, 1f, 0f, 1f);

    [Test]
    public static void ARibbonGoesWithTime()
    {
        using FilledPicture weave = new FilledPicture(Green, Green);
        Ribbon ribbon = new Ribbon(weave.Texture, 0.5f);
        Check.True(ribbon.IsGone, "nothing laid yet");
        ribbon.Lay(Vector3.Zero, Vector3.UnitY);
        ribbon.Lay(Vector3.UnitX, Vector3.One);
        ribbon.Update(0.3f);
        Check.True(!ribbon.IsGone, "still there after 0.3 of 0.5 seconds");
        ribbon.Update(0.3f);
        Check.True(ribbon.IsGone, "gone after 0.6");
        ribbon.Destroy();
    }

    [Test]
    public static void ARibbonNeedsTimeAndPlaces()
    {
        using FilledPicture weave = new FilledPicture(Green, Green);
        void WeaveForNoTime() => new Ribbon(weave.Texture, 0f);
        Check.Throws<ArgumentOutOfRangeException>(WeaveForNoTime, "seconds");
        Ribbon ribbon = new Ribbon(weave.Texture, 1f);
        void LayNowhere() => ribbon.Lay(new Vector3(float.NaN, 0f, 0f), Vector3.UnitY);
        Check.Throws<ArgumentException>(LayNowhere, "near edge");
        void SpreadOverNothing() => ribbon.Metres = 0f;
        Check.Throws<ArgumentOutOfRangeException>(SpreadOverNothing, "metres");
        ribbon.Destroy();
    }

    [Test]
    [Draws]
    public static void ARibbonIsSeenWhereItWasLaidAndNotAcrossABreak()
    {
        using RenderedWorld view = new RenderedWorld(64, 48);
        using FilledPicture weave = new FilledPicture(Green, Green);
        Ribbon ribbon = view.Root.Add(new Ribbon(weave.Texture, 10f));
        Sweep(ribbon, -3f, -1f);
        ribbon.Break();
        Sweep(ribbon, 1f, 3f);
        ribbon.Update(0.01f);
        Check.True(Seen(view, -2f) > 0.5f, "the first stroke");
        Check.True(Seen(view, 2f) > 0.5f, "the second stroke");
        Check.True(Seen(view, 0f) < 0.05f, "and nothing between the two");
        ribbon.Update(11f);
        Check.True(Seen(view, 2f) < 0.05f, "after its time the world is empty again");
    }

    [Test]
    [Draws]
    public static void ATiedRibbonIsLaidWhereTheThingStandsWhenThePictureIsDrawn()
    {
        using RenderedWorld view = new RenderedWorld(64, 48);
        using FilledPicture weave = new FilledPicture(Green, Green);
        Ribbon ribbon = view.Root.Add(new Ribbon(weave.Texture, 10f));
        WorldObject blade = view.Root.Add(new WorldObject("blade"));
        ribbon.Tie(blade, new Vector3(0f, -0.5f, 0f), new Vector3(0f, 0.5f, 0f));
        for (int step = 0; step <= 8; step++)
        {
            blade.Position = new Vector3(step / 4f, 0f, 0f);
            _ = Seen(view, 1f);
        }

        Check.True(Seen(view, 1f) > 0.5f, "the blade went by here");
        ribbon.Untie();
        blade.Position = new Vector3(4f, 0f, 0f);
        Check.True(Seen(view, 3f) < 0.05f, "untied it follows no longer");
        ribbon.Tie(blade, Vector3.Zero, Vector3.UnitY);
        Check.True(Seen(view, 3f) < 0.05f, "and a new knot starts a new stroke");
        blade.Destroy();
        Check.True(Seen(view, 1f) > 0.5f, "what was laid stays when the thing is gone");
    }

    private static void Sweep(Ribbon ribbon, float from, float to)
    {
        for (int step = 0; step <= 8; step++)
        {
            float across = from + ((to - from) * step / 8f);
            ribbon.Lay(new Vector3(across, -0.5f, 0f), new Vector3(across, 0.5f, 0f));
        }
    }

    private static float Seen(RenderedWorld view, float across)
    {
        view.Look(new Vector3(across, 0f, 2f), new Vector3(across, 0f, 0f));
        return view.Middle().G;
    }
}
