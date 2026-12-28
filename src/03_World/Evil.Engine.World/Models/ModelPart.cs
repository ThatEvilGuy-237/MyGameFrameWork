using Godot;

namespace Evil.Engine.World;

public sealed class ModelPart : MeshObject
{
    private Material? _material;

    internal ModelPart(MeshInstance3D node)
        : base(node, node.Name.ToString())
    {
    }

    public Material? Material
    {
        get => _material;
        set
        {
            _material = value;
            Instance.MaterialOverride = value?.Native;
        }
    }

    public IReadOnlyList<string> Surfaces
    {
        get
        {
            List<string> names = new List<string>();
            for (int index = 0; index < Instance.Mesh.GetSurfaceCount(); index++)
            {
                names.Add(NameOf(index));
            }

            return names;
        }
    }

    public void Dress(string surface, Material? material)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(surface);
        bool found = false;
        for (int index = 0; index < Instance.Mesh.GetSurfaceCount(); index++)
        {
            if (NameOf(index) == surface)
            {
                Instance.SetSurfaceOverrideMaterial(index, material?.Native);
                found = true;
            }
        }

        if (!found)
        {
            throw new ArgumentException($"The model part '{Name}' has no surface named '{surface}'. It has: {string.Join(", ", Surfaces)}.", nameof(surface));
        }
    }

    private string NameOf(int surface) => Instance.Mesh.SurfaceGetMaterial(surface)?.ResourceName ?? string.Empty;
}
