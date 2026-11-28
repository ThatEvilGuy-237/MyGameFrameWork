using System.Numerics;
using Evil.Engine.Mathematics;

namespace Evil.Engine.Tests.Mathematics.SoftEdges;

internal sealed class TheBandIsOneScreenPixelUnderAnyStretch : Property<StretchedOutline>
{
    protected override StretchedOutline Generate(Random random)
    {
        Matrix3x2 stretch = Matrix3x2.CreateScale(Gen.Number(random, 0.5f, 40f), Gen.Number(random, 0.5f, 40f));
        Matrix3x2 turn = Matrix3x2.CreateRotation(Gen.Number(random, 0f, MathF.Tau));
        return new StretchedOutline(Gen.StarShape(random), turn * stretch * Matrix3x2.CreateRotation(Gen.Number(random, 0f, MathF.Tau)));
    }

    protected override void Verify(StretchedOutline sample)
    {
        Polygon shape = new Polygon(sample.Corners);
        SoftEdge edge = new SoftEdge(sample.Corners, shape.Triangles, sample.ToScreen);
        int count = sample.Corners.Length;
        for (int i = 0; i < count; i++)
        {
            int previous = (i + count - 1) % count;
            Vector2 offset = edge.Points[count + i] - edge.Points[i];
            bool cut = offset.Length() >= 2f * MathF.Max(edge.Widths[previous], edge.Widths[i]) - 1e-5f;
            CheckSide(sample, previous, ScreenRim(sample, edge, i), cut, $"corner {i} against the side before it");
            CheckSide(sample, i, ScreenRim(sample, edge, i), cut, $"corner {i} against the side after it");
        }
    }

    private static Vector2 ScreenRim(StretchedOutline sample, SoftEdge edge, int corner) =>
        Vector2.Transform(edge.Points[sample.Corners.Length + corner], sample.ToScreen);

    private static void CheckSide(StretchedOutline sample, int side, Vector2 rim, bool cut, string what)
    {
        Vector2 from = Vector2.Transform(sample.Corners[side], sample.ToScreen);
        Vector2 to = Vector2.Transform(sample.Corners[(side + 1) % sample.Corners.Length], sample.ToScreen);
        if (Vector2.Distance(from, to) < 1e-3f)
        {
            return;
        }

        float distance = SideDistance.To(rim, from, to);
        if (cut)
        {
            Check.True(distance <= 1f + 2e-2f, $"{what}: a cut-off sharp corner stays within one screen pixel, got {distance}");
        }
        else
        {
            Check.Near(1f, distance, $"{what}: one screen pixel of band", 2e-2f);
        }
    }
}
