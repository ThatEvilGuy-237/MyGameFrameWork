using System.Numerics;

namespace Evil.Engine.Mathematics;

internal sealed class SoftEdge
{
    private const float LongestMiter = 2f;

    private static readonly int[] OneTriangle = [0, 1, 2];

    public SoftEdge(ReadOnlySpan<Vector2> outline, IReadOnlyList<int> triangles, float width)
        : this(outline, triangles, Matrix3x2.CreateScale(1f / width))
    {
    }

    public SoftEdge(ReadOnlySpan<Vector2> outline, IReadOnlyList<int> triangles, Matrix3x2 toScreen)
    {
        Count = outline.Length;
        Points = new Vector2[Count * 2];
        Triangles = new int[triangles.Count + Count * 6];
        Widths = new float[Count];
        float outward = Triangulator.SignedArea(outline) < 0f ? -1f : 1f;
        Vector2[] normals = new Vector2[Count];
        for (int i = 0; i < Count; i++)
        {
            normals[i] = Normal(outline[(i + 1) % Count] - outline[i]) * outward;
            Widths[i] = OnePixel(normals[i], toScreen);
            Width = MathF.Max(Width, Widths[i]);
        }

        PlaceBand(outline, normals);
        for (int i = 0; i < triangles.Count; i++)
        {
            Triangles[i] = triangles[i];
        }

        JoinBand(triangles.Count);
    }

    public int Count { get; }

    public float Width { get; }

    public float[] Widths { get; }

    public Vector2[] Points { get; }

    public int[] Triangles { get; }

    public static SoftEdge Triangle(Vector2 a, Vector2 b, Vector2 c, Matrix3x2 toScreen) => new SoftEdge([a, b, c], OneTriangle, toScreen);

    public static SoftEdge Circle(Vector2 center, float radius, int sides, float width) => Circle(center, radius, sides, Matrix3x2.CreateScale(1f / width));

    public static SoftEdge Circle(Vector2 center, float radius, int sides, Matrix3x2 toScreen)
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

        return new SoftEdge(outline, fan, toScreen);
    }

    public static int SidesFor(float screenRadius) => Math.Clamp((int)MathF.Ceiling(7f * MathF.Sqrt(MathF.Max(screenRadius, 0f))), 12, 256);

    public static float LongestStretch(Matrix3x2 toScreen)
    {
        float squares = toScreen.M11 * toScreen.M11 + toScreen.M12 * toScreen.M12 + toScreen.M21 * toScreen.M21 + toScreen.M22 * toScreen.M22;
        float area = toScreen.M11 * toScreen.M22 - toScreen.M12 * toScreen.M21;
        float spread = MathF.Sqrt(MathF.Max(squares * squares - 4f * area * area, 0f));
        return MathF.Sqrt((squares + spread) / 2f);
    }

    private static float OnePixel(Vector2 normal, Matrix3x2 toScreen)
    {
        if (normal == Vector2.Zero || !Matrix3x2.Invert(toScreen, out Matrix3x2 inverse))
        {
            return 0f;
        }

        Vector2 across = new Vector2(inverse.M11 * normal.X + inverse.M12 * normal.Y, inverse.M21 * normal.X + inverse.M22 * normal.Y);
        return across.Length();
    }

    private void PlaceBand(ReadOnlySpan<Vector2> outline, Vector2[] normals)
    {
        for (int i = 0; i < Count; i++)
        {
            int previous = (i + Count - 1) % Count;
            Points[i] = outline[i];
            Points[Count + i] = outline[i] + Miter(normals[previous], Widths[previous], normals[i], Widths[i]);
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

    private static Vector2 Miter(Vector2 before, float beforeWidth, Vector2 after, float afterWidth)
    {
        if (before == Vector2.Zero)
        {
            return after * afterWidth;
        }

        if (after == Vector2.Zero)
        {
            return before * beforeWidth;
        }

        float cross = before.X * after.Y - before.Y * after.X;
        Vector2 offset = MathF.Abs(cross) < 1e-6f
            ? before * beforeWidth
            : new Vector2(beforeWidth * after.Y - before.Y * afterWidth, before.X * afterWidth - beforeWidth * after.X) / cross;
        float longest = LongestMiter * MathF.Max(beforeWidth, afterWidth);
        float length = offset.Length();
        return length > longest ? offset * (longest / length) : offset;
    }

    private static Vector2 Normal(Vector2 edge)
    {
        float length = edge.Length();
        return length < 1e-9f ? Vector2.Zero : new Vector2(edge.Y, -edge.X) / length;
    }
}
