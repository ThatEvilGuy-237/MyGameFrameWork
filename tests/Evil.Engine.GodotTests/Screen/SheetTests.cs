using Evil.Engine.Mathematics;

namespace Evil.Engine.GodotTests.Screen;

internal static class SheetTests
{
    private static readonly RectF Dot = new RectF(0f, 0f, 4f, 4f);

    [Test]
    public static void OnlySeeThroughOutlinedTextGetsASheetOfItsOwn()
    {
        Godot.Node2D node = new Godot.Node2D();
        GodotCanvasTarget target = new GodotCanvasTarget(node);
        Canvas canvas = new Canvas(target);
        canvas.Begin(new Vector2(200f, 100f));
        TextStyle outlined = new TextStyle(Outline: 2f);
        canvas.DrawText("solid", Vector2.Zero, 16f, Color.White, outlined);
        canvas.DrawText("plain", Vector2.Zero, 16f, Color.White.WithAlpha(0.5f));
        Check.Equal(0, target.SheetCount, "opaque outlined text and see-through text without an outline stay on the overlay");
        canvas.DrawText("halo", Vector2.Zero, 16f, Color.White, new TextStyle(Outline: 2f, OutlineColor: Color.Black.WithAlpha(0.5f)));
        canvas.Fade(0.5f);
        canvas.DrawText("faded", Vector2.Zero, 16f, Color.White, outlined);
        canvas.FillRect(Dot, Color.Red);
        Check.Equal(2, target.TextSheetsShown, "a see-through outline and a faded outlined word each get a sheet");
        Check.Equal(3, target.SheetCount, "and what is drawn after them goes on a sheet above them");
        canvas.End();
        target.Close();
        Check.Equal(0, target.SheetCount, "freed when the overlay closes");
        node.Free();
    }

    [Test]
    public static void SheetsAreKeptForTheNextFrame()
    {
        Godot.Node2D node = new Godot.Node2D();
        GodotCanvasTarget target = new GodotCanvasTarget(node);
        Canvas canvas = new Canvas(target);
        DrawFadedWord(target, canvas);
        DrawFadedWord(target, canvas);
        Check.Equal(2, target.SheetCount, "the second frame uses the first frame's sheets again");
        target.StartFrame();
        canvas.Begin(new Vector2(200f, 100f));
        canvas.FillRect(Dot, Color.Red);
        canvas.End();
        Check.Equal(0, target.TextSheetsShown, "a frame without a faded word shows no text sheet");
        target.Close();
        node.Free();
    }

    private static void DrawFadedWord(GodotCanvasTarget target, Canvas canvas)
    {
        target.StartFrame();
        canvas.Begin(new Vector2(200f, 100f));
        canvas.Fade(0.4f);
        canvas.DrawText("faded", Vector2.Zero, 16f, Color.White, new TextStyle(Outline: 2f));
        canvas.FillRect(Dot, Color.Red);
        canvas.End();
        Check.Equal(1, target.TextSheetsShown, "one faded word, one text sheet");
    }
}
