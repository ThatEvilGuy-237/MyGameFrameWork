namespace OrbitDemo;

internal sealed class EffectsFlag : CommandLineFlag
{
    public override string Name => "--effects";

    public override void Read(SampleOptions options, ArgumentQueue arguments) => options.EffectsContent = arguments.ValueFor(Name);
}
