using Godot;

namespace Evil.Engine.Characters;

internal sealed record EffectFace(Vector3 OneEye, Vector3 OtherEye)
{
    private const float EyesHigh = 1.575f;
    private const float EyesApart = 0.033f;
    private const float EyesAhead = 0.085f;

    private static readonly Vector3 ToWound = new Vector3(0.122f, -0.184f, -0.061f);

    public Vector3 Middle => (OneEye + OtherEye) / 2f;

    public Vector3 Across => (OtherEye - OneEye).Normalized();

    public Vector3 Forward => Across.Cross(Vector3.Up).Normalized();

    public Vector3 Upward => Forward.Cross(Across);

    public Vector3 Skull => Middle + (Upward * 0.030f) - (Forward * 0.080f);

    public Vector3 Wound => Middle + ToWound;

    public static EffectFace Of(Mesh? eyes, float restUnit)
    {
        if (eyes is null || eyes.GetSurfaceCount() == 0)
        {
            return new EffectFace(new Vector3(-EyesApart, EyesHigh, EyesAhead), new Vector3(EyesApart, EyesHigh, EyesAhead));
        }

        Vector3[] places = eyes.SurfaceGetArrays(0)[(int)Mesh.ArrayType.Vertex].AsVector3Array();
        float middle = eyes.GetAabb().GetCenter().X;
        return new EffectFace(Centre(places, middle, false) / restUnit, Centre(places, middle, true) / restUnit);
    }

    private static Vector3 Centre(Vector3[] places, float middle, bool right)
    {
        Vector3 sum = Vector3.Zero;
        int count = 0;
        foreach (Vector3 place in places)
        {
            if (place.X > middle == right)
            {
                sum += place;
                count++;
            }
        }

        return sum / Math.Max(count, 1);
    }
}
