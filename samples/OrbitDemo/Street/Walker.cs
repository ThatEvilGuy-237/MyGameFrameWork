namespace OrbitDemo;

internal sealed class Walker
{
    private const string Walk = "walk";
    private const string Stand = "stand";
    private const float TurnSpeed = 90f;
    private const float Edge = 6.6f;

    private readonly CharacterModel _body;
    private int _going;

    public Walker(CharacterModel body)
    {
        _body = body;
        Speed = body.Clips.Metres(Walk) / body.Clips.Seconds(Walk) * body.Scale.Y;
        body.Clips.Play(Stand);
    }

    public CharacterModel Body => _body;

    public float Speed { get; }

    public float Walked { get; private set; }

    public void Update(Keyboard keys, float seconds)
    {
        float turn = (keys.IsDown(Key.A) ? 1f : 0f) - (keys.IsDown(Key.D) ? 1f : 0f);
        _body.RotateY(turn * TurnSpeed * seconds);
        int going = (keys.IsDown(Key.W) ? 1 : 0) - (keys.IsDown(Key.S) ? 1 : 0);
        if (going != _going)
        {
            _going = going;
            _body.Clips.Speed = going < 0 ? -1f : 1f;
            _body.Clips.Play(going == 0 ? Stand : Walk);
        }

        Vector3 step = _body.Forward * (Speed * going * seconds);
        Vector3 next = _body.Position + new Vector3(step.X, 0f, step.Z);
        _body.Position = new Vector3(Math.Clamp(next.X, -Edge, Edge), next.Y, Math.Clamp(next.Z, NightStreet.Far + 1f, NightStreet.Near));
        Walked += MathF.Abs(Speed * going * seconds);
    }
}
