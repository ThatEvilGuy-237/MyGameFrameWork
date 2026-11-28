using Evil.Engine.Mathematics;

namespace Evil.Engine.GodotTests.Screen;

internal static class OpacityTests
{
    [Test]
    public static void FadeMultipliesInsideAGroupAndEndsWithIt()
    {
        RecordingTarget target = new RecordingTarget();
        Canvas canvas = target.OpenCanvas();
        RectF dot = new RectF(0f, 0f, 1f, 1f);
        using (canvas.Group())
        {
            canvas.Fade(0.5f);
            canvas.FillRect(dot, Color.White);
            using (canvas.Group())
            {
                canvas.Fade(0.5f);
                canvas.FillRect(dot, Color.White.WithAlpha(0.8f));
            }

            canvas.FillRect(dot, Color.White);
        }

        canvas.FillRect(dot, Color.White);
        Check.Near(0.5f, target.Colors[0].A, "half");
        Check.Near(0.2f, target.Colors[1].A, "0.8 times a half times a half");
        Check.Near(0.5f, target.Colors[2].A, "back to half when the inner group ends");
        Check.Near(1f, target.Colors[3].A, "whole outside");
    }

    [Test]
    public static void FadeReachesTextOutlinesPicturesAndShapes()
    {
        using TestPicture picture = new TestPicture(8, 8);
        RecordingTarget target = new RecordingTarget();
        Canvas canvas = target.OpenCanvas();
        canvas.Push();
        canvas.Fade(0.5f);
        canvas.DrawText("Hi", new Vector2(0f, 0f), 16f, Color.White, new TextStyle(Outline: 2f, OutlineColor: Color.Red));
        canvas.DrawTexture(picture.Texture, new RectF(0f, 0f, 8f, 8f));
        canvas.FillCircle(Vector2.Zero, 4f, Color.Yellow);
        canvas.Pop();
        Check.Near(0.5f, target.Texts[0].Color.A, "the letters");
        Check.Near(0.5f, (target.Texts[0].Look.Style.OutlineColor ?? Color.Black).A, "their outline");
        Check.Near(0.5f, target.Pictures[0].Tint.A, "the picture");
        Check.Near(0.5f, target.Shapes[0].Color.A, "the shape");
        Check.Near(1f, canvas.Opacity, "Pop ends the fade too");
    }

    [Test]
    public static void EachSceneAndFrameStartsOpaque()
    {
        RecordingTarget target = new RecordingTarget();
        Canvas canvas = target.OpenCanvas();
        canvas.Fade(0.2f);
        canvas.ResetTransform();
        Check.Near(1f, canvas.Opacity, "the next scene");
        canvas.Fade(0.2f);
        canvas.End();
        canvas.Begin(new Vector2(800f, 600f));
        Check.Near(1f, canvas.Opacity, "the next frame");
        void BrighterThanWhole() => canvas.Fade(2f);
        Check.Throws<ArgumentOutOfRangeException>(BrighterThanWhole, "Canvas.Fade's opacity goes from 0 (nothing shows) to 1");
    }
}
