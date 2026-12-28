using Godot;

namespace Evil.Engine.Characters;

internal sealed class LookShaders : IDisposable
{
    public LookShaders()
    {
        Flat = Load("flat.gdshader");
        TwoTones = Load("two-tones.gdshader");
        Lifelike = Load("lifelike.gdshader");
        Line = Load("line.gdshader");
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

    private static Shader Load(string file)
    {
        using Stream stream = typeof(LookShaders).Assembly.GetManifestResourceStream(file)
            ?? throw new InvalidOperationException($"The engine was built without its shader '{file}'.");
        using StreamReader reader = new StreamReader(stream);
        Shader shader = new Shader();
        shader.Code = reader.ReadToEnd();
        return shader;
    }
}
