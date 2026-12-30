using Godot;

namespace Evil.Engine.Characters;

internal sealed class EffectSkin : IStandFollower, IDisposable
{
    private const string Eye = "eye";

    private readonly Dictionary<PartKind, ShaderMaterial> _materials = new Dictionary<PartKind, ShaderMaterial>();

    public EffectSkin(Shader shader, PaintOrder order, IReadOnlyList<PartKind> reach)
    {
        foreach (PartKind kind in reach)
        {
            ShaderMaterial material = new ShaderMaterial();
            material.Shader = shader;
            material.RenderPriority = (int)order;
            material.SetShaderParameter(Eye, kind == PartKind.Eyes ? 1f : 0f);
            _materials[kind] = material;
        }
    }

    public ShaderMaterial? For(PartKind kind) => _materials.GetValueOrDefault(kind);

    public EffectSkin Set(string name, Variant value)
    {
        foreach (ShaderMaterial material in _materials.Values)
        {
            material.SetShaderParameter(name, value);
        }

        return this;
    }

    public void Follow(StandPose pose) => Set("head_space", pose.Head);

    public void Dispose()
    {
        foreach (ShaderMaterial material in _materials.Values)
        {
            material.NextPass = null;
            material.Dispose();
        }

        _materials.Clear();
    }
}
