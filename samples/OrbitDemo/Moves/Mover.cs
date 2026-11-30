namespace OrbitDemo;

internal sealed class Mover
{
    private readonly CharacterModel _body;
    private readonly Vector3 _start;
    private bool _started;

    public Mover(CharacterModel body, string clip)
    {
        _body = body;
        _start = body.Position;
        Clip = clip;
        body.Clips.Play(clip);
    }

    public string Clip { get; }

    public bool IsOver { get; private set; }

    public float Gap { get; private set; }

    public bool IsHalfWay => !IsOver && _body.Clips.Moment >= _body.Clips.Seconds(Clip) / 2f;

    public Vector3 Expected => Place(_body.Clips.Travel(Clip, _body.Clips.Seconds(Clip)));

    public void Update()
    {
        if (_body.Clips.Current == Clip)
        {
            _started = true;
            _body.Position = Place(_body.Clips.Travel(Clip, _body.Clips.Moment));
            return;
        }

        if (_started && !IsOver)
        {
            Gap = Vector3.Distance(_body.Position, Expected);
            _body.Position = Expected;
            IsOver = true;
        }
    }

    private Vector3 Place(Vector2 path)
    {
        float size = _body.Scale.Y;
        return _start + (_body.Right * (path.X * size)) + (_body.Forward * (path.Y * size));
    }
}
