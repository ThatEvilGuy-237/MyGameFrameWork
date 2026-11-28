namespace OrbitDemo;

internal sealed class DiscSample : EdgeSample
{
    public override void Fill(Canvas canvas) => canvas.FillCircle(Vector2.Zero, 34f, Color.FromHex("#F2E6CC"));
}
