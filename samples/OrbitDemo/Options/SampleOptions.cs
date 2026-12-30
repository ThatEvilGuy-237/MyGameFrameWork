namespace OrbitDemo;

internal sealed class SampleOptions
{
    private const string Usage = "Use --capture <file.png> [--frame <n>] [--drive] [--record-audio <file.wav>] [--art] [--shading <content folder with characters/postman>] [--effects <content folder with characters/postman and characters/strongman>] [--feed <folder for its pictures>] [--exit-code <0 to 125>] [--street <character package with a walk clip>] [--moves <character package with clips that travel>].";

    private static readonly CommandLineFlag[] Flags = [new CaptureFlag(), new FrameFlag(), new DriveFlag(), new RecordAudioFlag(), new ArtFlag(), new ShadingFlag(), new EffectsFlag(), new FeedFlag(), new ExitCodeFlag(), new StreetFlag(), new MovesFlag()];

    public string? CapturePath { get; set; }

    public int CaptureFrame { get; set; } = 90;

    public bool Driven { get; set; }

    public bool Art { get; set; }

    public string? ShadingContent { get; set; }

    public string? EffectsContent { get; set; }

    public string? RecordAudioPath { get; set; }

    public string? FeedFolder { get; set; }

    public string? WalkPackage { get; set; }

    public string? MovesPackage { get; set; }

    public int ExitCode { get; set; }

    public static SampleOptions Parse(IReadOnlyList<string> args)
    {
        SampleOptions options = new SampleOptions();
        ArgumentQueue arguments = new ArgumentQueue(args);
        while (arguments.TryTake(out string? argument))
        {
            FlagFor(argument).Read(options, arguments);
        }

        return options;
    }

    private static CommandLineFlag FlagFor(string argument)
    {
        foreach (CommandLineFlag flag in Flags)
        {
            if (flag.Name == argument)
            {
                return flag;
            }
        }

        throw new ArgumentException($"Unknown argument '{argument}'. {Usage}");
    }
}
