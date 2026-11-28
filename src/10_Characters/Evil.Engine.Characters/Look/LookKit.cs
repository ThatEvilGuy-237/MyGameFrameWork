namespace Evil.Engine.Characters;

internal sealed class LookKit : IDisposable
{
    public LookShaders Shaders { get; } = new LookShaders();

    public LineNormals Lines { get; } = new LineNormals();

    public void Dispose()
    {
        Lines.Dispose();
        Shaders.Dispose();
    }
}
