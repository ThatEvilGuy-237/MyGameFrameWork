using Evil.Engine.Input;
using GodotButton = Godot.MouseButton;
using GodotKey = Godot.Key;

namespace Evil.Engine.GodotTests.Driving;

internal static class RealInput
{
    public static Godot.InputEventKey Key(Key key, bool pressed)
    {
        Godot.InputEventKey input = new Godot.InputEventKey();
        input.PhysicalKeycode = GodotKeyOf(key);
        input.Pressed = pressed;
        return input;
    }

    public static Godot.InputEventMouseMotion Motion(Vector2 point)
    {
        Godot.InputEventMouseMotion input = new Godot.InputEventMouseMotion();
        input.Position = point.ToGodot();
        return input;
    }

    public static Godot.InputEventMouseButton Button(MouseButton button, bool pressed, Vector2 point)
    {
        GodotButton index = button switch
        {
            MouseButton.Left => GodotButton.Left,
            MouseButton.Right => GodotButton.Right,
            MouseButton.Middle => GodotButton.Middle,
            MouseButton.Back => GodotButton.Xbutton1,
            MouseButton.Forward => GodotButton.Xbutton2,
            _ => throw new ArgumentOutOfRangeException(nameof(button), button, "not a mouse button"),
        };
        return ButtonEvent(index, pressed, point, 0f);
    }

    public static Godot.InputEventMouseButton Wheel(float steps, Vector2 point) =>
        ButtonEvent(steps > 0f ? GodotButton.WheelUp : GodotButton.WheelDown, true, point, MathF.Abs(steps));

    private static Godot.InputEventMouseButton ButtonEvent(GodotButton index, bool pressed, Vector2 point, float factor)
    {
        Godot.InputEventMouseButton input = new Godot.InputEventMouseButton();
        input.ButtonIndex = index;
        input.Pressed = pressed;
        input.Position = point.ToGodot();
        input.Factor = factor;
        return input;
    }

    private static GodotKey GodotKeyOf(Key key)
    {
        foreach (KeyValuePair<GodotKey, Key> pair in GodotKeys.All)
        {
            if (pair.Value == key)
            {
                return pair.Key;
            }
        }

        throw new ArgumentOutOfRangeException(nameof(key), key, "no Godot key");
    }
}
