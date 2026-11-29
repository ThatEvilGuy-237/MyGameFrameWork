namespace Evil.Engine.GodotTests;

public partial class Runner : Godot.Node
{
    private const string DrawingPass = "--drawing";

    private int _code = 2;
    private int _framesAfterTests;

    public override void _Ready()
    {
        try
        {
            Stage.Host = this;
            List<string> arguments = new List<string>(Godot.OS.GetCmdlineUserArgs());
            bool drawing = arguments.Remove(DrawingPass);
            TestRunner runner = new TestRunner(typeof(Runner).Assembly, drawing ? "Godot drawing tests" : "Godot tests", drawing);
            _code = runner.Run(arguments.Count > 0 ? arguments[0] : null);
        }
        catch (Exception error)
        {
            Console.WriteLine($"FAIL  the runner itself: {error}");
        }
    }

    public override void _Process(double delta)
    {
        _framesAfterTests++;
        if (_framesAfterTests == 2)
        {
            GetTree().Quit(_code);
        }
    }
}
