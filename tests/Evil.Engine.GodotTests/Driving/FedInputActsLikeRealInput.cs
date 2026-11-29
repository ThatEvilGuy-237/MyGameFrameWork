using Evil.Engine.GodotTests.Driving.Steps;
using Evil.Engine.Input;

namespace Evil.Engine.GodotTests.Driving;

internal sealed class FedInputActsLikeRealInput : Property<InputStep[]>
{
    protected override InputStep[] Generate(Random random) => InputScript.Make(random);

    protected override void Verify(InputStep[] sample)
    {
        TestInput real = new TestInput();
        TestInput fed = new TestInput();
        fed.Driver.TakeOver();
        fed.Feed.BeginFrame();
        int frame = 0;
        foreach (InputStep step in sample)
        {
            if (step.RealEvent() is Godot.InputEvent input)
            {
                real.Feed.Feed(input);
            }

            step.FeedTo(fed.Driver);
            if (step.EndsFrame)
            {
                frame++;
                CompareFrame(real, fed, frame);
            }
        }

        CompareFrame(real, fed, frame + 1);
    }

    private static void CompareFrame(TestInput real, TestInput fed, int frame)
    {
        fed.Feed.BeginFrame();
        string when = $"in frame {frame}";
        Check.Near(real.Mouse.Position, fed.Mouse.Position, $"pointer {when}");
        Check.Near(real.Mouse.Delta, fed.Mouse.Delta, $"pointer movement {when}");
        Check.Near(real.Mouse.Scroll, fed.Mouse.Scroll, $"wheel {when}");
        Check.Equal(real.Keyboard.IsAnyDown, fed.Keyboard.IsAnyDown, $"any key down {when}");
        foreach (MouseButton button in InputScript.Buttons)
        {
            Check.Equal(real.Mouse.IsDown(button), fed.Mouse.IsDown(button), $"{button} down {when}");
            Check.Equal(real.Mouse.WasPressed(button), fed.Mouse.WasPressed(button), $"{button} pressed {when}");
            Check.Equal(real.Mouse.WasReleased(button), fed.Mouse.WasReleased(button), $"{button} released {when}");
        }

        foreach (Key key in InputScript.Keys)
        {
            Check.Equal(real.Keyboard.IsDown(key), fed.Keyboard.IsDown(key), $"{key} down {when}");
            Check.Equal(real.Keyboard.WasPressed(key), fed.Keyboard.WasPressed(key), $"{key} pressed {when}");
            Check.Equal(real.Keyboard.WasReleased(key), fed.Keyboard.WasReleased(key), $"{key} released {when}");
        }

        real.Feed.EndFrame();
        fed.Feed.EndFrame();
    }
}
