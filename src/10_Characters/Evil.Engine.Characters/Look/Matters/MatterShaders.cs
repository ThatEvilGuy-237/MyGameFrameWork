using Godot;

namespace Evil.Engine.Characters;

internal sealed class MatterShaders : IDisposable
{
    private readonly Dictionary<MatterKind, Shader> _shaders = new Dictionary<MatterKind, Shader>();

    public MatterShaders()
    {
        foreach (MatterKind kind in Enum.GetValues<MatterKind>())
        {
            _shaders[kind] = ShaderFile.Load($"matter-{kind.ToString().ToLowerInvariant()}.gdshader");
        }
    }

    public Shader For(MatterKind kind) => _shaders[kind];

    public void Dispose()
    {
        foreach (Shader shader in _shaders.Values)
        {
            shader.Dispose();
        }
    }
}
