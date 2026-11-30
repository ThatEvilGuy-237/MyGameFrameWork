using Evil.Engine.GodotTests.Screen;
using Evil.Engine.Mathematics;

namespace Evil.Engine.GodotTests.Walking;

internal static class StreetPieceTests
{
    [Test]
    public static void AnEightSidedStoneHasFlatSidesAndIsPickedByItsShape()
    {
        Prism stone = new Prism(8, 2.1f, 0.3f, Color.Gray);
        Godot.ArrayMesh mesh = (Godot.ArrayMesh)stone.Instance.Mesh;
        Check.Equal(8 * 12, mesh.SurfaceGetArrayLen(0), "a top, a bottom and a side of two triangles for each of the 8 sides");
        Check.Equal(10, Facings(mesh), "every face flat: 8 side normals, up and down");
        Check.Near(stone.Shape.Bounds.Max, stone.LocalBounds.Max, "Godot's box round the mesh is the prism's");
        Check.True(stone.HitDistance(new Ray3(new Vector3(0f, 5f, -1.8f), -Vector3.UnitY)) is not null, "inside the front side");
        Check.True(stone.HitDistance(new Ray3(new Vector3(1.7f, 5f, -1.7f), -Vector3.UnitY)) is null, "in the box's corner, off the stone");
        stone.Radius = 3f;
        Check.Near(3f * MathF.Cos(MathF.PI / 8f), stone.LocalBounds.Max.X, "a new radius rebuilds the mesh");
        void TooFewSides() => stone.Sides = 2;
        Check.Throws<ArgumentOutOfRangeException>(TooFewSides, "3 to 64 sides");
        Check.Equal(8, stone.Sides, "and leaves the stone as it was");
        stone.Destroy();
    }

    [Test]
    public static void FogBetweenTwoDistancesFadesFromOneToTheOther()
    {
        Atmosphere air = new Atmosphere();
        air.Fog = Fog.Between(Color.Red, 14f, 70f);
        Check.Equal(Godot.Environment.FogModeEnum.Depth, air.Native.FogMode, "Godot's depth fog");
        Check.Near(14f, air.Native.FogDepthBegin, "from");
        Check.Near(70f, air.Native.FogDepthEnd, "to");
        Check.Near(1f, air.Native.FogDensity, "all of the colour at the far distance");
        Check.True(air.Fog!.IsBetween && !new Fog(Color.Red, 0.02f).IsBetween, "a fog knows its kind");
        air.Fog = new Fog(Color.Gray, 0.02f);
        Check.Equal(Godot.Environment.FogModeEnum.Exponential, air.Native.FogMode, "a density fog is exponential again");
        void Backwards() => Fog.Between(Color.Red, 70f, 14f);
        Check.Throws<ArgumentOutOfRangeException>(Backwards, "from 70 to 14");
        void BeforeTheCamera() => Fog.Between(Color.Red, -1f, 14f);
        Check.Throws<ArgumentOutOfRangeException>(BeforeTheCamera, "from is 0 or more");
    }

    [Test]
    public static void APictureShowsBothSidesLiesInItsOrderAndGlows()
    {
        using TestPicture picture = new TestPicture(4, 4);
        Material sign = Material.GlowingPicture(picture.Texture, 1.5f);
        Check.True(sign.ClearParts && sign.PictureGlows, "a glowing picture keeps its clear parts");
        Check.True(ReferenceEquals(picture.Texture.Native, sign.Native.EmissionTexture), "the glow is the picture");
        Check.Near(1.5f, sign.GlowStrength, "as strong as asked");
        Check.Equal(Color.Black, sign.Color, "no colour of its own, so lamps do not light it");
        sign.Texture = null;
        Check.True(sign.Native.EmissionTexture is null, "no picture, nothing to glow");
        Check.True(!sign.BothSides && sign.Native.CullMode == Godot.BaseMaterial3D.CullModeEnum.Back, "one side at first");
        sign.BothSides = true;
        Check.Equal(Godot.BaseMaterial3D.CullModeEnum.Disabled, sign.Native.CullMode, "both sides");
        sign.Order = 3;
        Check.Equal(3, sign.Native.RenderPriority, "drawn after order 0, before order 4");
        void TooHigh() => sign.Order = 128;
        Check.Throws<ArgumentOutOfRangeException>(TooHigh, "-128 to 127");
    }

    private static int Facings(Godot.ArrayMesh mesh)
    {
        Godot.Collections.Array arrays = mesh.SurfaceGetArrays(0);
        Godot.Vector3[] normals = arrays[(int)Godot.Mesh.ArrayType.Normal].AsVector3Array();
        List<Godot.Vector3> seen = new List<Godot.Vector3>();
        foreach (Godot.Vector3 normal in normals)
        {
            if (!Known(seen, normal))
            {
                seen.Add(normal);
            }
        }

        return seen.Count;
    }

    private static bool Known(List<Godot.Vector3> seen, Godot.Vector3 normal)
    {
        foreach (Godot.Vector3 other in seen)
        {
            if (other.IsEqualApprox(normal))
            {
                return true;
            }
        }

        return false;
    }
}
