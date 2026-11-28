namespace OrbitDemo;

internal sealed class LinePanel() : ArtPanel("LINES", new RectF(646f, 370f, 610f, 160f))
{
    private static readonly Vector2[] Wave = MakeWave();

    protected override void DrawInside(Canvas canvas, ArtKit kit)
    {
        canvas.DrawDashedLine(new Vector2(666f, 414f), new Vector2(1236f, 414f), Color.FromHex("#E6C36A"), 2f, 10f);
        Caption(canvas, "a dashed line, dashes of 10 px", 666f, 422f);
        canvas.DrawLine(Wave, Color.FromHex("#7FB8FF"), 3f);
        Caption(canvas, "one line through 24 points", 666f, 504f);
    }

    private static Vector2[] MakeWave()
    {
        Vector2[] points = new Vector2[24];
        for (int i = 0; i < points.Length; i++)
        {
            float x = 666f + i * 570f / (points.Length - 1);
            points[i] = new Vector2(x, 472f + MathF.Sin(i * 0.7f) * 20f);
        }

        return points;
    }
}
