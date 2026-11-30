namespace Evil.Engine.GodotTests.Walking;

internal sealed class FilledPicture : IDisposable
{
    private readonly Godot.ImageTexture _native;

    public FilledPicture(Godot.Color left, Godot.Color right)
    {
        using Godot.Image image = Godot.Image.CreateEmpty(8, 8, false, Godot.Image.Format.Rgba8);
        image.FillRect(new Godot.Rect2I(0, 0, 4, 8), left);
        image.FillRect(new Godot.Rect2I(4, 0, 4, 8), right);
        _native = Godot.ImageTexture.CreateFromImage(image);
        Texture = new Texture(_native, "walking/filled.png");
    }

    public Texture Texture { get; }

    public void Dispose() => _native.Dispose();
}
