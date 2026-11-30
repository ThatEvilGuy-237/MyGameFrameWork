namespace OrbitDemo;

internal sealed class MapCity(WorldObject world, Random random)
{
    private readonly HouseFront _front = new HouseFront(random);

    public void Build(float from, float to)
    {
        for (float z = from; z > to; z -= 7f)
        {
            Block(new Vector3(-24f, 0f, z), 90f);
            Block(new Vector3(24f, 0f, z), -90f);
        }

        WorldObject line = world.Add(new WorldObject("el"));
        line.Position = new Vector3(-21f, 0f, 0f);
        new ElevatedRailway(new Solids(line)).Build(from, to);
        foreach (MeshObject part in line.Descendants<MeshObject>())
        {
            part.Pickable = false;
        }
    }

    private void Block(Vector3 foot, float facing)
    {
        WorldObject house = world.Add(new WorldObject("house"));
        house.Position = foot;
        house.RotateY(facing);
        _front.Build(new Solids(house), 6.5f, 6f + (random.NextSingle() * 7f));
    }
}
