namespace OrbitDemo;

internal sealed class FedRun
{
    private const int PauseFrames = 10;

    private readonly FedStage _stage;
    private readonly FedStep[] _steps;
    private int _next;
    private int _wait = 2 * PauseFrames;

    public FedRun(FedStage stage)
    {
        _stage = stage;
        _steps = Script();
        stage.Driver.TakeOver();
        Console.WriteLine($"fed: arguments {string.Join(' ', stage.Arguments)}");
    }

    public void Update()
    {
        if (_wait > 0)
        {
            _wait--;
            return;
        }

        if (_next < _steps.Length && _steps[_next].Advance(_stage))
        {
            _next++;
            _wait = PauseFrames;
        }
    }

    public void Draw(Canvas canvas, Vector2 pointer)
    {
        canvas.FillTriangle(pointer + new Vector2(-2f, -4f), pointer + new Vector2(-2f, 27f), pointer + new Vector2(19f, 20f), Color.Black);
        canvas.FillTriangle(pointer, pointer + new Vector2(0f, 22f), pointer + new Vector2(15f, 17f), Color.White);
    }

    private static FedStep[] Script() =>
    [
        new TapKey(Key.Space),
        new PointAt("pawn-blue"),
        new Shoot("fed-1-pawn.png"),
        new Click(),
        new PointAt("Attack"),
        new Shoot("fed-2-button.png"),
        new Click(),
        new PointAt("Side button"),
        new Shoot("fed-3-side.png"),
        new TapKey(Key.Escape),
    ];
}
