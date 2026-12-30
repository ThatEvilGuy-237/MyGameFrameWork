using Godot;

namespace Evil.Engine.Characters;

internal sealed class HelixRibbon
{
    private const int Strands = 2;
    private const int Steps = 110;

    private readonly MeshDraft _draft = new MeshDraft();

    public ArrayMesh Made()
    {
        for (int strand = 0; strand < Strands; strand++)
        {
            Strand(strand);
        }

        return _draft.Made();
    }

    private void Strand(int strand)
    {
        Vector3 told = new Vector3(strand, 0f, 0f);
        int first = _draft.Corners;
        for (int step = 0; step <= Steps; step++)
        {
            float along = (float)step / Steps;
            _draft.Corner(told, Vector3.Up, new Vector2(0f, along));
            _draft.Corner(told, Vector3.Up, new Vector2(1f, along));
        }

        for (int step = 0; step < Steps; step++)
        {
            int here = first + (step * 2);
            _draft.Quad(here, here + 1, here + 3, here + 2);
        }
    }
}
