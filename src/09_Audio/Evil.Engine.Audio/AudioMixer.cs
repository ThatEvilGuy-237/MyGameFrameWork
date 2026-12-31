using Evil.Engine.World;
using Godot;

namespace Evil.Engine.Audio;

public sealed class AudioMixer
{
    private const float Silent = 0.0001f;
    private const float LoudestDecibels = -0.5f;
    private const float LimiterLetsGoSeconds = 0.12f;

    private readonly Node _root;
    private readonly LoopLane _music;
    private readonly LoopLane _ambience;
    private readonly MasterEffect _limiter;
    private AudioEffectRecord? _recorder;
    private MasterEffect? _recording;

    internal AudioMixer(Node root)
    {
        _root = root;
        foreach (AudioGroup group in Enum.GetValues<AudioGroup>())
        {
            EnsureBus(group);
        }

        _music = new LoopLane(root, AudioGroup.Music);
        _ambience = new LoopLane(root, AudioGroup.Ambience);
        AudioEffectHardLimiter limiter = new AudioEffectHardLimiter();
        limiter.CeilingDb = LoudestDecibels;
        limiter.Release = LimiterLetsGoSeconds;
        _limiter = new MasterEffect(limiter);
    }

    public Sound? Music => _music.Now;

    public Sound? Ambience => _ambience.Now;

    public bool IsRecording => _recorder is not null && _recorder.IsRecordingActive();

    public float MasterVolume
    {
        get => Linear(0);
        set => SetBusVolume(0, value);
    }

    internal IReadOnlyList<MusicTrack> Tracks => _music.Tracks;

    internal IReadOnlyList<MusicTrack> AmbienceTracks => _ambience.Tracks;

    public float GetVolume(AudioGroup group) => Linear(BusIndex(group));

    public void SetVolume(AudioGroup group, float volume) => SetBusVolume(BusIndex(group), volume);

    public bool IsMuted(AudioGroup group) => AudioServer.IsBusMute(BusIndex(group));

    public void Mute(AudioGroup group, bool muted) => AudioServer.SetBusMute(BusIndex(group), muted);

    public SoundPlayback Play(Sound sound, AudioGroup group = AudioGroup.Effects, float volume = 1f, float pitch = 1f)
    {
        ArgumentNullException.ThrowIfNull(sound);
        AudioStreamPlayer player = new AudioStreamPlayer();
        player.Stream = sound.Native;
        player.Bus = BusName(group);
        player.VolumeDb = Decibels(volume);
        player.PitchScale = Math.Max(0.01f, pitch);
        player.Finished += player.QueueFree;
        _root.AddChild(player);
        player.Play();
        return new SoundPlayback(player, sound, group);
    }

    public SoundPlayback PlayAt(Sound sound, WorldObject source, AudioGroup group = AudioGroup.Effects, float volume = 1f)
    {
        ArgumentNullException.ThrowIfNull(sound);
        ArgumentNullException.ThrowIfNull(source);
        source.RequireAlive();
        if (!source.Node.IsInsideTree())
        {
            throw new InvalidOperationException($"AudioMixer.PlayAt needs '{source.Name}' in a scene's world: World.Add it first, or use Play for a sound that comes from nowhere in particular.");
        }

        AudioStreamPlayer3D player = new AudioStreamPlayer3D();
        player.Stream = sound.Native;
        player.Bus = BusName(group);
        player.VolumeDb = Decibels(volume);
        player.Finished += player.QueueFree;
        source.Node.AddChild(player);
        player.Play();
        return new SoundPlayback(player, sound, group);
    }

    public void PlayMusic(Sound sound, float fadeSeconds = 1f) => _music.Play(sound, 1f, fadeSeconds);

    public void StopMusic(float fadeSeconds = 1f) => _music.Stop(fadeSeconds);

    public void PlayAmbience(Sound sound, float fadeSeconds = 1f, float volume = 1f) => _ambience.Play(sound, volume, fadeSeconds);

    public void StopAmbience(float fadeSeconds = 1f) => _ambience.Stop(fadeSeconds);

    public void StartRecording()
    {
        if (_recorder is null)
        {
            _recorder = new AudioEffectRecord();
            _recording = new MasterEffect(_recorder);
        }

        _recorder.SetRecordingActive(true);
    }

    public void SaveRecording(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        if (_recorder is null || !_recorder.IsRecordingActive())
        {
            throw new InvalidOperationException("AudioMixer.SaveRecording needs StartRecording first.");
        }

        AudioStreamWav? recording = _recorder.GetRecording();
        _recorder.SetRecordingActive(false);
        if (recording is null)
        {
            throw new InvalidOperationException("AudioMixer.SaveRecording: nothing was recorded.");
        }

        string? folder = System.IO.Path.GetDirectoryName(System.IO.Path.GetFullPath(path));
        if (!string.IsNullOrEmpty(folder))
        {
            Directory.CreateDirectory(folder);
        }

        Error error = recording.SaveToWav(path);
        recording.Dispose();
        if (error != Error.Ok)
        {
            throw new IOException($"Could not save the recording to '{path}': {error}.");
        }
    }

    public void StopAll()
    {
        _music.Clear();
        _ambience.Clear();
        foreach (Node child in _root.GetChildren())
        {
            if (child is AudioStreamPlayer player)
            {
                player.Stop();
                player.QueueFree();
            }
        }
    }

    internal void Close()
    {
        StopAll();
        _limiter.Remove();
        _recorder?.SetRecordingActive(false);
        _recording?.Remove();
        _recorder = null;
        _recording = null;
    }

    internal void Update(float seconds)
    {
        _music.Update(seconds);
        _ambience.Update(seconds);
    }

    internal static float Decibels(float volume) => Mathf.LinearToDb(Math.Max(volume, Silent));

    internal static string BusName(AudioGroup group) => group.ToString();

    private static int BusIndex(AudioGroup group) => AudioServer.GetBusIndex(BusName(group));

    private static void EnsureBus(AudioGroup group)
    {
        string name = BusName(group);
        if (AudioServer.GetBusIndex(name) >= 0)
        {
            return;
        }

        AudioServer.AddBus();
        int index = AudioServer.BusCount - 1;
        AudioServer.SetBusName(index, name);
        AudioServer.SetBusSend(index, "Master");
    }

    private static float Linear(int bus) => Mathf.DbToLinear(AudioServer.GetBusVolumeDb(bus));

    private static void SetBusVolume(int bus, float volume) => AudioServer.SetBusVolumeDb(bus, Decibels(Math.Clamp(volume, 0f, 4f)));
}
