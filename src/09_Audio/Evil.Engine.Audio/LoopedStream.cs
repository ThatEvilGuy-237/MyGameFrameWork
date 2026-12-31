using Godot;

namespace Evil.Engine.Audio;

internal static class LoopedStream
{
    public static AudioStream CopyOf(AudioStream stream)
    {
        AudioStream copy = (AudioStream)stream.Duplicate();
        switch (copy)
        {
            case AudioStreamOggVorbis ogg:
                ogg.Loop = true;
                break;
            case AudioStreamWav wav:
                wav.LoopMode = AudioStreamWav.LoopModeEnum.Forward;
                wav.LoopBegin = 0;
                wav.LoopEnd = (int)Math.Round(wav.GetLength() * wav.MixRate);
                break;
        }

        return copy;
    }
}
