namespace OrbitDemo;

internal sealed class GreyStage(float width, float depth)
{
    public Atmosphere Sky()
    {
        Atmosphere sky = new Atmosphere();
        sky.Background = Background.Solid(Color.FromHex("#707070"));
        sky.AmbientColor = Color.White;
        sky.ToneMapping = ToneMapping.Linear;
        return sky;
    }

    public void Build(WorldObject world)
    {
        world.Add(new Sun(new Vector3(0.3f, -1f, -0.5f)));
        Box platform = world.Add(new Box(new Vector3(width, 0.2f, depth), Color.FromHex("#7A7A7A")));
        platform.Position = new Vector3(0f, -0.1f, 0f);
    }
}
