using System.Numerics;
using Evil.Engine.Mathematics;

namespace Evil.Engine.Tests.Mathematics.SoftEdges;

internal sealed class TheSoftBandLiesJustOutsideTheOutline : Property<Vector2[]>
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
            Check.Near(sample[i], edge.Points[i], "the solid part ends exactly on the outline", 1e-5f);
            Check.True(!shape.Contains(edge.Points[sample.Length + i]), $"corner {i} of the faded rim {edge.Points[sample.Length + i]} lies outside the outline");
            Check.True(Vector2.Distance(sample[i], edge.Points[sample.Length + i]) <= 2f * Width + 2e-5f, $"corner {i} of the rim stays within two widths");
        }
    }
}
