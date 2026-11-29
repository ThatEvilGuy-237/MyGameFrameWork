using Evil.Engine.Input;

namespace Evil.Engine.GodotTests.Driving;

internal sealed class TestInput
{
    public TestInput()
    {
        Keyboard = new Keyboard();
        Mouse = new Mouse();
        Driver = new InputDriver();
        Feed = new InputFeed(Keyboard, Mouse, Driver);
    }

    public Keyboard Keyboard { get; }

    public Mouse Mouse { get; }

    public InputDriver Driver { get; }

    public InputFeed Feed { get; }
}
