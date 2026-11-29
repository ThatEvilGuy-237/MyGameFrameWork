using Evil.Engine.Mathematics;
using Evil.Engine.Platform;
using Godot;
using Color = Evil.Engine.Core.Color;
using Matrix3x2 = System.Numerics.Matrix3x2;
using Texture = Evil.Engine.World.Texture;
using Vector2 = System.Numerics.Vector2;

namespace Evil.Engine.Screen;

internal sealed class GodotCanvasTarget(CanvasItem item) : ICanvasTarget
{
    private readonly StyledFonts _fonts = new StyledFonts();
    private readonly SheetChain _sheets = new SheetChain(item);

    public float PixelScale => item.IsInsideTree() ? MathF.Max(1f, item.GetViewportTransform().X.Length()) : 1f;

    public int StyledFontCount => _fonts.Count;

    public int SheetCount => _sheets.Count;

    public int TextSheetsShown => _sheets.TextSheetsShown;

    public void StartFrame() => _sheets.StartFrame();

    public void SetTransform(Matrix3x2 matrix) =>
        _sheets.SetTransform(new Godot.Transform2D(
            new Godot.Vector2(matrix.M11, matrix.M12),
            new Godot.Vector2(matrix.M21, matrix.M22),
            new Godot.Vector2(matrix.M31, matrix.M32)));

    public void Rect(RectF rect, Color color, bool filled, float thickness)
    {
        Rect2 area = ToGodot(rect).Abs();
        Godot.Color ink = color.ToGodot();
        if (filled)
        {
            RenderingServer.CanvasItemAddRect(_sheets.Current, area, ink, true);
        }
        else if (thickness >= area.Size.X || thickness >= area.Size.Y)
        {
            RenderingServer.CanvasItemAddRect(_sheets.Current, area.Grow(0.5f * thickness), ink, true);
        }
        else
        {
            RenderingServer.CanvasItemAddPolyline(_sheets.Current, Corners(area), OneColor(color), thickness, true);
        }
    }

    public void Line(Vector2 from, Vector2 to, Color color, float thickness) =>
        RenderingServer.CanvasItemAddLine(_sheets.Current, from.ToGodot(), to.ToGodot(), color.ToGodot(), thickness, true);

    public void Lines(IReadOnlyList<Vector2> points, Color color, float thickness) =>
        RenderingServer.CanvasItemAddPolyline(_sheets.Current, ToGodot(points), OneColor(color), thickness, true);

    public void Dashes(Vector2 from, Vector2 to, Color color, float thickness, float dash)
    {
        DashedLine line = new DashedLine(from.ToGodot(), to.ToGodot(), dash);
        if (line.IsOneDash)
        {
            Line(from, to, color, thickness);
            return;
        }

        RenderingServer.CanvasItemAddMultiline(_sheets.Current, line.Points(), OneColor(color), thickness, true);
    }

    public void Circle(Vector2 center, float radius, Color color) =>
        RenderingServer.CanvasItemAddCircle(_sheets.Current, center.ToGodot(), radius, color.ToGodot());

    public void Polygon(ReadOnlySpan<Vector2> points, Color color) =>
        RenderingServer.CanvasItemAddPolygon(_sheets.Current, ToGodot(points.ToArray()), OneColor(color));

    public void SoftShape(SoftEdge shape, Color color)
    {
        Godot.Color solid = color.ToGodot();
        Godot.Color clear = new Godot.Color(solid.R, solid.G, solid.B, 0f);
        Godot.Color[] colors = new Godot.Color[shape.Points.Length];
        for (int i = 0; i < colors.Length; i++)
        {
            colors[i] = i < shape.Count ? solid : clear;
        }

        RenderingServer.CanvasItemAddTriangleArray(_sheets.Current, shape.Triangles, ToGodot(shape.Points), colors);
    }

    public void Texture(Texture texture, RectF source, RectF target, Color tint) =>
        texture.Native.DrawRectRegion(_sheets.Current, ToGodot(target), ToGodot(source), tint.ToGodot());

