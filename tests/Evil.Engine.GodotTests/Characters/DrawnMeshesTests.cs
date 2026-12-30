namespace Evil.Engine.GodotTests.Characters;

internal static class DrawnMeshesTests
{
    [Test]
    public static void TheLineGoesOutAlongTheAverageNormalWhereCornersMeet()
    {
        using DrawnMeshes drawn = new DrawnMeshes();
        Godot.ArrayMesh fold = Fold();
        Godot.ArrayMesh made = (Godot.ArrayMesh)drawn.For(fold);
        float[] outward = made.SurfaceGetArrays(0)[(int)Godot.Mesh.ArrayType.Tangent].AsFloat32Array();
        Vector3 shared = new Vector3(outward[4], outward[5], outward[6]);
        Check.Near(Vector3.Normalize(new Vector3(0f, 1f, 1f)), shared, "a corner on the fold goes out between both faces", 1e-3f);
        Check.Near(new Vector3(0f, 0f, 1f), new Vector3(outward[0], outward[1], outward[2]), "a corner of one face goes out along it", 1e-3f);
        Check.Near(1f, made.SurfaceGetArrays(0)[(int)Godot.Mesh.ArrayType.Normal].AsVector3Array()[1].Z, "the shading normals stay as they were");
        Check.True(drawn.For(fold) == made, "made once per mesh");
        Check.True(drawn.For(made) == made, "and never twice");
    }

    [Test]
    public static void AMeshKeepsItsShapesAndPatchesWhenItGetsItsLine()
    {
        using DrawnMeshes drawn = new DrawnMeshes();
        Godot.ArrayMesh shaped = new PuppetMesh(2, 0).Shaped("eyes-blink");
        Godot.ArrayMesh made = (Godot.ArrayMesh)drawn.For(shaped);
        Check.Equal(1, made.GetBlendShapeCount(), "the shape is still there");
        Check.Equal("eyes-blink", made.GetBlendShapeName(0).ToString(), "by its name");
        Check.Equal(shaped.SurfaceGetArrays(0)[(int)Godot.Mesh.ArrayType.Index].AsInt32Array().Length, made.SurfaceGetArrays(0)[(int)Godot.Mesh.ArrayType.Index].AsInt32Array().Length, "every triangle");
        Check.Near(2f, made.SurfaceGetArrays(0)[(int)Godot.Mesh.ArrayType.TexUV2].AsVector2Array()[4].X, "the skin patches");
    }

    [Test]
    public static void EveryCornerKnowsWhereItIsAtRest()
    {
        using DrawnMeshes drawn = new DrawnMeshes();
        Godot.ArrayMesh made = (Godot.ArrayMesh)drawn.For(Fold());
        CheckRest(made);
        CheckRest(Cut((Godot.ArrayMesh)drawn.For(new PuppetMesh(2, 0).Plain())));
    }

    private static Godot.ArrayMesh Cut(Godot.ArrayMesh whole)
    {
        Godot.MeshInstance3D skin = new Godot.MeshInstance3D();
        skin.Mesh = whole;
        SkinPatches patches = new SkinPatches(skin);
        HashSet<int> hidden = new HashSet<int>();
        hidden.Add(1);
        patches.Hide(hidden);
        Check.Equal(2, patches.Triangles, "half the skin is hidden");
        Godot.ArrayMesh cut = (Godot.ArrayMesh)skin.Mesh;
        skin.Free();
        return cut;
    }

    private static void CheckRest(Godot.ArrayMesh mesh)
    {
        Godot.Collections.Array arrays = mesh.SurfaceGetArrays(0);
        Godot.Vector3[] places = arrays[(int)Godot.Mesh.ArrayType.Vertex].AsVector3Array();
        float[] rest = arrays[(int)Godot.Mesh.ArrayType.Custom0].AsFloat32Array();
        Check.Equal(places.Length * 3, rest.Length, "three numbers for every corner");
        for (int corner = 0; corner < places.Length; corner++)
        {
            Vector3 told = new Vector3(rest[corner * 3], rest[(corner * 3) + 1], rest[(corner * 3) + 2]);
            Check.Near(places[corner].ToEvil(), told, "its place before any bone moves it", 1e-5f);
        }
    }

    private static Godot.ArrayMesh Fold()
    {
        Godot.Collections.Array arrays = new Godot.Collections.Array();
        arrays.Resize((int)Godot.Mesh.ArrayType.Max);
        Godot.Vector3[] places = [new Godot.Vector3(0f, 0f, 0f), new Godot.Vector3(1f, 0f, 0f), new Godot.Vector3(0f, 1f, 0f), new Godot.Vector3(1f, 0f, 0f), new Godot.Vector3(0f, 0f, -1f), new Godot.Vector3(1f, 0f, -1f)];
        Godot.Vector3[] normals = [Godot.Vector3.Back, Godot.Vector3.Back, Godot.Vector3.Back, Godot.Vector3.Up, Godot.Vector3.Up, Godot.Vector3.Up];
        int[] order = [0, 1, 2, 3, 4, 5];
        arrays[(int)Godot.Mesh.ArrayType.Vertex] = places;
        arrays[(int)Godot.Mesh.ArrayType.Normal] = normals;
        arrays[(int)Godot.Mesh.ArrayType.Index] = order;
        Godot.ArrayMesh fold = new Godot.ArrayMesh();
        fold.AddSurfaceFromArrays(Godot.Mesh.PrimitiveType.Triangles, arrays);
        return fold;
    }
}
