namespace OrbitDemo;

internal sealed class Solids(WorldObject parent)
{
    public WorldObject Parent => parent;

    public Box Block(Vector3 size, Vector3 middle, Color color)
    {
        Box block = parent.Add(new Box(size, color));
        block.Position = middle;
        return block;
    }

    public Box Glowing(Vector3 size, Vector3 middle, Color color, float strength)
    {
        Box block = Block(size, middle, color);
        block.Material = Material.Glowing(color, strength);
        block.CastsShadow = false;
        return block;
    }
}
