namespace OrbitDemo;

internal sealed class FramePanel() : ArtPanel("A FRAME THAT STRETCHES", new RectF(436f, 58f, 820f, 300f))
{
    private static readonly FrameBorders Borders = new FrameBorders(24f);

    protected override void DrawInside(Canvas canvas, ArtKit kit)
    {
        canvas.DrawFrame(kit.Frame, Borders, new RectF(450f, 96f, 120f, 96f));
        canvas.DrawFrame(kit.Frame, Borders, new RectF(586f, 96f, 220f, 150f));
        canvas.DrawFrame(kit.Frame, Borders, new RectF(822f, 96f, 420f, 88f));
        Caption(canvas, "one 96 px picture with 24 px borders,", 450f, 256f);
        Caption(canvas, "stretched to 120x96, 220x150 and 420x88:", 450f, 274f);
        Caption(canvas, "the corners keep their size", 450f, 292f);
        canvas.DrawFrame(kit.Frame, Borders, new RectF(822f, 192f, 206f, 96f), FrameFill.RepeatWhole, FrameFill.Repeat);
        Caption(canvas, "edges whole, middle repeated", 822f, 296f);
        canvas.DrawFrame(kit.Frame, Borders, new RectF(1036f, 192f, 206f, 96f), FrameFill.Mirror, FrameFill.Mirror);
        Caption(canvas, "mirrored: every second turned", 1036f, 296f);
    }
}
