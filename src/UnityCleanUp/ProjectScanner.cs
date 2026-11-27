using System.IO;
using System.IO.Enumeration;

namespace UnityCleanUp;

public sealed record ProjectSizes(long Total, long BuildCache, long FullClean);

public static class ProjectScanner
{
    /// <summary>Folders Unity regenerates on its own. Relative to the project root.</summary>
    public static readonly string[] FullCleanFolders = ["Library", "Temp", "obj", "Logs"];

    /// <summary>Build and script compilation cache. Usually the biggest part of Library.</summary>
    public static readonly string[] BuildCacheFolders = [Path.Combine("Library", "Bee")];

    static readonly HashSet<string> SkippedNames = new(StringComparer.OrdinalIgnoreCase)
    {
        ".git", ".svn", ".vs", ".idea", "node_modules", "$RECYCLE.BIN", "System Volume Information",
    };

    static readonly EnumerationOptions TopLevelOptions = new() { IgnoreInaccessible = true, AttributesToSkip = 0 };

    static readonly EnumerationOptions RecursiveOptions = new()
    {
        IgnoreInaccessible = true, AttributesToSkip = 0, RecurseSubdirectories = true,
    };

    public static bool IsUnityProject(string dir) =>
        File.Exists(Path.Combine(dir, "ProjectSettings", "ProjectVersion.txt"))
        && Directory.Exists(Path.Combine(dir, "Assets"));

    /// <summary>Walks the tree under <paramref name="root"/>. Never descends into a found project or a symlink.</summary>
    public static List<string> FindProjects(string root, IProgress<(string Dir, int Found)>? progress = null, CancellationToken ct = default)
    {
        var found = new List<string>();
        var pending = new Stack<string>();
        pending.Push(root);
        long lastReport = 0;

        while (pending.TryPop(out var dir))
        {
            ct.ThrowIfCancellationRequested();
            if (IsUnityProject(dir))
            {
                found.Add(dir);
                continue;
            }

            if (progress != null && Environment.TickCount64 - lastReport > 50)
            {
                progress.Report((dir, found.Count));
                lastReport = Environment.TickCount64;
            }

            try
            {
                foreach (var sub in new DirectoryInfo(dir).EnumerateDirectories("*", TopLevelOptions))
                    if (!IsLink(sub) && !SkippedNames.Contains(sub.Name))
                        pending.Push(sub.FullName);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        found.Sort(StringComparer.OrdinalIgnoreCase);
        return found;
    }

    public static string ReadUnityVersion(string project)
    {
        const string key = "m_EditorVersion:";
        try
        {
            foreach (var line in File.ReadLines(Path.Combine(project, "ProjectSettings", "ProjectVersion.txt")))
                if (line.StartsWith(key, StringComparison.Ordinal))
                    return line[key.Length..].Trim();
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
        return "unknown";
    }

    /// <summary>The Unity Editor keeps Temp\UnityLockfile exclusively locked while the project is open.</summary>
    public static bool IsOpenInUnity(string project)
    {
        var lockFile = Path.Combine(project, "Temp", "UnityLockfile");
        if (!File.Exists(lockFile)) return false;
        try
        {
            using var _ = new FileStream(lockFile, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
            return false;
        }
        catch (IOException) { return true; }
        catch (UnauthorizedAccessException) { return true; }
    }

    /// <summary>One pass over the project: Library\Bee is counted once and reused for all three numbers.</summary>
    public static ProjectSizes Measure(string project, CancellationToken ct = default)
    {
        long total = 0, buildCache = 0, fullClean = 0;
        foreach (var entry in new DirectoryInfo(project).EnumerateFileSystemInfos("*", TopLevelOptions))
        {
            long size;
            if (entry is DirectoryInfo library && !IsLink(library) && library.Name.Equals("Library", StringComparison.OrdinalIgnoreCase))
            {
                size = 0;
                foreach (var child in library.EnumerateFileSystemInfos("*", TopLevelOptions))
                {
                    long childSize = SizeOf(child, ct);
                    if (child.Name.Equals("Bee", StringComparison.OrdinalIgnoreCase)) buildCache = childSize;
                    size += childSize;
                }
            }
            else
            {
                size = SizeOf(entry, ct);
            }

            total += size;
            if (entry is DirectoryInfo && FullCleanFolders.Contains(entry.Name, StringComparer.OrdinalIgnoreCase))
                fullClean += size;
        }
        return new ProjectSizes(total, buildCache, fullClean);
    }

    public static long GetFolderSize(string dir, CancellationToken ct = default)
    {
        if (!Directory.Exists(dir)) return 0;
        long total = 0;
        int count = 0;
        foreach (var length in EnumerateFiles(dir, (ref FileSystemEntry e) => e.Length))
        {
            total += length;
            if ((++count & 4095) == 0) ct.ThrowIfCancellationRequested();
        }
        return total;
    }

    /// <summary>All files under <paramref name="dir"/>, without following symlinks/junctions.</summary>
    internal static FileSystemEnumerable<T> EnumerateFiles<T>(string dir, FileSystemEnumerable<T>.FindTransform transform) =>
        new(dir, transform, RecursiveOptions)
        {
            ShouldIncludePredicate = (ref FileSystemEntry e) => !e.IsDirectory,
            ShouldRecursePredicate = (ref FileSystemEntry e) => (e.Attributes & FileAttributes.ReparsePoint) == 0,
        };

    static long SizeOf(FileSystemInfo entry, CancellationToken ct) => entry switch
    {
        FileInfo file => file.Length,
        DirectoryInfo dir when !IsLink(dir) => GetFolderSize(dir.FullName, ct),
        _ => 0,
    };

    static bool IsLink(FileSystemInfo entry) => entry.Attributes.HasFlag(FileAttributes.ReparsePoint);
}
