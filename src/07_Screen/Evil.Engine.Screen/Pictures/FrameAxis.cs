namespace Evil.Engine.Screen;

internal sealed class FrameAxis
{
    private readonly float[] _source;
    private readonly float[] _target;

    public FrameAxis(float pictureLength, float startBorder, float endBorder, float targetStart, float targetLength)
    {
        float squash = targetLength < startBorder + endBorder ? targetLength / (startBorder + endBorder) : 1f;
        _source = [0f, startBorder, pictureLength - endBorder, pictureLength];
        _target = [targetStart, targetStart + startBorder * squash, targetStart + targetLength - endBorder * squash, targetStart + targetLength];
    }

    public List<FrameSpan> Spans(int part, FrameFill fill)
    {
        float source = _source[part + 1] - _source[part];
        float target = _target[part + 1] - _target[part];
        List<FrameSpan> spans = new List<FrameSpan>();
        if (source <= 0f || target <= 0f)
        {
            return spans;
        }

        if (fill == FrameFill.Stretch)
        {
            spans.Add(new FrameSpan(_source[part], source, _target[part], target));
        }
        else
        {
            AddTiles(spans, part, fill == FrameFill.RepeatWhole);
        }

        return spans;
    }

    private void AddTiles(List<FrameSpan> spans, int part, bool whole)
    {
        float source = _source[part + 1] - _source[part];
        float target = _target[part + 1] - _target[part];
        int count = whole ? Math.Max(1, (int)MathF.Round(target / source, MidpointRounding.AwayFromZero)) : (int)MathF.Ceiling(target / source - 1e-4f);
        float tile = whole ? target / count : source;
        for (int i = 0; i < count; i++)
        {
            float start = _target[part] + i * tile;
            float length = MathF.Min(tile, _target[part + 1] - start);
            float shown = whole ? source : length;
            spans.Add(new FrameSpan(_source[part], shown, start, length));
        }
    }
}
