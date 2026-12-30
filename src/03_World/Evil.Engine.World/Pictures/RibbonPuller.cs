using Godot;

namespace Evil.Engine.World;

internal sealed partial class RibbonPuller : Node
{
    private readonly Ribbon? _ribbon;

    public RibbonPuller()
    {
    }

    public RibbonPuller(Ribbon ribbon)
    {
        _ribbon = ribbon;
    }

    public override void _EnterTree() => RenderingServer.FramePreDraw += Pull;

    public override void _ExitTree() => RenderingServer.FramePreDraw -= Pull;

    private void Pull() => _ribbon?.Pull();
}
