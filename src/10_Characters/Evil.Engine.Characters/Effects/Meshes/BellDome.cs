using Godot;

namespace Evil.Engine.Characters;

internal sealed class BellDome
{
    private const int Round = 64;
    private const int Rows = 40;
    private const float High = 2.12f;
    private const float Wide = 0.72f;
    private const float Foot = 0.90f;

    private readonly MeshDraft _draft = new MeshDraft();

    public ArrayMesh Made()
    {
        for (int row = 0; row <= Rows; row++)
        {
            Ring((float)row / Rows);
        }

        for (int row = 0; row < Rows; row++)
        {
            for (int side = 0; side < Round; side++)
            {
                int here = (row * (Round + 1)) + side;
                _draft.Quad(here, here + 1, here + Round + 2, here + Round + 1);
            }
        }

        return _draft.Made();
    }

    private static float Radius(float share)
    {
        float belly = Mathf.Lerp(Foot, 1f, Mathf.SmoothStep(0f, 0.38f, share));
        return Wide * belly * MathF.Sqrt(1f - MathF.Pow(Math.Min(share, 0.9995f), 3.4f));
    }

    private static Vector2 Slope(float share)
    {
        const float Step = 0.004f;
        float low = Math.Max(0f, share - Step);
        float high = Math.Min(1f, share + Step);
        Vector2 along = new Vector2(Radius(high) - Radius(low), (high - low) * High);
        return new Vector2(along.Y, -along.X).Normalized();
    }

    private void Ring(float share)
    {
        float radius = Radius(share);
        Vector2 slope = Slope(share);
        for (int side = 0; side <= Round; side++)
        {
            float round = (float)side / Round;
            float turn = round * MathF.Tau;
            Vector3 outward = new Vector3(MathF.Cos(turn), 0f, MathF.Sin(turn));
            Vector3 place = (outward * radius) + new Vector3(0f, share * High, 0f);
            _draft.Corner(place, (outward * slope.X) + new Vector3(0f, slope.Y, 0f), new Vector2(round, share));
        }
    }
}
