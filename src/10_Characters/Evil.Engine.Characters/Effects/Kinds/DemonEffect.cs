using Godot;

namespace Evil.Engine.Characters;

internal sealed class DemonEffect : BodyEffect
{
    private const int Embers = 60;
    private const float Lifted = 0.055f;

    private static readonly Vector3 Black = new Vector3(0.0040f, 0.0010f, 0.0070f);
    private static readonly Vector3 Deep = new Vector3(0.103f, 0.0065f, 0.279f);
    private static readonly Vector3 Hot = new Vector3(1f, 0.0137f, 0.112f);

    private static readonly TubePath[] Horns =
    [
        new TubePath(new Vector3(0.066f, 0.078f, -0.010f), new Vector3(0.176f, 0.112f, -0.030f), new Vector3(0.196f, 0.232f, -0.022f), new Vector3(0.112f, 0.300f, 0.030f), 0.031f, 0.0008f, 0.72f),
    ];

    private static readonly TubePath[] Arms =
    [
        new TubePath(new Vector3(0.200f, 1.380f, -0.060f), new Vector3(0.430f, 1.450f, -0.050f), new Vector3(0.585f, 1.260f, 0.000f), new Vector3(0.500f, 1.010f, 0.060f), 0.088f, 0.052f, 1f),
        new TubePath(new Vector3(0.230f, 1.290f, -0.060f), new Vector3(0.370f, 1.260f, -0.050f), new Vector3(0.430f, 1.120f, 0.000f), new Vector3(0.400f, 0.940f, 0.000f), 0.165f, 0.095f, 0.8f),
        new TubePath(new Vector3(0.500f, 1.040f, 0.050f), new Vector3(0.498f, 1.000f, 0.070f), new Vector3(0.490f, 0.965f, 0.080f), new Vector3(0.484f, 0.940f, 0.080f), 0.064f, 0.044f, 1f),
        new TubePath(new Vector3(0.455f, 0.965f, 0.075f), new Vector3(0.395f, 0.930f, 0.110f), new Vector3(0.300f, 0.840f, 0.130f), new Vector3(0.292f, 0.670f, 0.130f), 0.032f, 0.0006f, 0.70f),
        new TubePath(new Vector3(0.470f, 0.930f, 0.080f), new Vector3(0.445f, 0.820f, 0.110f), new Vector3(0.398f, 0.710f, 0.130f), new Vector3(0.418f, 0.545f, 0.130f), 0.034f, 0.0006f, 0.70f),
        new TubePath(new Vector3(0.500f, 0.930f, 0.080f), new Vector3(0.520f, 0.820f, 0.110f), new Vector3(0.532f, 0.700f, 0.130f), new Vector3(0.545f, 0.550f, 0.120f), 0.034f, 0.0006f, 0.70f),
        new TubePath(new Vector3(0.525f, 0.960f, 0.075f), new Vector3(0.600f, 0.900f, 0.090f), new Vector3(0.660f, 0.800f, 0.110f), new Vector3(0.665f, 0.660f, 0.110f), 0.031f, 0.0006f, 0.70f),
    ];

    public override string Name => "Demon";

    internal override void Dress(EffectDress dress)
    {
        dress.Paint("demon-paint", PaintOrder.Body);
        dress.Line = new LineGlow(Hot * 0.8f, 0.55f);
        Shadow(dress, Black, 0f, 0f).Set("streaks", Deep * 0.30f);
        Shadow(dress, Deep * 0.9f, 0.016f, 0.08f);
        Shadow(dress, Hot * 1.5f, 0.022f, 0.16f);
        Shadow(dress, Black, 0.034f, 0.24f);
        Part(dress, new FaceSheet().Made(), "demon-face");
        Part(dress, new TubePair().Made(Horns), "demon-limb");
        Part(dress, new TubePair().Made(Arms), "demon-limb").Set("claws", 1f);
        dress.Board("veil").Set("tone", Black).Set("cover", 0.7f).Set("behind", 1f).Set("reach", new Vector2(1.7f, 2.2f));
        dress.Floor("demon-ground", 3f);
        dress.Motes(Embers).Set("young", Hot * 2f).Set("old", Deep * 2f).Set("big", 0.020f).Set("wide", 0.75f);
        dress.Shine(new Color(0.75f, 0.10f, 0.45f), 1.6f, 3f);
    }

    private static EffectSkin Shadow(EffectDress dress, Vector3 tone, float swell, float behind)
    {
        EffectSkin shadow = dress.Layer("demon-shadow", tone, swell, behind).Set("lifted", Lifted);
        EffectFace face = dress.Face;
        shadow.Set("skull_at", face.Skull).Set("skull_across", face.Across).Set("skull_upward", face.Upward).Set("skull_forward", face.Forward);
        dress.Follows(shadow);
        return shadow;
    }

    private static MeshProp Part(EffectDress dress, Mesh mesh, string shader)
    {
        MeshProp part = dress.Hang(mesh, shader, EffectPlace.Floor);
        EffectFace face = dress.Face;
        part.Set("lifted", Lifted).Set("skull_at", face.Skull).Set("skull_across", face.Across).Set("skull_upward", face.Upward).Set("skull_forward", face.Forward);
        dress.Follows(part);
        return part;
    }
}
