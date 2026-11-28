namespace OrbitDemo;

internal sealed class FadePanel() : ArtPanel("FADING A GROUP", new RectF(876f, 542f, 380f, 166f))
{
    private static readonly float[] Opacities = [1f, 0.6f, 0.3f];

    protected override void DrawInside(Canvas canvas, ArtKit kit)
    {
        float x = 892f;
        foreach (float opacity in Opacities)
        {
            DrawCard(canvas, kit, x, opacity);
            x += 120f;
        }

        Caption(canvas, "one card, Fade 1, 0.6 and 0.3", 892f, 682f);
    }

    private static void DrawCard(Canvas canvas, ArtKit kit, float x, float opacity)
    {
        using TransformScope card = canvas.Group();
        canvas.Fade(opacity);
        canvas.DrawFrame(kit.Frame, new FrameBorders(24f), new RectF(x, 574f, 104f, 100f));
        canvas.DrawTexture(kit.Emblem, new RectF(x + 28f, 588f, 48f, 48f));
        canvas.DrawText(opacity.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture), new RectF(x, 640f, 104f, 24f), 15f, Color.White, TextAlign.Center);
    }
}
