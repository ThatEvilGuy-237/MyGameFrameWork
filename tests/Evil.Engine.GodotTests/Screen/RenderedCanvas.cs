namespace Evil.Engine.GodotTests.Screen;

internal sealed class RenderedCanvas : IDisposable
{
    private readonly Godot.SubViewport _view = new Godot.SubViewport();
    private readonly GodotCanvasTarget _target;

    public RenderedCanvas(int width, int height)
    {
        Godot.Node host = Stage.Host ?? throw new InvalidOperationException("The runner has not set Stage.Host.");
        _view.Size = new Godot.Vector2I(width, height);
        _view.RenderTargetUpdateMode = Godot.SubViewport.UpdateMode.Always;
        Godot.Node2D overlay = new Godot.Node2D();
        _view.AddChild(overlay);
        host.AddChild(_view);
        _target = new GodotCanvasTarget(overlay);
        Canvas = new Canvas(_target);
        Canvas.Begin(new Vector2(width, height));
    }

    public Canvas Canvas { get; }

    public Godot.Image Render()
    {
        Canvas.End();
        Godot.RenderingServer.ForceDraw(false);
        Godot.Image? picture = _view.GetTexture().GetImage();
        if (picture is null || picture.IsEmpty())
        {
            throw new InvalidOperationException("Godot drew nothing: drawing tests need a renderer, run them with --drawing and without --headless.");
        }

        return picture;
    }

    public void Dispose()
    {
        _target.Close();
        _view.GetParent()?.RemoveChild(_view);
        _view.Free();
    }
}
