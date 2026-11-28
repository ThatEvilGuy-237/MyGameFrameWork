namespace OrbitDemo;

internal sealed class TextPanel() : ArtPanel("TEXT", new RectF(24f, 542f, 840f, 166f))
{
    private const string LongName = "Lady Albright of Gaslight Row";
    private const string ShortName = "Lady Albright";

    protected override void DrawInside(Canvas canvas, ArtKit kit)
    {
        canvas.Font = kit.Lato;
        canvas.DrawText("Letter spacing", new Vector2(40f, 578f), 24f, Color.White, new TextStyle(Spacing: 6));
        canvas.DrawText("Outlined", new Vector2(330f, 574f), 30f, Color.White, new TextStyle(Outline: 3f, OutlineColor: Color.FromHex("#7A1E24")));
        canvas.DrawText("Halo", new Vector2(500f, 574f), 30f, Color.FromHex("#1B2528"), new TextStyle(Outline: 5f, OutlineColor: Color.FromHex("#F2C66D").WithAlpha(0.6f)));
        canvas.Font = null;
        canvas.DrawText("Bold", new Vector2(612f, 580f), 24f, Color.White, new TextStyle(Bold: true));
        canvas.DrawText("Slanted", new Vector2(686f, 580f), 24f, Color.White, new TextStyle(Slant: true));
        DrawScaled(canvas);
        DrawFitting(canvas, kit);
    }

    private static void DrawScaled(Canvas canvas)
    {
        using (canvas.Group())
        {
            canvas.Translate(40f, 622f);
            canvas.Scale(3f);
            canvas.DrawText("Sharp at 3x", new Vector2(0f, 0f), 10f, Color.White);
        }

        Caption(canvas, "10 px text in a group scaled 3 times", 40f, 666f);
    }

    private static void DrawFitting(Canvas canvas, ArtKit kit)
    {
        canvas.Font = kit.Lato;
        RectF box = new RectF(420f, 628f, 200f, 30f);
        bool fits = canvas.TextFits(LongName, box, 20f);
        canvas.DrawRect(box, fits ? Color.Green : Color.FromHex("#E5484D"), 2f);
        canvas.DrawText(fits ? LongName : ShortName, box, 20f, Color.White, TextAlign.Center);
        canvas.Font = null;
        Caption(canvas, $"the long name fits: {fits}, so the short one is shown", 420f, 666f);
    }
}
