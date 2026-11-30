using System.Numerics;
using Evil.Engine.Mathematics;

namespace Evil.Engine.Tests.Mathematics.Rays;

internal sealed class ARayHitsAPrismOnItsSurface : Property<RayAtPrism>
{
    private const float Step = 0.01f;

    protected override RayAtPrism Generate(Random random)
    {
        Prism3 prism = new Prism3(random.Next(Prism3.FewestSides, Prism3.MostSides + 1), Gen.Number(random, 0.2f, 6f), Gen.Number(random, 0.1f, 4f));
        Vector3 target = Gen.Point3(random, prism.Radius) * new Vector3(1f, prism.Height / (2f * prism.Radius), 1f);
        return new RayAtPrism(prism, RayAim.Toward(random, Gen.Point3(random, 20f), target));
    }

    protected override void Verify(RayAtPrism sample)
    {
        float? hit = sample.Ray.Intersect(sample.Prism);
        float? walked = FirstInside(sample);
        if (hit is not float distance)
        {
            Check.True(walked is null, $"missed, but walking along the ray finds the prism at {walked}");
            return;
        }

        if (Outside(sample.Prism, sample.Ray.Origin) < 0f)
        {
            Check.Equal(0f, distance, "a ray starting inside hits at once");
            return;
        }

        Check.Near(0f, Outside(sample.Prism, sample.Ray.PointAt(distance)), "the hit lies on the surface", 1e-3f * (1f + distance));
        Check.True(walked is null || walked >= distance - (2f * Step), $"nothing of the prism lies before the hit ({walked} before {distance})");
    }

    private static float? FirstInside(RayAtPrism sample)
    {
        for (float distance = 0f; distance <= 45f; distance += Step)
        {
            if (Outside(sample.Prism, sample.Ray.PointAt(distance)) < -1e-4f)
            {
                return distance;
            }
        }

        return null;
    }

    private static float Outside(Prism3 prism, Vector3 point)
    {
        float most = MathF.Abs(point.Y) - (prism.Height / 2f);
        for (int side = 0; side < prism.Sides; side++)
        {
            most = MathF.Max(most, Vector3.Dot(prism.Normal(side), point) - prism.Apothem);
        }

        return most;
    }
}
