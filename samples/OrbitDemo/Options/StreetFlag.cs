namespace OrbitDemo;

internal sealed class StreetFlag : CommandLineFlag
{
    public override string Name => "--street";

    public override void Read(SampleOptions options, ArgumentQueue arguments) => options.WalkPackage = arguments.ValueFor(Name);
}
