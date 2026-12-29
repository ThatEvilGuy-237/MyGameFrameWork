using Evil.Engine.Platform;
using Godot;

namespace Evil.Engine.Characters;

internal sealed class RealSurface : SurfaceLook
{
    private const string Tone = "tone";

    public RealSurface(string name, MatterDescription matter, PictureBook pictures, MatterShaders shaders)
    {
        Shader shader = shaders.For(matter.Kind);
        HashSet<string> known = Known(shader);
        Material.Shader = shader;
        Material.SetShaderParameter(Tone, new Godot.Color(matter.Tone.X, matter.Tone.Y, matter.Tone.Z));
        foreach (KeyValuePair<string, string> picture in matter.Pictures)
        {
            Require(known, picture.Key, name, matter.Kind);
            Material.SetShaderParameter(picture.Key, pictures.Of(picture.Value).Texture);
        }

        foreach (KeyValuePair<string, float> amount in matter.Amounts)
        {
            Require(known, amount.Key, name, matter.Kind);
            Material.SetShaderParameter(amount.Key, amount.Value);
        }
    }

    public override void Restyle(Shader drawn, Material? line)
    {
    }

    private static HashSet<string> Known(Shader shader)
    {
        HashSet<string> names = new HashSet<string>(StringComparer.Ordinal);
        foreach (Variant uniform in shader.GetShaderUniformList())
        {
            names.Add(uniform.AsGodotDictionary()["name"].AsString());
        }

        return names;
    }

    private static void Require(HashSet<string> known, string given, string surface, MatterKind kind)
    {
        if (!known.Contains(given))
        {
            throw new InvalidDataException($"Character: the surface '{surface}' gives '{given}', which {kind.ToString().ToLowerInvariant()} does not have.");
        }
    }
}
