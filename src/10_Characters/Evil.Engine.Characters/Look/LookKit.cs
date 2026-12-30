namespace Evil.Engine.Characters;

internal sealed class LookKit : IDisposable
{
    public LookShaders Shaders { get; } = new LookShaders();

    public MatterShaders Matters { get; } = new MatterShaders();

    public DrawnMeshes Meshes { get; } = new DrawnMeshes();

    public EffectShaders Effects { get; } = new EffectShaders();

    public void Dispose()
    {
        Meshes.Dispose();
        Effects.Dispose();
        Matters.Dispose();
        Shaders.Dispose();
    }
}
