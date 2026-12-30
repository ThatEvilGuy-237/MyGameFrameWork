using Evil.Engine.Platform;
using Godot;

namespace Evil.Engine.Characters;

internal sealed class LightProp : EffectProp
{
    private readonly OmniLight3D _light;
    private readonly float _energy;

    public LightProp(Color colour, float energy, float range)
        : base(new OmniLight3D(), EffectPlace.Heart)
    {
        _light = (OmniLight3D)Node;
        _energy = energy;
        _light.LightColor = colour;
        _light.OmniRange = range;
        _light.LightCullMask = RenderLayers.AllButCharacters;
        _light.LightSpecular = 0.4f;
    }

    public override float Force
    {
        set => _light.LightEnergy = _energy * value;
    }
}
