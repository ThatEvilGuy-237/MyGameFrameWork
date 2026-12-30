using Godot;

namespace Evil.Engine.Characters;

internal sealed class SkinStack
{
    private const string EyesPart = "eyes";
    private const string GlowColour = "glow_color";
    private const string GlowAmount = "glow_amount";
    private const float Roomy = 1.2f;

    private readonly Dictionary<MeshInstance3D, PartKind> _parts = new Dictionary<MeshInstance3D, PartKind>();
    private readonly Dictionary<PartKind, ShaderMaterial?> _first = new Dictionary<PartKind, ShaderMaterial?>();
    private readonly Dictionary<EffectDress, LineGlow> _glows = new Dictionary<EffectDress, LineGlow>();
    private readonly List<EffectSkin> _skins = new List<EffectSkin>();
    private readonly EyePaint _eyes = new EyePaint();
    private readonly ShaderMaterial _line;

    public SkinStack(ShaderMaterial line) => _line = line;

    public MeshInstance3D? Eyes { get; private set; }

    public void Cover(MeshInstance3D mesh, PartDescription part)
    {
        PartKind kind = part.Name == EyesPart ? PartKind.Eyes : part.IsLined ? PartKind.Lined : PartKind.Plain;
        _parts[mesh] = kind;
        if (kind == PartKind.Eyes)
        {
            Eyes = mesh;
            _eyes.Of(mesh);
        }

        Lay(mesh, kind);
    }

    public void Forget(MeshInstance3D mesh) => _parts.Remove(mesh);

    public void Put(IReadOnlyList<EffectSkin> skins)
    {
        _skins.AddRange(skins);
        Link();
    }

    public void Drop(IReadOnlyList<EffectSkin> skins)
    {
        foreach (EffectSkin skin in skins)
        {
            _skins.Remove(skin);
        }

        Link();
    }

    public void FollowEyes()
    {
        foreach (EffectSkin skin in _skins)
        {
            if (skin.For(PartKind.Eyes) is ShaderMaterial material)
            {
                _eyes.Write(material);
            }
        }
    }

    public void Glow(EffectDress dress, LineGlow? glow, float force)
    {
        _glows.Remove(dress);
        if (glow is not null)
        {
            _glows[dress] = glow with { Amount = glow.Amount * force };
        }

        LineGlow most = new LineGlow(Vector3.Zero, 0f);
        foreach (LineGlow one in _glows.Values)
        {
            most = one.Amount > most.Amount ? one : most;
        }

        _line.SetShaderParameter(GlowColour, most.Colour);
        _line.SetShaderParameter(GlowAmount, most.Amount);
    }

    private void Link()
    {
        foreach (PartKind kind in Enum.GetValues<PartKind>())
        {
            _first[kind] = Chained(kind);
        }

        FollowEyes();
        foreach (KeyValuePair<MeshInstance3D, PartKind> part in _parts)
        {
            Lay(part.Key, part.Value);
        }
    }

    private ShaderMaterial? Chained(PartKind kind)
    {
        ShaderMaterial? first = null;
        ShaderMaterial? last = null;
        foreach (EffectSkin skin in _skins)
        {
            if (skin.For(kind) is not ShaderMaterial material)
            {
                continue;
            }

            material.NextPass = null;
            first ??= material;
            if (last is not null)
            {
                last.NextPass = material;
            }

            last = material;
        }

        return first;
    }

    private void Lay(MeshInstance3D mesh, PartKind kind)
    {
        ShaderMaterial? first = _first.GetValueOrDefault(kind);
        mesh.MaterialOverlay = first;
        mesh.ExtraCullMargin = first is null ? 0f : Roomy;
    }
}
