namespace OrbitDemo;

internal sealed class Snap(string name, params string[] spots) : WalkStep
{
    public override bool Play(WalkStage stage)
    {
        stage.Snap(name);
        foreach (string spot in spots)
        {
            Console.WriteLine($"walk: {spot} at {stage.Tell(spot)}");
        }

        return true;
    }
}
