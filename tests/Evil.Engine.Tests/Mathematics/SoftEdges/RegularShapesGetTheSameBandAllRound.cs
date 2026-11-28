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
            Check.Near(width, SideDistance.To(edge.Points[sample.Sides + i], from, to), $"the rim reaches one width past side {i}", 1e-4f * sample.Radius + 1e-4f);
            Check.Near(0f, SideDistance.To(edge.Points[i], from, to), $"the solid part ends on side {i}", 1e-4f * sample.Radius + 1e-4f);
        }
    }
}
