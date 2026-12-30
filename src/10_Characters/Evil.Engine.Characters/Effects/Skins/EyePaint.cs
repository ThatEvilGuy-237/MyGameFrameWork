using Godot;

namespace Evil.Engine.Characters;

internal sealed class EyePaint
{
    private static readonly string[] Told = ["paint_a", "paint_a_region"];

    private ShaderMaterial? _eyes;

    public void Of(MeshInstance3D mesh) => _eyes = mesh.GetSurfaceOverrideMaterial(0) as ShaderMaterial;

    public void Write(ShaderMaterial onto)
    {
        if (_eyes is null)
        {
            return;
        }

        foreach (string name in Told)
        {
            Variant value = _eyes.GetShaderParameter(name);
            if (value.VariantType != Variant.Type.Nil)
            {
                onto.SetShaderParameter(name, value);
            }
        }
    }
}
