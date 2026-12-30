namespace Evil.Engine.GodotTests.Walking;

internal sealed class RenderedWorld : IDisposable
{
    private readonly Godot.SubViewport _view = new Godot.SubViewport();

    public RenderedWorld(int width, int height)
    {
        Godot.Node host = Stage.Host ?? throw new InvalidOperationException("The runner has not set Stage.Host.");
        _view.Size = new Godot.Vector2I(width, height);
        _view.OwnWorld3D = true;
        _view.RenderTargetUpdateMode = Godot.SubViewport.UpdateMode.Always;
        host.AddChild(_view);
        Root = new WorldObject("drawn");
        _view.AddChild(Root.Node);
        Camera = Root.Add(new Camera());
        Camera.MakeCurrent();
        Air = new Atmosphere();
        Air.Background = Background.Solid(Color.Black);
        Air.AmbientStrength = 0f;
        Air.ToneMapping = ToneMapping.Linear;
        Air.ShowThrough(Camera);
    }

    public WorldObject Root { get; }

    public Camera Camera { get; }

    public Atmosphere Air { get; }

    public void Look(Vector3 from, Vector3 at)
    {
        Camera.Position = from;
        Camera.LookAt(at);
    }

    public Godot.Image Picture()
    {
        Settle(Root.Node);
        Godot.RenderingServer.ForceDraw(false);
        return _view.GetTexture().GetImage() ?? throw new InvalidOperationException("Godot drew nothing: drawing tests need a renderer.");
    }

    public Godot.Color Middle()
    {
        using Godot.Image picture = Picture();
        return picture.GetPixel(picture.GetWidth() / 2, picture.GetHeight() / 2);
    }

    private static void Settle(Godot.Node node)
    {
        if (node is Godot.Node3D placed)
        {
            placed.ForceUpdateTransform();
        }

        if (node is Godot.Skeleton3D rig)
        {
            rig.Notification((int)Godot.Skeleton3D.NotificationUpdateSkeleton);
        }

        foreach (Godot.Node child in node.GetChildren())
        {
            Settle(child);
        }
    }

    public void Dispose()
    {
        _view.GetParent()?.RemoveChild(_view);
        _view.Free();
    }
}
