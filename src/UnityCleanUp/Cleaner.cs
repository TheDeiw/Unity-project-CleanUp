using System.IO;
using System.IO.Enumeration;

namespace UnityCleanUp;

public sealed record CleanResult(long FreedBytes, int FailedFiles, bool Cancelled);

public static class Cleaner
{
    /// <summary>
    /// Deletes <paramref name="relativeFolders"/> inside a Unity project file by file, reporting freed bytes.
    /// Files that are in use are skipped and counted in <see cref="CleanResult.FailedFiles"/>.
    /// </summary>
    public static CleanResult Delete(string project, IEnumerable<string> relativeFolders, IProgress<long>? freed = null, CancellationToken ct = default)
    {
        if (!ProjectScanner.IsUnityProject(project))
            throw new InvalidOperationException($"Not a Unity project: {project}");

        var root = Path.GetFullPath(project);
        long freedBytes = 0;
        int failed = 0;

        foreach (var relative in relativeFolders)
        {
            var dir = Path.GetFullPath(Path.Combine(root, relative));
            // Guard against ever deleting outside the project or the project itself.
            if (!dir.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException($"Folder is outside the project: {relative}");
            // A junction or symlink anywhere on the way would redirect the delete outside the project.
            if (!Directory.Exists(dir) || IsBehindLink(root, dir)) continue;

            var result = Wipe(dir, freedBytes, freed, ct);
            freedBytes += result.FreedBytes;
            failed += result.FailedFiles;
            if (result.Cancelled) return new CleanResult(freedBytes, failed, true);
        }

        freed?.Report(freedBytes);
        return new CleanResult(freedBytes, failed, false);
    }

    /// <summary>Deletes one cache folder. A folder that is itself a junction or symlink is left alone.</summary>
    public static CleanResult DeleteFolder(string dir, IProgress<long>? freed = null, CancellationToken ct = default)
    {
        if (!Directory.Exists(dir) || new DirectoryInfo(dir).Attributes.HasFlag(FileAttributes.ReparsePoint))
            return new CleanResult(0, 0, false);
        return Wipe(dir, 0, freed, ct);
    }

    /// <summary>Deletes one downloaded .unitypackage inside <paramref name="cacheRoot"/>. False if it could not be deleted.</summary>
    public static bool DeletePackage(string cacheRoot, string file)
    {
        var root = Path.GetFullPath(cacheRoot);
        var full = Path.GetFullPath(file);
        if (!full.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
            || !full.EndsWith(".unitypackage", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException($"Not a package in the cache: {file}");
        if (!File.Exists(full) || new DirectoryInfo(root).Attributes.HasFlag(FileAttributes.ReparsePoint)
            || IsBehindLink(root, Path.GetDirectoryName(full)!))
            return false;
        return TryDeleteFile(full);
    }

    /// <summary>Deletes a folder file by file; progress is reported on top of <paramref name="before"/>.</summary>
    static CleanResult Wipe(string dir, long before, IProgress<long>? freed, CancellationToken ct)
    {
        long freedBytes = 0, lastReport = 0;
        int failed = 0;

        foreach (var (path, length) in ProjectScanner.EnumerateFiles(dir, (ref FileSystemEntry e) => (e.ToFullPath(), e.Length)))
        {
            if (ct.IsCancellationRequested) return new CleanResult(freedBytes, failed, true);

            if (TryDeleteFile(path)) freedBytes += length;
            else failed++;

            if (freed != null && Environment.TickCount64 - lastReport > 50)
            {
                freed.Report(before + freedBytes);
                lastReport = Environment.TickCount64;
            }
        }

        // Removes the now-empty folder tree; links are removed without touching their targets.
        try { Directory.Delete(dir, recursive: true); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }

        freed?.Report(before + freedBytes);
        return new CleanResult(freedBytes, failed, false);
    }

    static bool IsBehindLink(string root, string dir)
    {
        for (var d = new DirectoryInfo(dir); d != null && d.FullName.Length > root.Length; d = d.Parent)
            if (d.Attributes.HasFlag(FileAttributes.ReparsePoint)) return true;
        return false;
    }

    static bool TryDeleteFile(string path)
    {
        try
        {
            File.Delete(path);
            return true;
        }
        catch (UnauthorizedAccessException)
        {
            // Read-only files (common in PackageCache) need their attribute cleared first.
            try
            {
                File.SetAttributes(path, FileAttributes.Normal);
                File.Delete(path);
                return true;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return false; }
        }
        catch (IOException) { return false; }
    }
}
