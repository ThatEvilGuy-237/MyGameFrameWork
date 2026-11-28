using Evil.Engine.Platform;
using Godot;

namespace Evil.Engine.Characters;

internal sealed partial class KeyLight : DirectionalLight3D
{
    private const float Reach = 30f;
    private const float Bias = 0.02f;
    private const float NormalBias = 0.5f;

    private const string FilterSetting = "rendering/lights_and_shadows/directional_shadow/soft_shadow_filter_quality";

    private Vector3 _seen = Vector3.Forward;

    public KeyLight()
    {
        Name = "KeyLight";
        LightCullMask = RenderLayers.Characters;
        ShadowCasterMask = RenderLayers.Characters;
        ShadowEnabled = true;
        DirectionalShadowMode = ShadowMode.Parallel4Splits;
        DirectionalShadowMaxDistance = Reach;
        ShadowBias = Bias;
        ShadowNormalBias = NormalBias;
        Visible = false;
    }

    public void Point(System.Numerics.Vector3 seen)
    {
        _seen = seen.ToGodot();
        Follow();
    }

    public void Shine(bool on)
    {
        Visible = on;
        RenderingServer.ShadowQuality made = (RenderingServer.ShadowQuality)ProjectSettings.GetSetting(FilterSetting, (int)RenderingServer.ShadowQuality.SoftLow).AsInt32();
        RenderingServer.DirectionalSoftShadowFilterSetQuality(on ? RenderingServer.ShadowQuality.Hard : made);
    }

    public override void _Process(double delta) => Follow();

    public void Follow()
    {
        Basis view = IsInsideTree() && GetViewport().GetCamera3D() is Camera3D camera ? camera.GlobalBasis.Orthonormalized() : Basis.Identity;
        Basis turned = view * Facing.Along(_seen);
        if (IsInsideTree())
        {
            GlobalBasis = turned;
        }
        else
        {
            Basis = turned;
        }
    }
}
