using Godot;

namespace Evil.Engine.Characters;

internal sealed class OutlinedLifelikeShading : LifelikeShading
{
    public override string Name => "Lifelike and outline";

    internal override Shader SurfaceShader(LookShaders shaders, PartDescription part) =>
        part.TakesShadow ? shaders.LifelikeWithEdge : shaders.LifelikeFaceWithEdge;

    internal override Material? Line(PartDescription part, ShaderMaterial line) => part.IsLined ? line : null;
}
