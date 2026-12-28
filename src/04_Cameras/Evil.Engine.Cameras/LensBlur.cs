using Godot;

namespace Evil.Engine.Cameras;

internal sealed class LensBlur
{
    private const float GrowsAsInALens = -1f;

    private readonly CameraAttributesPractical _attributes = new CameraAttributesPractical();

    public CameraAttributes Native => _attributes;

    public void Set(Focus focus)
    {
        float before = focus.Distance - focus.Depth;
        _attributes.DofBlurFarEnabled = true;
        _attributes.DofBlurFarDistance = focus.Distance + focus.Depth;
        _attributes.DofBlurFarTransition = GrowsAsInALens;
        _attributes.DofBlurNearEnabled = before > 0f;
        _attributes.DofBlurNearDistance = MathF.Max(0f, before);
        _attributes.DofBlurNearTransition = GrowsAsInALens;
        _attributes.DofBlurAmount = focus.Softness;
    }
}
