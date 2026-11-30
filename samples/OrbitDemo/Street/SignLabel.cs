namespace OrbitDemo;

internal sealed class SignLabel(Font font, string kind, string name)
{
    private const float Height = 41.3f;
    private const float Reach = 22f;
    private const float Margin = 8f;

    private static readonly Color Paper = Color.FromHex("#EFE6D2");
    private static readonly Color Ink = Color.FromHex("#2A1E1A");
    private static readonly Color Oxblood = Color.FromHex("#7A2420");

    public RectF? Shown { get; private set; }

    public void Draw(Canvas canvas, Camera camera, SignBoard sign, Vector3 viewer)
    {
        Shown = null;
        if (!camera.CanSee(sign.Top) || Vector3.Distance(viewer, sign.WorldPosition) > Reach)
        {
            return;
        }

        Vector2 over = camera.WorldToScreen(sign.Top);
        TextStyle spaced = new TextStyle(Spacing: 1);
        float width = MathF.Max(150f, MathF.Max(canvas.MeasureText(kind, 12f, spaced, font).X, canvas.MeasureText(name, 13f, font).X) + 28f);
        float x = Math.Clamp(over.X - (width / 2f), Margin, canvas.Size.X - width - Margin);
        float y = Math.Clamp(over.Y - Height - Margin, Margin, canvas.Size.Y - Height - Margin);
        RectF slip = new RectF(x, y, width, Height);
        canvas.FillRect(slip, Paper);
        canvas.FillRect(new RectF(x + 8f, y + 10f, 5f, 5f), Oxblood);
        canvas.Font = font;
        canvas.DrawText(kind, new Vector2(x + 18f, y + 4f), 12f, Oxblood, spaced);
        canvas.DrawText(name, new Vector2(x + 10f, y + 21f), 13f, Ink);
        Shown = slip;
    }
}
