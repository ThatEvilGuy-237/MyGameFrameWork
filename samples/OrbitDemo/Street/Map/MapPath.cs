namespace OrbitDemo;

internal sealed class MapPath(WorldObject world)
{
    private static readonly Color Plain = Color.FromHex("#38373E");
    private static readonly Color Lit = Color.FromHex("#CFA265");

    public void Join(Vector3 from, Vector3 to, bool lit)
    {
        Vector3 along = to - from;
        float width = lit ? 2f : 1.7f;
        Floor strip = world.Add(new Floor(new Vector2(width, along.Length()), lit ? Lit : Plain));
        strip.Material.Roughness = 1f;
        strip.Position = ((from + to) / 2f) + new Vector3(0f, lit ? 0.03f : 0.02f, 0f);
        strip.RotateY(Angle.ToDegrees(MathF.Atan2(-along.X, -along.Z)));
        strip.Pickable = false;
    }
}
