using Godot;

namespace Evil.Engine.Characters;

internal sealed class PartLook
{
    public const string Surroundings = "surroundings";

    private readonly MeshInstance3D _mesh;
    private readonly PartDescription _part;
    private readonly List<SurfaceLook> _surfaces = new List<SurfaceLook>();

    public PartLook(MeshInstance3D mesh, PartDescription part, PictureBook pictures, MatterShaders matters)
    {
        _mesh = mesh;
        _part = part;
        if (part.Shadow == ShadowRole.Only)
        {
            return;
        }

        if (mesh.Mesh.GetSurfaceCount() != part.Surfaces.Count)
        {
            throw new InvalidDataException($"Character: the part '{part.Name}' has {mesh.Mesh.GetSurfaceCount()} surfaces in its file, its description lists {part.Surfaces.Count}.");
        }

        for (int index = 0; index < part.Surfaces.Count; index++)
        {
            SurfaceLook surface = SurfaceLook.Of(part.Surfaces[index], pictures, matters);
            mesh.SetSurfaceOverrideMaterial(index, surface.Material);
            _surfaces.Add(surface);
        }
    }

    public void Show(IReadOnlyDictionary<string, string> swaps)
    {
        foreach (SurfaceLook surface in _surfaces)
        {
            surface.Show(swaps);
        }
    }

    public void StandIn(Color light)
    {
        foreach (SurfaceLook surface in _surfaces)
        {
            surface.Material.SetShaderParameter(Surroundings, light);
        }
    }

    public void Restyle(CharacterShading shading, LookShaders shaders, ShaderMaterial line)
    {
        shading.Place(_mesh, _part.Shadow);
        Shader shader = shading.SurfaceShader(shaders, _part);
        Material? next = shading.Line(_part, line);
        foreach (SurfaceLook surface in _surfaces)
        {
            surface.Restyle(shader, next);
        }
    }
}
