using System.Numerics;

namespace Evil.Engine.Tests.Mathematics.SoftEdges;

internal static class SideDistance
{
    public static float To(Vector2 point, Vector2 from, Vector2 to)
    {
        Vector2 along = Vector2.Normalize(to - from);
        Vector2 offset = point - from;
        return MathF.Abs(offset.X * along.Y - offset.Y * along.X);
    }
}
