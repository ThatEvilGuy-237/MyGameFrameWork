using Godot;

namespace Evil.Engine.Characters;

internal sealed class MeshDraft
{
    private readonly List<Vector3> _places = new List<Vector3>();
    private readonly List<Vector3> _sides = new List<Vector3>();
    private readonly List<Vector2> _maps = new List<Vector2>();
    private readonly List<int> _order = new List<int>();

    public int Corners => _places.Count;

    public void Corner(Vector3 place, Vector3 side, Vector2 map)
    {
        _places.Add(place);
        _sides.Add(side);
        _maps.Add(map);
    }

    public void Quad(int one, int two, int three, int four)
    {
        _order.AddRange([one, two, three, one, three, four]);
    }

    public ArrayMesh Made()
    {
        Godot.Collections.Array arrays = new Godot.Collections.Array();
        arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = _places.ToArray();
        arrays[(int)Mesh.ArrayType.Normal] = _sides.ToArray();
        arrays[(int)Mesh.ArrayType.TexUV] = _maps.ToArray();
        arrays[(int)Mesh.ArrayType.Index] = _order.ToArray();
        ArrayMesh made = new ArrayMesh();
        made.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
        return made;
    }
}
