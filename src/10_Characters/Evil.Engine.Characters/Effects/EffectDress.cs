using Godot;

namespace Evil.Engine.Characters;

internal sealed class EffectDress
{
    private const string Strength = "force";
    private const string RestUnit = "rest_unit";
    private const float OffTheFloor = 0.012f;

    private readonly List<EffectSkin> _skins = new List<EffectSkin>();
    private readonly List<EffectProp> _props = new List<EffectProp>();
    private readonly List<IStandFollower> _followers = new List<IStandFollower>();
    private readonly EffectBody _body;
    private EffectStand? _stand;
    private float _force;

    public EffectDress(EffectBody body) => _body = body;

    public LineGlow? Line { get; set; }

    public EffectFace Face => _body.Face;

    public float Force
    {
        get => _force;
        set
        {
            _force = value;
            foreach (EffectSkin skin in _skins)
            {
                skin.Set(Strength, value);
            }

            foreach (EffectProp prop in _props)
            {
                prop.Force = value;
            }

            _body.Skins.Glow(this, Line, value);
        }
    }

    public EffectSkin Paint(string shader, PaintOrder order) => Kept(new EffectSkin(_body.Shaders.For(shader), order, [PartKind.Lined, PartKind.Plain, PartKind.Eyes]));

    public EffectSkin Hull(string shader) => Kept(new EffectSkin(_body.Shaders.For(shader), PaintOrder.Body, [PartKind.Lined]));

    public EffectSkin Hull(string shader, string part) => Kept(new EffectSkin(_body.Shaders.For(shader, part), PaintOrder.Body, [PartKind.Lined]));

    public EffectSkin Layer(string shader, Vector3 tone, float swell, float behind) =>
        Hull(shader).Set("tone", tone).Set("swell", swell).Set("behind", behind);

    public MeshProp Floor(string shader, float wide)
    {
        PlaneMesh floor = new PlaneMesh();
        floor.Size = new Vector2(wide, wide);
        floor.CenterOffset = new Vector3(0f, OffTheFloor, 0f);
        return Hang(floor, shader, EffectPlace.Floor);
    }

    public MeshProp Board(string shader) => Hang(new QuadMesh(), shader, EffectPlace.Heart);

    public MeshProp Motes(int many) => Hang(new MoteSwarm(many).Made(), "motes", EffectPlace.Floor);

    public MeshProp Hang(Mesh mesh, string shader, EffectPlace place)
    {
        MeshProp prop = new MeshProp(mesh, _body.Shaders.For(shader), place);
        prop.Set(RestUnit, _body.RestUnit);
        _props.Add(prop);
        return prop;
    }

    public void Shine(Color colour, float energy, float range) => _props.Add(new LightProp(colour, energy, range));

    public void Follows(IStandFollower follower) => _followers.Add(follower);

    public void PutOn()
    {
        _stand = _body.Stood();
        foreach (EffectProp prop in _props)
        {
            _stand.Hold(prop);
        }

        _stand.Lead(_followers);
        _stand.Follow();
        _body.Skins.Put(_skins);
    }

    public void TakeOff()
    {
        _body.Skins.Glow(this, null, 0f);
        _body.Skins.Drop(_skins);
        _stand?.Leave(_followers);
        foreach (EffectProp prop in _props)
        {
            prop.Free();
        }

        foreach (EffectSkin skin in _skins)
        {
            skin.Dispose();
        }

        _body.Left();
    }

    private EffectSkin Kept(EffectSkin skin)
    {
        skin.Set(RestUnit, _body.RestUnit);
        _skins.Add(skin);
        return skin;
    }
}
