using Evil.Engine.Platform;
using Godot;
using Color = Evil.Engine.Core.Color;
using Vector2 = System.Numerics.Vector2;

namespace Evil.Engine.World;

public sealed class Material
{
    private const float ShadeInLight = 0.35f;
    private const float SidesMeetSharply = 6f;
    private const float SheenTakesColour = 0.6f;
    private const float GlassPolish = 0.03f;
    private const float GlassMirrors = 0.75f;

    private Texture? _texture;
    private Texture? _relief;
    private Texture? _finish;
    private bool _clearParts;
    private bool _pictureGlows;

    public Material()
        : this(Color.White)
    {
    }

    public Material(Color color)
    {
        Color = color;
        Native.TextureFilter = BaseMaterial3D.TextureFilterEnum.LinearWithMipmapsAnisotropic;
        Native.AOTextureChannel = BaseMaterial3D.TextureChannel.Red;
        Native.AOLightAffect = ShadeInLight;
        Native.RoughnessTextureChannel = BaseMaterial3D.TextureChannel.Green;
        Native.MetallicTextureChannel = BaseMaterial3D.TextureChannel.Blue;
        Native.Uv1TriplanarSharpness = SidesMeetSharply;
    }

    public Color Color
    {
        get => Native.AlbedoColor.ToEvil();
        set
        {
            Native.AlbedoColor = value.ToGodot();
            ShowThrough();
        }
    }

    public bool ClearParts
    {
        get => _clearParts;
        set
        {
            _clearParts = value;
            ShowThrough();
        }
    }

    public float Roughness
    {
        get => Native.Roughness;
        set => Native.Roughness = Math.Clamp(value, 0f, 1f);
    }

    public float Metallic
    {
        get => Native.Metallic;
        set => Native.Metallic = Math.Clamp(value, 0f, 1f);
    }

    public float Sheen
    {
        get => Native.RimEnabled ? Native.Rim : 0f;
        set
        {
            Native.RimEnabled = value > 0f;
            Native.Rim = Math.Clamp(value, 0f, 1f);
            Native.RimTint = SheenTakesColour;
        }
    }

    public bool Glazed
    {
        get => Native.NextPass is not null;
        set => Native.NextPass = value ? Glaze() : null;
    }

    public Color Glow
    {
        get => Native.EmissionEnabled ? Native.Emission.ToEvil() : Color.Black;
        set
        {
            Native.EmissionEnabled = value.R > 0f || value.G > 0f || value.B > 0f;
            Native.Emission = value.ToGodot();
        }
    }

    public float GlowStrength
    {
        get => Native.EmissionEnergyMultiplier;
        set => Native.EmissionEnergyMultiplier = Math.Max(0f, value);
    }

    public Texture? Texture
    {
        get => _texture;
        set
        {
            _texture = value;
            Native.AlbedoTexture = value?.Native;
            GlowFromPicture();
        }
    }

    public Texture? Relief
    {
        get => _relief;
        set
        {
            _relief = value;
            Native.NormalEnabled = value is not null;
            Native.NormalTexture = value?.Native;
        }
    }

    public float ReliefDepth
    {
        get => Native.NormalScale;
        set => Native.NormalScale = Math.Max(0f, value);
    }

    public Texture? Finish
    {
        get => _finish;
        set
        {
            _finish = value;
            Native.AOEnabled = value is not null;
            Native.AOTexture = value?.Native;
            Native.RoughnessTexture = value?.Native;
            Native.MetallicTexture = value?.Native;
            if (value is not null)
            {
                Roughness = 1f;
                Metallic = 1f;
            }
        }
    }

    public float PictureMetres
    {
        get => Native.Uv1Triplanar ? 1f / Native.Uv1Scale.X : 0f;
        set
        {
            bool measured = value > 0f;
            float scale = measured ? 1f / value : 1f;
            Native.Uv1Triplanar = measured;
            Native.Uv1Scale = new Godot.Vector3(scale, scale, scale);
        }
    }

