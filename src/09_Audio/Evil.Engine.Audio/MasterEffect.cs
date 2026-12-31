using Godot;

namespace Evil.Engine.Audio;

internal sealed class MasterEffect
{
    private const int Master = 0;

    private readonly AudioEffect _effect;

    public MasterEffect(AudioEffect effect)
    {
        _effect = effect;
        AudioServer.AddBusEffect(Master, effect);
    }

    public void Remove()
    {
        for (int i = AudioServer.GetBusEffectCount(Master) - 1; i >= 0; i--)
        {
            if (ReferenceEquals(AudioServer.GetBusEffect(Master, i), _effect))
            {
                AudioServer.RemoveBusEffect(Master, i);
            }
        }

        _effect.Dispose();
    }
}
