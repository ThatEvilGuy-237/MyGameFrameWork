using Godot;

namespace Evil.Engine.Characters;

internal sealed class LookShaders : IDisposable
{
    public LookShaders()
    {
        Flat = ShaderFile.Load("flat.gdshader");
        TwoTones = ShaderFile.Load("two-tones.gdshader");
        Lifelike = ShaderFile.Load("lifelike.gdshader");
        Line = ShaderFile.Load("line.gdshader");
    }

    public Shader Flat { get; }

    public Shader TwoTones { get; }

    public Shader Lifelike { get; }

    public Shader Line { get; }

    public void Dispose()
    {
        Flat.Dispose();
        TwoTones.Dispose();
        Lifelike.Dispose();
        Line.Dispose();
    }
}
