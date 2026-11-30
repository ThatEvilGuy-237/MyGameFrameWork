namespace OrbitDemo;

internal sealed class HouseRow(WorldObject world, Random random)
{
    private readonly HouseFront _front = new HouseFront(random);

    public void Along(float x, float facing, float from, float to)
    {
        float z = from;
        while (z - to > 1f)
        {
            float width = MathF.Min(5f + (random.NextSingle() * 3f), z - to);
            House(new Vector3(x, 0f, z - (width / 2f)), facing, width);
            z -= width;
        }
    }

    public void House(Vector3 foot, float facing, float width)
    {
        WorldObject house = world.Add(new WorldObject("house"));
        house.Position = foot;
        house.RotateY(facing);
        _front.Build(new Solids(house), width, 8f + (random.NextSingle() * 6f));
    }
}
