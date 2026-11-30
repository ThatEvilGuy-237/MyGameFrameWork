using System.Globalization;
using Godot;
using Vector2 = System.Numerics.Vector2;

namespace Evil.Engine.Characters;

public sealed class CharacterClips
{
    private const float Slack = 0.05f;

    private readonly Dictionary<string, FaceTrack> _faces = new Dictionary<string, FaceTrack>(StringComparer.Ordinal);
    private readonly IReadOnlyDictionary<string, ClipDescription> _told;
    private readonly AnimationPlayer? _player;
    private readonly string _source;
    private readonly float _scale;
    private string? _held;

    internal CharacterClips(AnimationPlayer? player, IReadOnlyDictionary<string, ClipDescription> told, float scale, string source)
    {
        _player = player;
        _told = told;
        _scale = scale;
        _source = source;
        foreach (KeyValuePair<string, ClipDescription> clip in told)
        {
            Animation animation = Player.HasAnimation(clip.Key)
                ? Player.GetAnimation(clip.Key)
                : throw new InvalidDataException($"Character: {source} describes the clip '{clip.Key}', but its body file has no such animation.");
            if (Math.Abs(animation.Length - clip.Value.Seconds) > Slack)
            {
                throw new InvalidDataException(string.Create(CultureInfo.InvariantCulture, $"Character: the clip '{clip.Key}' of {source} is {animation.Length:0.00} s long in its body file, its description says {clip.Value.Seconds:0.00} s."));
            }

            RequireWalk(clip.Key, clip.Value);
            RequireTravel(clip.Key, clip.Value);
            animation.LoopMode = clip.Value.Loops ? Animation.LoopModeEnum.Linear : Animation.LoopModeEnum.None;
            _faces[clip.Key] = new FaceTrack(clip.Value.Faces);
        }

        if (player is not null)
        {
            player.Deterministic = true;
        }
    }

    public IReadOnlyList<string> Names => [.. _told.Keys];

    public string? Current
    {
        get
        {
            string name = _player?.CurrentAnimation.ToString() ?? string.Empty;
            return name.Length == 0 ? null : name;
        }
    }

    public float Moment => Current is null ? 0f : (float)Player.CurrentAnimationPosition;

    public float Blend { get; set; } = 0.25f;

    public float Speed
    {
        get => Player.SpeedScale;
        set => Player.SpeedScale = float.IsFinite(value)
            ? value
            : throw new ArgumentException($"Clips.Speed of {_source} must be a finite number, got {value}.", nameof(value));
    }

    internal string Face => (Current ?? _held) is string clip ? _faces[clip].At((float)Player.CurrentAnimationPosition) : FaceTrack.Neutral;

    private AnimationPlayer Player => _player ?? throw new InvalidOperationException($"Character: {_source} came without animations.");

    public bool Has(string name) => _told.ContainsKey(name);

    public float Seconds(string name) => Told(name).Seconds;

    public bool Loops(string name) => Told(name).Loops;

    public float Metres(string name) => Told(name).Metres * _scale;

    public bool HasTravel(string name) => Told(name).Travel is not null;

    public Vector2 Travel(string name, float seconds)
    {
        float moment = Within(name, seconds);
        return Told(name).Travel is ClipTravel travel ? travel.At(moment) * _scale : Vector2.Zero;
    }

    public void Play(string name) => Play(name, 0f);

    public void Play(string name, float from)
    {
        float start = Within(name, from);
        _held = null;
        Player.ClearQueue();
        Player.Play(name, Math.Max(0f, Blend));
        Player.Seek(start, true);
    }

    public void Hold(string name, float at = 0f)
    {
        float moment = Within(name, at);
        Player.ClearQueue();
        Player.Play(name, 0f);
        Player.Seek(moment, true);
        Player.Pause();
        _held = name;
    }

    public void Then(string name)
    {
        Told(name);
        Player.Queue(name);
    }

    private float Within(string name, float seconds)
    {
        float length = Told(name).Seconds;
        if (!(seconds >= 0f && seconds <= length))
        {
            throw new ArgumentOutOfRangeException(nameof(seconds), seconds, $"The clip '{name}' of {_source} is {length} s long: a moment in it lies between 0 and that.");
        }

        return seconds;
    }

    private void RequireWalk(string name, ClipDescription clip)
    {
        if (clip.Metres != 0f && !(clip.Loops && clip.Metres > 0f && float.IsFinite(clip.Metres)))
        {
            throw new InvalidDataException(string.Create(CultureInfo.InvariantCulture, $"Character: the clip '{name}' of {_source} carries the figure {clip.Metres} metres a loop, but only a clip that loops carries it forward, by more than 0."));
        }
    }

    private void RequireTravel(string name, ClipDescription clip)
    {
        if (clip.Travel is not ClipTravel travel)
        {
            return;
        }

        if (clip.Loops)
        {
            throw new InvalidDataException($"Character: the clip '{name}' of {_source} loops and has a travel; only a clip played once carries the character along a path.");
        }

        if (travel.Fault(clip.Seconds, Slack) is string fault)
        {
            throw new InvalidDataException($"Character: the clip '{name}' of {_source} has {fault}.");
        }
    }

    private ClipDescription Told(string name) =>
        _told.TryGetValue(name, out ClipDescription? clip) ? clip : throw new ArgumentException($"{_source} has no clip named '{name}'. It has: {string.Join(", ", _told.Keys)}.", nameof(name));
}
