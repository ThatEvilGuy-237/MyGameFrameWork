using Godot;

namespace Evil.Engine.Characters;

internal sealed class WardEffect : BodyEffect
{
    private const int Dust = 26;
    private const int DotShape = 2;

    private static readonly Vector3 Gold = new Vector3(1f, 0.70f, 0.26f);
    private static readonly Vector3 Cream = new Vector3(1f, 0.90f, 0.68f);

    public override string Name => "Ward";

    internal override void Dress(EffectDress dress)
    {
        dress.Line = new LineGlow(Gold, 0.45f);
        dress.Floor("ward-ground", 2f);
        dress.Hang(new BellDome().Made(), "ward-dome", EffectPlace.Floor);
        dress.Paint("ward-paint", PaintOrder.Light);
        dress.Motes(Dust).Set("shape", DotShape).Set("young", Cream * 1.6f).Set("old", Gold * 1.4f).Set("big", 0.010f).Set("pace", 0.12f).Set("wide", 0.70f).Set("narrow", 0.45f);
        dress.Shine(new Color(1f, 0.80f, 0.48f), 1.1f, 2.8f);
    }
}
