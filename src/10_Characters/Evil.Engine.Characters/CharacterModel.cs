using Evil.Engine.Platform;
using Evil.Engine.World;
using Godot;
using Color = Evil.Engine.Core.Color;

namespace Evil.Engine.Characters;

public sealed class CharacterModel : WorldObject
{
    private const float FacingForward = 180f;

    private readonly CharacterDescription _told;
    private readonly CharacterLook _look;
    private readonly Wardrobe _wardrobe;
    private readonly FaceTicker _faces;
    private readonly ShadingFollower _shading;
    private readonly Dictionary<HandSide, WorldObject> _hands = new Dictionary<HandSide, WorldObject>();
    private readonly Skeleton3D _rig;

    internal CharacterModel(CharacterDescription told, ICharacterFiles files, LookKit kit, CharacterLighting lighting)
        : base(new Node3D(), told.Name)
    {
        _told = told;
        Source = files.Source;
        Node.Name = told.Name;
        LoadedScene body = Hung(files.Scene(told.Body.File));
        try
        {
            _rig = body.Skeleton;
            _look = new CharacterLook(told.Outline, kit, new PictureBook(told.Pictures, files), lighting.Shading);
            foreach (PartDescription part in told.Body.Parts)
            {
                _look.Paint(body.Mesh(part.Name), part);
            }

            _wardrobe = new Wardrobe(told, files, body, _look);
            Clips = new CharacterClips(body.Player, told.Clips, told.Scale, files.Source);
            _faces = new FaceTicker(Clips, _look, told.Expressions);
            _faces.Name = "Faces";
            Node.AddChild(_faces);
            _shading = new ShadingFollower(lighting, _look);
            _shading.Name = "Shading";
            Node.AddChild(_shading);
            Effects = new BodyEffects(new EffectBody(Node, body.Skeleton, told, _look.Skins, kit.Effects));
        }
        catch
        {
            Node.Free();
            throw;
        }
    }

    public string Source { get; }

    public float Height => _told.Height * _told.Scale;

    public IReadOnlyList<string> Clothing => [.. _told.Clothing.Keys];

    public IReadOnlyList<string> Outfits => [.. _told.Outfits.Keys];

    public IReadOnlyList<string> Worn => _wardrobe.Worn;

    public CharacterClips Clips { get; }

    public BodyEffects Effects { get; }

    public Color Light
    {
        get => _look.Light.ToEvil();
        set => _look.Light = value.ToGodot();
    }

    internal int SkinTriangles => _wardrobe.SkinTriangles;

    internal void ShowFaceNow() => _faces.Tick();

    internal void ShadeNow() => _shading.Follow();

    public void Wear(string piece)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(piece);
        RequireAlive();
        _wardrobe.Wear(piece);
    }

    public void WearOutfit(string outfit)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(outfit);
        if (!_told.Outfits.TryGetValue(outfit, out IReadOnlyList<string>? pieces))
        {
            throw new ArgumentException($"{_told.Name} has no outfit named '{outfit}'. It has: {string.Join(", ", _told.Outfits.Keys)}.", nameof(outfit));
        }

        foreach (string piece in pieces)
        {
            Wear(piece);
        }
    }

    public void TakeOff(string piece)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(piece);
        RequireAlive();
        _wardrobe.TakeOff(piece);
    }

    public bool Wears(string piece) => _wardrobe.Wears(piece);

    public void Hide(string piece) => Show(piece, false);

    public void Show(string piece) => Show(piece, true);

    public WorldObject Hand(HandSide side)
    {
        RequireAlive();
        if (!_hands.TryGetValue(side, out WorldObject? hand))
        {
            hand = new WorldObject(new HandGrip(_rig, side).Made(Source), $"{side}Hand");
            Adopt(hand);
            _hands[side] = hand;
        }

        return hand;
    }

    private void Show(string piece, bool shown)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(piece);
        RequireAlive();
        _wardrobe.Show(piece, shown);
    }

    private LoadedScene Hung(Node3D body)
    {
        Node3D pivot = new Node3D();
        pivot.Name = "Pivot";
        pivot.RotationDegrees = new Vector3(0f, FacingForward, 0f);
        pivot.Scale = new Vector3(_told.Scale, _told.Scale, _told.Scale);
        Node.AddChild(pivot);
        pivot.AddChild(body);
        return new LoadedScene(body, Source);
    }
}
