using Evil.Engine.Input;

namespace Evil.Engine.GodotTests.Driving.Steps;

internal sealed record FrameEnd : InputStep
{
    public override bool EndsFrame => true;

    public override Godot.InputEvent? RealEvent() => null;

    public override void FeedTo(InputDriver driver)
    {
    }
}
