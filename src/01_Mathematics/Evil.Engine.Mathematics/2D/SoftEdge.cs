using System.Numerics;

namespace Evil.Engine.Mathematics;

internal sealed class SoftEdge
{
    private const float LongestMiter = 4f;

    private static readonly int[] OneTriangle = [0, 1, 2];

    public SoftEdge(ReadOnlySpan<Vector2> outline, IReadOnlyList<int> triangles, float width)
    {
        Count = outline.Length;
        Width = width;
        Points = new Vector2[Count * 2];
        Triangles = new int[triangles.Count + Count * 6];
        float outward = Triangulator.SignedArea(outline) < 0f ? -1f : 1f;
        PlaceBand(outline, width / 2f * outward);
        for (int i = 0; i < triangles.Count; i++)
        {
            Triangles[i] = triangles[i];
        }

        JoinBand(triangles.Count);
    }

    public int Count { get; }

    public float Width { get; }

    public Vector2[] Points { get; }

    public int[] Triangles { get; }

    public static SoftEdge Triangle(Vector2 a, Vector2 b, Vector2 c, float width) => new SoftEdge([a, b, c], OneTriangle, width);

    public static SoftEdge Circle(Vector2 center, float radius, int sides, float width)
    {
        Vector2[] outline = new Vector2[sides];
        int[] fan = new int[(sides - 2) * 3];
        for (int i = 0; i < sides; i++)
        {
            float angle = MathF.Tau * i / sides;
            outline[i] = center + new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * radius;
        }

        for (int i = 1; i < sides - 1; i++)
        {
            fan[(i - 1) * 3] = 0;
            fan[(i - 1) * 3 + 1] = i;
            fan[(i - 1) * 3 + 2] = i + 1;
        }

        return new SoftEdge(outline, fan, width);
    }

    public static int SidesFor(float screenRadius) => Math.Clamp((int)MathF.Ceiling(7f * MathF.Sqrt(MathF.Max(screenRadius, 0f))), 12, 256);

    private void PlaceBand(ReadOnlySpan<Vector2> outline, float half)
    {
        for (int i = 0; i < Count; i++)
        {
            Vector2 miter = Miter(outline[(i + Count - 1) % Count], outline[i], outline[(i + 1) % Count]);
            Points[i] = outline[i] - miter * half;
            Points[Count + i] = outline[i] + miter * half;
        }
    }

    private void JoinBand(int start)
    {
        for (int i = 0; i < Count; i++)
        {
            int next = (i + 1) % Count;
            int at = start + i * 6;
            Triangles[at] = i;
            Triangles[at + 1] = next;
            Triangles[at + 2] = Count + next;
            Triangles[at + 3] = i;
            Triangles[at + 4] = Count + next;
            Triangles[at + 5] = Count + i;
        }
    }

    private static Vector2 Miter(Vector2 previous, Vector2 corner, Vector2 next)
    {
        Vector2 before = Normal(corner - previous);
        Vector2 after = Normal(next - corner);
        Vector2 side = before == Vector2.Zero ? after : before;
        Vector2 sum = before + after;
        if (sum.LengthSquared() < 1e-12f)
        {
            return side;
        }

        Vector2 direction = Vector2.Normalize(sum);
        return direction / MathF.Max(Vector2.Dot(direction, side), 1f / LongestMiter);
    }

    private static Vector2 Normal(Vector2 edge)
    {
        float length = edge.Length();
        return length < 1e-9f ? Vector2.Zero : new Vector2(edge.Y, -edge.X) / length;
    }
}
