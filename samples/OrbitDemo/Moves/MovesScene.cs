using System.Globalization;

namespace OrbitDemo;

internal sealed class MovesScene(string package, string shots) : Scene
{
    private const float Standing = 0.9f;

    private readonly Queue<string> _clips = new Queue<string>();
    private CharacterModel _body = null!;
    private Mover? _move;
    private bool _shot;

    protected override void Enter()
    {
        GreyStage stage = new GreyStage(8f, 6f);
        Atmosphere = stage.Sky();
        stage.Build(World);
        _body = new Hero(Game.Content, package).Dressed(World);
        float scale = Standing / _body.Height;
        _body.Scale = new Vector3(scale, scale, scale);
        Camera.Position = new Vector3(1.9f, 1.1f, 1.3f);
        Camera.LookAt(new Vector3(-0.6f, 0.35f, -0.2f));
        foreach (string clip in _body.Clips.Names)
        {
            if (_body.Clips.HasTravel(clip))
            {
                _clips.Enqueue(clip);
            }
        }

        Console.WriteLine($"moves: {_clips.Count} clips that travel");
    }

    protected override void Update(GameTime time)
    {
        _move?.Update();
        if (_move is not null && _move.IsHalfWay && !_shot)
        {
            Game.CaptureFrame(Path.ChangeExtension(shots, null) + $"-{_move.Clip}.png");
            _shot = true;
        }

        if (_move is not null && !_move.IsOver)
        {
            return;
        }

        if (_move is not null)
        {
            Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"moves: {_move.Clip} carried {Vector3.Distance(Vector3.Zero, _move.Expected):0.000} to {_move.Expected.X:0.000}, {_move.Expected.Z:0.000}, the last frame {_move.Gap:0.000} short"));
        }

        Next();
    }

    private void Next()
    {
        if (_clips.Count == 0)
        {
            Console.WriteLine("moves: over");
            Game.Exit();
            return;
        }

        _body.Position = Vector3.Zero;
        _shot = false;
        _move = new Mover(_body, _clips.Dequeue());
    }
}
