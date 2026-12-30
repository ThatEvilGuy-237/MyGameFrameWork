using Godot;

namespace Evil.Engine.Platform;

internal static class RenderLayers
{
    public const uint World = 1u;
    public const uint Characters = 1u << 19;
    public const uint All = (1u << 20) - 1u;
    public const uint AllButCharacters = All & ~Characters;

    public static void Move(VisualInstance3D shown, uint layers)
    {
        if (shown.Layers == layers)
        {
            return;
        }

        bool wasVisible = shown.Visible;
        shown.Visible = false;
        shown.Layers = layers;
        shown.Visible = wasVisible;
    }
}
