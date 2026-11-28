namespace OrbitDemo;

internal sealed class IconSample : EdgeSample
{
    private static readonly Polygon Shield = new Polygon(
        new Vector2(-0.5f, -0.55f), new Vector2(0.5f, -0.55f), new Vector2(0.5f, 0.05f), new Vector2(0.3f, 0.4f),
        new Vector2(0f, 0.6f), new Vector2(-0.3f, 0.4f), new Vector2(-0.5f, 0.05f));

    public override void Fill(Canvas canvas)
    {
        canvas.Scale(66f);
        canvas.FillPolygon(Shield, Color.FromHex("#B8323C"));
        canvas.FillTriangle(new Vector2(0f, -0.35f), new Vector2(0.22f, 0.2f), new Vector2(-0.22f, 0.2f), Color.FromHex("#F2E6CC"));
    }
}
