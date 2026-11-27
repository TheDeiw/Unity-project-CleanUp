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

    /// <summary>True while any operation runs; disables the clean buttons.</summary>
    public bool IsLocked { get; set { field = value; Changed(); } }

    public string? Error { get; set { field = value; Changed(); } }

    /// <summary>Checkbox for cleaning several projects at once.</summary>
    public bool IsChecked { get; set { field = value; Changed(); } }

    public void SetSizes(ProjectSizes sizes)
    {
        (Total, BuildCache, FullClean, IsMeasured) = (sizes.Total, sizes.BuildCache, sizes.FullClean, true);
        Changed();
    }

    public string Details => IsOpen ? $"Unity {UnityVersion}  ·  open in Unity" : $"Unity {UnityVersion}";
    public string TotalText => Error ?? (IsMeasured ? FormatBytes(Total) : "Measuring…");

    /// <summary>Share of the project that is cache, 0..1, for the size bar.</summary>
    public double CacheShare => Total == 0 ? 0 : (double)FullClean / Total;
    public string CacheShareText => IsMeasured ? string.Create(CultureInfo.InvariantCulture, $"{CacheShare * 100:0}% is cache") : "";

    public string BuildCacheText => IsMeasured ? FormatBytes(BuildCache) : "…";
    public string FullCleanText => IsMeasured ? FormatBytes(FullClean) : "…";

    public bool CanSelect => IsMeasured && !IsOpen && !IsLocked && FullClean > 0;
    public bool CanClearBuildCache => IsMeasured && !IsOpen && !IsLocked && BuildCache > 0;
    public bool CanFullClean => IsMeasured && !IsOpen && !IsLocked && FullClean > 0;

    public string BuildCacheTip => BuildCache == 0
        ? "No build cache to clear."
        : $"Deletes Library\\Bee ({FormatBytes(BuildCache)}). Opens without a reimport; the next build is slower.";

    public string FullCleanTip => FullClean == 0
        ? "Nothing to clean."
        : $"Deletes Library, Temp, obj and Logs ({FormatBytes(FullClean)}). Unity reimports the project on next open.";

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
