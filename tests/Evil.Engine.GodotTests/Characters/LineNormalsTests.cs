namespace Evil.Engine.GodotTests.Characters;

internal static class LineNormalsTests
{
    [Test]
    public static void TheLineGoesOutAlongTheAverageNormalWhereCornersMeet()
    {
        using LineNormals lines = new LineNormals();
        Godot.ArrayMesh fold = Fold();
        Godot.ArrayMesh made = (Godot.ArrayMesh)lines.For(fold);
        float[] outward = made.SurfaceGetArrays(0)[(int)Godot.Mesh.ArrayType.Tangent].AsFloat32Array();
        Vector3 shared = new Vector3(outward[4], outward[5], outward[6]);
        Check.Near(Vector3.Normalize(new Vector3(0f, 1f, 1f)), shared, "a corner on the fold goes out between both faces", 1e-3f);
        Check.Near(new Vector3(0f, 0f, 1f), new Vector3(outward[0], outward[1], outward[2]), "a corner of one face goes out along it", 1e-3f);
        Check.Near(1f, made.SurfaceGetArrays(0)[(int)Godot.Mesh.ArrayType.Normal].AsVector3Array()[1].Z, "the shading normals stay as they were");
        Check.True(lines.For(fold) == made, "made once per mesh");
        Check.True(lines.For(made) == made, "and never twice");
    }

    [Test]
    public static void AMeshKeepsItsShapesAndPatchesWhenItGetsItsLine()
    {
        using LineNormals lines = new LineNormals();
        Godot.ArrayMesh shaped = new PuppetMesh(2, 0).Shaped("eyes-blink");
        Godot.ArrayMesh made = (Godot.ArrayMesh)lines.For(shaped);
        Check.Equal(1, made.GetBlendShapeCount(), "the shape is still there");
        Check.Equal("eyes-blink", made.GetBlendShapeName(0).ToString(), "by its name");
        Check.Equal(shaped.SurfaceGetArrays(0)[(int)Godot.Mesh.ArrayType.Index].AsInt32Array().Length, made.SurfaceGetArrays(0)[(int)Godot.Mesh.ArrayType.Index].AsInt32Array().Length, "every triangle");
        Check.Near(2f, made.SurfaceGetArrays(0)[(int)Godot.Mesh.ArrayType.TexUV2].AsVector2Array()[4].X, "the skin patches");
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
