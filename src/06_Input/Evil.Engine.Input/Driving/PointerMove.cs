using System.Numerics;

namespace Evil.Engine.Input;

internal sealed class PointerMove(Vector2 position) : FedInput
{
    public override void Apply(Keyboard keyboard, Mouse mouse) => mouse.Move(position);
}
