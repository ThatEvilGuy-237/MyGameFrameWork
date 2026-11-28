using Evil.Engine.Platform;
using Godot;

namespace Evil.Engine.Characters;

internal sealed partial class KeyLight : DirectionalLight3D
{
    private const float Reach = 30f;
    private const float Bias = 0.01f;
    private const float NormalBias = 0.5f;
    private const float Blur = 0.1f;
    private const int Shares = 2;

    private const string MapSize = "rendering/lights_and_shadows/directional_shadow/size";
    private const string MapDepth = "rendering/lights_and_shadows/directional_shadow/16_bits";

    private Vector3 _seen = Vector3.Forward;

    public KeyLight()
    {
        Name = "KeyLight";
        LightCullMask = RenderLayers.Characters;
        ShadowCasterMask = RenderLayers.Characters;
        ShadowEnabled = true;
        DirectionalShadowMode = ShadowMode.Parallel4Splits;
        DirectionalShadowMaxDistance = Reach;
        ShadowBias = Bias / Blur;
        ShadowNormalBias = NormalBias;
        ShadowBlur = Blur;
        Visible = false;
    }

    public void Point(System.Numerics.Vector3 seen)
    {
        _seen = seen.ToGodot();
        Follow();
    }

    public void Shine(bool on)
    {
        if (on == Visible)
        {
            return;
        }

        Visible = on;
        int made = ProjectSettings.GetSetting(MapSize, 4096).AsInt32();
        bool shallow = ProjectSettings.GetSetting(MapDepth, true).AsBool();
        RenderingServer.DirectionalShadowAtlasSetSize(on ? made * Shares : made, shallow);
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
