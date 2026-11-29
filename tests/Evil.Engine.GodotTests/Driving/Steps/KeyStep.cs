using Evil.Engine.Input;

namespace Evil.Engine.GodotTests.Driving.Steps;

internal sealed record KeyStep(Key Key, bool GoesDown) : InputStep
{
    public override Godot.InputEvent RealEvent() => RealInput.Key(Key, GoesDown);

    public override void FeedTo(InputDriver driver)
    {
        if (!GoesDown)
        {
            driver.Release(Key);
            return;
        }

        driver.Press(Key);
    }
}
