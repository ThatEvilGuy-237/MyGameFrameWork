namespace OrbitDemo;

internal sealed class ShadingFlag : CommandLineFlag
{
    public override string Name => "--shading";

    public override void Read(SampleOptions options, ArgumentQueue arguments) => options.ShadingContent = arguments.ValueFor(Name);
}
