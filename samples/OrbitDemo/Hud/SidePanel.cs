namespace OrbitDemo;

internal sealed class SidePanel
{
    public const float Width = 320f;

    private const string ButtonLabel = "Side button";

    private bool _hovered;

    public RectF? Find(string label, Vector2 screen) => label == ButtonLabel ? Button(screen) : null;

    public void Update(Vector2 screen, Vector2 mouse)
    {
        bool hovered = Button(screen).Contains(mouse);
        if (hovered == _hovered)
        {
            return;
        }

        _hovered = hovered;
        Console.WriteLine($"side: {(hovered ? "hovered" : "left")} at {(int)mouse.X},{(int)mouse.Y}");
    }

    public void Draw(Canvas canvas)
    {
        RectF panel = new RectF(canvas.Size.X, 0f, Width, canvas.Size.Y);
        canvas.FillRect(panel, Color.FromHex("#101818"));
        canvas.DrawText("Side room", new Vector2(panel.X + 40f, 40f), 20f, Color.White);
        ActionBar.DrawButton(canvas, Button(canvas.Size), ButtonLabel, _hovered, false);
    }

    private static RectF Button(Vector2 screen) => new RectF(screen.X + 40f, 90f, Width - 80f, 56f);
}
