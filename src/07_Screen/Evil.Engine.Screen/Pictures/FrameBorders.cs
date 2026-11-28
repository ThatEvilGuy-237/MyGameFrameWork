using Evil.Engine.World;

namespace Evil.Engine.Screen;

public readonly record struct FrameBorders(float Left, float Top, float Right, float Bottom)
{
    public FrameBorders(float all)
        : this(all, all, all, all)
    {
    }

    internal FrameBorders Checked(Texture texture, string call)
    {
        bool numbers = Left >= 0f && Top >= 0f && Right >= 0f && Bottom >= 0f && float.IsFinite(Left + Top + Right + Bottom);
        if (!numbers || Left + Right > texture.Width || Top + Bottom > texture.Height)
        {
            throw new ArgumentOutOfRangeException(nameof(FrameBorders), this, $"{call}: the borders of '{texture.Name}' must be 0 or more and fit inside its {texture.Width}x{texture.Height} pixels, left and right together, top and bottom together.");
        }

        return this;
    }
}
