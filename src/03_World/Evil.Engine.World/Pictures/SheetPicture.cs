using Evil.Engine.Mathematics;
using Godot;
using Vector2 = System.Numerics.Vector2;

namespace Evil.Engine.World;

public sealed class SheetPicture : PaintedLight
{
    private const string Sheet = "sheet";
    private const string Grid = "grid";

    private int _shown;
    private float _turn;
    private float _there = 1f;
    private float _toward;
    private float? _floor;
    private bool _facesCamera = true;

    public SheetPicture(Texture sheet, int across, int down, Vector2 size)
        : base(Card(sheet, across, down, size), "sheet-picture")
    {
        Pictures = across * down;
        Size = size;
        Paint.SetShaderParameter(Sheet, sheet.Native);
        Paint.SetShaderParameter(Grid, new Godot.Vector2(across, down));
        Reach();
    }

    public int Pictures { get; }

    public Vector2 Size { get; }

    public int Shown
    {
        get => _shown;
        set
        {
            if (value < 0 || value >= Pictures)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, $"{Name}'s Shown is one of its {Pictures} pictures, from 0 up to {Pictures - 1}.");
            }

            _shown = value;
            Paint.SetShaderParameter("shown", (float)value);
        }
    }

    public float Turn
    {
        get => _turn;
        set
        {
            _turn = Finite.Number(value, $"{Name}'s Turn");
            Paint.SetShaderParameter("turn", Mathf.DegToRad(_turn));
        }
    }

    public float There
    {
        get => _there;
        set
        {
            _there = Mathf.Clamp(Finite.Number(value, $"{Name}'s There"), 0f, 1f);
            Paint.SetShaderParameter("there", _there);
        }
    }

    public float Toward
    {
        get => _toward;
        set
        {
            _toward = Finite.Number(value, $"{Name}'s Toward");
            Paint.SetShaderParameter("toward", _toward);
            Reach();
        }
    }

    public float? Floor
    {
        get => _floor;
        set
        {
            _floor = value is float height ? Finite.Number(height, $"{Name}'s Floor") : null;
            Paint.SetShaderParameter("lies", _floor.HasValue);
            Paint.SetShaderParameter("ground", _floor ?? 0f);
        }
    }

    public bool FacesCamera
    {
        get => _facesCamera;
        set
        {
            _facesCamera = value;
            Paint.SetShaderParameter("faces", value);
        }
    }

    public int Order
    {
        get => Paint.RenderPriority;
        set => Paint.RenderPriority = Math.Clamp(value, (int)Godot.Material.RenderPriorityMin, (int)Godot.Material.RenderPriorityMax);
    }

    private static QuadMesh Card(Texture sheet, int across, int down, Vector2 size)
    {
        ArgumentNullException.ThrowIfNull(sheet);
        ArgumentOutOfRangeException.ThrowIfLessThan(across, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(down, 1);
        if (!(size.X > 0f && size.Y > 0f && float.IsFinite(size.X + size.Y)))
        {
            throw new ArgumentOutOfRangeException(nameof(size), size, "A picture out of a sheet needs a width and a height above 0.");
        }

        QuadMesh card = new QuadMesh();
        card.Size = new Godot.Vector2(size.X, size.Y);
        return card;
    }

    private void Reach()
    {
        float far = (Size.Length() / 2f) + Math.Abs(_toward);
        ((MeshInstance3D)Node).CustomAabb = new Aabb(-far, -far, -far, far * 2f, far * 2f, far * 2f);
    }
}
