using System.Numerics;
using Evil.Engine.Core;
using Evil.Engine.Mathematics;
using Evil.Engine.World;

namespace Evil.Engine.Screen;

public sealed class Canvas : IGroupStack
{
    private const int MostDashes = 4096;

    private readonly ICanvasTarget _target;
    private readonly TransformStack _transforms = new TransformStack();
    private readonly Stack<float> _savedOpacity = new Stack<float>();
    private Matrix3x2 _sent = Matrix3x2.Identity;
    private float _pixelScale = 1f;
    private bool _drawing;

    internal Canvas(ICanvasTarget target) => _target = target;

    public Vector2 Size { get; private set; }

    public RectF Bounds => new RectF(0f, 0f, Size.X, Size.Y);

    public int Depth => _transforms.Depth;

    public Matrix3x2 Transform => _transforms.Current;

    public Font? Font { get; set; }

    public bool SmoothEdges { get; set; } = true;

    public float Opacity { get; private set; } = 1f;

    public void Push()
    {
        _transforms.Push();
        _savedOpacity.Push(Opacity);
    }

    public void Pop()
    {
        _transforms.Pop();
        Opacity = _savedOpacity.Pop();
    }

    public TransformScope Group()
    {
        Push();
        return new TransformScope(this);
    }

    public void Translate(float x, float y) => _transforms.Translate(x, y);

    public void Translate(Vector2 offset) => _transforms.Translate(offset);

    public void Rotate(float degrees) => _transforms.Rotate(degrees);

    public void Scale(float factor) => _transforms.Scale(factor);

    public void Scale(float x, float y) => _transforms.Scale(x, y);

    public void Apply(Transform2D transform) => _transforms.Apply(transform);

    public void Fade(float opacity) => Opacity *= Share(opacity, "Canvas.Fade's opacity");

    public Vector2 ToWorld(Vector2 local) => _transforms.ToWorld(local);

    public Vector2 ToLocal(Vector2 screen) => _transforms.ToLocal(screen);

    public void FillRect(RectF rect, Color color) => Ready().Rect(rect, Faded(color), true, 0f);

    public void DrawRect(RectF rect, Color color, float thickness = 1f)
    {
        if (thickness > 0f)
        {
            Ready().Rect(rect, Faded(color), false, thickness);
        }
    }

    public void DrawLine(Vector2 from, Vector2 to, Color color, float thickness = 1f)
    {
        if (thickness > 0f)
        {
            Ready().Line(from, to, Faded(color), thickness);
        }
    }

    public void DrawLine(IReadOnlyList<Vector2> points, Color color, float thickness = 1f)
    {
        ArgumentNullException.ThrowIfNull(points);
        if (thickness > 0f && points.Count >= 2)
        {
            Ready().Lines(points, Faded(color), thickness);
        }
    }

    public void DrawDashedLine(Vector2 from, Vector2 to, Color color, float thickness = 1f, float dash = 4f)
    {
        if (!(dash > 0f && float.IsFinite(dash)))
        {
            throw new ArgumentOutOfRangeException(nameof(dash), dash, "Canvas.DrawDashedLine's dash is the length of one dash in pixels, above 0; the gaps are as long.");
        }

        float dashes = Vector2.Distance(from, to) / dash;
        if (dashes > MostDashes)
        {
            throw new ArgumentOutOfRangeException(nameof(dash), dash, $"Canvas.DrawDashedLine: dashes of {dash} over {Vector2.Distance(from, to)} pixels make {MathF.Ceiling(dashes)} dashes and gaps; one call draws at most {MostDashes}. Use longer dashes.");
        }

        if (thickness > 0f)
        {
            Ready().Dashes(from, to, Faded(color), thickness, dash);
        }
    }

    public void FillCircle(Vector2 center, float radius, Color color)
    {
        if (radius <= 0f)
        {
            return;
        }

        ICanvasTarget target = Ready();
        if (SmoothEdges)
        {
            Matrix3x2 toScreen = ToScreen();
            target.SoftShape(SoftEdge.Circle(center, radius, SoftEdge.SidesFor(radius * SoftEdge.LongestStretch(toScreen)), toScreen), Faded(color));
        }
        else
        {
            target.Circle(center, radius, Faded(color));
        }
    }

    public void FillTriangle(Vector2 a, Vector2 b, Vector2 c, Color color)
    {
        ICanvasTarget target = Ready();
        if (SmoothEdges)
        {
            target.SoftShape(SoftEdge.Triangle(a, b, c, ToScreen()), Faded(color));
        }
        else
        {
            target.Polygon([a, b, c], Faded(color));
        }
    }

    public void FillPolygon(Polygon polygon, Color color)
    {
        ArgumentNullException.ThrowIfNull(polygon);
        if (polygon.Count < 3)
        {
            return;
        }

        ICanvasTarget target = Ready();
        if (SmoothEdges)
        {
            target.SoftShape(new SoftEdge(polygon.Corners, polygon.Triangles, ToScreen()), Faded(color));
        }
        else
        {
            target.Polygon(polygon.Corners, Faded(color));
        }
    }

    public void DrawTexture(Texture texture, RectF target, Color? tint = null, float opacity = 1f)
    {
        ArgumentNullException.ThrowIfNull(texture);
        DrawTexture(texture, new RectF(0f, 0f, texture.Width, texture.Height), target, tint, opacity);
    }

    public void DrawTexture(Texture texture, RectF source, RectF target, Color? tint = null, float opacity = 1f)
    {
        ArgumentNullException.ThrowIfNull(texture);
        Color look = Tinted(tint, opacity, "Canvas.DrawTexture's opacity");
        Ready().Texture(texture, source, target, look);
    }

