using Evil.Engine.Input;

namespace Evil.Engine.GodotTests.Driving;

internal static class DriverTests
{
    [Test]
    public static void FedInputArrivesWhenTheNextFrameBegins()
    {
        TestInput input = new TestInput();
        input.Driver.TakeOver();
        input.Driver.MoveTo(new Vector2(300f, 200f));
        input.Driver.Press(MouseButton.Left);
        Check.True(!input.Mouse.IsDown(MouseButton.Left) && input.Mouse.Position == Vector2.Zero, "nothing before the frame begins");
        input.Feed.BeginFrame();
        Check.Near(new Vector2(300f, 200f), input.Mouse.Position, "the pointer is there");
        Check.Near(new Vector2(300f, 200f), input.Mouse.Delta, "and moved there this frame");
        Check.True(input.Mouse.WasPressed(MouseButton.Left) && input.Mouse.IsDown(MouseButton.Left), "pressed and held");
        input.Feed.EndFrame();
        input.Driver.Release(MouseButton.Left);
        input.Feed.BeginFrame();
        Check.True(!input.Mouse.IsDown(MouseButton.Left) && input.Mouse.WasReleased(MouseButton.Left), "let go a frame later");
        Check.True(!input.Mouse.WasPressed(MouseButton.Left), "not pressed again");
    }

    [Test]
    public static void AFedTapInsideOneFrameIsKept()
    {
        TestInput input = new TestInput();
        input.Driver.TakeOver();
        input.Driver.Press(Key.Space);
        input.Driver.Release(Key.Space);
        input.Driver.Scroll(-2f);
        input.Feed.BeginFrame();
        Check.True(input.Keyboard.WasPressed(Key.Space) && input.Keyboard.WasReleased(Key.Space), "pressed and released this frame");
        Check.True(!input.Keyboard.IsDown(Key.Space), "not held");
        Check.Near(-2f, input.Mouse.Scroll, "two steps down");
        input.Feed.EndFrame();
        input.Feed.BeginFrame();
        Check.True(!input.Keyboard.WasPressed(Key.Space) && input.Mouse.Scroll == 0f, "the next frame starts clean");
    }

    [Test]
    public static void TakingOverSetsTheRealDevicesAside()
    {
        TestInput input = new TestInput();
        input.Feed.Feed(RealInput.Key(Key.W, pressed: true));
        input.Driver.TakeOver();
        input.Feed.Feed(RealInput.Motion(new Vector2(50f, 60f)));
        input.Feed.Feed(RealInput.Key(Key.A, pressed: true));
        input.Feed.BeginFrame();
        Check.True(!input.Keyboard.IsDown(Key.W) && input.Keyboard.WasReleased(Key.W), "what the real keyboard held is let go");
        Check.True(!input.Keyboard.IsDown(Key.A), "a real key is not read while the driver drives");
        Check.Near(Vector2.Zero, input.Mouse.Position, "nor the real pointer");
        input.Feed.EndFrame();
        input.Driver.Press(MouseButton.Right);
        input.Feed.BeginFrame();
        input.Feed.LoseFocus();
        Check.True(input.Mouse.IsDown(MouseButton.Right), "losing focus does not let go of what the driver holds");
    }

    [Test]
    public static void GivingBackLetsGoAndReadsTheRealDevicesFromTheNextFrame()
    {
        TestInput input = new TestInput();
        input.Driver.TakeOver();
        input.Driver.Press(Key.Shift);
        input.Driver.MoveTo(new Vector2(100f, 120f));
        input.Feed.BeginFrame();
        input.Feed.EndFrame();
        input.Driver.GiveBack();
        Check.True(!input.Driver.IsDriving, "the driver no longer drives");
        input.Feed.Feed(RealInput.Key(Key.B, pressed: true));
        input.Feed.BeginFrame();
        Check.True(!input.Keyboard.IsDown(Key.Shift) && input.Keyboard.WasReleased(Key.Shift), "the driver's keys are let go");
        Check.True(!input.Keyboard.IsDown(Key.B), "the real keyboard waits for the next frame");
        Check.Near(new Vector2(100f, 120f), input.Mouse.Position, "the pointer stays where the driver left it");
        input.Feed.EndFrame();
        input.Feed.Feed(RealInput.Key(Key.B, pressed: true));
        input.Feed.Feed(RealInput.Motion(new Vector2(7f, 8f)));
        Check.True(input.Keyboard.IsDown(Key.B), "the real keyboard is read again");
        Check.Near(new Vector2(7f, 8f), input.Mouse.Position, "and the real pointer");
    }

    [Test]
    public static void ADriverThatNeverTakesOverChangesNothing()
    {
        TestInput input = new TestInput();
        input.Feed.Feed(RealInput.Button(MouseButton.Left, true, new Vector2(20f, 30f)));
        input.Feed.BeginFrame();
        Check.True(input.Mouse.IsDown(MouseButton.Left) && input.Mouse.WasPressed(MouseButton.Left), "the real click is read");
        Check.Near(new Vector2(20f, 30f), input.Mouse.Position, "where it happened");
        input.Feed.EndFrame();
        input.Feed.BeginFrame();
        Check.True(input.Mouse.IsDown(MouseButton.Left), "and held over the next frame");
        input.Feed.LoseFocus();
        Check.True(!input.Mouse.IsDown(MouseButton.Left) && input.Mouse.WasReleased(MouseButton.Left), "losing focus lets go as before");
        Check.True(!input.Driver.IsDriving, "the driver never drove");
    }

    [Test]
    public static void FeedingNeedsTheDriverToHaveTakenOver()
    {
        InputDriver driver = new InputDriver();
        void PressWithoutTakingOver() => driver.Press(Key.A);
        void MoveToNowhere() => driver.MoveTo(new Vector2(float.NaN, 0f));
        void PressAKeyThatIsNone() => driver.Press((Key)999);
        void ClickAButtonThatIsNone() => driver.Release((MouseButton)99);
        Check.Throws<InvalidOperationException>(PressWithoutTakingOver, "Game.Driver.Press: the driver has not taken over the input");
        driver.TakeOver();
        Check.Throws<ArgumentException>(MoveToNowhere, "Game.Driver.MoveTo's position must be finite");
        Check.Throws<ArgumentOutOfRangeException>(PressAKeyThatIsNone, "Game.Driver.Press: 999 is not a Key");
        Check.Throws<ArgumentOutOfRangeException>(ClickAButtonThatIsNone, "Game.Driver.Release: 99 is not a MouseButton");
        driver.GiveBack();
        Check.Throws<InvalidOperationException>(PressWithoutTakingOver, "Call Game.Driver.TakeOver() first");
    }

    [Test]
    public static void WhatIsUnderTheFedPointerIsPicked()
    {
        using Stage stage = Stage.Open();
        Camera camera = stage.AddCamera(new Vector3(0f, 0f, 10f));
        Box box = new Box();
        box.Name = "box";
        stage.Root.Add(box);
        TestInput input = new TestInput();
        input.Driver.TakeOver();
        input.Driver.MoveTo(Stage.ScreenMiddle);
        input.Feed.BeginFrame();
        Check.True(ReferenceEquals(box, Picker.Pick(camera, stage.Root, input.Mouse.Position)?.Target), "the box under the pointer");
        input.Feed.EndFrame();
        input.Driver.MoveTo(Vector2.Zero);
        input.Feed.BeginFrame();
        Check.True(Picker.Pick(camera, stage.Root, input.Mouse.Position) is null, "nothing in the corner");
    }
}
