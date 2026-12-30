using Godot;

namespace Evil.Engine.Characters;

internal sealed class MoteSwarm
{
    private const int Corners = 4;
    private const int Numbers = 4;
    private const int Seed = 20261230;
    private const float Around = 1.6f;
    private const float Below = 0.4f;
    private const float Above = 3.4f;

    private static readonly int[] Order = [0, 1, 2, 0, 2, 3];

    private readonly Random _dice = new Random(Seed);
    private readonly int _count;

    public MoteSwarm(int count) => _count = count;

    public ArrayMesh Made()
    {
        Vector3[] places = new Vector3[_count * Corners];
        Vector2[] corners = new Vector2[_count * Corners];
        float[] luck = new float[_count * Corners * Numbers];
        int[] order = new int[_count * Order.Length];
        for (int mote = 0; mote < _count; mote++)
        {
            Add(mote, places, corners, luck, order);
        }

        Godot.Collections.Array arrays = new Godot.Collections.Array();
        arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = places;
        arrays[(int)Mesh.ArrayType.TexUV] = corners;
        arrays[(int)Mesh.ArrayType.Custom0] = luck;
        arrays[(int)Mesh.ArrayType.Index] = order;
        ArrayMesh swarm = new ArrayMesh();
        swarm.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays, flags: (Mesh.ArrayFormat)((long)Mesh.ArrayCustomFormat.RgbaFloat << (int)Mesh.ArrayFormat.FormatCustom0Shift));
        swarm.CustomAabb = new Aabb(-Around, -Below, -Around, Around * 2f, Below + Above, Around * 2f);
        return swarm;
    }

    private void Add(int mote, Vector3[] places, Vector2[] corners, float[] luck, int[] order)
    {
        int first = mote * Corners;
        float[] thrown = [_dice.NextSingle(), _dice.NextSingle(), _dice.NextSingle(), _dice.NextSingle()];
        for (int corner = 0; corner < Corners; corner++)
        {
            places[first + corner] = new Vector3(mote, 0f, 0f);
            corners[first + corner] = new Vector2(corner is 1 or 2 ? 1f : 0f, corner is 2 or 3 ? 1f : 0f);
            thrown.CopyTo(luck, (first + corner) * Numbers);
        }

        for (int step = 0; step < Order.Length; step++)
        {
            order[(mote * Order.Length) + step] = first + Order[step];
        }
    }
}
