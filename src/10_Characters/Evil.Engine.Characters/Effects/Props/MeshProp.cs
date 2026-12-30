using Evil.Engine.Platform;
using Godot;

namespace Evil.Engine.Characters;

internal sealed class MeshProp : EffectProp, IStandFollower
{
    private const string Strength = "force";
    private const float Around = 2.4f;
    private const float Below = 2f;
    private const float Above = 3.6f;

    private readonly ShaderMaterial _material = new ShaderMaterial();

    public MeshProp(Mesh mesh, Shader shader, EffectPlace place)
        : base(new MeshInstance3D(), place)
    {
        _material.Shader = shader;
        MeshInstance3D shown = (MeshInstance3D)Node;
        shown.Mesh = mesh;
        shown.MaterialOverride = _material;
        shown.Layers = RenderLayers.World;
        shown.CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
        shown.GIMode = GeometryInstance3D.GIModeEnum.Disabled;
        shown.CustomAabb = new Aabb(-Around, -Below, -Around, Around * 2f, Below + Above, Around * 2f);
    }

    public override float Force
    {
        set => _material.SetShaderParameter(Strength, value);
    }

    public MeshProp Set(string name, Variant value)
    {
        _material.SetShaderParameter(name, value);
        return this;
    }

    public void Follow(StandPose pose)
    {
        _material.SetShaderParameter("root", pose.Root);
        _material.SetShaderParameter("size", pose.Size);
        _material.SetShaderParameter("head_space", pose.Head);
        _material.SetShaderParameter("chest_space", pose.Chest);
    }
}
