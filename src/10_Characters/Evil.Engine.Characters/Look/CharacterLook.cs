using Evil.Engine.Platform;
using Godot;

namespace Evil.Engine.Characters;

internal sealed class CharacterLook
{
    private static readonly IReadOnlyDictionary<string, string> NoSwaps = new Dictionary<string, string>();

    private readonly Dictionary<MeshInstance3D, PartLook> _parts = new Dictionary<MeshInstance3D, PartLook>();
    private readonly LookKit _kit;
    private readonly PictureBook _pictures;
    private readonly ShaderMaterial _line = new ShaderMaterial();
    private IReadOnlyDictionary<string, string> _swaps = NoSwaps;
    private Color _light = Colors.White;

    public CharacterLook(OutlineDescription outline, LookKit kit, PictureBook pictures, CharacterShading shading)
    {
        _kit = kit;
        _pictures = pictures;
        Shading = shading;
        _line.Shader = kit.Shaders.Line;
        _line.SetShaderParameter("line_color", outline.Colour.ToGodot());
        _line.SetShaderParameter("width", outline.Width);
        _line.SetShaderParameter("least_share", outline.LeastShare);
    }

    public CharacterShading Shading { get; private set; }

    public Color Light
    {
        get => _light;
        set
        {
            _light = value;
            _line.SetShaderParameter(PartLook.Surroundings, value);
            foreach (PartLook part in _parts.Values)
            {
                part.StandIn(value);
            }
        }
    }

    public void Paint(MeshInstance3D mesh, PartDescription part)
    {
        if (part.IsLined)
        {
            mesh.Mesh = _kit.Lines.For(mesh.Mesh);
        }

        PartLook look = new PartLook(mesh, part, _pictures, _kit.Matters);
        look.Restyle(Shading, _kit.Shaders, _line);
        look.Show(_swaps);
        look.StandIn(_light);
        _parts[mesh] = look;
    }

    public void Forget(MeshInstance3D mesh) => _parts.Remove(mesh);

    public void Show(IReadOnlyDictionary<string, string> swaps)
    {
        _swaps = swaps;
        foreach (PartLook part in _parts.Values)
        {
            part.Show(swaps);
        }
    }

    public void Restyle(CharacterShading shading)
    {
        Shading = shading;
        foreach (PartLook part in _parts.Values)
        {
            part.Restyle(shading, _kit.Shaders, _line);
        }
    }
}
