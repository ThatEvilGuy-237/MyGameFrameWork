using Godot;

namespace Evil.Engine.Screen;

internal readonly record struct TextInk(Rid Sheet, Godot.Color Letters, Godot.Color Outline);
