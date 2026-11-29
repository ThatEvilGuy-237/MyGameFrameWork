using Godot;

namespace Evil.Engine.Screen;

internal sealed class SheetChain(CanvasItem owner)
{
    private readonly List<Rid> _plain = new List<Rid>();
    private readonly List<TextSheet> _texts = new List<TextSheet>();
    private TextSheetShader? _shader;
    private Rid _current = owner.GetCanvasItem();
    private Transform2D _transform = Transform2D.Identity;
    private int _plainUsed;
    private int _textsUsed;
    private int _order;
    private bool _needsPlain;

    public int Count => _plain.Count + _texts.Count;

    public int TextSheetsShown => _textsUsed;

    public Rid Current
    {
        get
        {
            if (_needsPlain)
            {
                NextPlain();
            }

            return _current;
        }
    }

    public void StartFrame()
    {
        for (int i = 0; i < _plainUsed; i++)
        {
            RenderingServer.CanvasItemClear(_plain[i]);
        }

        for (int i = 0; i < _textsUsed; i++)
        {
            _texts[i].Hide();
        }

        _plainUsed = 0;
        _textsUsed = 0;
        _order = 0;
        _needsPlain = false;
        _current = owner.GetCanvasItem();
        _transform = Transform2D.Identity;
    }

    public void SetTransform(Transform2D transform)
    {
        _transform = transform;
        if (!_needsPlain)
        {
            RenderingServer.CanvasItemAddSetTransform(_current, transform);
        }
    }

    public TextInk Ink(Godot.Color letters, Godot.Color outline, bool outlined)
    {
        if (!outlined || (letters.A >= 1f && outline.A >= 1f))
        {
            return new TextInk(Current, letters, outline);
        }

        TextSheet sheet = NextText();
        sheet.Show(++_order, letters, outline, _transform);
        _needsPlain = true;
        return new TextInk(sheet.Content, TextSheet.LetterMark, TextSheet.OutlineMark);
    }

    public void Close()
    {
        StartFrame();
        foreach (Rid sheet in _plain)
        {
            RenderingServer.FreeRid(sheet);
        }

        foreach (TextSheet sheet in _texts)
        {
            sheet.Close();
        }

        _plain.Clear();
        _texts.Clear();
        _shader?.Close();
        _shader = null;
    }

    private void NextPlain()
    {
        if (_plainUsed == _plain.Count)
        {
            Rid made = RenderingServer.CanvasItemCreate();
            RenderingServer.CanvasItemSetParent(made, owner.GetCanvasItem());
            RenderingServer.CanvasItemSetDefaultTextureFilter(made, RenderingServer.CanvasItemTextureFilter.LinearWithMipmaps);
            _plain.Add(made);
        }

        _current = _plain[_plainUsed++];
        _needsPlain = false;
        RenderingServer.CanvasItemSetDrawIndex(_current, ++_order);
        RenderingServer.CanvasItemAddSetTransform(_current, _transform);
    }

    private TextSheet NextText()
    {
        if (_textsUsed == _texts.Count)
        {
            _shader ??= new TextSheetShader();
            _texts.Add(new TextSheet(owner.GetCanvasItem(), _shader));
        }

        return _texts[_textsUsed++];
    }
}
