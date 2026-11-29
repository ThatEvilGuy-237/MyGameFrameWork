using Evil.Engine.Input;

namespace Evil.Engine.GodotTests.Driving.Steps;

internal abstract record InputStep
{
    public virtual bool EndsFrame => false;

    public abstract Godot.InputEvent? RealEvent();

    public abstract void FeedTo(InputDriver driver);
}
