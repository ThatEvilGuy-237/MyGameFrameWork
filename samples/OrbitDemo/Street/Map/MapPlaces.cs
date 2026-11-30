namespace OrbitDemo;

internal sealed class MapPlaces
{
    private const float RowStep = 10f;
    private const float Across = 9.5f;

    private static readonly int[] Rows = [1, 3, 4, 3, 4, 3, 4, 1];

    private readonly List<List<MapPlace>> _rows = [];
    private readonly WorldObject _world;
    private readonly GroundPicture _pools;
    private readonly Texture _sign;

    public MapPlaces(WorldObject world, ContentLibrary content)
    {
        _world = world;
        _pools = new GroundPicture(content.Texture("ui/pool.png"));
        _sign = content.Texture("ui/sign.png");
        for (int row = 0; row < Rows.Length; row++)
        {
            _rows.Add(Row(row));
        }

        MapPath paths = new MapPath(world);
        for (int row = 0; row + 1 < Rows.Length; row++)
        {
            Join(paths, _rows[row], _rows[row + 1], row == 0);
        }
    }

    public MapPlace Start => _rows[0][0];

    public MapPlace Named(string name)
    {
        foreach (List<MapPlace> row in _rows)
        {
            foreach (MapPlace place in row)
            {
                if (place.Name == name)
                {
                    return place;
                }
            }
        }

        throw new ArgumentException($"map: no place called '{name}'", nameof(name));
    }

    private List<MapPlace> Row(int row)
    {
        List<MapPlace> places = [];
        int count = Rows[row];
        bool end = row == 0 || row == Rows.Length - 1;
        for (int column = 0; column < count; column++)
        {
            MapPlace place = _world.Add(new MapPlace($"place-{row}-{column}", end ? 3f : 2.1f, row <= 1, _sign));
            place.Position = new Vector3((column - ((count - 1) / 2f)) * Across, 0f, -RowStep * row);
            _pools.Lay(_world, place.Position, 7f, Color.FromHex("#F2B56B").WithAlpha(row <= 1 ? 0.5f : 0.25f), 3);
            places.Add(place);
        }

        return places;
    }

    private static void Join(MapPath paths, List<MapPlace> here, List<MapPlace> next, bool lit)
    {
        foreach (MapPlace from in here)
        {
            foreach (MapPlace to in next)
            {
                if (MathF.Abs(from.Position.X - to.Position.X) <= Across || here.Count == 1 || next.Count == 1)
                {
                    paths.Join(from.Position, to.Position, lit);
                }
            }
        }
    }
}
