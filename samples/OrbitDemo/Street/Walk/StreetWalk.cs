namespace OrbitDemo;

internal sealed class StreetWalk(string package, string shots)
{
    private readonly WalkStep[] _steps = Script();
    private int _next;
    private bool _driving;

    public string Package => package;

    public void Update(GameContext game, IWalkSpots spots)
    {
        if (!_driving)
        {
            game.Driver.TakeOver();
            _driving = true;
        }

        WalkStage stage = new WalkStage(game, spots, shots);
        if (_next < _steps.Length && _steps[_next].Play(stage))
        {
            _next++;
        }
    }

    public void Draw(Canvas canvas, Vector2 pointer)
    {
        canvas.FillCircle(pointer, 7f, Color.Black.WithAlpha(0.6f));
        canvas.FillCircle(pointer, 4.5f, Color.White);
    }

    private static WalkStep[] Script() =>
    [
        new Frames(20),
        new KeyDown(Key.W),
        new Frames(80),
        new Snap("walk", "sign", "label"),
        new Frames(2),
        new KeyUp(Key.W),
        new Frames(30),
        new KeyDown(Key.M),
        new KeyUp(Key.M),
        new Frames(15),
        new PointerTo("place-2-1"),
        new Frames(8),
        new Snap("map", "place-2-1", "place-2-0"),
        new KeyDown(Key.M),
        new KeyUp(Key.M),
        new Frames(15),
        new Snap("back"),
        new KeyDown(Key.M),
        new KeyUp(Key.M),
        new Frames(8),
        new KeyDown(Key.M),
        new KeyUp(Key.M),
        new Frames(4),
        new WalkOver(),
    ];
}
