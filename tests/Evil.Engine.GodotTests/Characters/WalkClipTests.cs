namespace Evil.Engine.GodotTests.Characters;

internal static class WalkClipTests
{
    [Test]
    public static void AWalkingLoopSaysHowFarItCarriesTheCharacter()
    {
        ContentLibrary content = new ContentLibrary(new PuppetPackage().Root);
        CharacterModel puppet = content.Character("puppet");
        Check.Near(0.75f, puppet.Clips.Metres("stand"), "1.5 metres a loop in the file, at the package's scale of 0.5");
        Check.Near(0f, puppet.Clips.Metres("wave"), "a clip without metres stays where it is");
        void Missing() => puppet.Clips.Metres("dance");
        Check.Throws<ArgumentException>(Missing, "stand, wave");
        puppet.Destroy();
        content.Close();
    }

    [Test]
    public static void OnlyALoopCarriesTheCharacterForward()
    {
        new PuppetPackage().Refuses("\"wave\": {\"seconds\": 1.0, \"loops\": false,", "\"wave\": {\"seconds\": 1.0, \"loops\": false, \"metres\": 0.8,", "the clip 'wave' of", "only a clip that loops carries it forward");
        new PuppetPackage().Refuses("\"metres\": 1.5", "\"metres\": -1.5", "the clip 'stand' of", "by more than 0");
    }

    [Test]
    public static void ClipsPlayFasterSlowerOrBackwards()
    {
        ContentLibrary content = new ContentLibrary(new PuppetPackage().Root);
        using Stage stage = Stage.Open();
        CharacterModel puppet = stage.Root.Add(content.Character("puppet"));
        Godot.AnimationPlayer player = new NodeSearch(puppet).First<Godot.AnimationPlayer>();
        Check.Near(1f, puppet.Clips.Speed, "as made at first");
        puppet.Clips.Play("stand");
        puppet.Clips.Speed = -1f;
        Check.Near(-1f, player.SpeedScale, "backwards: a walk played for a step back");
        player.Advance(0.5);
        Check.Near(1.5f, (float)player.CurrentAnimationPosition, "half a second back from the start of a 2 second loop");
        void Endless() => puppet.Clips.Speed = float.NaN;
        Check.Throws<ArgumentException>(Endless, "finite");
        content.Close();
    }
}
