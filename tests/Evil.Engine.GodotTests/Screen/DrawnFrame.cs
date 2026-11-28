using Evil.Engine.Mathematics;

namespace Evil.Engine.GodotTests.Screen;

internal sealed record DrawnFrame(Texture Texture, FrameBorders Borders, RectF Target, FrameFill Edges, FrameFill Middle, Color Tint);
