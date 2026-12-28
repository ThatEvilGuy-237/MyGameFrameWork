using Evil.Engine.Mathematics;

namespace Evil.Engine.Lighting;

public sealed record CornerShade
{
    public CornerShade(float strength, float reach, float inLight)
    {
        Strength = Math.Max(0f, Finite.Number(strength, "CornerShade's strength"));
        Reach = Math.Max(0.01f, Finite.Number(reach, "CornerShade's reach"));
        InLight = Math.Clamp(Finite.Number(inLight, "CornerShade's inLight"), 0f, 1f);
    }

    public float Strength { get; }

    public float Reach { get; }

    public float InLight { get; }
}
