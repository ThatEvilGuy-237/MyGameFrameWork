namespace OrbitDemo;

public partial class Main : GameMain
{
    protected override GameHost CreateGame()
    {
        SampleOptions options = SampleOptions.Parse(Arguments);
        if (options.ShadingContent is not null)
        {
            return ShadingDemo(options);
        }

        if (options.EffectsContent is not null)
        {
            return EffectsDemo(options);
        }

        if (options.WalkPackage is not null)
        {
            return StreetDemo(options);
        }

        return options.MovesPackage is not null ? MovesDemo(options) : OrbitGame(options);
    }

    private static GameHost OrbitGame(SampleOptions options)
    {
        Scene first = options.Art ? new ArtScene() : new OrbitScene(options);
        WindowSettings window = new WindowSettings("Evil Engine orbit demo", 1280, 720, ScalesWithWindow: options.FeedFolder is not null);
        GameBuilder builder = GameBuilder.Create(window)
            .ClearColor(Color.FromHex("#1B2A2A"))
            .Content("res://content")
            .Start(first);

        if (options.CapturePath is not null)
        {
            builder.CaptureAndExit(options.CapturePath, options.Driven ? 20000 : options.CaptureFrame);
        }

        return builder.Build();
    }

    private static GameHost StreetDemo(SampleOptions options)
    {
        string shots = options.CapturePath ?? throw new ArgumentException("--street needs --capture <file.png>: the walk saves its pictures next to it.");
        StreetWalk walk = new StreetWalk(options.WalkPackage!, shots);
        return GameBuilder.Create(new WindowSettings("Evil Engine street demo", 1280, 720, ScalesWithWindow: true))
            .Graphics(new GraphicsSettings(EdgeSmoothing.X4, PictureSmoothing.Off, 1.5f))
            .Content("res://content")
            .Start(new StreetScene(walk))
            .Build();
    }

    private static GameHost MovesDemo(SampleOptions options)
    {
        string shots = options.CapturePath ?? throw new ArgumentException("--moves needs --capture <file.png>: each move saves its picture next to it.");
        return GameBuilder.Create(new WindowSettings("Evil Engine moves demo", 1280, 720))
            .Content("res://content")
            .Start(new MovesScene(options.MovesPackage!, shots))
            .Build();
    }

    private static GameHost EffectsDemo(SampleOptions options)
    {
        string shots = options.CapturePath ?? throw new ArgumentException("--effects needs --capture <file.png>: the scene saves its pictures next to it.");
        return GameBuilder.Create(new WindowSettings("Evil Engine effects demo", 1280, 720))
            .Graphics(new GraphicsSettings(EdgeSmoothing.X4, PictureSmoothing.Off, 1f))
            .Content(options.EffectsContent!)
            .Start(new EffectsScene(shots))
            .Build();
    }

    private static GameHost ShadingDemo(SampleOptions options)
    {
        string shots = options.CapturePath ?? throw new ArgumentException("--shading needs --capture <file.png>: the scene saves its pictures next to it.");
        return GameBuilder.Create(new WindowSettings("Evil Engine shading demo", 1280, 720))
            .Content(options.ShadingContent!)
            .Start(new ShadingScene(shots))
            .Build();
    }
}
