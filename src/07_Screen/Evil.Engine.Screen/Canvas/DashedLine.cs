using Godot;

namespace Evil.Engine.Screen;

internal sealed class DashedLine(Vector2 from, Vector2 to, float dash)
{
    private readonly float _length = (to - from).Length();

    public bool IsOneDash => _length < dash || _length == 0f;

    public Vector2[] Points()
    {
        Vector2 along = (to - from).Normalized();
        Vector2 step = along * dash;
        int steps = (int)MathF.Ceiling(_length / dash);
        if (steps % 2 == 0)
        {
            steps--;
        }

        Vector2 start = from + along * ((_length - steps * dash) / 2f);
        Vector2[] points = new Vector2[steps + 1];
        for (int i = 0; i < steps; i += 2)
        {
            points[i] = i == 0 ? from : start;
            points[i + 1] = i == steps - 1 ? to : start + step;
            start += step * 2f;
        }

        return points;
    }
}
