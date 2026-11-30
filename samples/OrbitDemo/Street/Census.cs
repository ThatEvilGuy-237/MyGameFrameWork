namespace OrbitDemo;

internal sealed class Census(WorldObject world)
{
    public int Solids
    {
        get
        {
            int count = 0;
            foreach (MeshObject _ in world.Descendants<MeshObject>())
            {
                count++;
            }

            return count;
        }
    }
}
