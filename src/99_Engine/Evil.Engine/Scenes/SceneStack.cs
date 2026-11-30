using Evil.Engine.Cameras;
using Evil.Engine.Core;
using Evil.Engine.Hosting;
using Evil.Engine.Lighting;
using Evil.Engine.Screen;
using Evil.Engine.World;

namespace Evil.Engine.Scenes;

public sealed class SceneStack
{
    private readonly List<Scene> _scenes = [];
    private readonly Queue<SceneChange> _pending = new Queue<SceneChange>();
    private readonly Dictionary<Scene, List<Scene>> _aside = new Dictionary<Scene, List<Scene>>();
    private readonly GameContext? _game;
    private readonly WorldObject _worlds;

    internal SceneStack(GameContext? game, WorldObject worlds)
    {
        _game = game;
        _worlds = worlds;
    }

    public Scene? Current => _scenes.Count > 0 ? _scenes[^1] : null;

    public int Count => _scenes.Count;

    public IReadOnlyList<Scene> All => _scenes;

    public bool HasPendingChanges => _pending.Count > 0;

    public void Push(Scene scene)
    {
        ArgumentNullException.ThrowIfNull(scene);
        _pending.Enqueue(new SceneChange(SceneChangeKind.Push, scene));
    }

    public void Pop() => _pending.Enqueue(new SceneChange(SceneChangeKind.Pop, null));

    public void SetAside() => _pending.Enqueue(new SceneChange(SceneChangeKind.SetAside, null));

    public bool IsSetAside(Scene scene) => Owner(scene) is not null;

    public void Switch(Scene scene)
    {
        ArgumentNullException.ThrowIfNull(scene);
        _pending.Enqueue(new SceneChange(SceneChangeKind.Switch, scene));
    }

    internal void ApplyChanges()
    {
        while (_pending.TryDequeue(out SceneChange change))
        {
            switch (change.Kind)
            {
                case SceneChangeKind.Push:
                    Current?.RunPause();
                    Add(change.Scene!);
                    break;
                case SceneChangeKind.Pop:
                    RemoveTop();
                    Current?.RunResume();
                    break;
                case SceneChangeKind.SetAside:
                    PutTopAside();
                    Current?.RunResume();
                    break;
                case SceneChangeKind.Switch:
                    if (Current is not null)
                    {
                        RemoveTop();
                    }

                    Add(change.Scene!);
                    break;
            }
        }
    }

    internal void Update(GameTime time) => Current?.RunUpdate(time);

    internal void KeepRoom(float sideRoom)
    {
        foreach (Scene scene in _scenes)
        {
            scene.View?.KeepRoom(sideRoom);
        }
    }

    internal void Draw(Canvas canvas)
    {
        for (int i = FirstVisible(); i < _scenes.Count; i++)
        {
            Scene scene = _scenes[i];
            canvas.ResetTransform();
            scene.RunDraw(canvas);
            if (canvas.Depth != 0)
            {
                throw new InvalidOperationException($"{scene.GetType().Name}.Draw left {canvas.Depth} Push() without a matching Pop(). Write using (canvas.Group()) so each group closes itself.");
            }
        }
    }

    internal void ExitAll()
    {
        _pending.Clear();
        for (int i = _scenes.Count - 1; i >= 0; i--)
        {
            EndAside(_scenes[i]);
            _scenes[i].RunExit();
            _scenes[i].Detach();
        }

        _scenes.Clear();
    }

    private void Add(Scene scene)
    {
        if (Owner(scene) is Scene owner)
        {
            BringBack(scene, owner);
            return;
        }

        if (_scenes.Contains(scene))
        {
            throw new InvalidOperationException($"{scene.GetType().Name} is already on the scene stack. A scene object can be there once: make a new one to show it again.");
        }

        WorldObject world = _worlds.Add(new WorldObject(scene.GetType().Name));
        Camera camera = new Camera();
        camera.Name = "Camera";
        world.Add(camera);
        camera.KeepRoom(_game?.Display.SideRoom ?? 0f);
        scene.Attach(_game, world, camera, new Atmosphere());
        _scenes.Add(scene);
        RefreshViews();
        scene.RunEnter();
    }

    private void RemoveTop()
    {
        if (_scenes.Count == 0)
        {
            throw new InvalidOperationException("Scenes.Pop() with no scene on the stack. Push a scene first, or call Game.Exit() to end the game.");
        }

        Scene top = _scenes[^1];
        _scenes.RemoveAt(_scenes.Count - 1);
        End(top);
        RefreshViews();
    }

    private void End(Scene scene)
    {
        EndAside(scene);
        scene.RunExit();
        scene.Root!.Destroy();
        scene.Detach();
    }

    private void EndAside(Scene owner)
    {
        if (_aside.Remove(owner, out List<Scene>? kept))
        {
            foreach (Scene scene in kept)
            {
                End(scene);
            }
        }
    }

    private void PutTopAside()
    {
        if (_scenes.Count < 2)
        {
            throw new InvalidOperationException("Scenes.SetAside() needs a scene below the top one to go back to. Pop() ends the last scene; Game.Exit() ends the game.");
        }

        Scene top = _scenes[^1];
        _scenes.RemoveAt(_scenes.Count - 1);
        top.RunPause();
        top.Root!.Visible = false;
        Scene owner = _scenes[^1];
        if (!_aside.TryGetValue(owner, out List<Scene>? kept))
        {
            kept = [];
            _aside[owner] = kept;
        }

        kept.Add(top);
        RefreshViews();
    }

    private void BringBack(Scene scene, Scene owner)
    {
        _aside[owner].Remove(scene);
        _scenes.Add(scene);
        scene.View!.KeepRoom(_game?.Display.SideRoom ?? 0f);
        RefreshViews();
        scene.RunResume();
    }

    private Scene? Owner(Scene scene)
    {
        foreach (KeyValuePair<Scene, List<Scene>> pair in _aside)
        {
            if (pair.Value.Contains(scene))
            {
                return pair.Key;
            }
        }

        return null;
    }

    private void RefreshViews()
    {
        if (_scenes.Count == 0)
        {
            return;
        }

        int first = FirstVisible();
        for (int i = 0; i < _scenes.Count; i++)
        {
            _scenes[i].Root!.Visible = i >= first;
        }

        _scenes[first].View!.MakeCurrent();
    }

    private int FirstVisible()
    {
        if (_scenes.Count == 0)
        {
            return 0;
        }

        int first = _scenes.Count - 1;
        while (first > 0 && _scenes[first].IsOverlay)
        {
            first--;
        }

        return first;
    }
}
