using System.Numerics;
using Evil.Engine.Mathematics;

namespace Evil.Engine.Tests.Mathematics.Rays;

internal static class PrismTests
{
    [Test]
    public static void AnEightSidedStoneFacesForwardWithASide()
    {
        Prism3 stone = new Prism3(8, 2.1f, 0.3f);
        Check.Near(-Vector3.UnitZ, stone.Normal(0), "side 0 faces -Z, the way everything in the engine faces");
        Check.Near(-Vector3.UnitX, stone.Normal(2), "a positive turn is to the left, so side 2 faces -X");
        Check.Near(2.1f * MathF.Cos(MathF.PI / 8f), stone.Apothem, "middle to side");
        Check.Near(2.1f, new Vector2(stone.Corner(3, true).X, stone.Corner(3, true).Z).Length(), "a corner lies on the radius");
        Check.Near(0.15f, stone.Corner(0, true).Y, "the top at half the height");
        Check.Near(new Vector3(2.1f * MathF.Cos(MathF.PI / 8f), 0.15f, 2.1f * MathF.Cos(MathF.PI / 8f)), stone.Bounds.Max, "bounds reach the sides, not the corners, along the axes");
    }

    [Test]
    public static void ARayStopsAtTheFaceItMeetsFirst()
    {
        Prism3 stone = new Prism3(8, 2f, 0.4f);
        Check.Near(5f - stone.Apothem, new Ray3(new Vector3(0f, 0f, -5f), Vector3.UnitZ).Intersect(stone) ?? -1f, "from the front, on the side");
        Check.Near(9.8f, new Ray3(new Vector3(0.5f, 10f, 0.5f), -Vector3.UnitY).Intersect(stone) ?? -1f, "from above, on the top");
        Check.True(new Ray3(new Vector3(1.7f, 10f, 1.7f), -Vector3.UnitY).Intersect(stone) is null, "the corner of the bounding box is not the stone");
        Check.Equal(0f, new Ray3(Vector3.Zero, Vector3.UnitX).Intersect(stone), "a ray starting inside hits at once");
        Check.True(new Ray3(new Vector3(0f, 0f, -5f), -Vector3.UnitZ).Intersect(stone) is null, "nothing behind the ray");
    }

    [Test]
    public static void APrismWithoutSizeOrSidesIsRefused()
    {
        Check.Throws<ArgumentOutOfRangeException>(TwoSides, "3 to 64 sides");
        Check.Throws<ArgumentOutOfRangeException>(NoRadius, "radius must be above 0");
        Check.Throws<ArgumentException>(EndlessHeight, "finite");
    }

    private static void TwoSides() => _ = new Prism3(2, 1f, 1f);

    private static void NoRadius() => _ = new Prism3(8, 0f, 1f);

    private static void EndlessHeight() => _ = new Prism3(8, 1f, float.PositiveInfinity);
}
