using Evil.Engine.Platform;
using Godot;

namespace Evil.Engine.Characters;

internal class TwoToneShading : CharacterShading
{
    public override string Name => "Two tones";

    internal override Shader SurfaceShader(LookShaders shaders) => shaders.TwoTones;

    internal override void Place(MeshInstance3D mesh, ShadowRole role)
    {
        mesh.Layers = RenderLayers.Characters;
        if (role == ShadowRole.Only)
        {
            mesh.Visible = true;
        }

        mesh.CastShadow = role switch
        {
            ShadowRole.Only => GeometryInstance3D.ShadowCastingSetting.ShadowsOnly,
            ShadowRole.Off => GeometryInstance3D.ShadowCastingSetting.Off,
            _ => GeometryInstance3D.ShadowCastingSetting.On,
        };
    }

    internal override void Light(KeyLight key) => key.Shine(true);
}
