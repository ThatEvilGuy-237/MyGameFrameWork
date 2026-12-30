using Godot;

namespace Evil.Engine.Characters;

internal sealed class BrokenEffect : BodyEffect
{
    private const int Embers = 60;
    private const int DotShape = 2;

    private static readonly Vector3 Orange = new Vector3(1f, 0.26f, 0.05f);
    private static readonly Vector3 Pale = new Vector3(1f, 0.66f, 0.26f);

    public override string Name => "Broken";

    internal override void Dress(EffectDress dress)
    {
        Told(dress, dress.Paint("broken-paint", PaintOrder.Cracks));
        Told(dress, dress.Hull("broken-chips"));
        dress.Board("rays").Set("tone", Orange * 0.9f);
        dress.Motes(Embers).Set("shape", DotShape).Set("young", Pale * 2.6f).Set("old", Orange * 1.2f).Set("big", 0.008f).Set("pace", 0.22f).Set("high", 2f);
        dress.Shine(new Color(1f, 0.50f, 0.20f), 1.3f, 2.6f);
    }

    private static void Told(EffectDress dress, EffectSkin skin)
    {
        EffectFace face = dress.Face;
        skin.Set("wound", face.Wound).Set("face", face.Middle - (face.Upward * 0.030f)).Set("eye_one", face.OneEye).Set("eye_two", face.OtherEye);
    }
}
