namespace Evil.Engine.Mathematics;

public readonly struct TransformScope : IDisposable
{
    private readonly IGroupStack? _stack;

    internal TransformScope(IGroupStack stack) => _stack = stack;

    public void Dispose() => _stack?.Pop();
}
