using Godot;

namespace Evil.Engine.Characters;

internal sealed class DrawnMeshes : IDisposable
{
    private const int TangentSize = 4;
    private const int PlaceSize = 3;
    private const Mesh.ArrayFormat RestPlaces = (Mesh.ArrayFormat)((long)Mesh.ArrayCustomFormat.RgbFloat << (int)Mesh.ArrayFormat.FormatCustom0Shift);
    private const Mesh.ArrayFormat Told = Mesh.ArrayFormat.FlagUse8BoneWeights | (Mesh.ArrayFormat)((long)Mesh.ArrayFormat.FormatCustomMask << (int)Mesh.ArrayFormat.FormatCustom0Shift);

    private readonly Dictionary<ulong, ArrayMesh> _made = new Dictionary<ulong, ArrayMesh>();
    private readonly HashSet<ulong> _ours = new HashSet<ulong>();

    public static Mesh.ArrayFormat Flags(ArrayMesh mesh, int surface) => mesh.SurfaceGetFormat(surface) & Told;

    public Mesh For(Mesh mesh)
    {
        ulong id = mesh.GetInstanceId();
        if (mesh is not ArrayMesh source || _ours.Contains(id))
        {
            return mesh;
        }

        if (!_made.TryGetValue(id, out ArrayMesh? made))
        {
            made = Made(source);
            _made[id] = made;
            _ours.Add(made.GetInstanceId());
        }

        return made;
    }

    public void Dispose()
    {
        foreach (ArrayMesh made in _made.Values)
        {
            made.Dispose();
        }

        _made.Clear();
        _ours.Clear();
    }

    private static ArrayMesh Made(ArrayMesh source)
    {
        ArrayMesh made = new ArrayMesh();
        made.BlendShapeMode = source.BlendShapeMode;
        for (int shape = 0; shape < source.GetBlendShapeCount(); shape++)
        {
            made.AddBlendShape(source.GetBlendShapeName(shape));
        }

        Dictionary<PlaceKey, Vector3> smooth = Smoothed(source);
        for (int surface = 0; surface < source.GetSurfaceCount(); surface++)
        {
            Copy(source, surface, made, smooth);
        }

        made.CustomAabb = source.CustomAabb;
        return made;
    }

    private static Dictionary<PlaceKey, Vector3> Smoothed(ArrayMesh source)
    {
        Dictionary<PlaceKey, Vector3> sums = new Dictionary<PlaceKey, Vector3>();
        for (int surface = 0; surface < source.GetSurfaceCount(); surface++)
        {
            Godot.Collections.Array arrays = source.SurfaceGetArrays(surface);
            Vector3[] places = arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
            Vector3[] normals = arrays[(int)Mesh.ArrayType.Normal].AsVector3Array();
            for (int corner = 0; corner < places.Length && corner < normals.Length; corner++)
            {
                PlaceKey key = PlaceKey.Of(places[corner]);
                sums[key] = sums.GetValueOrDefault(key) + normals[corner];
            }
        }

        return sums;
    }

    private static void Copy(ArrayMesh source, int surface, ArrayMesh made, Dictionary<PlaceKey, Vector3> smooth)
    {
        Godot.Collections.Array arrays = source.SurfaceGetArrays(surface);
        float[] tangents = Outward(arrays, smooth);
        arrays[(int)Mesh.ArrayType.Tangent] = tangents;
        arrays[(int)Mesh.ArrayType.Custom0] = AtRest(arrays);
        Godot.Collections.Array<Godot.Collections.Array> shapes = source.SurfaceGetBlendShapeArrays(surface);
        foreach (Godot.Collections.Array shape in shapes)
        {
            shape[(int)Mesh.ArrayType.Tangent] = tangents;
        }

        Mesh.ArrayFormat flags = source.SurfaceGetFormat(surface) & Mesh.ArrayFormat.FlagUse8BoneWeights | RestPlaces;
        made.AddSurfaceFromArrays(source.SurfaceGetPrimitiveType(surface), arrays, shapes, flags: flags);
        made.SurfaceSetName(made.GetSurfaceCount() - 1, source.SurfaceGetName(surface));
    }

    private static float[] AtRest(Godot.Collections.Array arrays)
    {
        Vector3[] places = arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
        float[] rest = new float[places.Length * PlaceSize];
        for (int corner = 0; corner < places.Length; corner++)
        {
            rest[corner * PlaceSize] = places[corner].X;
            rest[(corner * PlaceSize) + 1] = places[corner].Y;
            rest[(corner * PlaceSize) + 2] = places[corner].Z;
        }

        return rest;
    }

    private static float[] Outward(Godot.Collections.Array arrays, Dictionary<PlaceKey, Vector3> smooth)
    {
        Vector3[] places = arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
        Vector3[] normals = arrays[(int)Mesh.ArrayType.Normal].AsVector3Array();
        float[] tangents = new float[places.Length * TangentSize];
        for (int corner = 0; corner < places.Length; corner++)
        {
            Vector3 sum = smooth.GetValueOrDefault(PlaceKey.Of(places[corner]));
            Vector3 outward = sum.LengthSquared() > 1e-8f ? sum.Normalized() : Own(normals, corner);
            tangents[corner * TangentSize] = outward.X;
            tangents[corner * TangentSize + 1] = outward.Y;
            tangents[corner * TangentSize + 2] = outward.Z;
            tangents[corner * TangentSize + 3] = 1f;
        }

        return tangents;
    }

    private static Vector3 Own(Vector3[] normals, int corner) =>
        corner < normals.Length && normals[corner].LengthSquared() > 1e-8f ? normals[corner].Normalized() : Vector3.Up;
}
