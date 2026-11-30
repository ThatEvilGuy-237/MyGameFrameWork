namespace OrbitDemo;

internal sealed class ElevatedRailway(Solids iron)
{
    public const float PostSpacing = 6.5f;
    public const float Kerb = 4.6f;

    private const float PostHeight = 6.75f;
    private const float TieSpacing = 0.7f;

    private static readonly Color Iron = Color.FromHex("#161B1B");

    public void Build(float from, float to)
    {
        for (float z = from - 1f; z > to; z -= PostSpacing)
        {
            iron.Block(new Vector3(0.42f, PostHeight, 0.42f), new Vector3(-Kerb, PostHeight / 2f, z), Iron);
            iron.Block(new Vector3(0.42f, PostHeight, 0.42f), new Vector3(Kerb, PostHeight / 2f, z), Iron);
            iron.Block(new Vector3((2f * Kerb) + 0.8f, 0.5f, 0.5f), new Vector3(0f, PostHeight + 0.25f, z), Iron);
        }

        float length = from - to;
        float middle = (from + to) / 2f;
        iron.Block(new Vector3(0.5f, 0.7f, length), new Vector3(-2.8f, 7.35f, middle), Iron);
        iron.Block(new Vector3(0.5f, 0.7f, length), new Vector3(2.8f, 7.35f, middle), Iron);
        for (float z = from; z > to; z -= TieSpacing)
        {
            iron.Block(new Vector3(7f, 0.16f, 0.25f), new Vector3(0f, 7.78f, z), Iron);
        }
    }
}
