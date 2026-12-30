using Evil.Engine.Platform;
using Godot;

namespace Evil.Engine.Characters;

internal static class ShaderFile
{
    private static readonly ShaderShelf Shelf = new ShaderShelf(typeof(ShaderFile).Assembly);

    public static Shader Load(string file, params string[] parts) => Shelf.Load(file, parts);
}
