using Godot;

namespace Evil.Engine.Characters;

internal sealed class DimensionEffect : BodyEffect
{
    private const int Dust = 70;
    private const int DotShape = 2;
    private const string Shell = "shell";

    private static readonly Vector3 Amber = new Vector3(1f, 0.62f, 0.28f);
    private static readonly Vector3 Night = new Vector3(0.0020f, 0.0015f, 0.0070f);
    private static readonly Vector3 Violet = new Vector3(0.34f, 0.26f, 1f);
    private static readonly Vector3 White = new Vector3(0.86f, 0.82f, 1f);

    public override string Name => "Dimension";

    internal override void Dress(EffectDress dress)
    {
        dress.Board("dimension-rift");
        dress.Floor("dimension-ground", 2.2f);
        dress.Paint("dimension-paint", PaintOrder.Body);
        dress.Line = new LineGlow(Violet * 1.1f, 0.9f);
        dress.Layer(Shell, Amber * 2.6f, 0.0085f, 0.10f);
        dress.Layer(Shell, Night, 0.0145f, 0.13f);
        dress.Layer(Shell, Violet * 1.7f, 0.0175f, 0.16f);
        dress.Motes(Dust).Set("shape", DotShape).Set("young", White * 1.6f).Set("old", Violet * 1.6f).Set("big", 0.011f).Set("pace", 0.16f).Set("wide", 0.95f).Set("narrow", 0.35f).Set("whirl", 3.4f);
        dress.Shine(new Color(0.42f, 0.32f, 1f), 1.6f, 3f);
    }
}
