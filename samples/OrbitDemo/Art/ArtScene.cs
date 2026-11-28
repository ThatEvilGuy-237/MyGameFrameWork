namespace OrbitDemo;

internal sealed class ArtScene : Scene
{
    private readonly ArtPanel[] _panels = [new PicturePanel(), new FramePanel(), new EdgePanel(), new LinePanel(), new TextPanel(), new FadePanel()];
    private ArtKit _kit = null!;

    protected override void Enter()
    {
        _kit = new ArtKit(Game.Content.Font("fonts/Lato-Bold.ttf"), Game.Content.Texture("ui/emblem.png"), Game.Content.Texture("ui/frame.png"));
    }

    protected override void Draw(Canvas canvas)
    {
        canvas.FillRect(canvas.Bounds, Color.FromHex("#12191B"));
        canvas.Font = _kit.Lato;
        canvas.DrawText("Evil Engine 0.4.7: pictures, frames, smooth edges and styled text", new Vector2(24f, 14f), 26f, Color.White, new TextStyle(Spacing: 1, Outline: 2f));
        canvas.Font = null;
        foreach (ArtPanel panel in _panels)
        {
            panel.Draw(canvas, _kit);
        }
    }
}
