using Godot;

namespace Evil.Engine.Characters;

internal abstract class ShadedShading : CharacterShading
{
    private protected abstract uint Layer { get; }

    internal override void Place(MeshInstance3D mesh, ShadowRole role)
    {
        mesh.Layers = Layer;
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
}