    public bool PictureGlows
    {
        get => _pictureGlows;
        set
        {
            _pictureGlows = value;
            GlowFromPicture();
        }
    }

    public bool BothSides
    {
        get => Native.CullMode == BaseMaterial3D.CullModeEnum.Disabled;
        set => Native.CullMode = value ? BaseMaterial3D.CullModeEnum.Disabled : BaseMaterial3D.CullModeEnum.Back;
    }

    public int Order
    {
        get => Native.RenderPriority;
        set
        {
            if (value < Godot.Material.RenderPriorityMin || value > Godot.Material.RenderPriorityMax)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, $"Material.Order goes from {Godot.Material.RenderPriorityMin} to {Godot.Material.RenderPriorityMax}.");
            }

            Native.RenderPriority = value;
        }
    }

    public Vector2 TextureScale
    {
        get => new Vector2(Native.Uv1Scale.X, Native.Uv1Scale.Y);
        set => Native.Uv1Scale = new Godot.Vector3(value.X, value.Y, 1f);
    }

    public bool Unshaded
    {
        get => Native.ShadingMode == BaseMaterial3D.ShadingModeEnum.Unshaded;
        set => Native.ShadingMode = value
            ? BaseMaterial3D.ShadingModeEnum.Unshaded
            : BaseMaterial3D.ShadingModeEnum.PerPixel;
    }

    internal StandardMaterial3D Native { get; } = new StandardMaterial3D();

    public static Material Matte(Color color)
    {
        Material material = new Material(color);
        material.Roughness = 1f;
        return material;
    }

    public static Material Shiny(Color color)
    {
        Material material = new Material(color);
        material.Roughness = 0.2f;
        return material;
    }

    public static Material Metal(Color color)
    {
        Material material = new Material(color);
        material.Metallic = 1f;
        material.Roughness = 0.3f;
        return material;
    }

    public static Material Glass(Color tint, float thickness)
    {
        Material material = new Material(tint.WithAlpha(Math.Clamp(thickness, 0f, 1f)));
        material.Roughness = GlassPolish;
        material.Glazed = true;
        return material;
    }

    public static Material Glowing(Color color, float strength = 2f)
    {
        Material material = new Material(color);
        material.Glow = color;
        material.GlowStrength = strength;
        return material;
    }

    public static Material GlowingPicture(Texture picture, float strength = 1f)
    {
        ArgumentNullException.ThrowIfNull(picture);
        Material material = new Material(Color.Black);
        material.Texture = picture;
        material.ClearParts = true;
        material.Glow = Color.White;
        material.GlowStrength = strength;
        material.PictureGlows = true;
        return material;
    }

    private static StandardMaterial3D Glaze()
    {
        StandardMaterial3D glaze = new StandardMaterial3D();
        glaze.AlbedoColor = Colors.Black;
        glaze.BlendMode = BaseMaterial3D.BlendModeEnum.Add;
        glaze.Transparency = BaseMaterial3D.TransparencyEnum.Alpha;
        glaze.Roughness = GlassPolish;
        glaze.MetallicSpecular = GlassMirrors;
        glaze.DisableFog = true;
        return glaze;
    }

    private void GlowFromPicture()
    {
        bool fromPicture = _pictureGlows && _texture is not null;
        Native.EmissionTexture = fromPicture ? _texture!.Native : null;
        Native.EmissionOperator = fromPicture ? BaseMaterial3D.EmissionOperatorEnum.Multiply : BaseMaterial3D.EmissionOperatorEnum.Add;
    }

    private void ShowThrough()
    {
        Native.Transparency = _clearParts || Native.AlbedoColor.A < 1f
            ? BaseMaterial3D.TransparencyEnum.Alpha
            : BaseMaterial3D.TransparencyEnum.Disabled;
    }
}
