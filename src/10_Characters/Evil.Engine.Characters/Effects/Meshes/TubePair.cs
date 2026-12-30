using Godot;

namespace Evil.Engine.Characters;

internal sealed class TubePair
{
    private const int Rings = 18;
    private const int Round = 10;

    private readonly MeshDraft _draft = new MeshDraft();

    public ArrayMesh Made(IReadOnlyList<TubePath> paths)
    {
        foreach (TubePath path in paths)
        {
            Add(path, 1f);
            Add(path, -1f);
        }

        return _draft.Made();
    }

    private void Add(TubePath path, float side)
    {
        int first = _draft.Corners;
        for (int ring = 0; ring <= Rings; ring++)
        {
            Ring(path, (float)ring / Rings, side);
        }

        for (int ring = 0; ring < Rings; ring++)
        {
            for (int step = 0; step < Round; step++)
            {
                int here = first + (ring * Round) + step;
                int next = first + (ring * Round) + ((step + 1) % Round);
                _draft.Quad(here, next, next + Round, here + Round);
            }
        }
    }

    private void Ring(TubePath path, float share, float side)
    {
        Vector3 along = path.Along(share);
        Vector3 one = along.Cross(Vector3.Back).Normalized();
        Vector3 two = along.Cross(one);
        Vector3 middle = path.At(share);
        float wide = path.Wide(share);
        for (int step = 0; step < Round; step++)
        {
            float turn = MathF.Tau * step / Round;
            Vector3 off = (one * MathF.Cos(turn)) + (two * MathF.Sin(turn));
            Vector3 place = middle + (off * wide);
            _draft.Corner(new Vector3(place.X * side, place.Y, place.Z), new Vector3(off.X * side, off.Y, off.Z), new Vector2((float)step / Round, share));
        }
    }
}
