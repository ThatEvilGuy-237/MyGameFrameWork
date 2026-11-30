namespace OrbitDemo;

internal sealed class StreetLamps(Solids street, GroundPicture pools)
{
    private const float Spacing = 6.5f;
    private const float Walk = 0.18f;

    private static readonly Color Light = Color.FromHex("#F2B56B");
    private static readonly Color Iron = Color.FromHex("#161B1B");

    public int Count { get; private set; }

    public void Build(float from, float to)
    {
        float side = 1f;
        for (float z = from - 4f; z > to; z -= Spacing)
        {
            Lamp(new Vector3(side * 5.3f, Walk, z), side);
            side = -side;
        }
    }

    private void Lamp(Vector3 foot, float side)
    {
        Cylinder post = street.Parent.Add(new Cylinder(0.07f, 3.5f, Iron));
        post.Position = foot + new Vector3(0f, 1.75f, 0f);
        Sphere head = street.Parent.Add(new Sphere(0.18f, Light));
        head.Material = Material.Glowing(Light, 2.5f);
        head.CastsShadow = false;
        head.Position = foot + new Vector3(0f, 3.62f, 0f);
        Lamp glow = street.Parent.Add(new Lamp(Light, 8f));
        glow.Intensity = 1.2f;
        glow.Position = head.Position;
        pools.Lay(street.Parent, new Vector3(side * 3.9f, 0f, foot.Z), 5.5f, Light.WithAlpha(0.55f), 0);
        Count++;
    }
}