    public void DrawFrame(Texture texture, FrameBorders borders, RectF target, FrameFill edges = FrameFill.Stretch, FrameFill middle = FrameFill.Stretch, Color? tint = null, float opacity = 1f)
    {
        ArgumentNullException.ThrowIfNull(texture);
        FrameBorders checkedBorders = borders.Checked(texture, "Canvas.DrawFrame");
        Color look = Tinted(tint, opacity, "Canvas.DrawFrame's opacity");
        Ready().Frame(texture, checkedBorders, target, edges, middle, look);
    }

    public void DrawText(string text, Vector2 topLeft, float size, Color color) => DrawText(text, topLeft, size, color, default(TextStyle));

    public void DrawText(string text, Vector2 topLeft, float size, Color color, TextStyle style)
    {
        ICanvasTarget target = Ready();
        int pixels = Pixels(size);
        target.Text(text, topLeft + new Vector2(0f, target.Ascent(pixels, Font)), pixels, Faded(color), TextAlign.Left, -1f, Look(style, "Canvas.DrawText"));
    }

    public void DrawText(string text, RectF box, float size, Color color, TextAlign align) => DrawText(text, box, size, color, align, default(TextStyle));

    public void DrawText(string text, RectF box, float size, Color color, TextAlign align, TextStyle style)
    {
        ICanvasTarget target = Ready();
        int pixels = Pixels(size);
        float height = target.Measure(text, pixels, Font, style).Y;
        float top = box.Y + (box.Height - height) / 2f;
        target.Text(text, new Vector2(box.X, top + target.Ascent(pixels, Font)), pixels, Faded(color), align, box.Width, Look(style, "Canvas.DrawText"));
    }

    public void DrawParagraph(string text, RectF box, float size, Color color) => DrawParagraph(text, box, size, color, default(TextStyle));

    public void DrawParagraph(string text, RectF box, float size, Color color, TextStyle style)
    {
        ICanvasTarget target = Ready();
        int pixels = Pixels(size);
        target.Paragraph(text, new Vector2(box.X, box.Y + target.Ascent(pixels, Font)), pixels, Faded(color), box.Width, Look(style, "Canvas.DrawParagraph"));
    }

    public Vector2 MeasureText(string text, float size, Font? font = null) => _target.Measure(text, Pixels(size), font, default(TextStyle));

    public Vector2 MeasureText(string text, float size, TextStyle style, Font? font = null) =>
        _target.Measure(text, Pixels(size), font, style.Checked("Canvas.MeasureText"));

    public Vector2 MeasureParagraph(string text, float size, float width, Font? font = null) =>
        _target.MeasureParagraph(text, Pixels(size), width, font, default(TextStyle));

    public float Ascent(float size, Font? font = null) => _target.Ascent(Pixels(size), font ?? Font);

    public bool TextFits(string text, RectF box, float size, TextStyle style = default, Font? font = null)
    {
        TextStyle used = style.Checked("Canvas.TextFits");
        int pixels = Pixels(size);
        float outline = 2f * used.Outline;
        float width = _target.Measure(text, pixels, font ?? Font, used).X + outline;
        return width <= box.Width + 0.01f && pixels + outline <= box.Height + 0.01f;
    }

    internal void Begin(Vector2 size)
    {
        Size = size;
        _pixelScale = _target.PixelScale;
        StartClean();
        _sent = Matrix3x2.Identity;
        _target.SetTransform(_sent);
        _drawing = true;
    }

    internal void ResetTransform() => StartClean();

    internal void End()
    {
        _drawing = false;
        int depth = _transforms.Depth;
        StartClean();
        if (depth != 0)
        {
            throw new InvalidOperationException($"{depth} Push() without a matching Pop() in this frame. Give each Push a Pop, or write using (canvas.Group()) so the group closes itself.");
        }
    }

    private void StartClean()
    {
        _transforms.Reset();
        _savedOpacity.Clear();
        Opacity = 1f;
        Font = null;
        SmoothEdges = true;
    }

    private static int Pixels(float size) => Math.Max(1, (int)MathF.Round(size));

    private static float Share(float value, string what)
    {
        if (!(value >= 0f && value <= 1f))
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, $"{what} goes from 0 (nothing shows) to 1 (as drawn).");
        }

        return value;
    }

    private float GroupScale() => MathF.Max(MathF.Sqrt(MathF.Abs(_transforms.Current.GetDeterminant())), 1e-6f);

    private Matrix3x2 ToScreen() => _transforms.Current * Matrix3x2.CreateScale(_pixelScale);

    private Color Faded(Color color) => Opacity == 1f ? color : color.WithAlpha(color.A * Opacity);

    private Color Tinted(Color? tint, float opacity, string what)
    {
        Color look = tint ?? Color.White;
        return Faded(look.WithAlpha(look.A * Share(opacity, what)));
    }

    private TextLook Look(TextStyle style, string call)
    {
        TextStyle used = style.Checked(call);
        if (used.HasOutline)
        {
            used = used with { OutlineColor = Faded(used.OutlineColor ?? Color.Black) };
        }

        return new TextLook(Font, used, GroupScale());
    }

    private ICanvasTarget Ready()
    {
        if (!_drawing)
        {
            throw new InvalidOperationException("The canvas only draws inside a scene's Draw(Canvas): move the drawing into your scene's Draw override.");
        }

        Matrix3x2 current = _transforms.Current;
        if (current != _sent)
        {
            _target.SetTransform(current);
            _sent = current;
        }

        return _target;
    }
}
