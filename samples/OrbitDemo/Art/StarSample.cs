namespace OrbitDemo;

internal sealed class StarSample : EdgeSample
{
    private static readonly Polygon Star = Polygon.Star(Vector2.Zero, 36f, 15f, 5);

    public override void Fill(Canvas canvas)
    {
        canvas.Rotate(12f);
        canvas.FillPolygon(Star, Color.FromHex("#E6B54A"));
    }
}
