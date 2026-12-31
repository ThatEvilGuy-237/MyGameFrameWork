using Godot;

namespace Evil.Engine.Hosting;

internal sealed class FetchedAhead
{
    private const string Folder = "/";
    private const string NoScreen = "headless";

    private readonly Dictionary<string, Resource?> _asked = new Dictionary<string, Resource?>(StringComparer.Ordinal);
    private readonly HashSet<string> _here = new HashSet<string>(StringComparer.Ordinal);

    public void Ask(ContentLocation location)
    {
        foreach (string file in FilesOf(location))
        {
            if (_asked.ContainsKey(file))
            {
                continue;
            }

            if (DisplayServer.GetName() == NoScreen)
            {
                _asked[file] = null;
                _here.Add(file);
                continue;
            }

            Error error = ResourceLoader.LoadThreadedRequest(file);
            if (error != Error.Ok)
            {
                throw location.Unreadable("something to fetch ahead", error);
            }

            _asked[file] = null;
        }
    }

    public bool Has(ContentLocation location)
    {
        bool all = true;
        foreach (string file in FilesOf(location))
        {
            all &= IsHere(file);
        }

        return all;
    }

    public void Close()
    {
        foreach (string file in new List<string>(_asked.Keys))
        {
            Resource? kept = _here.Contains(file) ? _asked[file] : ResourceLoader.LoadThreadedGet(file);
            kept?.Dispose();
        }

        _asked.Clear();
        _here.Clear();
    }

    private static IReadOnlyList<string> FilesOf(ContentLocation location)
    {
        if (location.IsImported)
        {
            return [location.Full];
        }

        List<string> files = new List<string>();
        foreach (string entry in ResourceLoader.ListDirectory(location.Full))
        {
            if (!entry.EndsWith(Folder, StringComparison.Ordinal))
            {
                files.Add(location.Inside(entry).Full);
            }
        }

        return files.Count > 0 ? files : throw location.NothingToFetch();
    }

    private bool IsHere(string file)
    {
        if (_here.Contains(file))
        {
            return true;
        }

        if (!_asked.ContainsKey(file) || ResourceLoader.LoadThreadedGetStatus(file) != ResourceLoader.ThreadLoadStatus.Loaded)
        {
            return false;
        }

        _asked[file] = ResourceLoader.LoadThreadedGet(file);
        _here.Add(file);
        return true;
    }
}
