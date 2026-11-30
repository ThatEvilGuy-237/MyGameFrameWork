using System.Globalization;
using System.Numerics;

namespace Evil.Engine.Characters;

internal sealed class ClipTravel
{
    private const float AtZero = 1e-6f;

    private readonly IReadOnlyList<Vector2> _points;

    public ClipTravel(float step, IReadOnlyList<Vector2> points)
    {
        Step = step;
        _points = points;
    }

    public float Step { get; }

    public int Count => _points.Count;

    public Vector2 At(float seconds)
    {
        float place = seconds / Step;
        int before = (int)MathF.Floor(place);
        if (before >= _points.Count - 1)
        {
            return _points[^1];
        }

        if (before < 0)
        {
            return _points[0];
        }

        return Vector2.Lerp(_points[before], _points[before + 1], place - before);
    }

    public string? Fault(float seconds, float slack)
    {
        if (!(float.IsFinite(Step) && Step > 0f))
        {
            return string.Create(CultureInfo.InvariantCulture, $"a travel step of {Step} s; it must be a finite number of seconds above 0");
        }

        if (_points.Count < 2)
        {
            return $"a travel of {_points.Count} point; it needs one point per frame, at least the first and the last";
        }

        if (!(MathF.Abs(_points[0].X) < AtZero && MathF.Abs(_points[0].Y) < AtZero))
        {
            return string.Create(CultureInfo.InvariantCulture, $"a travel whose first point is [{_points[0].X}, {_points[0].Y}]; it starts where the character stands, at [0, 0]");
        }

        float covered = (_points.Count - 1) * Step;
        if (MathF.Abs(covered - seconds) > slack)
        {
            return string.Create(CultureInfo.InvariantCulture, $"a travel of {_points.Count} points {Step:0.####} s apart, which covers {covered:0.00} s of a clip of {seconds:0.00} s; it needs one point per frame of the clip");
        }

        return null;
    }
}
