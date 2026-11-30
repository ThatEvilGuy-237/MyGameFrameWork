namespace OrbitDemo;

internal sealed class ChaseCamera
{
    private const float Behind = 4.4f;
    private const float Above = 2.3f;
    private const float Ahead = 8f;
    private const float LookHeight = 1.6f;
    private const float Sharpness = 6f;

    private readonly Camera _camera;
    private readonly WorldObject _hero;
    private Vector3 _eye;
    private Vector3 _aim;

    public ChaseCamera(Camera camera, WorldObject hero)
    {
        _camera = camera;
        _hero = hero;
        camera.FieldOfView = 60f;
        camera.Near = 0.1f;
        camera.Far = 120f;
        _eye = Eye();
        _aim = Aim();
        Place();
    }

    public void Follow(float seconds)
    {
        _eye = Smoothing.Toward(_eye, Eye(), Sharpness, seconds);
        _aim = Smoothing.Toward(_aim, Aim(), Sharpness, seconds);
        Place();
    }

    private Vector3 Along => Vector3.Normalize(new Vector3(_hero.Forward.X, 0f, _hero.Forward.Z));

    private Vector3 Eye() => _hero.WorldPosition - (Along * Behind) + new Vector3(0f, Above, 0f);

    private Vector3 Aim() => _hero.WorldPosition + (Along * Ahead) + new Vector3(0f, LookHeight, 0f);

    private void Place()
    {
        _camera.Position = _eye;
        _camera.LookAt(_aim);
    }
}
