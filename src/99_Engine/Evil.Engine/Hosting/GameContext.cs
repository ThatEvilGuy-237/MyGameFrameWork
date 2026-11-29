using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using Evil.Engine.Audio;
using Evil.Engine.Characters;
using Evil.Engine.Core;
using Evil.Engine.Input;
using Evil.Engine.Motion;
using Evil.Engine.Scenes;
using Evil.Engine.Screen;
using Evil.Engine.World;

namespace Evil.Engine.Hosting;

public sealed class GameContext
{
    private readonly Queue<string> _captures = new Queue<string>();

    internal GameContext(WorldObject worlds)
        : this(worlds, new Keyboard(), new Mouse(), new InputDriver(), new Display(new WindowSettings("Evil Engine")), new ContentLibrary("res://"), new AudioMixer(worlds.Node), new Graphics(new GraphicsSettings()))
    {
    }

    internal GameContext(WorldObject worlds, Keyboard keyboard, Mouse mouse, InputDriver driver, Display display, ContentLibrary content, AudioMixer audio, Graphics graphics)
    {
        Keyboard = keyboard;
        Mouse = mouse;
        Driver = driver;
        Display = display;
        Graphics = graphics;
        Content = content;
        Audio = audio;
        Motion = new MotionPlayer();
        Scenes = new SceneStack(this, worlds);
    }

    public SceneStack Scenes { get; }

    public Keyboard Keyboard { get; }

    public Mouse Mouse { get; }

    public InputDriver Driver { get; }

    public Display Display { get; }

    public Graphics Graphics { get; }

    public ContentLibrary Content { get; }

    public CharacterLighting Characters => Content.Characters;

    public MotionPlayer Motion { get; }

    public AudioMixer Audio { get; }

    public Vector2 ScreenSize { get; internal set; }

    public GameTime Time { get; internal set; }

    public IReadOnlyList<string> Arguments { get; internal set; } = [];

    public bool IsExiting { get; private set; }

    public int ExitCode { get; private set; }

    public void Exit() => Exit(0);

    public void Exit(int code)
    {
        if (code < 0 || code > 125)
        {
            throw new ArgumentOutOfRangeException(nameof(code), code, "Game.Exit takes an exit code from 0 to 125: 0 for success, 1 to 125 for a failure the caller can read.");
        }

        if (!IsExiting)
        {
            ExitCode = code;
        }

        IsExiting = true;
    }

    public void CaptureFrame(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        _captures.Enqueue(Path.GetFullPath(path));
    }

    internal bool HasPendingCaptures => _captures.Count > 0;

    internal bool TryTakeCapture([NotNullWhen(true)] out string? path) => _captures.TryDequeue(out path);
}
