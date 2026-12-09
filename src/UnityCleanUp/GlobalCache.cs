using System.ComponentModel;
using System.IO;

namespace UnityCleanUp;

public sealed record AssetPackage(string Path, string Name, string Publisher, long Size)
{
    public string SizeText => ProjectItem.FormatBytes(Size);
}

/// <summary>A cache Unity shares between all projects, shown on the "Global caches" page.</summary>
public sealed class GlobalCache(string key, string path) : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    public string Path { get; } = path;
    public string Name => L.T(key + "Name");
    public string Description => L.T(key + "Desc");

    /// <summary>Null until measured.</summary>
    public long? Size { get; set { field = value; Changed(); } }
    public bool IsLocked { get; set { field = value; Changed(); } }

    /// <summary>Individual downloads; only filled for the Asset Store cache.</summary>
    public List<AssetPackage>? Packages { get; set { field = value; Changed(); } }
    public bool HasPackages => Packages?.Count > 0;
    public string PackagesHeader => L.T("PackageList", Packages?.Count ?? 0);
    public bool IsExpanded { get; set; }
    public bool IsUnlocked => !IsLocked;
    public bool IsAssetStore => key == "AssetStore";

    /// <summary>Asset Store layout: Publisher\Category\Name.unitypackage. Largest first; links are not followed.</summary>
    public static List<AssetPackage> FindPackages(string root)
    {
        if (!Directory.Exists(root) || new DirectoryInfo(root).Attributes.HasFlag(FileAttributes.ReparsePoint)) return [];
        return ProjectScanner.EnumerateFiles(root, (ref System.IO.Enumeration.FileSystemEntry e) => (Path: e.ToFullPath(), e.Length))
            .Where(f => f.Path.EndsWith(".unitypackage", StringComparison.OrdinalIgnoreCase))
            .Select(f => new AssetPackage(f.Path,
                System.IO.Path.GetFileNameWithoutExtension(f.Path),
                System.IO.Path.GetRelativePath(root, f.Path).Split(System.IO.Path.DirectorySeparatorChar)[0],
                f.Length))
            .OrderByDescending(p => p.Size)
            .ToList();
    }

    public string SizeText => Size is { } size ? ProjectItem.FormatBytes(size) : "…";
    public bool CanClean => !IsLocked && Size > 0;
    public bool Exists => Directory.Exists(Path);

    // shortcut: default locations only (a relocated cache is not followed, so an odd path can never be wiped);
    // add UPM_CACHE_ROOT / ASSETSTORE_CACHE_PATH with strict validation if users ask.
    public static List<GlobalCache> All()
    {
        static string In(Environment.SpecialFolder folder, params string[] parts) =>
            System.IO.Path.Combine([Environment.GetFolderPath(folder), .. parts]);
        return
        [
            new("AssetStore", In(Environment.SpecialFolder.ApplicationData, "Unity", "Asset Store-5.x")),
            new("Packages", In(Environment.SpecialFolder.LocalApplicationData, "Unity", "cache")),
            new("Gi", In(Environment.SpecialFolder.UserProfile, "AppData", "LocalLow", "Unity", "Caches", "GiCache")),
        ];
    }

    /// <summary>Re-reads every text, e.g. after a language change.</summary>
    public void Refresh() => Changed();

    void Changed() => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string.Empty));
}
