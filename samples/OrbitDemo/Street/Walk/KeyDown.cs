namespace OrbitDemo;

internal sealed class KeyDown(Key key) : WalkStep
{
    public override bool Play(WalkStage stage)
    {
        stage.Driver.Press(key);
        Console.WriteLine($"walk: {key} down");
        return true;
    }
}
