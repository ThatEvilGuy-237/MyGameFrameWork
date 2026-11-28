namespace Evil.Engine.Characters;

internal readonly record struct PlaceKey(int X, int Y, int Z)
{
    private const float Grain = 10000f;

    public static PlaceKey Of(Godot.Vector3 place) =>
        new PlaceKey((int)MathF.Round(place.X * Grain), (int)MathF.Round(place.Y * Grain), (int)MathF.Round(place.Z * Grain));
}
