using Evil.Engine.Platform;
using Godot;

namespace Evil.Engine.World;

internal static class PictureShaders
{
    private static readonly ShaderShelf Shelf = new ShaderShelf(typeof(PictureShaders).Assembly);
    private static readonly Dictionary<string, WeakReference<Shader>> Made = new Dictionary<string, WeakReference<Shader>>(StringComparer.Ordinal);

    public static ShaderMaterial Paint(string name)
    {
        ShaderMaterial paint = new ShaderMaterial();
        paint.Shader = For(name);
        return paint;
    }

    private static Shader For(string name)
    {
        if (Made.TryGetValue(name, out WeakReference<Shader>? kept) && kept.TryGetTarget(out Shader? still) && GodotObject.IsInstanceValid(still))
        {
            return still;
        }

        Shader shader = Shelf.Load($"{name}.gdshader");
        Made[name] = new WeakReference<Shader>(shader);
        return shader;
    }
}
