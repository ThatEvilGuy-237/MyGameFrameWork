using Godot;

namespace Evil.Engine.Characters;

internal abstract class EffectProp
{
    protected EffectProp(Node3D node, EffectPlace place)
    {
        Node = node;
        Place = place;
    }

    public Node3D Node { get; }

    public EffectPlace Place { get; }

    public abstract float Force { set; }

    public void Free()
    {
        Node.GetParent()?.RemoveChild(Node);
        Node.Free();
    }
}
