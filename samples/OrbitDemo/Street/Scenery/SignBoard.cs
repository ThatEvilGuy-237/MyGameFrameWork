namespace OrbitDemo;

internal sealed class SignBoard : WorldObject
{
    private readonly Floor _face;

    public const int Order = 5;

    public SignBoard(Texture picture, float size, float glow)
        : base("sign")
    {
        Material lit = Material.GlowingPicture(picture, glow);
        lit.BothSides = true;
        lit.Order = Order;
        _face = Add(new Floor(new Vector2(size, size), Color.White));
        _face.Material = lit;
        _face.Rotation = new Vector3(90f, 0f, 0f);
        _face.CastsShadow = false;
        Size = size;
    }

    public float Size { get; }

    public Vector3 Top => WorldPosition + (Up * (Size / 2f));
}
