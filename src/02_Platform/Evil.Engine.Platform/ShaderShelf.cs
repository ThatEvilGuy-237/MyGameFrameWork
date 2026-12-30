using System.Reflection;
using System.Text;
using Godot;

namespace Evil.Engine.Platform;

internal sealed class ShaderShelf
{
    private const string FirstLine = "shader_type spatial;\n";
    private const string Include = "#include \"";

    private readonly Assembly _home;

    public ShaderShelf(Assembly home)
    {
        _home = home;
    }

    public Shader Load(string file, params string[] parts)
    {
        StringBuilder first = new StringBuilder(FirstLine);
        foreach (string part in parts)
        {
            first.Append("#define ").Append(part).Append('\n');
        }

        return Made(Read(file).Replace(FirstLine, first.ToString()));
    }

    private static Shader Made(string code)
    {
        Shader shader = new Shader();
        shader.Code = code;
        return shader;
    }

    private string Read(string file)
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

    private string Text(string file)
    {
        using Stream stream = _home.GetManifestResourceStream(file)
            ?? throw new InvalidOperationException($"The engine was built without its shader '{file}'.");
        using StreamReader reader = new StreamReader(stream);
        return reader.ReadToEnd().ReplaceLineEndings("\n");
    }
}
