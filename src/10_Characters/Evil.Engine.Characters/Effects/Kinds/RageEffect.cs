using Godot;

namespace Evil.Engine.Characters;

internal sealed class RageEffect : BodyEffect
{
    private const int Sparks = 90;
    private const string Flames = "flames";
    private const string Tongue = "tongue";

    private static readonly Vector3 Ink = new Vector3(0.012f, 0.0015f, 0.004f);
    private static readonly Vector3 Deep = new Vector3(0.392f, 0.003f, 0.014f);
    private static readonly Vector3 Hot = new Vector3(1f, 0.047f, 0.012f);
    private static readonly Vector3 Pale = new Vector3(1f, 0.791f, 0.552f);

    public override string Name => "Rage";

    internal override void Dress(EffectDress dress)
    {
        dress.Paint("rage-paint", PaintOrder.Body);
        dress.Line = new LineGlow(Hot * 1.2f, 0.85f);
        dress.Layer(Flames, Ink, 0.012f, 0.34f).Set(Tongue, 0.300f);
        dress.Layer(Flames, Deep, 0.006f, 0.29f).Set(Tongue, 0.255f);
        dress.Layer(Flames, Hot * 1.5f, 0.002f, 0.24f).Set(Tongue, 0.165f);
        dress.Layer(Flames, Pale * 1.6f, 0f, 0.19f).Set(Tongue, 0.080f);
        dress.Board("veil").Set("tone", Ink).Set("cover", 0.55f);
        dress.Floor("rage-ground", 2.2f);
        dress.Motes(Sparks).Set("young", new Vector3(1f, 0.36f, 0.08f) * 2.4f).Set("old", Hot * 1.3f).Set("big", 0.024f);
        dress.Shine(new Color(1f, 0.20f, 0.10f), 2.2f, 3.2f);
    }
}
