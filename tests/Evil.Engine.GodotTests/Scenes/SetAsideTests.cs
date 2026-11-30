namespace Evil.Engine.GodotTests.Scenes;

internal static class SetAsideTests
{
    [Test]
    public static void ASceneSetAsideComesBackAsItWas()
    {
        using Stage stage = Stage.Open();
        MapAndBattle game = new MapAndBattle(stage);
        game.BattleOverMap();
        WorldObject kept = game.Battle.OwnWorld;
        game.Scenes.SetAside();
        game.Scenes.ApplyChanges();
        Check.True(game.Scenes.IsSetAside(game.Battle) && ReferenceEquals(game.Map, game.Scenes.Current), "off the stack, the one below on top again");
        Check.True(!kept.IsDestroyed && !kept.Visible, "its world kept, hidden");
        Check.True(game.Map.OwnWorld.Visible && game.Map.OwnCamera.IsCurrent, "the one below shown through its own camera");
        game.Scenes.Push(game.Battle);
        game.Scenes.ApplyChanges();
        Check.True(ReferenceEquals(kept, game.Battle.OwnWorld) && kept.Visible, "pushed again: the same world, shown");
        Check.True(game.Battle.OwnCamera.IsCurrent && !game.Scenes.IsSetAside(game.Battle), "its camera on screen, on the stack again");
        Check.Equal("map.enter map.pause battle.enter battle.pause map.resume map.pause battle.resume", game.Hooks, "entered once: paused and resumed, never built again");
    }

    [Test]
    public static void ASceneSetAsideEndsWithTheSceneItWasSetAsideFrom()
    {
        using Stage stage = Stage.Open();
        List<string> log = new List<string>();
        SceneStack scenes = new SceneStack(null, stage.Root);
        ProbeScene title = new ProbeScene("title", log);
        ProbeScene street = new ProbeScene("street", log);
        ProbeScene map = new ProbeScene("map", log);
        scenes.Push(title);
        scenes.Push(street);
        scenes.Push(map);
        scenes.ApplyChanges();
        WorldObject mapWorld = map.OwnWorld;
        scenes.SetAside();
        scenes.Pop();
        scenes.ApplyChanges();
        log.Clear();
        Check.True(mapWorld.IsDestroyed && !scenes.IsSetAside(map), "the street left, and the map set aside over it ended with it");
        scenes.Push(map);
        scenes.ApplyChanges();
        Check.Equal("title.pause map.enter", string.Join(' ', log), "pushed again later, it is built anew");
    }

    [Test]
    public static void ScenesSetAsideEndWithTheGame()
    {
        using Stage stage = Stage.Open();
        MapAndBattle game = new MapAndBattle(stage);
        game.BattleOverMap();
        game.Scenes.SetAside();
        game.Scenes.ApplyChanges();
        game.Log.Clear();
        game.Scenes.ExitAll();
        Check.Equal("battle.exit map.exit", game.Hooks, "the scene set aside ends first, then the stack top down");
    }

    [Test]
    public static void SettingAsideTheLastSceneSaysWhatToDo()
    {
        using Stage stage = Stage.Open();
        SceneStack scenes = new SceneStack(null, stage.Root);
        scenes.Push(new ProbeScene("title", []));
        scenes.ApplyChanges();
        scenes.SetAside();
        Check.Throws<InvalidOperationException>(scenes.ApplyChanges, "needs a scene below the top one to go back to");
    }
}
