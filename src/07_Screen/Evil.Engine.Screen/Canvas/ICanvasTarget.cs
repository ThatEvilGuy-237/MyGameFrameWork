using System.Numerics;
using Evil.Engine.Core;
using Evil.Engine.Mathematics;
using Evil.Engine.World;

namespace Evil.Engine.Screen;

internal interface ICanvasTarget
{
    float PixelScale { get; }

    void SetTransform(Matrix3x2 matrix);

    void Rect(RectF rect, Color color, bool filled, float thickness);

    void Line(Vector2 from, Vector2 to, Color color, float thickness);

    void Lines(IReadOnlyList<Vector2> points, Color color, float thickness);

    void Dashes(Vector2 from, Vector2 to, Color color, float thickness, float dash);

    void Circle(Vector2 center, float radius, Color color);

    void Polygon(ReadOnlySpan<Vector2> points, Color color);

    void SoftShape(SoftEdge shape, Color color);

    void Texture(Texture texture, RectF source, RectF target, Color tint);

    void Frame(Texture texture, FrameBorders borders, RectF target, FrameFill edges, FrameFill middle, Color tint);

    void Text(string text, Vector2 baseline, int size, Color color, TextAlign align, float width, TextLook look);

    void Paragraph(string text, Vector2 baseline, int size, Color color, float width, TextLook look);

    Vector2 Measure(string text, int size, Font? font, TextStyle style);

    Vector2 MeasureParagraph(string text, int size, float width, Font? font, TextStyle style);

    float Ascent(int size, Font? font);
}
