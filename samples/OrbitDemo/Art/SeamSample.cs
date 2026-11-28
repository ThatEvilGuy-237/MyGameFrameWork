namespace OrbitDemo;

internal sealed class SeamSample : EdgeSample
{
    private static readonly Polygon LeftHalf = new Polygon(
        new Vector2(-0.72f, -0.8f), new Vector2(0f, -0.8f), new Vector2(0f, 0.92f), new Vector2(-0.72f, 0.08f));

    private static readonly Polygon LeftInside = new Polygon(
        new Vector2(-0.5f, -0.58f), new Vector2(0f, -0.58f), new Vector2(0f, 0.6f), new Vector2(-0.5f, 0f));

    public override void Fill(Canvas canvas)
    {
        Color ink = Color.FromHex("#B8323C");
        canvas.Scale(40f);
        canvas.FillPolygon(LeftHalf, ink);
        canvas.FillTriangle(new Vector2(0f, -0.8f), new Vector2(0.72f, -0.8f), new Vector2(0.72f, 0.08f), ink);
        canvas.FillTriangle(new Vector2(0f, -0.8f), new Vector2(0.72f, 0.08f), new Vector2(0f, 0.92f), ink);
        canvas.FillPolygon(LeftInside, Color.FromHex("#F2E6CC"));
    }
}
