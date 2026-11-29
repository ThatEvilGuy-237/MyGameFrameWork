namespace Evil.Engine.Input;

internal sealed class LetGoOfAll : FedInput
{
    public override void Apply(Keyboard keyboard, Mouse mouse)
    {
        keyboard.ReleaseAll();
        mouse.ReleaseAll();
    }
}
