using System.Numerics;

namespace Evil.Engine.Tests.Mathematics.SoftEdges;

internal sealed record StretchedOutline(Vector2[] Corners, Matrix3x2 ToScreen);
