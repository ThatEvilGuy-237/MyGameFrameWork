using System.Numerics;
using Evil.Engine.Mathematics;

namespace Evil.Engine.Tests.Mathematics.SoftEdges;

internal static class SoftEdgeExamples
{
    [Test]
    public static void ASquareKeepsItsOutlineAndGetsAPixelOutside()
    {
        Polygon square = Polygon.Rectangle(new RectF(0f, 0f, 10f, 10f));
        SoftEdge edge = new SoftEdge(square.Corners, square.Triangles, 1f);
        Check.Equal(4, edge.Count, "corners");
        Check.Near(new Vector2(0f, 0f), edge.Points[0], "the solid part ends on the outline");
        Check.Near(new Vector2(-1f, -1f), edge.Points[4], "rim corner a pixel out");
        Check.Near(new Vector2(11f, 11f), edge.Points[6], "opposite rim corner");
        Check.Equal(6 + 24, edge.Triangles.Length, "two triangles inside, eight in the rim");
    }

    [Test]
    public static void TheWindingDoesNotTurnTheBandInsideOut()
    {
        Polygon clockwise = new Polygon(new Vector2(0f, 0f), new Vector2(0f, 10f), new Vector2(10f, 10f), new Vector2(10f, 0f));
        SoftEdge edge = new SoftEdge(clockwise.Corners, clockwise.Triangles, 2f);
        Check.Near(new Vector2(0f, 0f), edge.Points[0], "solid corner on the outline");
        Check.Near(new Vector2(-2f, -2f), edge.Points[4], "rim corner outside");
    }

    [Test]
    public static void ACircleHasMoreSidesWhenItIsBigger()
    {
        Check.Equal(12, SoftEdge.SidesFor(1f), "a dot still gets a dozen");
        Check.True(SoftEdge.SidesFor(300f) > SoftEdge.SidesFor(30f), "more sides for a bigger circle");
        Check.Equal(256, SoftEdge.SidesFor(100000f), "at most 256");
        SoftEdge circle = SoftEdge.Circle(new Vector2(5f, 5f), 20f, 40, 1f);
        Check.Near(21f, Vector2.Distance(new Vector2(5f, 5f), circle.Points[40]), "the rim is a pixel out", 0.01f);
        Check.Near(20f, Vector2.Distance(new Vector2(5f, 5f), circle.Points[0]), "the solid part keeps the radius", 1e-4f);
        Check.Equal(38 * 3 + 40 * 6, circle.Triangles.Length, "a fan and the rim");
    }

    [Test]
    public static void ASharpTipKeepsItsRimClose()
    {
        SoftEdge tip = SoftEdge.Triangle(new Vector2(0f, 0f), new Vector2(100f, 1f), new Vector2(0f, 2f), Matrix3x2.Identity);
        Check.True(Vector2.Distance(new Vector2(100f, 1f), tip.Points[4]) <= 2.01f, $"the rim at the needle's tip stays within twice the width, got {tip.Points[4]}");
    }

    [Test]
    public static void AStretchedCircleCountsSidesByItsLongerAxis()
    {
        Check.Near(6f, SoftEdge.LongestStretch(Matrix3x2.CreateScale(6f, 1f)), "six times across", 1e-4f);
        Check.Near(8f, SoftEdge.LongestStretch(Matrix3x2.CreateScale(1f, 8f) * Matrix3x2.CreateRotation(0.7f)), "turning does not change it", 1e-3f);
        Check.Near(3f, SoftEdge.LongestStretch(Matrix3x2.CreateScale(3f)), "even scale", 1e-4f);
    }
}
