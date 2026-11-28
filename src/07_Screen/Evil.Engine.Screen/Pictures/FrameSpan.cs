namespace Evil.Engine.Screen;

internal sealed record FrameSpan(float SourceStart, float SourceLength, float TargetStart, float TargetLength, bool Turned = false);
