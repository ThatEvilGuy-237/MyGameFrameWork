namespace Evil.Engine.Characters;

internal sealed record PartDescription(string Name, bool Outline, ShadowRole Shadow, bool TakesShadow, IReadOnlyList<SurfaceDescription> Surfaces)
{
    public bool IsLined => Outline && Shadow != ShadowRole.Only;
}
