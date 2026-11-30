namespace OrbitDemo;

internal sealed class WalkStage(GameContext game, IWalkSpots spots, string shots)
{
    public InputDriver Driver => game.Driver;

    public Vector2 SpotOf(string name) => spots.SpotOf(name);

    public string Tell(string name) => spots.Tell(name);

    public void Snap(string name)
    {
        string path = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(shots)) ?? ".", $"{Path.GetFileNameWithoutExtension(shots)}-{name}.png");
        game.CaptureFrame(path);
        Console.WriteLine($"walk: picture {path}");
    }

    public void End() => game.Exit();
}
