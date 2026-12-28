using Godot;

namespace Evil.Engine.Characters;

internal abstract class SurfaceLook
{
    public ShaderMaterial Material { get; } = new ShaderMaterial();

    public static SurfaceLook Of(SurfaceDescription surface, PictureBook pictures, MatterShaders matters)
    {
        if (surface.Matter is MatterDescription matter)
        {
            return new RealSurface(surface.Name, matter, pictures, matters);
        }

        return new DrawnSurface(surface, pictures);
    }

    public abstract void Restyle(Shader drawn, Material? line);

    public virtual void Show(IReadOnlyDictionary<string, string> swaps)
    {
    }
}
