using Evil.Engine.Mathematics;

namespace Evil.Engine.GodotTests.Screen;

internal sealed class RecordingTarget : ICanvasTarget
{
    private readonly List<string> _steps = [];

    public List<DrawnText> Texts { get; } = new List<DrawnText>();

    public List<DrawnShape> Shapes { get; } = new List<DrawnShape>();

    public List<DrawnPicture> Pictures { get; } = new List<DrawnPicture>();

    public List<DrawnFrame> Frames { get; } = new List<DrawnFrame>();

    public List<Color> Colors { get; } = new List<Color>();

    public float PixelScale { get; set; } = 1f;

    public DrawnText OnlyText
    {
        get
        {
            Check.Equal(1, Texts.Count, "one text drawn");
            return Texts[0];
        }
    }

    public string Script => string.Join(" | ", _steps);

    public Canvas OpenCanvas()
    {
        Canvas canvas = new Canvas(this);
        canvas.Begin(new Vector2(800f, 600f));
        return canvas;
    }

    public void SetTransform(Matrix3x2 matrix) => _steps.Add($"transform {matrix.M31:0},{matrix.M32:0}");

    public void Rect(RectF rect, Color color, bool filled, float thickness) => Record("rect", color);

    public void Line(Vector2 from, Vector2 to, Color color, float thickness) => Record("line", color);

    public void Lines(IReadOnlyList<Vector2> points, Color color, float thickness) => Record($"lines {points.Count}", color);

    public void Dashes(Vector2 from, Vector2 to, Color color, float thickness, float dash) => Record($"dashes {dash:0}", color);

    public void Circle(Vector2 center, float radius, Color color) => Record("circle", color);

    public void Polygon(ReadOnlySpan<Vector2> points, Color color) => Record("polygon", color);

    public void SoftShape(SoftEdge shape, Color color)
    {
        Record($"soft {shape.Count}", color);
        Shapes.Add(new DrawnShape(shape, color));
    }

    public void Texture(Texture texture, RectF source, RectF target, Color tint)
    {
        Record("texture", tint);
        Pictures.Add(new DrawnPicture(texture, source, target, tint));
    }

    public void Frame(Texture texture, FrameBorders borders, RectF target, FrameFill edges, FrameFill middle, Color tint)
    {
        Record("frame", tint);
        Frames.Add(new DrawnFrame(texture, borders, target, edges, middle, tint));
    }

    public void Text(string text, Vector2 baseline, int size, Color color, TextAlign align, float width, TextLook look)
    {
        Record("text", color);
        Texts.Add(new DrawnText(baseline, size, width, align, color, look));
    }

    public void Paragraph(string text, Vector2 baseline, int size, Color color, float width, TextLook look)
    {
        Record("paragraph", color);
        Texts.Add(new DrawnText(baseline, size, width, TextAlign.Left, color, look));
    }

    public Vector2 Measure(string text, int size, Font? font, TextStyle style) => new Vector2(text.Length * 10f + Math.Max(0, text.Length - 1) * style.Spacing, 20f);

    public Vector2 MeasureParagraph(string text, int size, float width, Font? font, TextStyle style) => new Vector2(width, 60f);

    public float Ascent(int size, Font? font) => 15f;

    private void Record(string step, Color color)
    {
        _steps.Add(step);
        Colors.Add(color);
    }
}
