using Evil.Engine.Input;

namespace Evil.Engine.GodotTests.Driving.Steps;

internal sealed record PointerStep(Vector2 Point) : InputStep
{
    public override Godot.InputEvent RealEvent() => RealInput.Motion(Point);

    public override void FeedTo(InputDriver driver) => driver.MoveTo(Point);
}
