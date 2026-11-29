namespace OrbitDemo;

internal sealed class TapKey(Key key) : HeldPress
{
    public override string ToString() => $"key {key}";

    protected override void Press(InputDriver driver) => driver.Press(key);

    protected override void LetGo(InputDriver driver) => driver.Release(key);
}
