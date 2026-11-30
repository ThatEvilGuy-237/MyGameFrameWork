using System.Numerics;

namespace Evil.Engine.GodotTests.Characters;

internal static class TravelClipTests
{
    [Test]
    public static void AClipPlayedOnceCarriesTheCharacterAlongItsPath()
    {
        ContentLibrary content = new ContentLibrary(new PuppetPackage().Root);
        CharacterModel puppet = content.Character("puppet");
        Check.True(puppet.Clips.HasTravel("wave"), "the wave carries the puppet");
        Check.True(!puppet.Clips.HasTravel("stand"), "the stand has no travel");
        Check.Near(Vector2.Zero, puppet.Clips.Travel("wave", 0f), "where it starts");
        Check.Near(new Vector2(0.1f, 0.25f), puppet.Clips.Travel("wave", 0.25f), "half way to the second point, at the package's scale of 0.5");
        Check.Near(new Vector2(0.2f, 0.5f), puppet.Clips.Travel("wave", 0.5f), "on the second point");
        Check.Near(new Vector2(0.35f, 0.75f), puppet.Clips.Travel("wave", 0.75f), "a straight line between two points");
        Check.Near(new Vector2(0.5f, 1f), puppet.Clips.Travel("wave", 1f), "the last point at the clip's end");
        Check.Near(Vector2.Zero, puppet.Clips.Travel("stand", 1f), "a clip without a travel stays where it is");
        void TooLate() => puppet.Clips.Travel("wave", 1.5f);
        Check.Throws<ArgumentOutOfRangeException>(TooLate, "between 0 and that");
        void Missing() => puppet.Clips.Travel("dance", 0f);
        Check.Throws<ArgumentException>(Missing, "stand, wave");
        puppet.Destroy();
        content.Close();
    }

    [Test]
    public static void TheMomentSaysHowFarTheClipHasPlayedAndAClipPlayedOnceEnds()
    {
        ContentLibrary content = new ContentLibrary(new PuppetPackage().Root);
        using Stage stage = Stage.Open();
        CharacterModel puppet = stage.Root.Add(content.Character("puppet"));
        Godot.AnimationPlayer player = new NodeSearch(puppet).First<Godot.AnimationPlayer>();
        Check.Near(0f, puppet.Clips.Moment, "nothing plays before the first clip");
        puppet.Clips.Play("wave");
        player.Advance(0.4);
        Check.Equal("wave", puppet.Clips.Current, "the clip that plays");
        Check.Near(0.4f, puppet.Clips.Moment, "0.4 s into the wave");
        Check.Near(new Vector2(0.16f, 0.4f), puppet.Clips.Travel("wave", puppet.Clips.Moment), "the path at that moment");
        player.Advance(0.8);
        Check.Equal(null, puppet.Clips.Current, "a clip played once has ended and nothing waits after it");
        Check.Near(0f, puppet.Clips.Moment, "no moment once it ended");
        puppet.Clips.Play("wave");
        puppet.Clips.Then("stand");
        player.Advance(1.05);
        Check.Equal("stand", puppet.Clips.Current, "the clip that waited plays once the wave ended");
        player.Advance(0.3);
        Check.Near(0.3f, puppet.Clips.Moment, "the moment counts from the start of the clip that waited", 0.06f);
        content.Close();
    }

    [Test]
    public static void ABadTravelIsRefusedWithTheClipsName()
    {
        const string Path = "\"points\": [[0.0, 0.0], [0.4, 1.0], [1.0, 2.0]]";
        new PuppetPackage().Refuses(Path, "\"points\": [[0.1, 0.0], [0.4, 1.0], [1.0, 2.0]]", "the clip 'wave' of", "first point is [0.1, 0]");
        new PuppetPackage().Refuses(Path, "\"points\": [[0.0, 0.0], [0.4, 1.0], [1.0, 2.0], [1.0, 2.0], [1.0, 2.0]]", "the clip 'wave' of", "covers 2.00 s of a clip of 1.00 s");
        new PuppetPackage().Refuses(Path, "\"points\": [[0.0, 0.0]]", "the clip 'wave' of", "a travel of 1 point");
        new PuppetPackage().Refuses(Path, "\"points\": [[0.0, 0.0], [0.4, 1.0, 3.0], [1.0, 2.0]]", "'points' of", "points of two finite numbers each");
        new PuppetPackage().Refuses(Path, "\"points\": [[0.0, 0.0], [0.4, 1e39], [1.0, 2.0]]", "'points' of", "points of two finite numbers each");
        new PuppetPackage().Refuses("\"step\": 0.5", "\"step\": 0", "the clip 'wave' of", "a travel step of 0 s");
        new PuppetPackage().Refuses("\"metres\": 1.5,", "\"metres\": 1.5, \"travel\": {\"step\": 1.0, \"points\": [[0.0, 0.0], [0.0, 1.0], [0.0, 2.0]]},", "the clip 'stand' of", "only a clip played once carries the character along a path");
    }
}
