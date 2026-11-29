namespace OrbitDemo;

internal sealed class FeedFlag : CommandLineFlag
{
    public override string Name => "--feed";

    public override void Read(SampleOptions options, ArgumentQueue arguments) => options.FeedFolder = arguments.ValueFor(Name);
}
