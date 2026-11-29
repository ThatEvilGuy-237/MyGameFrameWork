namespace Evil.Engine.Input;

internal sealed class WheelTurn(float steps) : FedInput
{
    public override void Apply(Keyboard keyboard, Mouse mouse) => mouse.Wheel(steps);
}
