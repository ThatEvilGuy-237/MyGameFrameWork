namespace OrbitDemo;

internal sealed class StreetDoor(Solids street, GroundPicture pools, Texture sign)
{
    private static readonly Color Stone = Color.FromHex("#35353C");
    private static readonly Color Leaf = Color.FromHex("#0E0F14");
    private static readonly Color Iron = Color.FromHex("#161B1B");
    private static readonly Color DoorLight = Color.FromHex("#E9A050");

    public WorldObject Build(Vector3 foot, float facing, Color pool)
    {
        WorldObject door = street.Parent.Add(new WorldObject("door"));
        door.Position = foot;
        door.RotateY(facing);
        Solids parts = new Solids(door);
        parts.Block(new Vector3(0.22f, 2.7f, 0.3f), new Vector3(-0.74f, 1.35f, 0.1f), Stone);
        parts.Block(new Vector3(0.22f, 2.7f, 0.3f), new Vector3(0.74f, 1.35f, 0.1f), Stone);
        parts.Block(new Vector3(1.7f, 0.3f, 0.3f), new Vector3(0f, 2.85f, 0.1f), Stone);
        parts.Block(new Vector3(1.26f, 2.6f, 0.05f), new Vector3(0f, 1.3f, 0.02f), Leaf);
        parts.Glowing(new Vector3(1.3f, 0.18f, 0.06f), new Vector3(0f, 3.15f, 0.03f), DoorLight, 2f);
        parts.Glowing(new Vector3(0.08f, 2.2f, 0.06f), new Vector3(1.06f, 1.2f, 0.03f), DoorLight, 2f);
        parts.Block(new Vector3(2f, 0.15f, 0.6f), new Vector3(0f, 0.075f, 0.3f), Stone);
        pools.Lay(door, new Vector3(0f, 0f, 1.3f), 3.4f, pool.WithAlpha(0.6f), 1);
        Lamp light = door.Add(new Lamp(pool, 4f));
        light.Position = new Vector3(0f, 2.2f, 1.2f);
        return door;
    }

    public SignBoard Hang(Vector3 middle, float size, float wall)
    {
        float reach = MathF.Max(0.06f, MathF.Abs(wall - middle.X));
        street.Block(new Vector3(reach, 0.06f, 0.06f), new Vector3((wall + middle.X) / 2f, middle.Y + (size / 2f) + 0.1f, middle.Z), Iron);
        SignBoard board = street.Parent.Add(new SignBoard(sign, size, 1.4f));
        board.Position = middle;
        return board;
    }
}
