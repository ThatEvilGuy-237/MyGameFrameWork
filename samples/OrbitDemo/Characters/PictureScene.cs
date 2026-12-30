namespace OrbitDemo;

internal abstract class PictureScene(string pictures, int framesEach) : Scene
{
    private int _frames;

    protected int Step { get; private set; }

    protected abstract int Steps { get; }

    protected abstract string Mark { get; }

    protected override void Update(GameTime time)
    {
        _frames++;
        if (_frames == framesEach)
        {
            Game.CaptureFrame(Path.ChangeExtension(pictures, null) + $"-{Mark}.png");
        }

        if (_frames <= framesEach + 1)
        {
            return;
        }

        Step++;
        _frames = 0;
        if (Step == Steps)
        {
            Game.Exit();
            return;
        }

        Show();
    }

    protected abstract void Show();
}
