using Godot;

namespace Evil.Engine.Audio;

internal sealed class LoopLane
{
    private readonly Node _root;
    private readonly AudioGroup _group;
    private readonly List<MusicTrack> _tracks = [];

    public LoopLane(Node root, AudioGroup group)
    {
        _root = root;
        _group = group;
    }

    public Sound? Now { get; private set; }

    public IReadOnlyList<MusicTrack> Tracks => _tracks;

    public void Play(Sound sound, float volume, float fadeSeconds)
    {
        ArgumentNullException.ThrowIfNull(sound);
        if (ReferenceEquals(Now, sound))
        {
            return;
        }

        foreach (MusicTrack old in _tracks)
        {
            old.FadeTo(0f, fadeSeconds, stopAtEnd: true);
        }

        MusicTrack track = new MusicTrack(sound, AudioMixer.BusName(_group), fadeSeconds > 0f ? 0f : volume);
        _root.AddChild(track.Player);
        track.FadeTo(volume, fadeSeconds, stopAtEnd: false);
        track.Player.Play();
        _tracks.Add(track);
        Now = sound;
    }

    public void Stop(float fadeSeconds)
    {
        foreach (MusicTrack track in _tracks)
        {
            track.FadeTo(0f, fadeSeconds, stopAtEnd: true);
        }

        Now = null;
    }

    public void Clear()
    {
        foreach (MusicTrack track in _tracks)
        {
            track.Release();
        }

        _tracks.Clear();
        Now = null;
    }

    public void Update(float seconds)
    {
        for (int i = _tracks.Count - 1; i >= 0; i--)
        {
            _tracks[i].Advance(seconds);
            if (_tracks[i].IsGone)
            {
                _tracks.RemoveAt(i);
            }
        }
    }
}
