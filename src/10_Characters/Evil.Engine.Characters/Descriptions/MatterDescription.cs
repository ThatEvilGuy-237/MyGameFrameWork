using System.Numerics;

namespace Evil.Engine.Characters;

internal sealed record MatterDescription(
    MatterKind Kind,
    Vector3 Tone,
    IReadOnlyDictionary<string, string> Pictures,
    IReadOnlyDictionary<string, float> Amounts);
