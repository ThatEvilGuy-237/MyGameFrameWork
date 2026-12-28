namespace Evil.Engine.Characters;

internal sealed class LookKit : IDisposable
{
    public LookShaders Shaders { get; } = new LookShaders();

    public MatterShaders Matters { get; } = new MatterShaders();

    public LineNormals Lines { get; } = new LineNormals();

    public void Dispose()
    {
        Lines.Dispose();
        Matters.Dispose();
        Shaders.Dispose();
    }
}
