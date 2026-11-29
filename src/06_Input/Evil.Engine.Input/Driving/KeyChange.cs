namespace Evil.Engine.Input;

internal sealed class KeyChange(Key key, bool goesDown) : FedInput
{
    public override void Apply(Keyboard keyboard, Mouse mouse)
    {
        if (goesDown)
        {
            keyboard.Press(key, isRepeat: false);
        }
        else
        {
            keyboard.Release(key);
        }
    }
}
