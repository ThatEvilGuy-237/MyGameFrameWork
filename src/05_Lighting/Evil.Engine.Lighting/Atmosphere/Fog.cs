using Evil.Engine.Core;
using Evil.Engine.Mathematics;

namespace Evil.Engine.Lighting;

public sealed record Fog(Color Color, float Density)
{
    private Fog(Color color, float from, float to)
        : this(color, 1f)
    {
        From = from;
        To = to;
    }

    public float From { get; }

    public float To { get; }

    public bool IsBetween => To > 0f;

    public static Fog Between(Color color, float from, float to)
    {
        if (!(Finite.Number(from, "Fog.Between's from") >= 0f) || !(Finite.Number(to, "Fog.Between's to") > from))
        {
            throw new ArgumentOutOfRangeException(nameof(to), $"Fog.Between fades from {from} to {to}: from is 0 or more and to lies beyond it.");
        }

        return new Fog(color, from, to);
    }
}
