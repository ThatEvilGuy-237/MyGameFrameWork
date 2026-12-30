using Evil.Engine.GodotTests.Walking;

namespace Evil.Engine.GodotTests.WorldObjects;

internal static class SheetPictureTests
{
    private static readonly Godot.Color Red = new Godot.Color(1f, 0f, 0f, 1f);
    private static readonly Godot.Color Green = new Godot.Color(0f, 1f, 0f, 1f);

    [Test]
    public static void ASheetKnowsHowManyPicturesItHolds()
    {
        using FilledPicture sheet = new FilledPicture(Red, Green);
        SheetPicture picture = new SheetPicture(sheet.Texture, 4, 3, new Vector2(2f, 1f));
        Check.Equal(12, picture.Pictures, "four across and three down");
        picture.Shown = 11;
        Check.Equal(11, picture.Shown, "the last one");
        void ShowPastTheLast() => picture.Shown = 12;
        Check.Throws<ArgumentOutOfRangeException>(ShowPastTheLast, "Shown");
        void ShowBeforeTheFirst() => picture.Shown = -1;
        Check.Throws<ArgumentOutOfRangeException>(ShowBeforeTheFirst, "Shown");
        picture.There = 3f;
        Check.Near(1f, picture.There, "more than there is not possible");
        picture.Destroy();
    }

    [Test]
    public static void ASheetNeedsPicturesAndASize()
    {
        using FilledPicture sheet = new FilledPicture(Red, Green);
        void HangNothingAcross() => new SheetPicture(sheet.Texture, 0, 1, Vector2.One);
        Check.Throws<ArgumentOutOfRangeException>(HangNothingAcross, "across");
        void HangNothingDown() => new SheetPicture(sheet.Texture, 1, 0, Vector2.One);
        Check.Throws<ArgumentOutOfRangeException>(HangNothingDown, "down");
        void HangALine() => new SheetPicture(sheet.Texture, 1, 1, Vector2.UnitX);
        Check.Throws<ArgumentOutOfRangeException>(HangALine, "size");
    }

    [Test]
    [Draws]
    public static void ASheetShowsOnePictureAtATimeInItsOwnColours()
    {
        using RenderedWorld view = new RenderedWorld(64, 48);
        using FilledPicture sheet = new FilledPicture(Red, Green);
        SheetPicture picture = view.Root.Add(new SheetPicture(sheet.Texture, 2, 1, new Vector2(2f, 2f)));
        view.Look(new Vector3(0f, 0f, 3f), Vector3.Zero);
        Godot.Color first = view.Middle();
        Check.True(first.R > 0.95f && first.G < 0.05f, $"the first picture, without a light in the world ({first})");
        picture.Shown = 1;
        Godot.Color second = view.Middle();
        Check.True(second.G > 0.95f && second.R < 0.05f, $"the second picture ({second})");
        picture.There = 0f;
        Godot.Color gone = view.Middle();
        Check.True(gone.G < 0.02f && gone.R < 0.02f, $"faded away ({gone})");
    }

    [Test]
    [Draws]
    public static void APictureFacesTheCameraUntilItIsToldNotTo()
    {
        using RenderedWorld view = new RenderedWorld(64, 48);
        using FilledPicture sheet = new FilledPicture(Red, Red);
        SheetPicture picture = view.Root.Add(new SheetPicture(sheet.Texture, 1, 1, new Vector2(2f, 2f)));
        view.Look(new Vector3(3f, 0f, 0f), Vector3.Zero);
        Check.True(view.Middle().R > 0.95f, "seen from its side it has turned to the camera");
        picture.FacesCamera = false;
        view.Look(new Vector3(3f, 0f, 0.02f), new Vector3(0f, 0f, 0.02f));
        Check.True(view.Middle().R < 0.05f, "standing still it is seen on its edge");
        view.Look(new Vector3(0f, 0f, 3f), Vector3.Zero);
        Check.True(view.Middle().R > 0.95f, "and from the front it is there");
    }

    [Test]
    [Draws]
    public static void APictureStandsBeforeWhatItIsOn()
    {
        using RenderedWorld view = new RenderedWorld(64, 48);
        using FilledPicture sheet = new FilledPicture(Red, Red);
        SheetPicture picture = view.Root.Add(new SheetPicture(sheet.Texture, 1, 1, new Vector2(2f, 2f)));
        view.Root.Add(new Box(new Vector3(1f, 1f, 1f), Color.White));
        view.Look(new Vector3(0f, 0f, 4f), Vector3.Zero);
        Check.True(view.Middle().R < 0.05f, "inside a box it is hidden");
        picture.Toward = 0.8f;
        Check.True(view.Middle().R > 0.95f, "drawn 0.8 metres nearer it stands before the box");
    }

    [Test]
    [Draws]
    public static void APictureLiesOverItsFloorAndBehindWhatStandsOnIt()
    {
        using RenderedWorld view = new RenderedWorld(64, 48);
        using FilledPicture sheet = new FilledPicture(Red, Red);
        Box ground = view.Root.Add(new Box(new Vector3(20f, 0.2f, 20f), Color.White));
        ground.Material = Material.Glowing(Color.White);
        ground.Position = new Vector3(0f, -0.1f, 0f);
        SheetPicture picture = view.Root.Add(new SheetPicture(sheet.Texture, 1, 1, new Vector2(4f, 4f)));
        picture.Position = new Vector3(0f, 0.5f, 0f);
        view.Look(new Vector3(0f, 2f, 4f), new Vector3(0f, 0f, 1f));
        Check.True(view.Middle().G > 0.5f, $"what hangs below the floor is cut off by it ({view.Middle()})");
        picture.Floor = 0f;
        Godot.Color lying = view.Middle();
        Check.True(lying.R > 0.95f && lying.G < 0.05f, $"told where the floor is, it lies on it ({lying})");
        Box standing = view.Root.Add(new Box(new Vector3(0.5f, 0.5f, 0.5f), Color.White));
        standing.Material = Material.Glowing(Color.White);
        standing.Position = new Vector3(0f, 0.25f, 1.4f);
        Check.True(view.Middle().G > 0.5f, $"what stands on the floor still stands before it ({view.Middle()})");
        void LieOnNothing() => picture.Floor = float.NaN;
        Check.Throws<ArgumentException>(LieOnNothing, "Floor");
    }
}
