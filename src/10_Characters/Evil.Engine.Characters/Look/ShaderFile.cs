using Godot;

namespace Evil.Engine.Characters;

internal static class ShaderFile
{
    public static Shader Load(string file)
    {
        using Stream stream = typeof(ShaderFile).Assembly.GetManifestResourceStream(file)
            ?? throw new InvalidOperationException($"The engine was built without its shader '{file}'.");
        using StreamReader reader = new StreamReader(stream);
        Shader shader = new Shader();
        shader.Code = reader.ReadToEnd();
        return shader;
    }
}
