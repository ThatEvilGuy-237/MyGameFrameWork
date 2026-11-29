using System.Numerics;
using Evil.Engine.Mathematics;

namespace Evil.Engine.Input;

public sealed class InputDriver
{
    private readonly Queue<FedInput> _fed = new Queue<FedInput>();
    private bool _givingBack;

    internal InputDriver()
    {
    }

    public bool IsDriving { get; private set; }

    internal bool HoldsTheInput { get; private set; }

    public void TakeOver()
    {
        if (IsDriving)
        {
            return;
        }

        IsDriving = true;
        HoldsTheInput = true;
        _givingBack = false;
        _fed.Enqueue(new LetGoOfAll());
    }

    public void GiveBack()
    {
        if (!IsDriving)
        {
            return;
        }

        IsDriving = false;
        _givingBack = true;
        _fed.Enqueue(new LetGoOfAll());
    }

    public void MoveTo(Vector2 position) =>
        Feed(new PointerMove(Finite.Point(position, "Game.Driver.MoveTo's position")), nameof(MoveTo));

    public void Press(MouseButton button) => Feed(new ButtonChange(Known(button, nameof(Press)), true), nameof(Press));

    public void Release(MouseButton button) => Feed(new ButtonChange(Known(button, nameof(Release)), false), nameof(Release));

    public void Press(Key key) => Feed(new KeyChange(Known(key, nameof(Press)), true), nameof(Press));

    public void Release(Key key) => Feed(new KeyChange(Known(key, nameof(Release)), false), nameof(Release));

    public void Scroll(float steps) => Feed(new WheelTurn(Finite.Number(steps, "Game.Driver.Scroll's steps")), nameof(Scroll));

    internal void Play(Keyboard keyboard, Mouse mouse)
    {
        while (_fed.TryDequeue(out FedInput? input))
        {
            input.Apply(keyboard, mouse);
        }

        if (_givingBack)
        {
            _givingBack = false;
            HoldsTheInput = false;
        }
    }

    private void Feed(FedInput input, string call)
    {
        if (!IsDriving)
        {
            throw new InvalidOperationException($"Game.Driver.{call}: the driver has not taken over the input. Call Game.Driver.TakeOver() first; the real keyboard and mouse are set aside until Game.Driver.GiveBack().");
        }

        _fed.Enqueue(input);
    }

    private static TValue Known<TValue>(TValue value, string call)
        where TValue : struct, Enum
    {
        if (!Enum.IsDefined(value))
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, $"Game.Driver.{call}: {value} is not a {typeof(TValue).Name}.");
        }

        return value;
    }
}
