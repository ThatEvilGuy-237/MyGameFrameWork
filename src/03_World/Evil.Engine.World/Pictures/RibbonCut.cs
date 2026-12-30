using System.Numerics;

namespace Evil.Engine.World;

internal sealed class RibbonCut
{
    public RibbonCut(Vector3 near, Vector3 far, float along, bool starts)
    {
        Near = near;
        Far = far;
        Along = along;
        Starts = starts;
    }

    public Vector3 Near { get; }

    public Vector3 Far { get; }

    public float Along { get; }

    public bool Starts { get; }

    public float Age { get; set; }
}
