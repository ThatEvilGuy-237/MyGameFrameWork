using Evil.Engine.Mathematics;

namespace Evil.Engine.GodotTests.Screen;

internal static class ShapeTests
{
    [Test]
    public static void FilledShapesGetASoftEdgeOnePixelWide()
    {
        RecordingTarget target = new RecordingTarget();
        Canvas canvas = target.OpenCanvas();
        canvas.FillCircle(new Vector2(100f, 100f), 30f, Color.White);
        canvas.FillTriangle(new Vector2(0f, 0f), new Vector2(20f, 0f), new Vector2(0f, 20f), Color.Red);
        canvas.FillPolygon(Polygon.Star(new Vector2(50f, 50f), 30f, 12f, 5), Color.Yellow);
        Check.Equal("transform 0,0 | soft " + SoftEdge.SidesFor(30f) + " | soft 3 | soft 10", target.Script, "every fill is soft");
        foreach (DrawnShape shape in target.Shapes)
        {
            Check.Near(1f, shape.Edge.Width, "one pixel of soft edge");
        }

        Check.Equal(Color.Yellow, target.Shapes[2].Color, "in its colour");
    }

    [Test]
    public static void TheSoftEdgeStaysOnePixelInsideAScaledGroup()
    {
        RecordingTarget target = new RecordingTarget();
        Canvas canvas = target.OpenCanvas();
        using (canvas.Group())
        {
            canvas.Scale(40f);
            canvas.FillCircle(Vector2.Zero, 1f, Color.White);
        }

        Check.Near(1f / 40f, target.Shapes[0].Edge.Width, "a fortieth of a unit is one pixel");
        Check.Equal(SoftEdge.SidesFor(40f), target.Shapes[0].Edge.Count, "as many sides as a circle 40 pixels wide");
    }

    [Test]
    public static void AScaledWindowKeepsTheEdgeOneScreenPixel()
    {
        RecordingTarget target = new RecordingTarget();
        target.PixelScale = 1.5f;
        Canvas canvas = target.OpenCanvas();
        canvas.FillTriangle(new Vector2(0f, 0f), new Vector2(20f, 0f), new Vector2(0f, 20f), Color.Red);
        Check.Near(1f / 1.5f, target.Shapes[0].Edge.Width, "two thirds of a layout pixel is one screen pixel at 1.5 times");
    }

    [Test]
    public static void HardEdgesDrawAsBeforeUntilTheNextScene()
    {
        RecordingTarget target = new RecordingTarget();
        Canvas canvas = target.OpenCanvas();
        canvas.SmoothEdges = false;
        canvas.FillCircle(new Vector2(10f, 10f), 5f, Color.White);
        canvas.FillTriangle(new Vector2(0f, 0f), new Vector2(20f, 0f), new Vector2(0f, 20f), Color.Red);
        canvas.FillPolygon(Polygon.Regular(Vector2.Zero, 10f, 6), Color.Red);
        Check.Equal("transform 0,0 | circle | polygon | polygon", target.Script, "the 0.4.6 drawing");
        canvas.ResetTransform();
        Check.True(canvas.SmoothEdges, "the next scene starts smooth");
    }

    [Test]
    public static void OverlayEdgesSetTheOverlaysSamples()
    {
        Godot.SubViewport view = new Godot.SubViewport();
        Graphics graphics = new Graphics(new GraphicsSettings(EdgeSmoothing.X2, OverlayEdges: EdgeSmoothing.X4), view);
        Check.Equal(Godot.Viewport.Msaa.Msaa4X, view.Msaa2D, "the overlay from the settings");
        Check.Equal(Godot.Viewport.Msaa.Msaa2X, view.Msaa3D, "the world on its own setting");
        graphics.OverlayEdges = EdgeSmoothing.Off;
        Check.Equal(Godot.Viewport.Msaa.Disabled, view.Msaa2D, "overlay samples off");
        Check.Equal(EdgeSmoothing.Off, new GraphicsSettings().OverlayEdges, "off unless a game asks");
        view.Free();
    }

    [Test]
    public static void AStretchedGroupKeepsTheEdgeOneScreenPixelEachWay()
    {
        RecordingTarget target = new RecordingTarget();
        Canvas canvas = target.OpenCanvas();
        using (canvas.Group())
        {
            canvas.Scale(6f, 1f);
            canvas.FillCircle(Vector2.Zero, 10f, Color.White);
        }

        SoftEdge edge = target.Shapes[0].Edge;
        Check.Equal(SoftEdge.SidesFor(60f), edge.Count, "as many sides as a circle 60 pixels wide, its long axis");
        float thinnest = edge.Width;
        foreach (float width in edge.Widths)
        {
            thinnest = MathF.Min(thinnest, width);
        }

        Check.Near(1f, edge.Width, "one unit down is one screen pixel at the top and bottom", 0.01f);
        Check.Near(1f / 6f, thinnest, "a sixth of a unit across is one screen pixel at the ends", 0.01f);
    }
}
