namespace Evil.Engine.GodotTests.Screen;

internal static class LineTests
{
    [Test]
    public static void ALineGoesThroughEveryPoint()
    {
        RecordingTarget target = new RecordingTarget();
        Canvas canvas = target.OpenCanvas();
        canvas.DrawLine([new Vector2(0f, 0f), new Vector2(10f, 5f), new Vector2(20f, 0f), new Vector2(30f, 5f)], Color.White, 2f);
        canvas.DrawLine([new Vector2(0f, 0f)], Color.White, 2f);
        canvas.DrawLine([new Vector2(0f, 0f), new Vector2(5f, 5f)], Color.White, 0f);
        Check.Equal("transform 0,0 | lines 4", target.Script, "one line through four points; one point or no thickness draws nothing");
    }

    [Test]
    public static void ADashedLineHasDashesOfTheLengthAsked()
    {
        RecordingTarget target = new RecordingTarget();
        Canvas canvas = target.OpenCanvas();
        canvas.DrawDashedLine(new Vector2(0f, 0f), new Vector2(100f, 0f), Color.White, 2f, 6f);
        canvas.DrawDashedLine(new Vector2(0f, 0f), new Vector2(100f, 0f), Color.White);
        Check.Equal("transform 0,0 | dashes 6 | dashes 4", target.Script, "6 pixel dashes, then the 4 pixel default");
        void NoDash() => canvas.DrawDashedLine(new Vector2(0f, 0f), new Vector2(100f, 0f), Color.White, 2f, 0f);
        Check.Throws<ArgumentOutOfRangeException>(NoDash, "the length of one dash in pixels, above 0");
    }

    [Test]
    public static void TooManyDashesAreRefused()
    {
        RecordingTarget target = new RecordingTarget();
        Canvas canvas = target.OpenCanvas();
        canvas.DrawDashedLine(new Vector2(0f, 0f), new Vector2(2000f, 0f), Color.White, 1f, 0.6f);
        Check.Equal("transform 0,0 | dashes 1", target.Script, "3334 dashes and gaps of 0.6 px still draw");
        void Dust() => canvas.DrawDashedLine(new Vector2(0f, 0f), new Vector2(2000f, 0f), Color.White, 1f, 0.001f);
        Check.Throws<ArgumentOutOfRangeException>(Dust, "Canvas.DrawDashedLine: dashes of 0.001 over 2000 pixels make 2000000 dashes and gaps");
    }
}
