namespace OrbitDemo;

internal sealed class PointerTo(string place) : WalkStep
{
    public override bool Play(WalkStage stage)
    {
        Vector2 spot = stage.SpotOf(place);
        stage.Driver.MoveTo(spot);
        Console.WriteLine($"walk: pointer to {place} at {(int)spot.X},{(int)spot.Y}");
        return true;
    }
}
