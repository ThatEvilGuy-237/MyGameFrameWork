using Godot;

namespace Evil.Engine.Characters;

internal sealed partial class ShadingFollower : Node
{
    private readonly CharacterLighting? _lighting;
    private readonly CharacterLook? _look;

    public ShadingFollower()
    {
    }

    public ShadingFollower(CharacterLighting lighting, CharacterLook look)
    {
        _lighting = lighting;
        _look = look;
    }

    public override void _Process(double delta) => Follow();

    public void Follow()
    {
        if (_lighting is null || _look is null || _lighting.Shading == _look.Shading)
        {
            return;
        }

        _look.Restyle(_lighting.Shading);
    }
}
