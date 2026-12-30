using Evil.Engine.Platform;
using Godot;

namespace Evil.Engine.Characters;

internal sealed class FlatShading : CharacterShading
{
    public override string Name => "Flat";

    internal override Shader SurfaceShader(LookShaders shaders, PartDescription part) => shaders.Flat;

    internal override void Place(MeshInstance3D mesh, ShadowRole role)
    {
        RenderLayers.Move(mesh, RenderLayers.World);
        if (role == ShadowRole.Only)
        {
            mesh.Visible = false;
        }

        mesh.CastShadow = role == ShadowRole.Off ? GeometryInstance3D.ShadowCastingSetting.Off : GeometryInstance3D.ShadowCastingSetting.On;
    }

    internal override void Light(KeyLight key) => key.Shine(false);
}
