namespace Evil.Engine.GodotTests.Screen;

internal sealed class TestPicture : IDisposable
{
    private readonly Godot.ImageTexture _native;

    public TestPicture(int width, int height)
    {
        Godot.Image image = Godot.Image.CreateEmpty(width, height, false, Godot.Image.Format.Rgba8);
        _native = Godot.ImageTexture.CreateFromImage(image);
        image.Dispose();
        Texture = new Texture(_native, "ui/test.png");
    }

    public Texture Texture { get; }

    public void Dispose() => _native.Dispose();
}
