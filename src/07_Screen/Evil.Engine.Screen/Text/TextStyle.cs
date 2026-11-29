using Evil.Engine.Core;

namespace Evil.Engine.Screen;

public readonly record struct TextStyle(int Spacing = 0, float Outline = 0f, Color? OutlineColor = null, bool Bold = false, bool Slant = false)
{
    internal const float BoldAmount = 0.6f;
    internal const float SlantAmount = 0.2f;
    internal const float GodotOutlineShare = 4f;

    internal bool ChangesLetters => Spacing != 0 || Bold || Slant;

    internal bool HasOutline => Outline > 0f;

    internal int OutlineSize => (int)MathF.Round(Outline * GodotOutlineShare);

    internal TextStyle Checked(string call)
    {
        if (!(Outline >= 0f && float.IsFinite(Outline)))
        {
            throw new ArgumentOutOfRangeException(nameof(Outline), Outline, $"{call}: a TextStyle's Outline is 0 for none, or the pixels it reaches out round each letter.");
        }

        return this;
    }
}
