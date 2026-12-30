using Godot;

namespace Evil.Engine.Characters;

internal sealed class FaceSheet
{
    private const int Steps = 24;
    private const float Wide = 0.116f;
    private const float Tall = 0.126f;
    private const float Middle = -0.018f;

    private readonly MeshDraft _draft = new MeshDraft();

    public ArrayMesh Made()
    {
        for (int row = 0; row <= Steps; row++)
        {
            for (int column = 0; column <= Steps; column++)
            {
                Vector2 map = new Vector2((float)column / Steps, (float)row / Steps);
                _draft.Corner(new Vector3(((map.X * 2f) - 1f) * Wide, (((map.Y * 2f) - 1f) * Tall) + Middle, 0f), Vector3.Back, map);
            }
        }

        for (int row = 0; row < Steps; row++)
        {
            for (int column = 0; column < Steps; column++)
            {
                int here = (row * (Steps + 1)) + column;
                _draft.Quad(here, here + 1, here + Steps + 2, here + Steps + 1);
            }
        }

        return _draft.Made();
    }
}
