namespace OrbitDemo;

internal sealed class StreetScene(StreetWalk walk) : Scene, IWalkSpots
{
    private Walker _walker = null!;
    private ChaseCamera _chase = null!;
    private SignBoard _sign = null!;
    private SignLabel _label = null!;
    private Font _font = null!;
    private MapScene? _map;

    protected override void Enter()
    {
        Game.Display.Resize(1920, 1080);
        Atmosphere = new NightAir(14f, 70f).Make();
        NightStreet street = new NightStreet(World, Game.Content);
        _sign = street.Build();
        CharacterModel hero = new Hero(Game.Content, walk.Package).Dressed(World);
        hero.Position = new Vector3(-1.2f, 0f, 0f);
        _walker = new Walker(hero);
        _chase = new ChaseCamera(Camera, hero);
        _font = Game.Content.Font("fonts/Lato-Bold.ttf");
        _label = new SignLabel(_font, "A DOOR", "its label, held over the sign");
        Console.WriteLine($"street: {new Census(World).Solids} solids and pictures, {street.Lamps} lamps, the haze from 14 to 70");
        Console.WriteLine(string.Create(System.Globalization.CultureInfo.InvariantCulture, $"walk: {hero.Clips.Metres("walk"):0.000} m a loop of {hero.Clips.Seconds("walk"):0.00} s, so {_walker.Speed:0.000} m/s"));
    }

    protected override void Resume()
    {
        Console.WriteLine(string.Create(System.Globalization.CultureInfo.InvariantCulture, $"street: back, the hero still at {_walker.Body.Position.Z:0.00} after {_walker.Walked:0.00} m"));
    }

    protected override void Update(GameTime time)
    {
        walk.Update(Game, this);
        _walker.Update(Game.Keyboard, time.DeltaSeconds);
        _chase.Follow(time.DeltaSeconds);
        if (Game.Keyboard.WasPressed(Key.M))
        {
            Console.WriteLine(string.Create(System.Globalization.CultureInfo.InvariantCulture, $"street: M at {_walker.Body.Position.Z:0.00} after {_walker.Walked:0.00} m"));
            _map ??= new MapScene(walk);
            Game.Scenes.Push(_map);
        }
    }

    protected override void Draw(Canvas canvas)
    {
        _label.Draw(canvas, Camera, _sign, _walker.Body.WorldPosition);
        canvas.Font = _font;
        canvas.DrawText("W A S D walk  ·  M the map", new Vector2(canvas.Size.X - 220f, canvas.Size.Y - 30f), 14f, Color.FromHex("#D8CFBF"));
    }

    public Vector2 SpotOf(string name) => name == "sign"
        ? Camera.WorldToScreen(_sign.WorldPosition)
        : throw new InvalidOperationException($"walk: the street has no spot called '{name}'");

    public string Tell(string name)
    {
        if (name != "label")
        {
            Vector2 spot = SpotOf(name);
            return $"{(int)spot.X},{(int)spot.Y}";
        }

        return _label.Shown is RectF slip ? $"{(int)slip.X},{(int)slip.Y},{(int)slip.Width},{(int)slip.Height}" : "nowhere";
    }
}
