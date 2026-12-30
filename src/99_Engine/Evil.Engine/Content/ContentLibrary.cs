using Evil.Engine.Characters;
using EvilFont = Evil.Engine.Screen.Font;
using EvilModel = Evil.Engine.World.Model;
using EvilSound = Evil.Engine.Audio.Sound;
using EvilTexture = Evil.Engine.World.Texture;

namespace Evil.Engine.Hosting;

public sealed class ContentLibrary
{
    private readonly ModelLoader _models = new ModelLoader();
    private readonly TextureLoader _textures = new TextureLoader();
    private readonly FontLoader _fonts = new FontLoader();
    private readonly SoundLoader _sounds = new SoundLoader();
    private readonly CharacterLoader _characters;
    private readonly FetchedAhead _ahead = new FetchedAhead();

    internal ContentLibrary(string root)
    {
        Root = root;
        _characters = new CharacterLoader(_textures);
    }

    public string Root { get; }

    public EvilModel Model(string path) => _models.Load(Locate(path));

    public EvilTexture Texture(string path) => _textures.Load(Locate(path));

    public EvilFont Font(string path) => _fonts.Load(Locate(path));

    public EvilSound Sound(string path) => _sounds.Load(Locate(path));

    public CharacterModel Character(string path) => _characters.Load(Locate(path));

    public void FetchAhead(string path) => _ahead.Ask(Locate(path));

    public bool IsFetched(string path) => _ahead.Has(Locate(path));

    internal CharacterLighting Characters => _characters.Lighting;

    internal void Close()
    {
        _characters.Close();
        _sounds.Close();
        _textures.Close();
        _fonts.Close();
        _models.Close();
        _ahead.Close();
    }

    private ContentLocation Locate(string path) => ContentLocation.Resolve(Root, path);
}