    public void Frame(Texture texture, FrameBorders borders, RectF target, FrameFill edges, FrameFill middle, Color tint)
    {
        Godot.Color modulate = tint.ToGodot();
        FrameCut cut = new FrameCut(texture.Width, texture.Height, borders, target, edges, middle);
        foreach (FramePiece piece in cut.Pieces)
        {
            texture.Native.DrawRectRegion(_sheets.Current, Turned(piece), ToGodot(piece.Source), modulate);
        }
    }

    public void Text(string text, Vector2 baseline, int size, Color color, TextAlign align, float width, TextLook look)
    {
        Godot.Font font = _fonts.For(look.Font, look.Style);
        float oversampling = Oversampling(look.Scale);
        TextInk ink = _sheets.Ink(color.ToGodot(), OutlineColor(look.Style), look.Style.HasOutline);
        if (look.Style.HasOutline)
        {
            font.DrawStringOutline(ink.Sheet, baseline.ToGodot(), text, ToGodot(align), width, size, look.Style.OutlineSize, ink.Outline, oversampling: oversampling);
        }

        font.DrawString(ink.Sheet, baseline.ToGodot(), text, ToGodot(align), width, size, ink.Letters, oversampling: oversampling);
    }

    public void Paragraph(string text, Vector2 baseline, int size, Color color, float width, TextLook look)
    {
        Godot.Font font = _fonts.For(look.Font, look.Style);
        float oversampling = Oversampling(look.Scale);
        TextInk ink = _sheets.Ink(color.ToGodot(), OutlineColor(look.Style), look.Style.HasOutline);
        if (look.Style.HasOutline)
        {
            font.DrawMultilineStringOutline(ink.Sheet, baseline.ToGodot(), text, HorizontalAlignment.Left, width, size, -1, look.Style.OutlineSize, ink.Outline, oversampling: oversampling);
        }

        font.DrawMultilineString(ink.Sheet, baseline.ToGodot(), text, HorizontalAlignment.Left, width, size, -1, ink.Letters, oversampling: oversampling);
    }

    public Vector2 Measure(string text, int size, Font? font, TextStyle style) =>
        _fonts.For(font, style).GetStringSize(text, HorizontalAlignment.Left, -1f, size).ToEvil();

    public Vector2 MeasureParagraph(string text, int size, float width, Font? font, TextStyle style) =>
        _fonts.For(font, style).GetMultilineStringSize(text, HorizontalAlignment.Left, width, size).ToEvil();

    public float Ascent(int size, Font? font) => _fonts.For(font, default).GetAscent(size);

    public void Close()
    {
        _fonts.Close();
        _sheets.Close();
    }

    private static Godot.Color OutlineColor(TextStyle style) => (style.OutlineColor ?? Color.Black).ToGodot();

    private float Oversampling(float scale)
    {
        if (MathF.Abs(scale - 1f) < 1e-3f)
        {
            return 0f;
        }

        float window = item.IsInsideTree() ? item.GetViewport().GetOversampling() : 1f;
        return scale * window;
    }

    private static Godot.Vector2[] ToGodot(IReadOnlyList<Vector2> points)
    {
        Godot.Vector2[] converted = new Godot.Vector2[points.Count];
        for (int i = 0; i < converted.Length; i++)
        {
            converted[i] = points[i].ToGodot();
        }

        return converted;
    }

    private static Rect2 ToGodot(RectF rect) => new Rect2(rect.X, rect.Y, rect.Width, rect.Height);

    private static Godot.Color[] OneColor(Color color)
    {
        Godot.Color[] colors = [color.ToGodot()];
        return colors;
    }

    private static Godot.Vector2[] Corners(Rect2 area) =>
        [area.Position, area.Position + new Godot.Vector2(area.Size.X, 0f), area.End, area.Position + new Godot.Vector2(0f, area.Size.Y), area.Position];

    private static Rect2 Turned(FramePiece piece)
    {
        RectF target = piece.Target;
        return new Rect2(target.X, target.Y, piece.TurnedAcross ? -target.Width : target.Width, piece.TurnedDown ? -target.Height : target.Height);
    }

    private static HorizontalAlignment ToGodot(TextAlign align) => align switch
    {
        TextAlign.Center => HorizontalAlignment.Center,
        TextAlign.Right => HorizontalAlignment.Right,
        _ => HorizontalAlignment.Left,
    };
}
