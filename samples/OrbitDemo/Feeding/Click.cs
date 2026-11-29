namespace OrbitDemo;

internal sealed class Click : HeldPress
{
    public override string ToString() => "click";

    protected override void Press(InputDriver driver) => driver.Press(MouseButton.Left);

    protected override void LetGo(InputDriver driver) => driver.Release(MouseButton.Left);
}
