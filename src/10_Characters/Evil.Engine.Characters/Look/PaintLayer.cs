using Evil.Engine.Platform;
using Godot;
using Vector4 = System.Numerics.Vector4;

namespace Evil.Engine.Characters;

internal sealed class PaintLayer
{
    private readonly ShaderMaterial _material;
    private readonly string _slot;
    private readonly PaintDescription _paint;
    private readonly PictureBook _pictures;
    private string _shown;

    public PaintLayer(ShaderMaterial material, string slot, PaintDescription paint, PictureBook pictures)
    {
        _material = material;
        _slot = slot;
        _paint = paint;
        _pictures = pictures;
        _shown = paint.Picture;
        _pictures.Of(_shown);
    }

    public void Write()
    {
        _material.SetShaderParameter($"{_slot}_weight", Channel(_paint.Weight));
        _material.SetShaderParameter($"{_slot}_shade_tint", _paint.ShadeTint.ToGodot());
        _material.SetShaderParameter($"{_slot}_lit_only", _paint.LitOnly ? 1f : 0f);
        _material.SetShaderParameter($"{_slot}_amount", 1f);
        Draw();
    }

    public void Show(IReadOnlyDictionary<string, string> swaps)
    {
        _shown = swaps.TryGetValue(_paint.Picture, out string? other) ? other : _paint.Picture;
        Draw();
    }

    private void Draw()
    {
        LookPicture picture = _pictures.Of(_shown);
        Vector4 region = picture.Region;
        _material.SetShaderParameter(_slot, picture.Texture);
        _material.SetShaderParameter($"{_slot}_region", new Godot.Vector4(region.X, region.Y, region.Z, region.W));
    }

    private static Godot.Vector4 Channel(PaintWeight weight) => weight switch
    {
        PaintWeight.Front => new Godot.Vector4(1f, 0f, 0f, 0f),
        PaintWeight.Back => new Godot.Vector4(0f, 1f, 0f, 0f),
        _ => new Godot.Vector4(0f, 0f, 0f, 0f),
    };
}
