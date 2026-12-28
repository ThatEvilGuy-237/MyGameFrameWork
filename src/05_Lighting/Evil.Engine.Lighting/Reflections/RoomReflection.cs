using Evil.Engine.Mathematics;
using Evil.Engine.Platform;
using Evil.Engine.World;
using Godot;
using Vector3 = System.Numerics.Vector3;

namespace Evil.Engine.Lighting;

public sealed class RoomReflection : WorldObject
{
    public RoomReflection(Vector3 size)
        : base(new ReflectionProbe())
    {
        Size = size;
        Native.Interior = true;
        Native.BoxProjection = true;
        Native.UpdateMode = ReflectionProbe.UpdateModeEnum.Once;
        Native.CullMask = RenderLayers.AllButCharacters;
        LightsTheRoom = true;
    }

    public Vector3 Size
    {
        get => Native.Size.ToEvil();
        set
        {
            Vector3 size = Finite.Point(value, "RoomReflection's Size");
            if (size.X <= 0f || size.Y <= 0f || size.Z <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, "RoomReflection's Size is the room's width, height and depth, each above 0.");
            }

            Native.Size = size.ToGodot();
        }
    }

    public float Strength
    {
        get => Native.Intensity;
        set => Native.Intensity = Math.Max(0f, value);
    }

    public bool LightsTheRoom
    {
        get => Native.AmbientMode == ReflectionProbe.AmbientModeEnum.Environment;
        set => Native.AmbientMode = value ? ReflectionProbe.AmbientModeEnum.Environment : ReflectionProbe.AmbientModeEnum.Disabled;
    }

    private ReflectionProbe Native => (ReflectionProbe)Node;
}
