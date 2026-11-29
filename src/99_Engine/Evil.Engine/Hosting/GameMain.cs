using System.Reflection;
using Evil.Engine.Audio;
using Evil.Engine.Core;
using Evil.Engine.Input;
using Evil.Engine.Platform;
using Evil.Engine.Screen;
using Evil.Engine.World;
using Godot;

namespace Evil.Engine.Hosting;

public abstract partial class GameMain : Node, IOverlayPainter
{
    private readonly Keyboard _keyboard = new Keyboard();
    private readonly Mouse _mouse = new Mouse();
    private readonly InputDriver _driver = new InputDriver();
    private readonly InputFeed _input;
    private GameOptions? _options;
    private OverlayNode? _overlay;
    private Canvas? _canvas;
    private GameContext? _game;
    private double _totalSeconds;
    private long _frame;
    private bool _quitAfterCapture;
    private bool _quitting;
    private int _framesUntilQuit;

    protected GameMain() => _input = new InputFeed(_keyboard, _mouse, _driver);

    protected IReadOnlyList<string> Arguments => OS.GetCmdlineUserArgs();

    public override void _Ready()
    {
        GetTree().AutoAcceptQuit = false;
        _options = CreateGame().Options;
        WindowSetup.Apply(_options.Window, GetTree().Root);
        RenderingServer.SetDefaultClearColor(_options.ClearColor.ToGodot());
        WorldObject worlds = new WorldObject("Worlds");
        AddChild(worlds.Node);
        Node audio = new Node();
        audio.Name = "Audio";
        AddChild(audio);
        _overlay = AddOverlay();
        _canvas = new Canvas(_overlay.Target);
        _mouse.Place(GetViewport().GetMousePosition().ToEvil());
        _game = new GameContext(worlds, _keyboard, _mouse, _driver, new Display(_options.Window, GetTree().Root), new ContentLibrary(_options.ContentRoot), new AudioMixer(audio), new Graphics(_options.Graphics, GetViewport()));
        _game.ScreenSize = ScreenSize();
        _game.Arguments = Arguments;
        _game.Content.Characters.HangIn(worlds.Node);
        RenderingServer.FramePostDraw += OnFrameDrawn;
        AnnounceStart(_options);
        _game.Scenes.Push(_options.StartScene);
        _game.Scenes.ApplyChanges();
    }

    private OverlayNode AddOverlay()
    {
        CanvasLayer layer = new CanvasLayer();
        layer.Name = "Overlay";
        layer.Layer = 1;
        AddChild(layer);
        OverlayNode overlay = new OverlayNode();
        overlay.Name = "Canvas";
        overlay.Painter = this;
        layer.AddChild(overlay);
        return overlay;
    }

    private static void AnnounceStart(GameOptions options)
    {
        string? version = typeof(GameMain).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
        string engine = version is null ? "Evil Engine" : $"Evil Engine {version.Split('+')[0]}";
        WindowSettings window = options.Window;
        Console.WriteLine($"{engine}: \"{window.Title}\" {window.Width}x{window.Height}, first scene {options.StartScene.GetType().Name}, content {options.ContentRoot}");
    }

    public override void _Process(double delta)
    {
        if (_quitting)
        {
            CountDownToQuit();
            return;
        }

        if (_game is null || _options is null)
        {
            return;
        }

        RunFrame(_game, delta);
        TakeSnapshotWhenDue(_game, _options);
        _frame++;
        QuitWhenDone(_game);
    }

    private void CountDownToQuit()
    {
        _framesUntilQuit--;
        if (_framesUntilQuit <= 0)
        {
            GetTree().Quit(_game?.ExitCode ?? 0);
        }
    }

    private void RunFrame(GameContext game, double delta)
    {
        _input.BeginFrame();
        float seconds = (float)delta;
        _totalSeconds += delta;
        game.ScreenSize = ScreenSize();
        game.Scenes.KeepRoom(game.Display.SideRoom);
        game.Time = new GameTime(seconds, _totalSeconds, _frame);
        game.Scenes.Update(game.Time);
        game.Scenes.ApplyChanges();
        game.Motion.Update(seconds);
        game.Audio.Update(seconds);
        _input.EndFrame();
        _overlay?.QueueRedraw();
    }

    private void TakeSnapshotWhenDue(GameContext game, GameOptions options)
    {
        if (options.Snapshot is { } snapshot && snapshot.Frame == _frame)
        {
            game.CaptureFrame(snapshot.Path);
            _quitAfterCapture = true;
        }
    }

    private void QuitWhenDone(GameContext game)
    {
        bool playing = !game.IsExiting && game.Scenes.Count > 0;
        if (playing)
        {
            return;
        }

        if (game.HasPendingCaptures && game.Scenes.Count > 0)
        {
            _quitAfterCapture = true;
            return;
        }

        Quit();
    }

    public override void _Input(InputEvent @event) => _input.Feed(@event);

    public override void _Notification(int what)
    {
        if (what == NotificationWMCloseRequest)
        {
            Quit();
            return;
        }

        if (what == NotificationApplicationFocusOut)
        {
            _input.LoseFocus();
        }
    }

    public override void _ExitTree()
    {
        RenderingServer.FramePostDraw -= OnFrameDrawn;
        _game?.Scenes.ExitAll();
        _game?.Audio.Close();
        _game?.Content.Close();
    }

    protected abstract GameHost CreateGame();

    void IOverlayPainter.Paint(ICanvasTarget target)
    {
        if (_game is null || _canvas is null || _quitting)
        {
            return;
        }

        _canvas.Begin(ScreenSize());
        try
        {
            _game.Scenes.Draw(_canvas);
        }
        finally
        {
            _canvas.End();
        }
    }

    private void OnFrameDrawn()
    {
        if (_quitting || _game is null)
        {
            return;
        }

        while (_game.TryTakeCapture(out string? path))
        {
            FrameCapture.Save(GetViewport(), path);
        }

        if (_quitAfterCapture)
        {
            Quit();
        }
    }

    private void Quit()
    {
        if (_quitting)
        {
            return;
        }

        _quitting = true;
        _framesUntilQuit = 3;
        _game?.Audio.StopAll();
    }

    private System.Numerics.Vector2 ScreenSize()
    {
        System.Numerics.Vector2 whole = GetViewport().GetVisibleRect().Size.ToEvil();
        return new System.Numerics.Vector2(MathF.Max(1f, whole.X - (_game?.Display.SideRoom ?? 0f)), whole.Y);
    }
}
