namespace Evil.Engine.Characters;

internal sealed record ClipDescription(float Seconds, bool Loops, float Metres, ClipTravel? Travel, IReadOnlyList<FaceMoment> Faces);
