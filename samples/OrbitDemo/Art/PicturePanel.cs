namespace OrbitDemo;

internal sealed class PicturePanel() : ArtPanel("PICTURES", new RectF(24f, 58f, 400f, 300f))
{
    protected override void DrawInside(Canvas canvas, ArtKit kit)
    {
        canvas.DrawTexture(kit.Emblem, new RectF(36f, 96f, 160f, 160f));
        Caption(canvas, "whole, 160 px", 76f, 262f);
        canvas.DrawTexture(kit.Emblem, new RectF(64f, 40f, 128f, 128f), new RectF(212f, 96f, 96f, 96f));
        Caption(canvas, "a part", 240f, 196f);
        canvas.DrawTexture(kit.Emblem, new RectF(318f, 96f, 96f, 96f), Color.FromHex("#7FB8FF"), 0.85f);
        Caption(canvas, "tinted", 346f, 196f);
        canvas.DrawTexture(kit.Emblem, new RectF(212f, 236f, 48f, 48f));
        canvas.DrawTexture(kit.Emblem, new RectF(272f, 248f, 24f, 24f));
        canvas.DrawTexture(kit.Emblem, new RectF(308f, 254f, 12f, 12f));
        Caption(canvas, "256 px shown at 48, 24 and 12", 212f, 292f);
        Caption(canvas, "(smaller copies: mipmaps)", 212f, 310f);
    }
}
