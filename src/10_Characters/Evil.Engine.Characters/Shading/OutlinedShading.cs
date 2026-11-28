using Godot;

namespace Evil.Engine.Characters;

internal sealed class OutlinedShading : TwoToneShading
{
    public override string Name => "Two tones and outline";

    internal override Material? Line(PartDescription part, ShaderMaterial line) =>
        part.Outline && part.Shadow != ShadowRole.Only ? line : null;
}
