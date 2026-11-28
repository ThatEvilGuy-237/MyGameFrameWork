namespace OrbitDemo;

internal abstract class ArtPanel(string title, RectF area)
{
    protected static readonly Color CaptionColor = Color.FromHex("#9FB0B0");

    protected RectF Area => area;

    public void Draw(Canvas canvas, ArtKit kit)
    {
        canvas.FillRect(area, Color.FromHex("#1B2528"));
        canvas.Font = kit.Lato;
        canvas.DrawText(title, new Vector2(area.X + 12f, area.Y + 8f), 15f, Color.FromHex("#D9BE7A"), new TextStyle(Spacing: 2));
        canvas.Font = null;
        DrawInside(canvas, kit);
    }

    protected abstract void DrawInside(Canvas canvas, ArtKit kit);

    protected static void Caption(Canvas canvas, string text, float x, float y) =>
        canvas.DrawText(text, new Vector2(x, y), 13f, CaptionColor);
}
