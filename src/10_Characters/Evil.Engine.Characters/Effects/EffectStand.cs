using Godot;

namespace Evil.Engine.Characters;

internal sealed partial class EffectStand : Node3D
{
    private const string HipBone = "Hips";
    private const string ChestBone = "Chest";
    private const string HeadBone = "Head";
    private const float HipShare = 0.53f;
    private const float ChestShare = 0.72f;
    private const float HeadShare = 0.88f;
    private const float HeartShare = 0.40f;

    private readonly List<IStandFollower> _followers = new List<IStandFollower>();
    private readonly Node3D _crown = new Node3D();
    private readonly Node3D _heart = new Node3D();
    private readonly Node3D? _figure;
    private readonly Skeleton3D? _rig;
    private readonly BoneSpot _hips;
    private readonly BoneSpot _chest;
    private readonly BoneSpot _head;
    private readonly float _restUnit = 1f;
    private readonly float _unit = 1f;
    private readonly float _over;

    public EffectStand()
    {
    }

    public EffectStand(Node3D figure, Skeleton3D rig, CharacterDescription told)
    {
        _figure = figure;
        _rig = rig;
        _restUnit = told.Height / EffectBody.Person;
        _unit = _restUnit * told.Scale;
        _hips = BoneSpot.Of(rig, HipBone, told.Height * HipShare);
        _chest = BoneSpot.Of(rig, ChestBone, told.Height * ChestShare);
        _head = BoneSpot.Of(rig, HeadBone, told.Height * HeadShare);
        _over = (told.Height - _head.Rest) * told.Scale;
        TopLevel = true;
        AddChild(_crown);
        AddChild(_heart);
    }

    public override void _Process(double delta) => Follow();

    public void Hold(EffectProp prop)
    {
        Node3D place = prop.Place switch
        {
            EffectPlace.Crown => _crown,
            EffectPlace.Heart => _heart,
            _ => this,
        };
        place.AddChild(prop.Node);
    }

    public void Lead(IReadOnlyList<IStandFollower> followers) => _followers.AddRange(followers);

    public void Leave(IReadOnlyList<IStandFollower> followers)
    {
        foreach (IStandFollower follower in followers)
        {
            _followers.Remove(follower);
        }
    }

    public void Follow()
    {
        if (_figure is null || _rig is null || !_figure.IsInsideTree())
        {
            return;
        }

        Place(_figure.GlobalTransform);
        if (_followers.Count == 0)
        {
            return;
        }

        Transform3D stood = _rig.GlobalTransform;
        StandPose pose = new StandPose(stood.Origin, stood.Basis.Scale.Y * _restUnit, _head.FromRest(), _chest.FromRest());
        foreach (IStandFollower follower in _followers)
        {
            follower.Follow(pose);
        }
    }

    private void Place(Transform3D figure)
    {
        float size = figure.Basis.Scale.Y;
        Vector3 hips = _hips.Now(figure);
        Vector3 head = _head.Now(figure);
        GlobalTransform = new Transform3D(Basis.FromScale(Vector3.One * (size * _unit)), new Vector3(hips.X, figure.Origin.Y, hips.Z));
        _crown.GlobalPosition = head + (Vector3.Up * (_over * size));
        _heart.GlobalPosition = hips.Lerp(head, HeartShare);
    }
}
