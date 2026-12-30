using Evil.Engine.Mathematics;
using Evil.Engine.Platform;
using Godot;
using Color = Evil.Engine.Core.Color;
using Vector3 = System.Numerics.Vector3;

namespace Evil.Engine.World;

public sealed class Ribbon : PaintedLight
{
    private const int Between = 6;
    private const float Still = 0.0005f;

    private readonly ImmediateMesh _mesh;
    private readonly List<RibbonCut> _cuts = new List<RibbonCut>();
    private readonly float _seconds;
    private Color _edge = Color.White;
    private float _metres = 1f;
    private bool _broken = true;
    private RibbonTie? _tie;

    public Ribbon(Texture weave, float seconds)
        : base(Strip(weave, seconds), "ribbon")
    {
        _seconds = seconds;
        MeshInstance3D shown = (MeshInstance3D)Node;
        shown.TopLevel = true;
        shown.AddChild(new RibbonPuller(this));
        _mesh = (ImmediateMesh)shown.Mesh;
        Paint.SetShaderParameter("weave", weave.Native);
    }

    public bool IsGone => _cuts.Count == 0;

    public Color Edge
    {
        get => _edge;
        set
        {
            _edge = value;
            Paint.SetShaderParameter("edge", value.ToGodot());
        }
    }

    public float Metres
    {
        get => _metres;
        set => _metres = value > 0f && float.IsFinite(value)
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), value, "A picture on a ribbon covers more than 0 metres of it.");
    }

    public void Lay(Vector3 near, Vector3 far)
    {
        Finite.Point(near, $"{Name}'s near edge");
        Finite.Point(far, $"{Name}'s far edge");
        RibbonCut? last = _broken || _cuts.Count == 0 ? null : _cuts[^1];
        float step = last is null ? 0f : Vector3.Distance(last.Far, far);
        if (last is not null && step < Still)
        {
            return;
        }

        _cuts.Add(new RibbonCut(near, far, (last?.Along ?? 0f) + step, last is null));
        _broken = false;
    }

    public void Break() => _broken = true;

    public void Tie(WorldObject thing, Vector3 near, Vector3 far)
    {
        ArgumentNullException.ThrowIfNull(thing);
        thing.RequireAlive();
        Finite.Point(near, $"{Name}'s near edge");
        Finite.Point(far, $"{Name}'s far edge");
        _tie = new RibbonTie(thing, near, far);
        _broken = true;
    }

    public void Untie() => _tie = null;

    public void Update(float seconds)
    {
        foreach (RibbonCut cut in _cuts)
        {
            cut.Age += seconds;
        }

        _cuts.RemoveAll(IsOver);
        Draw();
    }

    internal void Pull()
    {
        if (_tie is not RibbonTie tie || tie.Thing.IsDestroyed)
        {
            return;
        }

        Lay(tie.Thing.ToWorld(tie.Near), tie.Thing.ToWorld(tie.Far));
        Draw();
    }

    private static ImmediateMesh Strip(Texture weave, float seconds)
    {
        ArgumentNullException.ThrowIfNull(weave);
        if (!(seconds > 0f && float.IsFinite(seconds)))
        {
            throw new ArgumentOutOfRangeException(nameof(seconds), seconds, "A ribbon has to stay for some time: seconds above 0.");
        }

        return new ImmediateMesh();
    }

    private static Vector3 Through(Vector3 before, Vector3 from, Vector3 to, Vector3 after, float share)
    {
        Vector3 slope = (to - before) * share;
        Vector3 bend = ((2f * before) - (5f * from) + (4f * to) - after) * (share * share);
        Vector3 twist = ((3f * from) - before - (3f * to) + after) * (share * share * share);
        return from + ((slope + bend + twist) / 2f);
    }

    private bool IsOver(RibbonCut cut) => cut.Age >= _seconds;

    private void Draw()
    {
        _mesh.ClearSurfaces();
        int first = 0;
        while (first < _cuts.Count)
        {
            int last = first;
            while (last + 1 < _cuts.Count && !_cuts[last + 1].Starts)
            {
                last++;
            }

            if (last > first)
            {
                Weave(first, last);
            }

            first = last + 1;
        }
    }

    private void Weave(int first, int last)
    {
        _mesh.SurfaceBegin(Mesh.PrimitiveType.TriangleStrip);
        for (int index = first; index < last; index++)
        {
            for (int part = 0; part < Between; part++)
            {
                Cross(first, last, index, part / (float)Between);
            }
        }

        Cross(first, last, last - 1, 1f);
        _mesh.SurfaceEnd();
    }

    private void Cross(int first, int last, int index, float share)
    {
        RibbonCut before = _cuts[Math.Max(index - 1, first)];
        RibbonCut from = _cuts[index];
        RibbonCut to = _cuts[index + 1];
        RibbonCut after = _cuts[Math.Min(index + 2, last)];
        float old = Mathf.Lerp(from.Age, to.Age, share) / _seconds;
        float along = Mathf.Lerp(from.Along, to.Along, share) / _metres;
        Corner(Through(before.Near, from.Near, to.Near, after.Near, share), along, 0f, old);
        Corner(Through(before.Far, from.Far, to.Far, after.Far, share), along, 1f, old);
    }

    private void Corner(Vector3 at, float along, float over, float old)
    {
        _mesh.SurfaceSetColor(new Godot.Color(old, 0f, 0f));
        _mesh.SurfaceSetUV(new Vector2(along, over));
        _mesh.SurfaceAddVertex(at.ToGodot());
    }
}
