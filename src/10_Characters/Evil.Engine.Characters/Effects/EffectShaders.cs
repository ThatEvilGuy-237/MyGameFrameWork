using Godot;

namespace Evil.Engine.Characters;

internal sealed class EffectShaders : IDisposable
{
    private readonly Dictionary<string, Shader> _made = new Dictionary<string, Shader>(StringComparer.Ordinal);

    public Shader For(string name)
    {
        if (!_made.TryGetValue(name, out Shader? shader))
        {
            shader = ShaderFile.Load($"effect-{name}.gdshader");
            _made[name] = shader;
        }

        return shader;
    }

    public Shader For(string name, string part)
    {
        string both = $"{name} {part}";
        if (!_made.TryGetValue(both, out Shader? shader))
        {
            shader = ShaderFile.Load($"effect-{name}.gdshader", part);
            _made[both] = shader;
        }

        return shader;
    }

    public void Dispose()
    {
        foreach (Shader shader in _made.Values)
        {
            shader.Dispose();
        }

        _made.Clear();
    }
}
