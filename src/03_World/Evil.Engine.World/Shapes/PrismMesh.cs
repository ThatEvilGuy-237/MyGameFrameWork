using Evil.Engine.Mathematics;
using Evil.Engine.Platform;
using Godot;
using Vector3 = System.Numerics.Vector3;

namespace Evil.Engine.World;

internal sealed class PrismMesh
{
    private readonly Prism3 _shape;
    private readonly SurfaceTool _tool = new SurfaceTool();

    public PrismMesh(Prism3 shape) => _shape = shape;

    public void Fill(ArrayMesh mesh)
    {
        _tool.Begin(Mesh.PrimitiveType.Triangles);
        for (int index = 0; index < _shape.Sides; index++)
        {
            Cap(index, true);
            Cap(index, false);
            Side(index);
        }

        mesh.ClearSurfaces();
        _tool.Commit(mesh);
        _tool.Clear();
    }

    private void Cap(int corner, bool top)
    {
        Vector3 facing = top ? Vector3.UnitY : -Vector3.UnitY;
        Vector3 middle = facing * (_shape.Height / 2f);
        Vector3 here = _shape.Corner(corner, top);
        Vector3 next = _shape.Corner(corner + 1, top);
        Point(middle, facing, Flat(middle));
        Point(top ? next : here, facing, Flat(top ? next : here));
        Point(top ? here : next, facing, Flat(top ? here : next));
    }

    private void Side(int side)
    {
        Vector3 facing = _shape.Normal(side);
        float left = (float)side / _shape.Sides;
        float right = (side + 1f) / _shape.Sides;
        Vector3 leftTop = _shape.Corner(side - 1, true);
        Vector3 rightTop = _shape.Corner(side, true);
        Vector3 rightFoot = _shape.Corner(side, false);
        Vector3 leftFoot = _shape.Corner(side - 1, false);
        Point(leftTop, facing, new Vector2(left, 0f));
        Point(rightTop, facing, new Vector2(right, 0f));
        Point(rightFoot, facing, new Vector2(right, 1f));
        Point(leftTop, facing, new Vector2(left, 0f));
        Point(rightFoot, facing, new Vector2(right, 1f));
        Point(leftFoot, facing, new Vector2(left, 1f));
    }

    private void Point(Vector3 at, Vector3 facing, Vector2 picture)
    {
        _tool.SetNormal(facing.ToGodot());
        _tool.SetUV(picture);
        _tool.AddVertex(at.ToGodot());
    }

    private Vector2 Flat(Vector3 at) => new Vector2((at.X / (2f * _shape.Radius)) + 0.5f, (at.Z / (2f * _shape.Radius)) + 0.5f);
}
