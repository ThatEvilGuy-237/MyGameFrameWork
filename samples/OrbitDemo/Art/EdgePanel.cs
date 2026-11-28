namespace OrbitDemo;

internal sealed class EdgePanel() : ArtPanel("SMOOTH EDGES: 0.4.6 LEFT, 0.4.7 RIGHT", new RectF(24f, 370f, 610f, 160f))
{
    private readonly EdgeSample[] _samples = [new DiscSample(), new StarSample(), new IconSample()];

    protected override void DrawInside(Canvas canvas, ArtKit kit)
    {
        float x = 80f;
        foreach (EdgeSample sample in _samples)
        {
            DrawPair(canvas, x, sample);
            x += 200f;
        }
    }

    private static void DrawPair(Canvas canvas, float x, EdgeSample sample)
    {
        canvas.SmoothEdges = false;
        DrawAt(canvas, new Vector2(x, 450f), sample);
        Caption(canvas, "0.4.6", x - 16f, 496f);
        canvas.SmoothEdges = true;
        DrawAt(canvas, new Vector2(x + 84f, 450f), sample);
        Caption(canvas, "0.4.7", x + 68f, 496f);
    }

    private static void DrawAt(Canvas canvas, Vector2 at, EdgeSample sample)
    {
        using TransformScope place = canvas.Group();
        canvas.Translate(at);
        sample.Fill(canvas);
    }
}
