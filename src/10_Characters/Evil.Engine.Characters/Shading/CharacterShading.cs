using Godot;

namespace Evil.Engine.Characters;

public abstract class CharacterShading
{
    private protected CharacterShading()
    {
    }

    public static CharacterShading Flat { get; } = new FlatShading();

    public static CharacterShading TwoTones { get; } = new TwoToneShading();

    public static CharacterShading TwoTonesAndOutline { get; } = new OutlinedShading();

    public static CharacterShading Lifelike { get; } = new LifelikeShading();

    public static CharacterShading LifelikeAndOutline { get; } = new OutlinedLifelikeShading();

    public static IReadOnlyList<CharacterShading> All { get; } = [Flat, TwoTones, TwoTonesAndOutline, Lifelike, LifelikeAndOutline];

    public abstract string Name { get; }

    public override string ToString() => Name;

    internal abstract Shader SurfaceShader(LookShaders shaders, PartDescription part);

    internal abstract void Place(MeshInstance3D mesh, ShadowRole role);

    internal abstract void Light(KeyLight key);

    internal virtual Material? Line(PartDescription part, ShaderMaterial line) => null;
}
