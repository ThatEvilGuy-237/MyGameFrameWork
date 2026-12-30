using Godot;

namespace Evil.Engine.Characters;

internal sealed class EffectBody
{
    public const float Person = 1.75f;

    private const string StandName = "Effects";

    private readonly CharacterDescription _told;
    private readonly Skeleton3D _rig;
    private readonly Node3D _figure;
    private EffectStand? _stand;
    private EffectFace? _face;
    private int _dressed;

    public EffectBody(Node3D figure, Skeleton3D rig, CharacterDescription told, SkinStack skins, EffectShaders shaders)
    {
        _figure = figure;
        _rig = rig;
        _told = told;
        Skins = skins;
        Shaders = shaders;
    }

    public SkinStack Skins { get; }

    public EffectShaders Shaders { get; }

    public float RestUnit => _told.Height / Person;

    public EffectFace Face => _face ??= EffectFace.Of(Skins.Eyes?.Mesh, RestUnit);

    public EffectStand Stood()
    {
        _dressed++;
        if (_stand is null)
        {
            _stand = new EffectStand(_figure, _rig, _told);
            _stand.Name = StandName;
            _figure.AddChild(_stand);
        }

        return _stand;
    }

    public void Left()
    {
        _dressed--;
        if (_dressed == 0 && _stand is not null)
        {
            _figure.RemoveChild(_stand);
            _stand.Free();
            _stand = null;
        }
    }
}
