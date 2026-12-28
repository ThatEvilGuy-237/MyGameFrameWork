using Evil.Engine.Platform;
using Godot;

namespace Evil.Engine.Characters;

internal sealed class LifelikeShading : ShadedShading
{
    public override string Name => "Lifelike";

    private protected override uint Layer => RenderLayers.World;

    internal override Shader SurfaceShader(LookShaders shaders) => shaders.Lifelike;

    internal override void Light(KeyLight key) => key.Shine(false);
}
