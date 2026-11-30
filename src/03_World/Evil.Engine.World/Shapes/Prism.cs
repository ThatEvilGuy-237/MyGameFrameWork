using Evil.Engine.Mathematics;
using Godot;
using Color = Evil.Engine.Core.Color;

namespace Evil.Engine.World;

public sealed class Prism : ShapeObject
{
    private readonly ArrayMesh _mesh;
    private Prism3 _shape;

    public Prism()
        : this(8, 0.5f, 1f, Color.White)
    {
    }

    public Prism(int sides, float radius, float height, Color color)
        : this(new Prism3(sides, radius, height), color)
    {
    }

    private Prism(Prism3 shape, Color color)
        : base(Built(shape), color)
    {
        _shape = shape;
        _mesh = (ArrayMesh)Mesh;
    }

    public Prism3 Shape => _shape;

    public int Sides
    {
        get => _shape.Sides;
        set => Reshape(new Prism3(value, _shape.Radius, _shape.Height));
    }

    public float Radius
    {
        get => _shape.Radius;
        set => Reshape(new Prism3(_shape.Sides, value, _shape.Height));
    }

    public float Height
    {
        get => _shape.Height;
        set => Reshape(new Prism3(_shape.Sides, _shape.Radius, value));
    }

    private protected override float? LocalHit(Ray3 localRay) => localRay.Intersect(_shape);

    private static ArrayMesh Built(Prism3 shape)
    {
        ArrayMesh mesh = new ArrayMesh();
        new PrismMesh(shape).Fill(mesh);
        return mesh;
    }

    private void Reshape(Prism3 shape)
    {
        RequireAlive();
        _shape = shape;
        new PrismMesh(shape).Fill(_mesh);
    }
}
