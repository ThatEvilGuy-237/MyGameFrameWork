using Evil.Engine.Input;

namespace Evil.Engine.GodotTests.Driving.Steps;

internal sealed record MouseButtonStep(MouseButton Button, bool GoesDown, Vector2 Pointer) : InputStep
{
    public override Godot.InputEvent RealEvent() => RealInput.Button(Button, GoesDown, Pointer);

    public override void FeedTo(InputDriver driver)
    {
        if (GoesDown)
        {
            driver.Press(Button);
            return;
        }

        driver.Release(Button);
    }
}
