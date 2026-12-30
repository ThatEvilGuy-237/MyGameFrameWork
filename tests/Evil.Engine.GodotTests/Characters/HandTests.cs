namespace Evil.Engine.GodotTests.Characters;

internal static class HandTests
{
    [Test]
    public static void AThingInTheHandGoesWhereTheHandGoes()
    {
        ContentLibrary content = new ContentLibrary(new PuppetPackage().Root);
        using Stage stage = Stage.Open();
        CharacterModel puppet = stage.Root.Add(content.Character("puppet"));
        WorldObject hand = puppet.Hand(HandSide.Right);
        Check.True(ReferenceEquals(hand, puppet.Hand(HandSide.Right)), "a hand is made once");
        Box held = hand.Add(new Box(new Vector3(0.1f, 0.1f, 0.1f), Color.White));
        Vector3 before = Place(held);
        Check.True(before.Y > 0.2f && before.Y < 0.3f, $"at the height of the hand, at half size ({before})");
        Godot.Skeleton3D rig = new NodeSearch(puppet).First<Godot.Skeleton3D>();
        rig.SetBonePosePosition(rig.FindBone("RightHand"), new Godot.Vector3(-0.5f, 1.5f, 0f));
        new NodeSearch(puppet).First<Godot.BoneAttachment3D>().OnSkeletonUpdate();
        Vector3 after = Place(held);
        Check.Near(0.5f, after.Y - before.Y, "the hand went up a metre, at half size, and the box with it");
        content.Close();
    }

    [Test]
    public static void ThingsStandUpAtTheThumbAndPointAlongTheFingers()
    {
        ContentLibrary content = new ContentLibrary(new PuppetPackage().Root);
        using Stage stage = Stage.Open();
        CharacterModel puppet = stage.Root.Add(content.Character("puppet"));
        Godot.Basis rig = new NodeSearch(puppet).First<Godot.Skeleton3D>().GlobalBasis.Orthonormalized();
        Godot.Basis hand = rig.Inverse() * ((Godot.Node3D)puppet.Hand(HandSide.Right).Node).GlobalBasis.Orthonormalized();
        Check.Near(1f, hand.Y.Dot(new Godot.Vector3(0f, 0f, 1f)), "up is from the little finger to the index");
        Check.Near(1f, (-hand.Z).Dot(new Godot.Vector3(-1f, 0f, 0f)), "forward is along the fingers");
        content.Close();
    }

    [Test]
    public static void AHandTheRigDoesNotHaveIsNamed()
    {
        ContentLibrary content = new ContentLibrary(new PuppetPackage().Root);
        using Stage stage = Stage.Open();
        CharacterModel puppet = stage.Root.Add(content.Character("puppet"));
        void TakeLeft() => puppet.Hand(HandSide.Left);
        Check.Throws<InvalidOperationException>(TakeLeft, "no bone 'LeftHand'");
        content.Close();
    }

    [Test]
    public static void APieceGoesOutOfSightAndIsStillWorn()
    {
        ContentLibrary content = new ContentLibrary(new PuppetPackage().Root);
        using Stage stage = Stage.Open();
        CharacterModel puppet = stage.Root.Add(content.Character("puppet"));
        Godot.MeshInstance3D Hat() => new NodeSearch(puppet).Mesh("hat") ?? throw new CheckFailed("the hat is gone");
        puppet.Wear("hat");
        puppet.Hide("hat");
        Check.True(puppet.Wears("hat") && !Hat().Visible, "worn, and not seen");
        puppet.Show("hat");
        Check.True(Hat().Visible, "seen again");
        void HideMissing() => puppet.Hide("scarf");
        Check.Throws<ArgumentException>(HideMissing, "not wearing 'scarf'");
        content.Close();
    }

    private static Vector3 Place(WorldObject held)
    {
        Godot.Vector3 at = ((Godot.Node3D)held.Node).GlobalPosition;
        return new Vector3(at.X, at.Y, at.Z);
    }
}
