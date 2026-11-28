using System.Numerics;
using Evil.Engine.Mathematics;

namespace Evil.Engine.Tests.Mathematics.SoftEdges;

internal sealed class TheSoftBandStraddlesTheOutline : Property<Vector2[]>
{
    private const float Width = 1e-3f;

    protected override Vector2[] Generate(Random random) =>
        Gen.StarShape(random);

    protected override void Verify(Vector2[] sample)
    {
        Polygon shape = new Polygon(sample);
        SoftEdge edge = new SoftEdge(sample, shape.Triangles, Width);
        Check.Equal(shape.Triangles.Count + sample.Length * 6, edge.Triangles.Length, "the fill's triangles and two per side of the band");
        for (int i = 0; i < sample.Length; i++)
        {
            Check.True(shape.Contains(edge.Points[i]), $"corner {i} of the solid part {edge.Points[i]} lies inside the outline");
            Check.True(!shape.Contains(edge.Points[sample.Length + i]), $"corner {i} of the faded rim {edge.Points[sample.Length + i]} lies outside the outline");
            Check.Near(sample[i], (edge.Points[i] + edge.Points[sample.Length + i]) / 2f, "the band is centred on the corner", 1e-5f);
        }
    }
}
