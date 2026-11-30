namespace OrbitDemo;

internal sealed class NightStreet(WorldObject world, ContentLibrary content)
{
    public const float Near = 2f;
    public const float Far = -42f;
    public const float Front = 7f;

    private const float Piece = 6.5f;

    private static readonly Color Roadway = Color.FromHex("#1F1F25");
    private static readonly Color Walks = Color.FromHex("#25252B");
    private static readonly Color Fight = Color.FromHex("#D2452F");
    private static readonly Color DoorLight = Color.FromHex("#E9A050");
    private static readonly Color Moonlight = Color.FromHex("#7C8DB5");

    public int Lamps { get; private set; }

    public SignBoard Build()
    {
        Random random = new Random(1910);
        Solids street = new Solids(world);
        Ground(street);
        HouseRow houses = new HouseRow(world, random);
        houses.Along(-Front, 90f, Near, Far);
        houses.Along(Front, -90f, Near, Far);
        houses.House(new Vector3(0f, 0f, Far), 0f, 2f * Front);
        new ElevatedRailway(street).Build(Near, Far);
        GroundPicture pools = new GroundPicture(content.Texture("ui/pool.png"));
        StreetLamps lamps = new StreetLamps(street, pools);
        lamps.Build(Near, Far);
        Lamps = lamps.Count;
        return Doors(new StreetDoor(street, pools, content.Texture("ui/sign.png")));
    }

    private static SignBoard Doors(StreetDoor doors)
    {
        doors.Build(new Vector3(Front, 0.18f, -12.5f), -90f, Fight);
        doors.Build(new Vector3(-Front, 0.18f, -21f), 90f, DoorLight);
        doors.Build(new Vector3(0f, 0f, Far), 0f, Fight);
        doors.Hang(new Vector3(-Front + 1.1f, 3.35f, -21f), 1.5f, -Front);
        doors.Hang(new Vector3(0f, 4.6f, Far + 0.08f), 2.2f, 0f);
        return doors.Hang(new Vector3(Front - 1.1f, 3.35f, -12.5f), 1.5f, Front);
    }

    private void Ground(Solids street)
    {
        for (float z = Near; z > Far; z -= Piece)
        {
            float length = MathF.Min(Piece, z - Far);
            float middle = z - (length / 2f);
            street.Block(new Vector3(9.2f, 0.1f, length), new Vector3(0f, -0.05f, middle), Roadway);
            street.Block(new Vector3(2.4f, 0.18f, length), new Vector3(-5.8f, 0.09f, middle), Walks);
            street.Block(new Vector3(2.4f, 0.18f, length), new Vector3(5.8f, 0.09f, middle), Walks);
        }

        Sun moon = world.Add(new Sun(new Vector3(0.3f, -1f, -0.4f)));
        moon.Color = Moonlight;
        moon.Intensity = 0.35f;
    }
}
