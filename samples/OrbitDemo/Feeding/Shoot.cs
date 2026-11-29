namespace OrbitDemo;

internal sealed class Shoot(string file) : FedStep
{
    public override bool Advance(FedStage stage)
    {
        stage.Shoot(file);
        return true;
    }
}
