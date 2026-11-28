using System.Numerics;
using Evil.Engine.Mathematics;

namespace Evil.Engine.Tests.Mathematics.SoftEdges;

internal sealed class RegularShapesGetTheSameBandAllRound : Property<RoundOutline>
{
    protected override RoundOutline Generate(Random random) =>
        new RoundOutline(Gen.Point2(random, 50f), Gen.Number(random, 2f, 200f), random.Next(3, 64), Gen.Number(random, 0.2f, 3f));

    protected override void Verify(RoundOutline sample)
    {
        Polygon shape = Polygon.Regular(sample.Center, sample.Radius, sample.Sides);
        float width = sample.Width;
        SoftEdge edge = new SoftEdge(shape.Corners, shape.Triangles, width);
        for (int i = 0; i < sample.Sides; i++)
        {
            Vector2 from = shape.Points[i];
            Vector2 to = shape.Points[(i + 1) % sample.Sides];
            Check.Near(width / 2f, DistanceToLine(edge.Points[sample.Sides + i], from, to), $"the rim reaches half the width past side {i}", 1e-4f * sample.Radius + 1e-4f);
            Check.Near(width / 2f, DistanceToLine(edge.Points[i], from, to), $"the solid part stops half the width inside side {i}", 1e-4f * sample.Radius + 1e-4f);
        }
    }

    private static float DistanceToLine(Vector2 point, Vector2 from, Vector2 to)
    {
        Vector2 along = Vector2.Normalize(to - from);
        Vector2 offset = point - from;
        return MathF.Abs(offset.X * along.Y - offset.Y * along.X);
    }
}
