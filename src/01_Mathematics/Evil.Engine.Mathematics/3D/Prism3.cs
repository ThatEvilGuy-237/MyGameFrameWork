using System.Numerics;

namespace Evil.Engine.Mathematics;

public readonly record struct Prism3
{
    public const int FewestSides = 3;

    public const int MostSides = 64;

    public Prism3(int sides, float radius, float height)
    {
        if (sides < FewestSides || sides > MostSides)
        {
            throw new ArgumentOutOfRangeException(nameof(sides), sides, $"A prism has {FewestSides} to {MostSides} sides.");
        }

        Sides = sides;
        Radius = Positive(radius, "A prism's radius");
        Height = Positive(height, "A prism's height");
    }

    public int Sides { get; }

    public float Radius { get; }

    public float Height { get; }

    public float Apothem => Radius * MathF.Cos(MathF.PI / Sides);

    public Bounds3 Bounds
    {
        get
        {
            Vector3[] corners = new Vector3[Sides * 2];
            for (int corner = 0; corner < Sides; corner++)
            {
                corners[corner * 2] = Corner(corner, true);
                corners[(corner * 2) + 1] = Corner(corner, false);
            }

            return Bounds3.FromPoints(corners);
        }
    }

    public Vector3 Normal(int side)
    {
        float turn = Turn(side, 0f);
        return new Vector3(-MathF.Sin(turn), 0f, -MathF.Cos(turn));
    }

    public Vector3 Corner(int corner, bool top)
    {
        float turn = Turn(corner, 0.5f);
        float y = top ? Height / 2f : -Height / 2f;
        return new Vector3(-MathF.Sin(turn) * Radius, y, -MathF.Cos(turn) * Radius);
    }

    private float Turn(int index, float shift) => (((index % Sides) + Sides) % Sides + shift) * 2f * MathF.PI / Sides;

    private static float Positive(float value, string what)
    {
        if (!(Finite.Number(value, what) > 0f))
        {
            throw new ArgumentOutOfRangeException(what, value, $"{what} must be above 0.");
        }

        return value;
    }
}
