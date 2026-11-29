using Godot;

namespace Evil.Engine.Screen;

internal sealed class TextSheet
{
    public static readonly Godot.Color LetterMark = new Godot.Color(0f, 1f, 0f);
    public static readonly Godot.Color OutlineMark = new Godot.Color(1f, 0f, 0f);

    private const float Margin = 10f;

    private readonly Rid _group;
    private readonly ShaderMaterial _material;

    public TextSheet(Rid parent, TextSheetShader shader)
    {
        _group = RenderingServer.CanvasItemCreate();
        RenderingServer.CanvasItemSetParent(_group, parent);
        RenderingServer.CanvasItemSetCanvasGroupMode(_group, RenderingServer.CanvasGroupMode.Transparent, Margin, true, Margin, false);
        _material = new ShaderMaterial();
        _material.Shader = shader.Native;
        RenderingServer.CanvasItemSetMaterial(_group, _material.GetRid());
        Content = RenderingServer.CanvasItemCreate();
        RenderingServer.CanvasItemSetParent(Content, _group);
        RenderingServer.CanvasItemSetDefaultTextureFilter(Content, RenderingServer.CanvasItemTextureFilter.LinearWithMipmaps);
    }

    public Rid Content { get; }

    public void Show(int order, Godot.Color letters, Godot.Color outline, Transform2D transform)
    {
        _material.SetShaderParameter(TextSheetShader.Letters, letters);
        _material.SetShaderParameter(TextSheetShader.Outline, outline);
        RenderingServer.CanvasItemSetDrawIndex(_group, order);
        RenderingServer.CanvasItemSetVisible(_group, true);
        RenderingServer.CanvasItemAddSetTransform(Content, transform);
    }

    public void Hide()
    {
        RenderingServer.CanvasItemClear(Content);
        RenderingServer.CanvasItemSetVisible(_group, false);
    }

    public void Close()
    {
        RenderingServer.FreeRid(Content);
        RenderingServer.FreeRid(_group);
        _material.Dispose();
    }
}
