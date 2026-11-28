namespace OrbitDemo;

internal sealed class ArtFlag : CommandLineFlag
{
    public override string Name => "--art";

    public override void Read(SampleOptions options, ArgumentQueue arguments) => options.Art = true;
}
