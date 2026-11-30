namespace OrbitDemo;

internal sealed class Frames(int count) : WalkStep
{
    private int _left = count;

    public override bool Play(WalkStage stage)
    {
        _left--;
        return _left <= 0;
    }
}
