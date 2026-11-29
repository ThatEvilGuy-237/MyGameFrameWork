using Evil.Engine.Input;

namespace Evil.Engine.GodotTests.Driving.Steps;

internal sealed record WheelStep(float Steps, Vector2 Pointer) : InputStep
{
    public override Godot.InputEvent RealEvent() => RealInput.Wheel(Steps, Pointer);

    public override void FeedTo(InputDriver driver) => driver.Scroll(Steps);
}
