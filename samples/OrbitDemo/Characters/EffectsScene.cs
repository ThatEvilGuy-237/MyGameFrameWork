namespace OrbitDemo;

internal sealed class EffectsScene(string shots) : PictureScene(shots, FramesPerShot)
{
    private const int FramesPerShot = 5;
    private const float Strength = 0.75f;

    private readonly List<CharacterModel> _people = new List<CharacterModel>();

    protected override int Steps => BodyEffect.All.Count + 2;

    protected override string Mark => $"{Step}";

    private BodyEffect? Effect => Step == 0 || Step == Steps - 1 ? null : BodyEffect.All[Step - 1];

    protected override void Enter()
    {
        Game.Characters.Shading = CharacterShading.LifelikeAndOutline;
        Atmosphere = Dark();
        Box floor = World.Add(new Box(new Vector3(9f, 0.1f, 9f), Color.FromHex("#5A4A40")));
        floor.Position = new Vector3(0f, -0.05f, 0f);
        Box wall = World.Add(new Box(new Vector3(9f, 5f, 0.1f), Color.FromHex("#6B3B36")));
        wall.Position = new Vector3(0f, 2.5f, -2.2f);
        Hang(new Vector3(-2.2f, 2.3f, 1.2f), Lamp.Warm(7f), 5f);
        Hang(new Vector3(2.4f, 2.2f, 0.4f), Lamp.Cool(7f), 3f);
        Stand("characters/postman", "mail", new Vector3(-0.72f, 0f, 0f), 172f);
        Stand("characters/strongman", "ring", new Vector3(0.72f, 0f, 0f), 196f);
        Camera.Position = new Vector3(0.1f, 1.45f, 4.6f);
        Camera.LookAt(new Vector3(0f, 1.16f, 0f));
        Camera.FieldOfView = 33f;
        Show();
    }

    private static Atmosphere Dark()
    {
        Atmosphere air = new Atmosphere();
        air.Background = Background.Solid(Color.FromHex("#050506"));
        air.AmbientColor = Color.FromHex("#C6C7CB");
        air.AmbientStrength = 0.10f;
        air.ToneMapping = ToneMapping.Filmic;
        air.Glow = 0.5f;
        return air;
    }

    private void Hang(Vector3 place, Lamp lamp, float strength)
    {
        lamp.Position = place;
        lamp.Intensity = strength;
        World.Add(lamp);
    }

    private void Stand(string package, string outfit, Vector3 place, float turn)
    {
        CharacterModel person = World.Add(Game.Content.Character(package));
        person.WearOutfit(outfit);
        person.Position = place;
        person.RotateY(turn);
        person.Clips.Hold("stand", 0f);
        _people.Add(person);
    }

    protected override void Show()
    {
        foreach (CharacterModel person in _people)
        {
            person.Effects.Clear();
            if (Effect is BodyEffect effect)
            {
                person.Effects[effect] = Strength;
            }
        }

        Console.WriteLine($"effects: {Effect?.Name ?? "none"}");
    }
}
