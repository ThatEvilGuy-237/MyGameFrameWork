using Evil.Engine.Mathematics;

namespace Evil.Engine.GodotTests.Screen;

internal static class PictureTests
{
    [Test]
    public static void AWholePictureFillsItsRectangle()
    {
        using TestPicture picture = new TestPicture(64, 32);
        RecordingTarget target = new RecordingTarget();
        Canvas canvas = target.OpenCanvas();
        canvas.DrawTexture(picture.Texture, new RectF(10f, 20f, 128f, 64f));
        DrawnPicture drawn = target.Pictures[0];
        Check.Equal(new RectF(0f, 0f, 64f, 32f), drawn.Source, "the whole picture");
        Check.Equal(new RectF(10f, 20f, 128f, 64f), drawn.Target, "into the rectangle");
        Check.Equal(Color.White, drawn.Tint, "as it is");
    }

    [Test]
    public static void APartOfAPictureTakesATintAndAnOpacity()
    {
        using TestPicture picture = new TestPicture(64, 32);
        RecordingTarget target = new RecordingTarget();
        Canvas canvas = target.OpenCanvas();
        canvas.DrawTexture(picture.Texture, new RectF(32f, 0f, 32f, 32f), new RectF(0f, 0f, 16f, 16f), Color.Red, 0.5f);
        DrawnPicture drawn = target.Pictures[0];
        Check.Equal(new RectF(32f, 0f, 32f, 32f), drawn.Source, "the right half");
        Check.Equal(new Color(1f, 0f, 0f, 0.5f), drawn.Tint, "tinted red at half opacity");
        canvas.DrawTexture(picture.Texture, new RectF(0f, 0f, 8f, 8f), opacity: 0.25f);
        Check.Equal(new Color(1f, 1f, 1f, 0.25f), target.Pictures[1].Tint, "an opacity without a tint");
        void TooOpaque() => canvas.DrawTexture(picture.Texture, new RectF(0f, 0f, 8f, 8f), opacity: 1.5f);
        Check.Throws<ArgumentOutOfRangeException>(TooOpaque, "Canvas.DrawTexture's opacity goes from 0");
    }

    [Test]
    public static void AFrameKeepsItsBordersAndHowItFills()
    {
        using TestPicture picture = new TestPicture(48, 48);
        RecordingTarget target = new RecordingTarget();
        Canvas canvas = target.OpenCanvas();
        canvas.DrawFrame(picture.Texture, new FrameBorders(16f), new RectF(0f, 0f, 300f, 120f), FrameFill.RepeatWhole, middle: FrameFill.Repeat, tint: Color.Yellow);
        DrawnFrame drawn = target.Frames[0];
        Check.Equal(new FrameBorders(16f, 16f, 16f, 16f), drawn.Borders, "one size for all four borders");
        Check.Equal(new RectF(0f, 0f, 300f, 120f), drawn.Target, "into the rectangle");
        Check.Equal(FrameFill.RepeatWhole, drawn.Edges, "edges repeat whole");
        Check.Equal(FrameFill.Repeat, drawn.Middle, "the middle repeats");
        Check.Equal(Color.Yellow, drawn.Tint, "tinted");
        canvas.DrawFrame(picture.Texture, new FrameBorders(8f, 4f, 8f, 4f), new RectF(0f, 0f, 30f, 30f));
        Check.Equal(FrameFill.Stretch, target.Frames[1].Edges, "edges stretch unless asked");
        Check.Equal(FrameFill.Stretch, target.Frames[1].Middle, "the middle stretches unless asked");
    }

    [Test]
    public static void BordersThatDoNotFitThePictureAreRefused()
    {
        using TestPicture picture = new TestPicture(48, 48);
        Canvas canvas = new RecordingTarget().OpenCanvas();
        void TooWide() => canvas.DrawFrame(picture.Texture, new FrameBorders(30f), new RectF(0f, 0f, 100f, 100f));
        Check.Throws<ArgumentOutOfRangeException>(TooWide, "the borders of 'ui/test.png' must be 0 or more and fit inside its 48x48 pixels");
        void LessThanNothing() => canvas.DrawFrame(picture.Texture, new FrameBorders(-1f, 4f, 4f, 4f), new RectF(0f, 0f, 100f, 100f));
        Check.Throws<ArgumentOutOfRangeException>(LessThanNothing, "Canvas.DrawFrame");
    }

    [Test]
    public static void TheOverlayShrinksPicturesThroughTheirMipmaps()
    {
        OverlayNode overlay = new OverlayNode();
        Check.Equal(Godot.CanvasItem.TextureFilterEnum.LinearWithMipmaps, overlay.TextureFilter, "pictures shown smaller use their smaller copies");
        overlay.Free();
    }
}
