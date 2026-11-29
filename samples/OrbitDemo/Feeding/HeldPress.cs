namespace OrbitDemo;

internal abstract class HeldPress : FedStep
{
    private bool _down;

    public override bool Advance(FedStage stage)
    {
        if (!_down)
        {
            Press(stage.Driver);
            _down = true;
            return false;
        }

        LetGo(stage.Driver);
        Console.WriteLine($"fed: {this}");
        return true;
    }

    protected abstract void Press(InputDriver driver);

    protected abstract void LetGo(InputDriver driver);
}
