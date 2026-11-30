namespace OrbitDemo;

internal sealed class GroundPicture
{
    private const float Lift = 0.012f;

    private readonly Texture _picture;

    public GroundPicture(Texture picture) => _picture = picture;

    public Floor Lay(WorldObject parent, Vector3 middle, float across, Color tint, int order)
    {
        Material light = new Material(tint);
        light.Texture = _picture;
        light.ClearParts = true;
        light.Unshaded = true;
        light.Order = order;
        Floor pool = parent.Add(new Floor(new Vector2(across, across), Color.White));
        pool.Material = light;
        pool.Position = middle + new Vector3(0f, Lift * (order + 1), 0f);
        pool.Pickable = false;
        pool.CastsShadow = false;
        return pool;
    }
}
