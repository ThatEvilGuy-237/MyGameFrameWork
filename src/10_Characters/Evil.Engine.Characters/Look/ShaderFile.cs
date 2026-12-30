using System.Text;
using Godot;

namespace Evil.Engine.Characters;

internal static class ShaderFile
{
    private const string FirstLine = "shader_type spatial;\n";
    private const string Include = "#include \"";

    public static Shader Load(string file) => Made(Read(file));

    public static Shader Load(string file, string part) => Made(Read(file).Replace(FirstLine, $"{FirstLine}#define {part}\n"));

    private static string Read(string file)
    {
        StringBuilder code = new StringBuilder();
        foreach (string line in Text(file).Split('\n'))
        {
            if (line.StartsWith(Include, StringComparison.Ordinal))
            {
                code.Append(Read(line[Include.Length..].TrimEnd('"')));
            }
            else
            {
                code.Append(line).Append('\n');
            }
        }

        return code.ToString();
    }

    private static string Text(string file)
    {
        using Stream stream = typeof(ShaderFile).Assembly.GetManifestResourceStream(file)
            ?? throw new InvalidOperationException($"The engine was built without its shader '{file}'.");
        using StreamReader reader = new StreamReader(stream);
        return reader.ReadToEnd().ReplaceLineEndings("\n");
    }

    private static Shader Made(string code)
    {
        Shader shader = new Shader();
        shader.Code = code;
        return shader;
    }
}
