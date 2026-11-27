using System.ComponentModel;
using System.Globalization;

namespace UnityCleanUp;

/// <summary>One row in the project list.</summary>
public sealed class ProjectItem(string path, string name, string unityVersion, bool isOpen) : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    public string Path { get; } = path;
    public string Name { get; } = name;
    public string UnityVersion { get; } = unityVersion;

    public bool IsOpen { get; set { field = value; Changed(); } } = isOpen;
    public bool IsMeasured { get; private set; }
    public long Total { get; private set; }
    public long BuildCache { get; private set; }
    public long FullClean { get; private set; }

    /// <summary>Total size relative to the largest project, 0..1, for the size bar.</summary>
    public double Share { get; set { field = value; Changed(); } }

    /// <summary>True while any operation runs; disables the clean buttons.</summary>
    public bool IsLocked { get; set { field = value; Changed(); } }

    public string? Error { get; set { field = value; Changed(); } }

    /// <summary>Checkbox for cleaning several projects at once.</summary>
    public bool IsChecked { get; set { field = value; Changed(); } }

    public bool CanSelect => IsMeasured && !IsOpen && !IsLocked && FullClean > 0;

    public void SetSizes(ProjectSizes sizes)
    {
        (Total, BuildCache, FullClean, IsMeasured) = (sizes.Total, sizes.BuildCache, sizes.FullClean, true);
        Changed();
    }

    public string Details => IsOpen ? $"Unity {UnityVersion}  ·  Open in Unity, close it to clean" : $"Unity {UnityVersion}";
    public string TotalText => Error ?? (IsMeasured ? FormatBytes(Total) : "Measuring…");
    public string CacheText => IsMeasured ? $"{FormatBytes(FullClean)} cache" : "";

    public bool CanClearBuildCache => IsMeasured && !IsOpen && !IsLocked && BuildCache > 0;
    public bool CanFullClean => IsMeasured && !IsOpen && !IsLocked && FullClean > 0;

    public string BuildCacheButton => IsMeasured ? $"Clear build cache · {FormatBytes(BuildCache)}" : "Clear build cache";
    public string FullCleanButton => IsMeasured ? $"Full clean · {FormatBytes(FullClean)}" : "Full clean";

    public string BuildCacheHint => !IsMeasured ? "" : BuildCache == 0
        ? "Nothing to clear: there is no build cache (Library\\Bee)."
        : $"Frees {FormatBytes(BuildCache)} by deleting Library\\Bee. The project opens without a reimport; scripts recompile and the next build is slower.";

    public string FullCleanHint => !IsMeasured ? "" : FullClean == 0
        ? "Nothing to clean: Library, Temp, obj and Logs are already gone."
        : $"Frees {FormatBytes(FullClean)} by deleting Library, Temp, obj and Logs. Unity fully reimports the project on next open, which can take a while.";

    /// <summary>Used as the row's accessible name by screen readers and UI automation.</summary>
    public override string ToString() => Name;

    void Changed() => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string.Empty));

    public static string FormatBytes(long bytes) => bytes switch
    {
        >= 1L << 30 => string.Create(CultureInfo.InvariantCulture, $"{bytes / (double)(1L << 30):0.00} GB"),
        >= 1L << 20 => string.Create(CultureInfo.InvariantCulture, $"{bytes / (double)(1L << 20):0.0} MB"),
        >= 1L << 10 => string.Create(CultureInfo.InvariantCulture, $"{bytes / (double)(1L << 10):0} KB"),
        _ => $"{bytes} B",
    };
}
