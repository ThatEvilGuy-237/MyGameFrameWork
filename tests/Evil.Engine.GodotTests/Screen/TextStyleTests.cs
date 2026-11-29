using Evil.Engine.Mathematics;

namespace Evil.Engine.GodotTests.Screen;

internal static class TextStyleTests
{
    [Test]
    public static void AStyleReachesTheText()
    {
        RecordingTarget target = new RecordingTarget();
        Canvas canvas = target.OpenCanvas();
        TextStyle title = new TextStyle(Spacing: 3, Outline: 2f, OutlineColor: Color.Red, Bold: true);
        canvas.DrawText("Albright", new Vector2(10f, 10f), 24f, Color.White, title);
        canvas.DrawText("Attack", new RectF(0f, 100f, 200f, 40f), 18f, Color.White, TextAlign.Center, new TextStyle(Slant: true));
        canvas.DrawParagraph("A long line that wraps", new RectF(0f, 200f, 100f, 80f), 14f, Color.White, new TextStyle(Outline: 1f));
        Check.Equal(title, target.Texts[0].Look.Style, "spacing, outline, outline colour and bold");
        Check.True(target.Texts[1].Look.Style.Slant, "slanted");
        Check.Equal(Color.Black, target.Texts[2].Look.Style.OutlineColor ?? Color.Transparent, "an outline is black unless a colour is given");
        Check.Equal(8, title.OutlineSize, "Godot's outline stroke reaches a quarter of its size, so 2 pixels out is 8");
        canvas.DrawText("plain", new Vector2(0f, 0f), 16f, Color.White);
        Check.Equal(default(TextStyle), target.Texts[3].Look.Style, "the old calls stay plain");
    }

    [Test]
    public static void AnOutlineOfLessThanNothingIsRefused()
    {
        Canvas canvas = new RecordingTarget().OpenCanvas();
        void Inward() => canvas.DrawText("x", new Vector2(0f, 0f), 16f, Color.White, new TextStyle(Outline: -1f));
        Check.Throws<ArgumentOutOfRangeException>(Inward, "Canvas.DrawText: a TextStyle's Outline is 0 for none");
    }

    [Test]
    public static void TextInAScaledGroupIsDrawnForItsSize()
    {
        RecordingTarget target = new RecordingTarget();
        Canvas canvas = target.OpenCanvas();
        canvas.DrawText("one", new Vector2(0f, 0f), 16f, Color.White);
        using (canvas.Group())
        {
            canvas.Scale(2f);
            canvas.Rotate(30f);
            canvas.DrawText("two", new Vector2(0f, 0f), 16f, Color.White);
        }

        Check.Near(1f, target.Texts[0].Look.Scale, "unscaled");
        Check.Near(2f, target.Texts[1].Look.Scale, "twice the size, so its letters are made twice as fine");
    }

    [Test]
    public static void TextFitsSaysWhenTheBoxIsTooSmall()
    {
        Canvas canvas = new RecordingTarget().OpenCanvas();
        Check.True(canvas.TextFits("Albright", new RectF(0f, 0f, 100f, 30f), 18f), "80 wide in 100");
        Check.True(!canvas.TextFits("Albright", new RectF(0f, 0f, 60f, 30f), 18f), "80 wide in 60 is cut");
        Check.True(!canvas.TextFits("Albright", new RectF(0f, 0f, 100f, 30f), 18f, new TextStyle(Spacing: 3)), "spaced out to 101 it is cut");
        Check.True(!canvas.TextFits("Albright", new RectF(0f, 0f, 100f, 10f), 18f), "18 px letters in 10");
        Check.Near(new Vector2(101f, 20f), canvas.MeasureText("Albright", 18f, new TextStyle(Spacing: 3)), "measured with its spacing");
    }

    [Test]
    public static void TheAscentSaysWhereTheLettersStand()
    {
        RecordingTarget target = new RecordingTarget();
        Canvas canvas = target.OpenCanvas();
        Check.Near(15f, canvas.Ascent(18f), "from the line's top to the foot the letters stand on");
        canvas.DrawText("Albright", new Vector2(10f, 20f), 18f, Color.White);
        Check.Near(20f + canvas.Ascent(18f), target.Texts[0].Baseline.Y, "a line drawn from its top-left corner stands that far lower");
        Godot.Node2D node = new Godot.Node2D();
        GodotCanvasTarget real = new GodotCanvasTarget(node);
        Check.True(real.Ascent(32, null) > real.Ascent(16, null), "bigger letters reach higher");
        node.Free();
    }

    [Test]
    public static void TheRealFontSpacesBoldsAndSlants()
    {
        Godot.Node2D node = new Godot.Node2D();
        GodotCanvasTarget target = new GodotCanvasTarget(node);
        float plain = target.Measure("Spacing", 20, null, default(TextStyle)).X;
        float spaced = target.Measure("Spacing", 20, null, new TextStyle(Spacing: 4)).X;
        float bold = target.Measure("Spacing", 20, null, new TextStyle(Bold: true, Slant: true)).X;
        Check.Near(plain + 6f * 4f, spaced, "four more pixels between each two of the seven letters", 1f);
        Check.True(bold >= plain, $"bold and slanted is at least as wide, got {bold} for {plain}");
        target.Measure("again", 20, null, new TextStyle(Spacing: 4));
        Check.Equal(2, target.StyledFontCount, "one font per style, made once");
        target.Close();
        Check.Equal(0, target.StyledFontCount, "freed when the overlay closes");
        node.Free();
    }

    [Test]
    public static void TextFitsCountsTheOutlineAndNotTheLineGap()
    {
        Canvas canvas = new RecordingTarget().OpenCanvas();
        TextStyle outlined = new TextStyle(Outline: 2f);
        Check.True(canvas.TextFits("Albright", new RectF(0f, 0f, 84f, 22f), 18f, outlined), "80 wide and 18 tall, 2 px of outline each side");
        Check.True(!canvas.TextFits("Albright", new RectF(0f, 0f, 82f, 30f), 18f, outlined), "the outline does not fit 82 wide");
        Check.True(!canvas.TextFits("Albright", new RectF(0f, 0f, 100f, 20f), 18f, outlined), "nor 20 tall");
        Check.True(canvas.TextFits("Albright", new RectF(0f, 0f, 100f, 18f), 18f), "a box as tall as the letters' size is enough");
    }
}
