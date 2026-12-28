using Evil.Engine.Core;
using Evil.Engine.Mathematics;

namespace Evil.Engine.Lighting;

public sealed record Haze
{
    public Haze(Color color, float density, float reach)
    {
        Color = color;
        Density = Math.Max(0f, Finite.Number(density, "Haze's density"));
        Reach = Math.Max(1f, Finite.Number(reach, "Haze's reach"));
    }

    public Color Color { get; }

    public float Density { get; }

    public float Reach { get; }
}
