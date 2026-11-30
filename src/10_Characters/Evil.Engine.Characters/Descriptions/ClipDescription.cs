namespace Evil.Engine.Characters;

internal sealed record ClipDescription(float Seconds, bool Loops, float Metres, IReadOnlyList<FaceMoment> Faces);
