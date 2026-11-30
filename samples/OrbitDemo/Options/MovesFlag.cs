namespace OrbitDemo;

internal sealed class MovesFlag : CommandLineFlag
{
    public override string Name => "--moves";

    public override void Read(SampleOptions options, ArgumentQueue arguments) => options.MovesPackage = arguments.ValueFor(Name);
}
