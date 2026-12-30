using Godot;

namespace Evil.Engine.Characters;

internal sealed record TubePath(Vector3 Root, Vector3 First, Vector3 Second, Vector3 Tip, float Thick, float End, float Curve)
{
    private const float Step = 0.01f;

    public Vector3 At(float share) => Root.BezierInterpolate(First, Second, Tip, share);

    public Vector3 Along(float share) => (At(Math.Min(1f, share + Step)) - At(Math.Max(0f, share - Step))).Normalized();

    public float Wide(float share) => End + ((Thick - End) * MathF.Pow(1f - share, Curve));
}
