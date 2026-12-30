using Godot;

namespace Evil.Engine.Characters;

internal sealed class LookShaders : IDisposable
{
    private const string LifelikeFile = "lifelike.gdshader";
    private const string Edge = "LIGHT_EDGE";
    private const string NoShadow = "TAKES_NO_SHADOW";

    public LookShaders()
    {
        Flat = ShaderFile.Load("flat.gdshader");
        TwoTones = ShaderFile.Load("two-tones.gdshader");
        Lifelike = ShaderFile.Load(LifelikeFile);
        LifelikeFace = ShaderFile.Load(LifelikeFile, NoShadow);
        LifelikeWithEdge = ShaderFile.Load(LifelikeFile, Edge);
        LifelikeFaceWithEdge = ShaderFile.Load(LifelikeFile, Edge, NoShadow);
        Line = ShaderFile.Load("line.gdshader");
    }

    public Shader Flat { get; }

    public Shader TwoTones { get; }

    public Shader Lifelike { get; }

    public Shader LifelikeFace { get; }

    public Shader LifelikeWithEdge { get; }

    public Shader LifelikeFaceWithEdge { get; }

    public Shader Line { get; }

    public void Dispose()
    {
        Flat.Dispose();
        TwoTones.Dispose();
        Lifelike.Dispose();
        LifelikeFace.Dispose();
        LifelikeWithEdge.Dispose();
        LifelikeFaceWithEdge.Dispose();
        Line.Dispose();
    }
}
