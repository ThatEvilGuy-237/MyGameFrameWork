using System.Numerics;
using Evil.Engine.Mathematics;

namespace Evil.Engine.Tests.Mathematics.SoftEdges;

internal static class SoftEdgeExamples
{
    [Test]
    public static void ASquareGetsAHalfPixelEachWay()
    {
        Polygon square = Polygon.Rectangle(new RectF(0f, 0f, 10f, 10f));
        SoftEdge edge = new SoftEdge(square.Corners, square.Triangles, 1f);
        Check.Equal(4, edge.Count, "corners");
        Check.Near(new Vector2(0.5f, 0.5f), edge.Points[0], "solid corner");
        Check.Near(new Vector2(-0.5f, -0.5f), edge.Points[4], "rim corner");
        Check.Near(new Vector2(10.5f, 10.5f), edge.Points[6], "opposite rim corner");
        Check.Equal(6 + 24, edge.Triangles.Length, "two triangles inside, eight in the rim");
    }

    [Test]
    public static void TheWindingDoesNotTurnTheBandInsideOut()
    {
        Polygon clockwise = new Polygon(new Vector2(0f, 0f), new Vector2(0f, 10f), new Vector2(10f, 10f), new Vector2(10f, 0f));
        SoftEdge edge = new SoftEdge(clockwise.Corners, clockwise.Triangles, 2f);
        Check.Near(new Vector2(1f, 1f), edge.Points[0], "solid corner inside");
        Check.Near(new Vector2(-1f, -1f), edge.Points[4], "rim corner outside");
    }

    [Test]
    public static void ACircleHasMoreSidesWhenItIsBigger()
    {
        Check.Equal(12, SoftEdge.SidesFor(1f), "a dot still gets a dozen");
        Check.True(SoftEdge.SidesFor(300f) > SoftEdge.SidesFor(30f), "more sides for a bigger circle");
        Check.Equal(256, SoftEdge.SidesFor(100000f), "at most 256");
        SoftEdge circle = SoftEdge.Circle(new Vector2(5f, 5f), 20f, 40, 1f);
        Check.Near(20.5f, Vector2.Distance(new Vector2(5f, 5f), circle.Points[40]), "the rim is half a pixel out", 0.01f);
        Check.Equal(38 * 3 + 40 * 6, circle.Triangles.Length, "a fan and the rim");
    }

    [Test]
    public static void ASharpTipKeepsItsRimClose()
    {
        SoftEdge tip = SoftEdge.Triangle(new Vector2(0f, 0f), new Vector2(100f, 1f), new Vector2(0f, 2f), 1f);
        Check.True(Vector2.Distance(new Vector2(100f, 1f), tip.Points[4]) <= 2.01f, $"the rim at the needle's tip stays within twice the width, got {tip.Points[4]}");
    }
}
