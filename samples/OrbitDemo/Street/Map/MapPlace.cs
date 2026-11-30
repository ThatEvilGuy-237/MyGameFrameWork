namespace OrbitDemo;

internal sealed class MapPlace : WorldObject
{
    private const float StoneHeight = 0.3f;

    private static readonly Color Plain = Color.FromHex("#49484D");
    private static readonly Color Lit = Color.FromHex("#D8B37A");
    private static readonly Color Under = Color.FromHex("#F4E2B8");
    private static readonly Color Iron = Color.FromHex("#161B1B");

    private readonly Prism _stone;
    private readonly bool _lit;

    public MapPlace(string name, float radius, bool lit, Texture sign)
        : base(name)
    {
        _lit = lit;
        _stone = Add(new Prism(8, radius, StoneHeight, lit ? Lit : Plain));
        _stone.Position = new Vector3(0f, StoneHeight / 2f, 0f);
        Box post = Add(new Box(new Vector3(0.12f, 1.5f, 0.12f), Iron));
        post.Position = new Vector3(0f, StoneHeight + 0.75f, 0f);
        Sign = Add(new SignBoard(sign, 2.7f, lit ? 1.4f : 0.5f));
        Sign.Position = new Vector3(0f, StoneHeight + 1.5f + 1.35f, 0f);
        Sign.Rotation = new Vector3(-37f, 0f, 0f);
    }

    public SignBoard Sign { get; }

    public Vector3 Top => WorldPosition + new Vector3(0f, StoneHeight, 0f);

    public void Light(bool under)
    {
        _stone.Color = under ? Under : (_lit ? Lit : Plain);
    }
}
