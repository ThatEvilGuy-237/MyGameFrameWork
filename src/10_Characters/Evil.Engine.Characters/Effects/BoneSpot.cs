using Godot;

namespace Evil.Engine.Characters;

internal readonly record struct BoneSpot(Skeleton3D? Rig, int Bone, float Rest)
{
    public static BoneSpot Of(Skeleton3D rig, string bone, float otherwise)
    {
        int found = rig.FindBone(bone);
        return new BoneSpot(rig, found, found < 0 ? otherwise : rig.GetBoneGlobalRest(found).Origin.Y);
    }

    public Vector3 Now(Transform3D figure)
    {
        if (Rig is null || Bone < 0)
        {
            return figure * new Vector3(0f, Rest, 0f);
        }

        return Rig.GlobalTransform * Rig.GetBoneGlobalPose(Bone).Origin;
    }

    public Transform3D FromRest()
    {
        if (Rig is null || Bone < 0)
        {
            return Transform3D.Identity;
        }

        return Rig.GetBoneGlobalPose(Bone) * Rig.GetBoneGlobalRest(Bone).AffineInverse();
    }
}
