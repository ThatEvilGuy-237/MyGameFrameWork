namespace Evil.Engine.Input;

internal sealed class ButtonChange(MouseButton button, bool goesDown) : FedInput
{
    public override void Apply(Keyboard keyboard, Mouse mouse)
    {
        if (goesDown)
        {
            mouse.Press(button);
        }
        else
        {
            mouse.Release(button);
        }
    }
}
