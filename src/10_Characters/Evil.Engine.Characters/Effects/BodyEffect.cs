namespace Evil.Engine.Characters;

public abstract class BodyEffect
{
    private protected BodyEffect()
    {
    }

    public static BodyEffect Rage { get; } = new RageEffect();

    public static BodyEffect Dimension { get; } = new DimensionEffect();

    public static BodyEffect Stun { get; } = new StunEffect();

    public static BodyEffect Heal { get; } = new HealEffect();

    public static BodyEffect Broken { get; } = new BrokenEffect();

    public static BodyEffect Demon { get; } = new DemonEffect();

    public static BodyEffect Ward { get; } = new WardEffect();

    public static IReadOnlyList<BodyEffect> All { get; } = [Rage, Dimension, Stun, Heal, Broken, Demon, Ward];

    public abstract string Name { get; }

    public override string ToString() => Name;

    internal abstract void Dress(EffectDress dress);
}
