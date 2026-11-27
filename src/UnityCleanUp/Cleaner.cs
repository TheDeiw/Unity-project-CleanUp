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
        long freedBytes = 0, lastReport = 0;
        int failed = 0;

        foreach (var relative in relativeFolders)
        {
            var dir = Path.GetFullPath(Path.Combine(root, relative));
            // Guard against ever deleting outside the project or the project itself.
            if (!dir.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException($"Folder is outside the project: {relative}");
            if (!Directory.Exists(dir)) continue;

            foreach (var (path, length) in ProjectScanner.EnumerateFiles(dir, (ref FileSystemEntry e) => (e.ToFullPath(), e.Length)))
            {
                if (ct.IsCancellationRequested) return new CleanResult(freedBytes, failed, true);

                if (TryDeleteFile(path)) freedBytes += length;
                else failed++;

                if (freed != null && Environment.TickCount64 - lastReport > 50)
                {
                    freed.Report(freedBytes);
                    lastReport = Environment.TickCount64;
                }
            }

            // Removes the now-empty folder tree; links are removed without touching their targets.
            try { Directory.Delete(dir, recursive: true); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        freed?.Report(freedBytes);
        return new CleanResult(freedBytes, failed, false);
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
