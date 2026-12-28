using Evil.Engine.Mathematics;

namespace Evil.Engine.Cameras;

public sealed record Focus
{
    private const float Closest = 0.05f;

    public Focus(float distance, float depth, float softness)
    {
        Distance = Math.Max(Closest, Finite.Number(distance, "Focus's distance"));
        Depth = Math.Max(0f, Finite.Number(depth, "Focus's depth"));
        Softness = Math.Clamp(Finite.Number(softness, "Focus's softness"), 0f, 1f);
    }

    public float Distance { get; }

    public float Depth { get; }

    public float Softness { get; }
}
