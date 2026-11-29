using System.Globalization;

namespace OrbitDemo;

internal sealed class ExitCodeFlag : CommandLineFlag
{
    public override string Name => "--exit-code";

    public override void Read(SampleOptions options, ArgumentQueue arguments) =>
        options.ExitCode = int.Parse(arguments.ValueFor(Name), CultureInfo.InvariantCulture);
}
