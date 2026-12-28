using Evil.Engine.Cameras;
using Evil.Engine.Platform;
using Godot;
using Color = Evil.Engine.Core.Color;

namespace Evil.Engine.Lighting;

public sealed class Atmosphere
{
    private Background _background = Background.ClearColor;
    private Fog? _fog;
    private Haze? _haze;
    private CornerShade? _cornerShade;
    private bool _ambientFromSky;
    private float _ambientStrength;

    public Atmosphere()
    {
        Background = Background.ClearColor;
        AmbientColor = new Color(0.75f, 0.78f, 0.85f);
        AmbientStrength = 0.5f;
        ToneMapping = ToneMapping.Filmic;
    }

    public Background Background
    {
        get => _background;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            _background = value;
            switch (value)
            {
                case SolidBackground solid:
                    Native.BackgroundMode = Godot.Environment.BGMode.Color;
                    Native.BackgroundColor = solid.Color.ToGodot();
                    break;
                case GradientBackground gradient:
                    Native.BackgroundMode = Godot.Environment.BGMode.Sky;
                    Native.Sky = SkyFor(gradient);
                    break;
                default:
                    Native.BackgroundMode = Godot.Environment.BGMode.ClearColor;
                    break;
            }

            RefreshAmbient();
        }
    }

    public Color AmbientColor
    {
        get => Native.AmbientLightColor.ToEvil();
        set => Native.AmbientLightColor = value.ToGodot();
    }

    public float AmbientStrength
    {
        get => _ambientStrength;
        set
        {
            _ambientStrength = Math.Max(0f, value);
            RefreshAmbient();
        }
    }

    public bool AmbientFromSky
    {
        get => _ambientFromSky;
        set
        {
            _ambientFromSky = value;
            RefreshAmbient();
        }
    }

    public Fog? Fog
    {
        get => _fog;
        set
        {
            _fog = value;
            Native.FogEnabled = value is not null;
            if (value is not null)
            {
                Native.FogMode = value.IsBetween ? Godot.Environment.FogModeEnum.Depth : Godot.Environment.FogModeEnum.Exponential;
                Native.FogLightColor = value.Color.ToGodot();
                Native.FogDensity = Math.Max(0f, value.Density);
                Native.FogSkyAffect = 0.25f;
                Native.FogDepthBegin = value.From;
                Native.FogDepthEnd = value.To;
                Native.FogDepthCurve = 1f;
            }
        }
    }

    public Haze? Haze
    {
        get => _haze;
        set
        {
            _haze = value;
            Native.VolumetricFogEnabled = value is not null;
            if (value is not null)
            {
                Native.VolumetricFogAlbedo = value.Color.ToGodot();
                Native.VolumetricFogDensity = value.Density;
                Native.VolumetricFogLength = value.Reach;
                Native.VolumetricFogAmbientInject = 0f;
                Native.VolumetricFogSkyAffect = 0f;
            }
        }
    }

    public CornerShade? CornerShade
    {
        get => _cornerShade;
        set
        {
            _cornerShade = value;
            Native.SsaoEnabled = value is not null;
            if (value is not null)
            {
                Native.SsaoIntensity = value.Strength;
                Native.SsaoRadius = value.Reach;
                Native.SsaoLightAffect = value.InLight;
            }
        }
    }

    public float BouncedLight
    {
        get => Native.SsilEnabled ? Native.SsilIntensity : 0f;
        set
        {
            Native.SsilEnabled = value > 0f;
            Native.SsilIntensity = Math.Max(0f, value);
        }
    }

    public bool Mirroring
    {
        get => Native.SsrEnabled;
        set => Native.SsrEnabled = value;
    }

    public float Glow
    {
        get => Native.GlowEnabled ? Native.GlowIntensity : 0f;
        set
        {
            Native.GlowEnabled = value > 0f;
            Native.GlowIntensity = Math.Max(0f, value);
        }
    }

    public ToneMapping ToneMapping
    {
        get => Native.TonemapMode switch
        {
            Godot.Environment.ToneMapper.Filmic => ToneMapping.Filmic,
            Godot.Environment.ToneMapper.Aces => ToneMapping.Aces,
            _ => ToneMapping.Linear,
        };
        set => Native.TonemapMode = value switch
        {
            ToneMapping.Filmic => Godot.Environment.ToneMapper.Filmic,
            ToneMapping.Aces => Godot.Environment.ToneMapper.Aces,
            _ => Godot.Environment.ToneMapper.Linear,
        };
    }

    public float Exposure
    {
        get => Native.TonemapExposure;
        set => Native.TonemapExposure = Math.Max(0.01f, value);
    }

    internal Godot.Environment Native { get; } = new Godot.Environment();

    public static Atmosphere Studio() => new Atmosphere();

    public static Atmosphere Daylight()
    {
        Atmosphere air = new Atmosphere();
        air.Background = Background.Gradient(Color.FromHex("#3E7CC9"), Color.FromHex("#A9C9E8"), Color.FromHex("#5A5A55"));
        air.AmbientFromSky = true;
        air.AmbientStrength = 0.1f;
        return air;
    }

    public static Atmosphere Dusk()
    {
        Atmosphere air = new Atmosphere();
        air.Background = Background.Gradient(Color.FromHex("#2B2F5A"), Color.FromHex("#E89A6A"), Color.FromHex("#3A3030"));
        air.AmbientFromSky = true;
        air.AmbientStrength = 1f;
        air.Glow = 0.4f;
        air.Fog = new Fog(Color.FromHex("#C9A088"), 0.004f);
        return air;
    }

    public static Atmosphere Night()
    {
        Atmosphere air = new Atmosphere();
        air.Background = Background.Solid(Color.FromHex("#0B1020"));
        air.AmbientColor = Color.FromHex("#30405A");
        air.AmbientStrength = 0.35f;
        air.Glow = 0.8f;
        return air;
    }

    internal void ShowThrough(Camera camera) => camera.Lens.Environment = Native;

    private static Sky SkyFor(GradientBackground gradient)
    {
        ProceduralSkyMaterial material = new ProceduralSkyMaterial();
        material.SkyTopColor = gradient.Top.ToGodot();
        material.SkyHorizonColor = gradient.Horizon.ToGodot();
        material.GroundHorizonColor = gradient.Horizon.ToGodot();
        material.GroundBottomColor = gradient.Ground.ToGodot();
        Sky sky = new Sky();
        sky.SkyMaterial = material;
        return sky;
    }

    private void RefreshAmbient()
    {
        if (_ambientFromSky && _background is GradientBackground)
        {
            Native.AmbientLightSource = Godot.Environment.AmbientSource.Sky;
            Native.AmbientLightSkyContribution = Math.Min(1f, _ambientStrength);
            Native.AmbientLightEnergy = 0f;
            return;
        }

        Native.AmbientLightSource = Godot.Environment.AmbientSource.Color;
        Native.AmbientLightSkyContribution = 1f;
        Native.AmbientLightEnergy = _ambientStrength;
    }
}
