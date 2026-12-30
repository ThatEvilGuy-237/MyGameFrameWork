using Godot;

namespace Evil.Engine.Characters;

internal readonly record struct StandPose(Vector3 Root, float Size, Transform3D Head, Transform3D Chest);
