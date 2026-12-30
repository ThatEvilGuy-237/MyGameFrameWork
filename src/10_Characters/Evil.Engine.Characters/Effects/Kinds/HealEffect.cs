using Godot;

namespace Evil.Engine.Characters;

internal sealed class HealEffect : BodyEffect
{
    private const int Crosses = 46;
    private const int CrossShape = 1;

    private static readonly Vector3 Mint = new Vector3(0.17f, 1f, 0.45f);
    private static readonly Vector3 Gold = new Vector3(1f, 0.89f, 0.40f);

    public override string Name => "Heal";

    internal override void Dress(EffectDress dress)
    {
        dress.Paint("heal-paint", PaintOrder.Light);
        dress.Line = new LineGlow(Mint * 0.9f, 0.55f);
        dress.Hull("halo").Set("tone", Mint * 0.16f).Set("swell", 0.016f);
        dress.Hull("halo").Set("tone", Mint * 0.06f).Set("swell", 0.048f);
        dress.Hang(new HelixRibbon().Made(), "heal-helix", EffectPlace.Floor);
        dress.Floor("heal-ground", 2.2f);
        dress.Motes(Crosses).Set("shape", CrossShape).Set("young", Mint * 2.2f).Set("old", Gold * 1.8f).Set("big", 0.036f).Set("pace", 0.26f).Set("wide", 0.62f);
        dress.Shine(new Color(0.45f, 1f, 0.62f), 1.5f, 3.2f);
    }
}
