using Evil.Engine.Mathematics;

namespace Evil.Engine.GodotTests.Screen;

internal static class FrameCutTests
{
    [Test]
    public static void AStretchedFrameIsNinePiecesWithCornersAtTheirOwnSize()
    {
        FrameCut cut = new FrameCut(96f, 96f, new FrameBorders(24f), new RectF(10f, 20f, 220f, 150f), FrameFill.Stretch, FrameFill.Stretch);
        Check.Equal(9, cut.Pieces.Count, "four corners, four edges, a middle");
        Check.Equal(new FramePiece(new RectF(0f, 0f, 24f, 24f), new RectF(10f, 20f, 24f, 24f)), cut.Pieces[0], "top left corner, as drawn");
        Check.Equal(new FramePiece(new RectF(72f, 72f, 24f, 24f), new RectF(206f, 146f, 24f, 24f)), cut.Pieces[8], "bottom right corner, as drawn");
        Check.Equal(new FramePiece(new RectF(24f, 0f, 48f, 24f), new RectF(34f, 20f, 172f, 24f)), cut.Pieces[1], "the top edge stretched across");
        Check.Equal(new FramePiece(new RectF(24f, 24f, 48f, 48f), new RectF(34f, 44f, 172f, 102f)), cut.Pieces[4], "the middle stretched both ways");
    }

    [Test]
    public static void RepeatedPartsAreWholeCopiesAndACutLastOne()
    {
        FrameCut cut = new FrameCut(96f, 96f, new FrameBorders(24f), new RectF(0f, 0f, 168f, 96f), FrameFill.Repeat, FrameFill.Stretch);
        List<FramePiece> top = TopRow(cut);
        Check.Equal(5, top.Count, "two corners and three copies of the edge");
        Check.Equal(new RectF(24f, 0f, 48f, 24f), top[1].Source, "a whole copy");
        Check.Equal(new RectF(72f, 0f, 48f, 24f), top[2].Target, "the next copy beside it");
        Check.Equal(new RectF(24f, 0f, 24f, 24f), top[3].Source, "the last copy cut to what is left");
        Check.Equal(new RectF(120f, 0f, 24f, 24f), top[3].Target, "ending at the corner");
    }

    [Test]
    public static void RepeatingWholeFitsAWholeNumberOfCopies()
    {
        FrameCut cut = new FrameCut(96f, 96f, new FrameBorders(24f), new RectF(0f, 0f, 168f, 168f), FrameFill.RepeatWhole, FrameFill.RepeatWhole);
        List<FramePiece> top = TopRow(cut);
        Check.Equal(5, top.Count, "120 pixels hold 2.5 copies, so three a little narrower");
        Check.Near(40f, top[1].Target.Width, "each copy 40 wide");
        Check.Equal(new RectF(24f, 0f, 48f, 24f), top[2].Source, "each one the whole edge");
        Check.Equal(4 + 4 * 3 + 9, cut.Pieces.Count, "corners, three copies on each edge, three by three in the middle");
    }

    [Test]
    public static void MirroredPartsTurnEverySecondCopyOver()
    {
        FrameCut cut = new FrameCut(96f, 96f, new FrameBorders(24f), new RectF(0f, 0f, 168f, 96f), FrameFill.Mirror, FrameFill.Stretch);
        List<FramePiece> top = TopRow(cut);
        Check.Equal(5, top.Count, "two corners and three copies of the edge, as with Repeat");
        Check.Equal(new FramePiece(new RectF(24f, 0f, 48f, 24f), new RectF(24f, 0f, 48f, 24f)), top[1], "the first copy as drawn");
        Check.Equal(new FramePiece(new RectF(24f, 0f, 48f, 24f), new RectF(72f, 0f, 48f, 24f), true), top[2], "the second turned over, so its left side matches the first copy's right");
        Check.Equal(new FramePiece(new RectF(24f, 0f, 24f, 24f), new RectF(120f, 0f, 24f, 24f)), top[3], "the third as drawn again, cut to what is left");
        FrameCut tall = new FrameCut(96f, 96f, new FrameBorders(24f), new RectF(0f, 0f, 96f, 136f), FrameFill.Mirror, FrameFill.Stretch);
        Check.Equal(new FramePiece(new RectF(0f, 32f, 24f, 40f), new RectF(0f, 72f, 24f, 40f), false, true), tall.Pieces[4], "a turned copy cut short keeps the end it shares with the copy before");
    }

    [Test]
    public static void AFrameSmallerThanItsBordersSquashesThem()
    {
        FrameCut cut = new FrameCut(96f, 96f, new FrameBorders(24f), new RectF(0f, 0f, 30f, 30f), FrameFill.Stretch, FrameFill.Stretch);
        Check.Equal(4, cut.Pieces.Count, "only the corners are left");
        Check.Equal(new RectF(15f, 15f, 15f, 15f), cut.Pieces[3].Target, "each corner half the frame");
    }

    private static List<FramePiece> TopRow(FrameCut cut)
    {
        List<FramePiece> top = new List<FramePiece>();
        foreach (FramePiece piece in cut.Pieces)
        {
            if (piece.Target.Y == 0f && piece.Target.Height == 24f)
            {
                top.Add(piece);
            }
        }

        return top;
    }

    [Test]
    public static void ATinyRepeatedPartIsRefused()
    {
        void OnePixelMiddle() => _ = new FrameCut(48f, 48f, new FrameBorders(23.5f), new RectF(0f, 0f, 2000f, 2000f), FrameFill.Stretch, FrameFill.Repeat);
        Check.Throws<InvalidOperationException>(OnePixelMiddle, "Canvas.DrawFrame: this frame needs");
        FrameCut fine = new FrameCut(48f, 48f, new FrameBorders(16f), new RectF(0f, 0f, 1920f, 1080f), FrameFill.Repeat, FrameFill.Repeat);
        Check.True(fine.Pieces.Count <= FrameCut.MostPieces, $"a full-screen frame of 16 px parts fits, {fine.Pieces.Count} pieces");
    }
}
