namespace OrbitDemo;

internal sealed class ShadingScene(string shots) : Scene
{
    private const int FramesPerShot = 8;
    private const float Standing = 0.9f;

    private static readonly ShadingShot[] Shots =
    [
        new ShadingShot("front and three-quarter", new Vector3(0f, 0.5f, 2.3f), new Vector3(0f, 0.45f, 0f), 36f),
        new ShadingShot("face", new Vector3(-0.3f, 0.79f, 0.55f), new Vector3(-0.3f, 0.79f, 0f), 22f),
        new ShadingShot("hand", new Vector3(-0.42f, 0.44f, 0.5f), new Vector3(-0.42f, 0.44f, 0f), 22f),
    ];

    private int _step;
    private int _frames;

    private CharacterShading Shading => CharacterShading.All[_step / Shots.Length];

    private ShadingShot Shot => Shots[_step % Shots.Length];

    protected override void Enter()
    {
        Atmosphere sky = new Atmosphere();
        sky.Background = Background.Solid(Color.FromHex("#707070"));
        sky.AmbientColor = Color.White;
        sky.ToneMapping = ToneMapping.Linear;
        Atmosphere = sky;
        World.Add(new Sun(new Vector3(0.3f, -1f, -0.5f)));
        Box platform = World.Add(new Box(new Vector3(6f, 0.2f, 4f), Color.FromHex("#7A7A7A")));
        platform.Position = new Vector3(0f, -0.1f, 0f);
        Postman(new Vector3(-0.3f, 0f, 0f), 180f).TakeOff("gloves");
        Postman(new Vector3(0.32f, 0f, 0f), 125f);
        Aim();
    }

    protected override void Update(GameTime time)
    {
        _frames++;
        if (_frames == FramesPerShot)
        {
            Game.CaptureFrame(Path.ChangeExtension(shots, null) + $"-{_step / Shots.Length}{_step % Shots.Length}.png");
        }

        if (_frames <= FramesPerShot + 1)
        {
            return;
        }

        _step++;
        _frames = 0;
        if (_step == CharacterShading.All.Count * Shots.Length)
        {
            Game.Exit();
            return;
        }

        Aim();
    }

    protected override void Draw(Canvas canvas)
    {
        canvas.DrawText($"{Shading.Name}: {Shot.View}", new Vector2(20f, 14f), 30f, Color.White, new TextStyle(Outline: 3f, OutlineColor: Color.FromHex("#202020")));
    }

    private CharacterModel Postman(Vector3 place, float turn)
    {
        CharacterModel postman = World.Add(Game.Content.Character("characters/postman"));
        postman.WearOutfit("mail");
        float scale = Standing / postman.Height;
        postman.Scale = new Vector3(scale, scale, scale);
        postman.Position = place;
        postman.RotateY(turn);
        postman.Clips.Hold("stand", 0f);
        return postman;
    }

    private void Aim()
    {
        Game.Characters.Shading = Shading;
        Camera.Position = Shot.Eye;
        Camera.LookAt(Shot.Target);
        Camera.FieldOfView = Shot.FieldOfView;
        Console.WriteLine($"shading: {Shading.Name}, {Shot.View}");
    }
}
