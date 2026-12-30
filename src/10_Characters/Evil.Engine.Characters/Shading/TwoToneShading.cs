using Evil.Engine.Platform;
using Godot;

namespace Evil.Engine.Characters;

internal class TwoToneShading : ShadedShading
{
    public override string Name => "Two tones";

    private protected override uint Layer => RenderLayers.Characters;

    internal override Shader SurfaceShader(LookShaders shaders, PartDescription part) => shaders.TwoTones;

    internal override void Light(KeyLight key) => key.Shine(true);
}
