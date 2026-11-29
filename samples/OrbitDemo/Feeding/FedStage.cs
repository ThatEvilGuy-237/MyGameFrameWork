namespace OrbitDemo;

internal sealed class FedStage(GameContext game, Camera camera, Pawns pawns, ActionBar actionBar, SidePanel side, string folder)
{
    private static readonly Vector3 LowerBody = new Vector3(0f, 0.3f, 0f);

    public InputDriver Driver => game.Driver;

    public IReadOnlyList<string> Arguments => game.Arguments;

    public Vector2 SpotOf(string name)
    {
        if (pawns.Named(name) is Capsule pawn)
        {
            return camera.WorldToScreen(pawn.WorldPosition - LowerBody);
        }

        RectF? box = actionBar.Find(name, game.ScreenSize) ?? side.Find(name, game.ScreenSize);
        return box?.Center ?? throw new InvalidOperationException($"fed: nothing called '{name}' on the screen");
    }

    public void Shoot(string file)
    {
        string path = Path.Combine(folder, file);
        game.CaptureFrame(path);
        Console.WriteLine($"fed: shot {path}");
    }
}
