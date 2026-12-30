using Evil.Engine.Mathematics;
using Godot;

namespace Evil.Engine.World;

public abstract class PaintedLight : WorldObject
{
    private float _strength = 1f;

    private protected PaintedLight(Mesh mesh, string shader)
        : base(Shown(mesh))
    {
        Paint = PictureShaders.Paint(shader);
        ((MeshInstance3D)Node).MaterialOverride = Paint;
    }

    public float Strength
    {
        get => _strength;
        set
        {
            _strength = Finite.Number(value, $"{Name}'s Strength");
            Paint.SetShaderParameter("strength", _strength);
        }
    }

    private protected ShaderMaterial Paint { get; }

    private static MeshInstance3D Shown(Mesh mesh)
    {
        MeshInstance3D shown = new MeshInstance3D();
        shown.Mesh = mesh;
        shown.CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
        shown.GIMode = GeometryInstance3D.GIModeEnum.Disabled;
        return shown;
    }
}
