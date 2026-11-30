namespace OrbitDemo;

internal sealed class WalkOver : WalkStep
{
    public override bool Play(WalkStage stage)
    {
        Console.WriteLine("walk: over");
        stage.End();
        return true;
    }
}
