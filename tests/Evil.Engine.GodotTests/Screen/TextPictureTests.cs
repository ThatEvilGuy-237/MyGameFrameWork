using Evil.Engine.Mathematics;

namespace Evil.Engine.GodotTests.Screen;

internal static class TextPictureTests
{
    private const float OneStep = 1f / 255f;

    private static readonly Color Panel = Color.FromHex("#1B2528");
    private static readonly Color Red = Color.FromHex("#C0392B");
    private static readonly Color Cream = Color.FromHex("#F2E6C8");

    [Test]
    [Draws]
    public static void TheOutlineReachesAsFarAsItSays()
    {
        using RenderedCanvas view = new RenderedCanvas(240, 90);
        Canvas canvas = view.Canvas;
        TextStyle outlined = new TextStyle(Outline: 3f, OutlineColor: Color.White);
        canvas.FillRect(canvas.Bounds, Color.Black);
        canvas.DrawText("I", new Vector2(20f, 10f), 48f, Color.White);
        canvas.DrawText("I", new Vector2(80f, 10f), 48f, Color.White, outlined);
        using (canvas.Group())
        {
            canvas.Translate(160f, 10f);
            canvas.Scale(2f);
            canvas.DrawText("I", Vector2.Zero, 24f, Color.White, outlined);
        }

        int row = 10 + (int)canvas.Ascent(48f) - 12;
        using Godot.Image picture = view.Render();
        float plain = Lit(picture, row, 0, 60);
        Check.True(plain > 3f, $"the plain I is a stem {plain} pixels wide on row {row}");
        Check.Near(3f, (Lit(picture, row, 60, 140) - plain) / 2f, "Outline 3 reaches 3 pixels round the stem", 0.25f);
        Check.Near(6f, (Lit(picture, row, 140, 240) - plain) / 2f, "in a group scaled twice it reaches 6 screen pixels", 0.25f);
    }

    [Test]
    [Draws]
    public static void AFadedOutlinedWordIsOnePicture()
    {
        using RenderedCanvas view = new RenderedCanvas(200, 70);
        Canvas canvas = view.Canvas;
        canvas.FillRect(canvas.Bounds, Panel);
        canvas.Fade(0.5f);
        canvas.DrawText("12", new Vector2(10f, 12f), 36f, Red);
        canvas.DrawText("12", new Vector2(110f, 12f), 36f, Red, new TextStyle(Outline: 3f, OutlineColor: Cream));
        using Godot.Image picture = view.Render();
        Godot.Color letter = Over(Red, 0.5f);
        List<Godot.Vector2I> inside = PixelsOf(picture, letter, 100);
        Check.True(inside.Count > 100, $"{inside.Count} pixels inside the plain letters at 0.5");
        float worst = 0f;
        foreach (Godot.Vector2I at in inside)
        {
            worst = MathF.Max(worst, Distance(picture.GetPixel(at.X + 100, at.Y), letter));
        }

        Check.Near(0f, worst / OneStep, "inside its letters the outlined word at 0.5 is the plain word at 0.5", 1.5f);
        float band = Brightness(Over(Cream, 0.5f));
        float brightest = Brightest(picture, 100, 200);
        Check.True(brightest <= band + 6f * OneStep, $"nothing is brighter than one outline at 0.5 ({band * 255f:0} of 765), got {brightest * 255f:0}");
    }

    [Test]
    [Draws]
    public static void WhatFollowsAFadedWordStaysInItsGroup()
    {
        using RenderedCanvas view = new RenderedCanvas(80, 60);
        Canvas canvas = view.Canvas;
        canvas.FillRect(canvas.Bounds, Color.Black);
        using (canvas.Group())
        {
            canvas.Translate(40f, 30f);
            canvas.Fade(0.5f);
            canvas.DrawText("1", Vector2.Zero, 16f, Color.White, new TextStyle(Outline: 1f));
            canvas.FillRect(new RectF(10f, 10f, 10f, 10f), Color.White);
        }

        using Godot.Image picture = view.Render();
        Check.Near(0.5f, picture.GetPixel(55, 45).R, "the square after the word is moved by the group to 50,40", 0.01f);
        Check.Near(0f, picture.GetPixel(15, 15).R, "and not left at 10,10", 0.01f);
    }

    private static float Lit(Godot.Image picture, int row, int from, int to)
    {
        float lit = 0f;
        for (int x = from; x < to; x++)
        {
            lit += picture.GetPixel(x, row).R;
        }

        return lit;
    }

    private static Godot.Color Over(Color ink, float share)
    {
        Godot.Color under = Panel.ToGodot();
        return under.Lerp(ink.ToGodot(), share);
    }

    private static List<Godot.Vector2I> PixelsOf(Godot.Image picture, Godot.Color look, int width)
    {
        List<Godot.Vector2I> found = new List<Godot.Vector2I>();
        for (int y = 0; y < picture.GetHeight(); y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (Distance(picture.GetPixel(x, y), look) <= OneStep)
                {
                    found.Add(new Godot.Vector2I(x, y));
                }
            }
        }

        return found;
    }

    private static float Brightest(Godot.Image picture, int from, int to)
    {
        float brightest = 0f;
        for (int y = 0; y < picture.GetHeight(); y++)
        {
            for (int x = from; x < to; x++)
            {
                brightest = MathF.Max(brightest, Brightness(picture.GetPixel(x, y)));
            }
        }

        return brightest;
    }

    private static float Brightness(Godot.Color color) => color.R + color.G + color.B;

    private static float Distance(Godot.Color first, Godot.Color second) =>
        MathF.Max(MathF.Abs(first.R - second.R), MathF.Max(MathF.Abs(first.G - second.G), MathF.Abs(first.B - second.B)));
}
