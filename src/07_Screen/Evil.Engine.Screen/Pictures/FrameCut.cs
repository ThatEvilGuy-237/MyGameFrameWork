using Evil.Engine.Mathematics;

namespace Evil.Engine.Screen;

internal sealed class FrameCut
{
    internal const int MostPieces = 16384;

    public FrameCut(float pictureWidth, float pictureHeight, FrameBorders borders, RectF target, FrameFill edges, FrameFill middle)
    {
        FrameAxis across = new FrameAxis(pictureWidth, borders.Left, borders.Right, target.X, target.Width);
        FrameAxis down = new FrameAxis(pictureHeight, borders.Top, borders.Bottom, target.Y, target.Height);
        for (int row = 0; row < 3; row++)
        {
            for (int column = 0; column < 3; column++)
            {
                FrameFill along = row == 1 ? middle : edges;
                FrameFill upDown = column == 1 ? middle : edges;
                AddCell(across.Spans(column, column == 1 ? along : FrameFill.Stretch), down.Spans(row, row == 1 ? upDown : FrameFill.Stretch));
            }
        }
    }

    public List<FramePiece> Pieces { get; } = new List<FramePiece>();

    internal static InvalidOperationException TooMany(long pieces) =>
        new InvalidOperationException($"Canvas.DrawFrame: this frame needs {pieces} pieces and one call draws at most {MostPieces}; a repeated part is too small for the size asked. Repeat a larger part of the picture, or use FrameFill.Stretch.");

    private void AddCell(List<FrameSpan> columns, List<FrameSpan> rows)
    {
        long needed = Pieces.Count + (long)columns.Count * rows.Count;
        if (needed > MostPieces)
        {
            throw TooMany(needed);
        }

        foreach (FrameSpan row in rows)
        {
            foreach (FrameSpan column in columns)
            {
                RectF source = new RectF(column.SourceStart, row.SourceStart, column.SourceLength, row.SourceLength);
                RectF target = new RectF(column.TargetStart, row.TargetStart, column.TargetLength, row.TargetLength);
                Pieces.Add(new FramePiece(source, target, column.Turned, row.Turned));
            }
        }
    }
}
