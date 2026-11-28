using Godot;

namespace Evil.Engine.Screen;

internal sealed class StyledFonts
{
    private readonly Dictionary<FontKey, FontVariation> _made = new Dictionary<FontKey, FontVariation>();

    public int Count => _made.Count;

    public Godot.Font For(Font? font, TextStyle style)
    {
        Godot.Font plain = font?.Native ?? ThemeDB.FallbackFont;
        if (!style.ChangesLetters)
        {
            return plain;
        }

        FontKey key = new FontKey(plain, style.Spacing, style.Bold, style.Slant);
        if (!_made.TryGetValue(key, out FontVariation? made))
        {
            made = Make(key);
            _made[key] = made;
        }

        return made;
    }

    public void Close()
    {
        foreach (FontVariation made in _made.Values)
        {
            made.Dispose();
        }

        _made.Clear();
    }

    private static FontVariation Make(FontKey key)
    {
        FontVariation made = new FontVariation();
        made.BaseFont = key.Plain;
        made.SpacingGlyph = key.Spacing;
        made.VariationEmbolden = key.Bold ? TextStyle.BoldAmount : 0f;
        made.VariationTransform = key.Slant ? new Transform2D(new Vector2(1f, 0f), new Vector2(TextStyle.SlantAmount, 1f), Vector2.Zero) : Transform2D.Identity;
        return made;
    }
}
