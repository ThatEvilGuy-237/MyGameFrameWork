using Godot;

namespace Evil.Engine.Characters;

internal sealed class HandGrip
{
    private const string Wrist = "Hand";
    private const string Index = "IndexProximal";
    private const string Little = "LittleProximal";
    private const float IntoThePalm = 0.028f;
    private const float PastTheKnuckles = 0.012f;

    private readonly Skeleton3D _rig;
    private readonly HandSide _side;

    public HandGrip(Skeleton3D rig, HandSide side)
    {
        _rig = rig;
        _side = side;
    }

    public Node3D Made(string source)
    {
        int hand = Bone(Wrist);
        if (hand < 0)
        {
            throw new InvalidOperationException($"{source} has no bone '{_side}{Wrist}', so there is no {_side.ToString().ToLowerInvariant()} hand to put a thing in.");
        }

        BoneAttachment3D follower = new BoneAttachment3D();
        follower.Name = $"{_side}Grip";
        _rig.AddChild(follower);
        follower.BoneName = _rig.GetBoneName(hand);
        Node3D grip = new Node3D();
        grip.Transform = _rig.GetBoneGlobalRest(hand).AffineInverse() * Fist(_rig.GetBoneGlobalRest(hand));
        follower.AddChild(grip);
        return grip;
    }

    private Transform3D Fist(Transform3D wrist)
    {
        int index = Bone(Index);
        int little = Bone(Little);
        if (index < 0 || little < 0)
        {
            return wrist;
        }

        Vector3 first = _rig.GetBoneGlobalRest(index).Origin;
        Vector3 last = _rig.GetBoneGlobalRest(little).Origin;
        Vector3 knuckles = (first + last) / 2f;
        Vector3 up = (first - last).Normalized();
        Vector3 fingers = (knuckles - wrist.Origin).Normalized();
        fingers = (fingers - (up * fingers.Dot(up))).Normalized();
        Vector3 across = up.Cross(-fingers);
        Vector3 palm = _side == HandSide.Right ? -across : across;
        return new Transform3D(new Basis(across, up, -fingers), knuckles + (palm * IntoThePalm) + (fingers * PastTheKnuckles));
    }

    private int Bone(string name) => _rig.FindBone($"{_side}{name}");
}
