namespace OrbitDemo;

internal sealed class HouseFront(Random random)
{
    private const float Depth = 4f;
    private const float FirstRow = 5.35f;
    private const float RowStep = 2.7f;
    private const float Across = 1.8f;

    private static readonly Color[] Tones = [Color.FromHex("#2B2428"), Color.FromHex("#252733"), Color.FromHex("#2E211F")];
    private static readonly Color Stone = Color.FromHex("#35353C");
    private static readonly Color Dark = Color.FromHex("#12141B");
    private static readonly Color Lit = Color.FromHex("#E8A04A");
    private static readonly Color Dim = Color.FromHex("#8B7F5C");

    public void Build(Solids house, float width, float height)
    {
        house.Block(new Vector3(width, height, Depth), new Vector3(0f, height / 2f, -Depth / 2f), Tones[random.Next(Tones.Length)]);
        house.Block(new Vector3(width, 0.45f, Depth + 0.5f), new Vector3(0f, height + 0.22f, 0.25f - (Depth / 2f)), Stone);
        house.Block(new Vector3(width, 0.3f, 0.3f), new Vector3(0f, 3.35f, 0.1f), Stone);
        int columns = Math.Max(1, (int)((width - 0.8f) / Across));
        for (float row = FirstRow; row + 0.75f < height - 0.8f; row += RowStep)
        {
            for (int column = 0; column < columns; column++)
            {
                Window(house, new Vector3(((column + 0.5f) * width / columns) - (width / 2f), row, 0.02f));
            }
        }
    }

    private void Window(Solids house, Vector3 middle)
    {
        Vector3 pane = new Vector3(0.9f, 1.5f, 0.1f);
        if (random.NextSingle() >= 1f / 3f)
        {
            house.Block(pane, middle, Dark);
            return;
        }

        house.Glowing(pane, middle, random.NextSingle() < 0.2f ? Dim : Lit, 1.3f);
    }
}
