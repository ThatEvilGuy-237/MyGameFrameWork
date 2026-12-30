namespace Evil.Engine.GodotTests.Characters;

internal static class EffectTests
{
    private const string Strength = "force";

    [Test]
    public static void TheEffectsComeInOrder()
    {
        Check.Equal("Rage|Dimension|Stun|Heal|Broken|Demon|Ward", string.Join('|', BodyEffect.All), "names, in the order a list shows them");
        Check.True(BodyEffect.All[0] == BodyEffect.Rage, "Rage first");
        Check.Equal("Broken", BodyEffect.Broken.Name, "a name of its own");
    }

    [Test]
    public static void EveryEffectLiesOverTheBodyAndComesOffWithoutATrace()
    {
        ContentLibrary content = new ContentLibrary(new PuppetPackage().Root);
        content.Characters.Shading = CharacterShading.LifelikeAndOutline;
        using Stage stage = Stage.Open();
        CharacterModel puppet = stage.Root.Add(content.Character("puppet"));
        NodeSearch search = new NodeSearch(puppet);
        Godot.Material own = search.Material("body");
        int nodes = search.Count<Godot.Node>();
        foreach (BodyEffect effect in BodyEffect.All)
        {
            Check.Near(0f, puppet.Effects[effect], $"no {effect} at first");
            puppet.Effects[effect] = 0.7f;
            Check.Near(0.7f, puppet.Effects[effect], $"as much {effect} as was asked");
            Check.Near(0.7f, Overlay(search, "body").GetShaderParameter(Strength).AsSingle(), $"{effect} over the body");
            Check.Near(0.7f, Overlay(search, "face").GetShaderParameter(Strength).AsSingle(), $"{effect} over a part without a line");
            Check.True(search.Count<Godot.Node>() > nodes, $"{effect} brings what stands round the body");
            Check.True(search.Material("body") == own, "the body keeps its own look under it");
            puppet.Effects[effect] = 0f;
            CheckPlain(search, nodes);
        }

        content.Close();
    }

    [Test]
    public static void ClearTakesEveryEffectOff()
    {
        ContentLibrary content = new ContentLibrary(new PuppetPackage().Root);
        using Stage stage = Stage.Open();
        CharacterModel puppet = stage.Root.Add(content.Character("puppet"));
        NodeSearch search = new NodeSearch(puppet);
        int nodes = search.Count<Godot.Node>();
        puppet.Effects[BodyEffect.Rage] = 1f;
        puppet.Effects[BodyEffect.Heal] = 0.5f;
        Check.Equal("Rage|Heal", string.Join('|', puppet.Effects.Shown), "both are on");
        Godot.Material? next = Overlay(search, "face").NextPass;
        Check.True(next is Godot.ShaderMaterial, "one lies over the other");
        puppet.Effects[BodyEffect.Rage] = 0f;
        Check.Equal("Heal", string.Join('|', puppet.Effects.Shown), "one stays");
        Check.Near(0.5f, Overlay(search, "face").GetShaderParameter(Strength).AsSingle(), "as strong as it was");
        puppet.Effects.Clear();
        Check.Equal(0, puppet.Effects.Shown.Count, "and then none");
        CheckPlain(search, nodes);
        content.Close();
    }

    [Test]
    public static void AStrengthGoesFromNothingToAllOfIt()
    {
        ContentLibrary content = new ContentLibrary(new PuppetPackage().Root);
        using Stage stage = Stage.Open();
        CharacterModel puppet = stage.Root.Add(content.Character("puppet"));
        void TooMuch() => puppet.Effects[BodyEffect.Rage] = 1.1f;
        void TooLittle() => puppet.Effects[BodyEffect.Rage] = -0.1f;
        void NoNumber() => puppet.Effects[BodyEffect.Rage] = float.NaN;
        void Nothing() => puppet.Effects[null!] = 1f;
        Check.Throws<ArgumentOutOfRangeException>(TooMuch, "Effects[Rage]");
        Check.Throws<ArgumentOutOfRangeException>(TooLittle, "from 0");
        Check.Throws<ArgumentOutOfRangeException>(NoNumber, "to 1");
        Check.Throws<ArgumentNullException>(Nothing, "effect");
        Check.Equal(0, puppet.Effects.Shown.Count, "a refused strength puts nothing on");
        content.Close();
    }

    [Test]
    public static void AnEffectStaysOnThroughClothingAndShading()
    {
        ContentLibrary content = new ContentLibrary(new PuppetPackage().Root);
        using Stage stage = Stage.Open();
        CharacterModel puppet = stage.Root.Add(content.Character("puppet"));
        CharacterModel other = stage.Root.Add(content.Character("puppet"));
        NodeSearch search = new NodeSearch(puppet);
        puppet.Effects[BodyEffect.Broken] = 0.6f;
        puppet.WearOutfit("dressed");
        Check.Near(0.6f, Overlay(search, "hat").GetShaderParameter(Strength).AsSingle(), "what is put on later has it too");
        content.Characters.Shading = CharacterShading.TwoTonesAndOutline;
        puppet.ShadeNow();
        Check.Near(0.6f, Overlay(search, "hat").GetShaderParameter(Strength).AsSingle(), "in every shading");
        Check.Equal(0, other.Effects.Shown.Count, "and nobody else has it");
        Check.True(new NodeSearch(other).Mesh("body")!.MaterialOverlay is null, "though they share their files");
        content.Close();
    }

    private static Godot.ShaderMaterial Overlay(NodeSearch search, string mesh) =>
        search.Mesh(mesh)?.MaterialOverlay as Godot.ShaderMaterial ?? throw new CheckFailed($"nothing lies over '{mesh}'");

    private static void CheckPlain(NodeSearch search, int nodes)
    {
        Godot.MeshInstance3D body = search.Mesh("body")!;
        Check.True(body.MaterialOverlay is null, "nothing lies over the body any more");
        Check.Near(0f, body.ExtraCullMargin, "and it is seen or not as before");
        Check.Equal(nodes, search.Count<Godot.Node>(), "no node is left behind");
        if (search.Material("body").NextPass is Godot.ShaderMaterial line)
        {
            Check.Near(0f, line.GetShaderParameter("glow_amount").AsSingle(), "the line is itself again");
        }
    }
}
