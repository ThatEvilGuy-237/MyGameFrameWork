namespace OrbitDemo;

internal sealed class PointAt(string name) : FedStep
{
    public override bool Advance(FedStage stage)
    {
        Vector2 spot = stage.SpotOf(name);
        stage.Driver.MoveTo(spot);
        Console.WriteLine($"fed: pointer to {name} at {(int)spot.X},{(int)spot.Y}");
        return true;
    }
}
