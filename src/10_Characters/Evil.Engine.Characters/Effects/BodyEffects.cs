namespace Evil.Engine.Characters;

public sealed class BodyEffects
{
    private readonly Dictionary<BodyEffect, EffectDress> _worn = new Dictionary<BodyEffect, EffectDress>();
    private readonly EffectBody _body;

    internal BodyEffects(EffectBody body) => _body = body;

    public IReadOnlyList<BodyEffect> Shown => [.. _worn.Keys];

    public float this[BodyEffect effect]
    {
        get
        {
            ArgumentNullException.ThrowIfNull(effect);
            return _worn.TryGetValue(effect, out EffectDress? dress) ? dress.Force : 0f;
        }

        set
        {
            ArgumentNullException.ThrowIfNull(effect);
            if (!float.IsFinite(value) || value < 0f || value > 1f)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, $"Effects[{effect.Name}] goes from 0, not there, to 1, all of it.");
            }

            if (value > 0f)
            {
                Worn(effect).Force = value;
            }
            else
            {
                TakeOff(effect);
            }
        }
    }

    public void Clear()
    {
        foreach (BodyEffect effect in Shown)
        {
            TakeOff(effect);
        }
    }

    private EffectDress Worn(BodyEffect effect)
    {
        if (!_worn.TryGetValue(effect, out EffectDress? dress))
        {
            dress = new EffectDress(_body);
            effect.Dress(dress);
            dress.PutOn();
            _worn[effect] = dress;
        }

        return dress;
    }

    private void TakeOff(BodyEffect effect)
    {
        if (_worn.Remove(effect, out EffectDress? dress))
        {
            dress.TakeOff();
        }
    }
}
