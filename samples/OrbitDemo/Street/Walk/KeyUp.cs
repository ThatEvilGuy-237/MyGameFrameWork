namespace OrbitDemo;

internal sealed class KeyUp(Key key) : WalkStep
{
    public override bool Play(WalkStage stage)
    {
        stage.Driver.Release(key);
        Console.WriteLine($"walk: {key} up");
        return true;
    }
}
