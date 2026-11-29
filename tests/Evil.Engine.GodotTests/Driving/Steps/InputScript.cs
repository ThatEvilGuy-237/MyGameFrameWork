using Evil.Engine.Input;

namespace Evil.Engine.GodotTests.Driving.Steps;

internal static class InputScript
{
    public static readonly MouseButton[] Buttons = [MouseButton.Left, MouseButton.Right, MouseButton.Middle];

    public static readonly Key[] Keys = [Key.A, Key.Space, Key.Escape, Key.Shift, Key.F1];

    private static readonly float[] WheelSteps = [1f, 2f, -1f, -3f];

    public static InputStep[] Make(Random random)
    {
        InputStep[] steps = new InputStep[random.Next(1, 40)];
        Vector2 pointer = Vector2.Zero;
        for (int i = 0; i < steps.Length; i++)
        {
            steps[i] = Step(random, pointer);
            if (steps[i] is PointerStep move)
            {
                pointer = move.Point;
            }
        }

        return steps;
    }

    private static InputStep Step(Random random, Vector2 pointer)
    {
        double roll = random.NextDouble();
        if (roll < 0.2)
        {
            return new PointerStep(new Vector2(Gen.Number(random, 0f, 1600f), Gen.Number(random, 0f, 900f)));
        }

        if (roll < 0.45)
        {
            return new MouseButtonStep(Gen.Pick(random, Buttons), Gen.Chance(random, 0.5), pointer);
        }

        if (roll < 0.7)
        {
            return new KeyStep(Gen.Pick(random, Keys), Gen.Chance(random, 0.5));
        }

        return roll < 0.8 ? new WheelStep(Gen.Pick(random, WheelSteps), pointer) : new FrameEnd();
    }
}
