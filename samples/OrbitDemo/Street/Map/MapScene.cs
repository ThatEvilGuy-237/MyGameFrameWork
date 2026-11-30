using System.Diagnostics;

namespace OrbitDemo;

internal sealed class MapScene(StreetWalk walk) : Scene, IWalkSpots
{
    private MapPlaces _places = null!;
    private SignLabel _label = null!;
    private MapPlace? _under;

    protected override void Enter()
    {
        Stopwatch watch = Stopwatch.StartNew();
        Atmosphere = new NightAir(70f, 130f).Make();
        World.Add(new Sun(new Vector3(0.3f, -1f, -0.4f))).Intensity = 0.4f;
        _places = new MapPlaces(World, Game.Content);
        new MapCity(World, new Random(1910)).Build(12f, -82f);
        Party(3);
        Camera.FieldOfView = 33f;
        Camera.Near = 1f;
        Camera.Far = 250f;
        Vector3 aim = _places.Start.Position + new Vector3(0f, 0f, -16f);
        Camera.Position = aim + new Vector3(0f, 33f, 44f);
        Camera.LookAt(aim);
        _label = new SignLabel(Game.Content.Font("fonts/Lato-Bold.ttf"), "UNDER THE POINTER", "a place of the map");
        Console.WriteLine($"map: built in {watch.ElapsedMilliseconds} ms, {new Census(World).Solids} solids and pictures, a party of 3");
    }

    protected override void Resume()
    {
        Console.WriteLine($"map: shown again as it was, {new Census(World).Solids} solids and pictures, nothing built");
    }

    protected override void Update(GameTime time)
    {
        walk.Update(Game, this);
        MapPlace? under = Pick(Game.Mouse.Position)?.Target.SelfOrAncestor<MapPlace>();
        if (!ReferenceEquals(under, _under))
        {
            _under?.Light(false);
            under?.Light(true);
            _under = under;
            Console.WriteLine($"map: under the pointer: {under?.Name ?? "nothing"}");
        }

        if (Game.Keyboard.WasPressed(Key.M))
        {
            Game.Scenes.SetAside();
        }
    }

    protected override void Draw(Canvas canvas)
    {
        if (_under is not null)
        {
            _label.Draw(canvas, Camera, _under.Sign, _under.Sign.WorldPosition);
        }

        walk.Draw(canvas, Game.Mouse.Position);
    }

    public Vector2 SpotOf(string name) => Camera.WorldToScreen(_places.Named(name).Top);

    public string Tell(string name) => $"{(int)SpotOf(name).X},{(int)SpotOf(name).Y}";

    private void Party(int heroes)
    {
        Hero party = new Hero(Game.Content, walk.Package);
        for (int hero = 0; hero < heroes; hero++)
        {
            CharacterModel member = party.Dressed(World);
            member.Position = _places.Start.Top + new Vector3((hero - 1) * 0.8f, 0f, 0f);
            member.RotateY(180f);
            member.Clips.Play("stand", hero * 0.7f);
        }
    }
}
