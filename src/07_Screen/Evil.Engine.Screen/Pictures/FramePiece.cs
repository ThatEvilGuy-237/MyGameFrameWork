using Evil.Engine.Mathematics;

namespace Evil.Engine.Screen;

internal sealed record FramePiece(RectF Source, RectF Target, bool TurnedAcross = false, bool TurnedDown = false);
