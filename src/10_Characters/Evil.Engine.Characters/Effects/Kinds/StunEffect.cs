using Godot;

namespace Evil.Engine.Characters;

internal sealed class StunEffect : BodyEffect
{
    private const int Stars = 5;

    private static readonly Vector3 Cyan = new Vector3(0.03f, 0.80f, 1f);
    private static readonly Vector3 Magenta = new Vector3(1f, 0.05f, 0.57f);
    private static readonly Vector3 Blue = new Vector3(0.10f, 0.32f, 1f);

    public override string Name => "Stun";

    internal override void Dress(EffectDress dress)
    {
        dress.Paint("stun-paint", PaintOrder.Dazed);
        dress.Line = new LineGlow(Blue, 0.35f);
        dress.Hull("stun-leap");
        dress.Hull("stun-echo").Set("tone", Cyan).Set("turn", 0f);
        dress.Hull("stun-echo", "SECOND").Set("tone", Magenta).Set("turn", 0.5f);
        dress.Hang(new MoteSwarm(Stars).Made(), "stun-stars", EffectPlace.Crown);
        dress.Hang(Ring(), "stun-ring", EffectPlace.Crown);
        dress.Floor("stun-ground", 2.2f);
        dress.Shine(new Color(0.40f, 0.62f, 1f), 1.1f, 2.6f);
    }

    private static PlaneMesh Ring()
    {
        PlaneMesh ring = new PlaneMesh();
        ring.Size = new Vector2(0.6f, 0.6f);
        ring.CenterOffset = new Vector3(0f, 0.075f, 0f);
        return ring;
    }
}
