using Godot;

namespace Evil.Engine.Screen;

internal sealed class TextSheetShader
{
    public const string Letters = "letters";
    public const string Outline = "outline";

    private const string Code = """
        shader_type canvas_item;
        render_mode unshaded;

        uniform sampler2D drawn : hint_screen_texture, repeat_disable, filter_nearest;
        uniform vec4 letters;
        uniform vec4 outline;

        void fragment() {
            vec4 marks = textureLod(drawn, SCREEN_UV, 0.0);
            float letter = marks.g * letters.a;
            float band = marks.r * outline.a;
            float shown = letter + band;
            vec3 tone = shown > 0.0001 ? (letters.rgb * letter + outline.rgb * band) / shown : vec3(0.0);
            COLOR *= vec4(tone, shown);
        }
        """;

    public TextSheetShader()
    {
        Native = new Shader();
        Native.Code = Code;
    }

    public Shader Native { get; }

    public void Close() => Native.Dispose();
}
