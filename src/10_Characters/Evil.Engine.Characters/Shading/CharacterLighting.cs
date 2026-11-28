using Godot;
using Vector3 = System.Numerics.Vector3;

namespace Evil.Engine.Characters;

public sealed class CharacterLighting
{
    public static Vector3 AsDesigned { get; } = Vector3.Normalize(new Vector3(0.55f, -0.6f, -0.75f));

    private CharacterShading _shading = CharacterShading.Flat;
    private Vector3 _keyLight = AsDesigned;
    private KeyLight? _key;

    internal CharacterLighting()
    {
    }

    public CharacterShading Shading
    {
        get => _shading;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            _shading = value;
            if (_key is not null)
            {
                value.Light(_key);
            }
        }
    }

    public Vector3 KeyLight
    {
        get => _keyLight;
        set
        {
            if (!float.IsFinite(value.X) || !float.IsFinite(value.Y) || !float.IsFinite(value.Z) || value.LengthSquared() < 1e-12f)
            {
                throw new ArgumentException($"Characters.KeyLight is the way the light falls as the camera sees it (x to the right, y up, negative z into the picture) and needs a direction with a length, got {value}: try CharacterLighting.AsDesigned.", nameof(value));
            }

            _keyLight = Vector3.Normalize(value);
            _key?.Point(_keyLight);
        }
    }

    internal DirectionalLight3D? Light => _key;

    internal void HangIn(Node home)
    {
        if (_key is not null)
        {
            return;
        }

        _key = new KeyLight();
        _key.Point(_keyLight);
        _shading.Light(_key);
        home.AddChild(_key);
    }

    internal void Close()
    {
        if (_key is not null)
        {
            _key.Shine(false);
            _key.GetParent()?.RemoveChild(_key);
            _key.Free();
            _key = null;
        }
    }
}
