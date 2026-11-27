using System.IO;
using UnityCleanUp;

public sealed class CleanUpTests : IDisposable
{
    readonly string root = Directory.CreateTempSubdirectory("unity-cleanup-tests-").FullName;

    public void Dispose() => Directory.Delete(root, recursive: true);

    string MakeProject(string relative)
    {
        var project = Path.Combine(root, relative);
        Directory.CreateDirectory(Path.Combine(project, "Assets"));
        Directory.CreateDirectory(Path.Combine(project, "ProjectSettings"));
        File.WriteAllText(Path.Combine(project, "ProjectSettings", "ProjectVersion.txt"), "m_EditorVersion: 6000.3.25f1\nm_EditorVersionWithRevision: x");
        WriteFile(project, @"Assets\scene.unity", 100);
        WriteFile(project, @"Library\Bee\artifacts.bin", 1000);
        WriteFile(project, @"Library\Artifacts\a.bin", 200);
        WriteFile(project, @"Temp\t.tmp", 30);
        WriteFile(project, @"Logs\log.txt", 7);
        return project;
    }

    static void WriteFile(string project, string relative, int bytes)
    {
        var path = Path.Combine(project, relative);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllBytes(path, new byte[bytes]);
    }

    [Fact]
    public void FindProjects_FindsNestedProjects_AndDoesNotDescendIntoThem()
    {
        var a = MakeProject("A");
        var b = MakeProject(@"Group\B");
        MakeProject(@"A\Library\PackageCache\Inner"); // copies inside a project must be ignored
        Directory.CreateDirectory(Path.Combine(root, @"NotAProject\ProjectSettings"));

        Assert.Equal([a, b], ProjectScanner.FindProjects(root));
    }

    [Fact]
    public void ReadUnityVersion_ReadsEditorVersion() =>
        Assert.Equal("6000.3.25f1", ProjectScanner.ReadUnityVersion(MakeProject("A")));

    [Fact]
    public void Measure_SplitsTotalBuildCacheAndFullClean()
    {
        var sizes = ProjectScanner.Measure(MakeProject("A"));

        Assert.Equal(1000, sizes.BuildCache);
        Assert.Equal(1000 + 200 + 30 + 7, sizes.FullClean);
        Assert.True(sizes.Total > sizes.FullClean + 100); // Assets + ProjectVersion.txt
    }

    [Fact]
    public void Delete_BuildCache_KeepsRestOfLibrary()
    {
        var project = MakeProject("A");

        var result = Cleaner.Delete(project, ProjectScanner.BuildCacheFolders);

        Assert.Equal(new CleanResult(1000, 0, false), result);
        Assert.False(Directory.Exists(Path.Combine(project, @"Library\Bee")));
        Assert.True(File.Exists(Path.Combine(project, @"Library\Artifacts\a.bin")));
    }

    [Fact]
    public void Delete_FullClean_KeepsAssetsAndSettings()
    {
        var project = MakeProject("A");
        File.SetAttributes(Path.Combine(project, @"Library\Artifacts\a.bin"), FileAttributes.ReadOnly);

        var result = Cleaner.Delete(project, ProjectScanner.FullCleanFolders);

        Assert.Equal(1237, result.FreedBytes);
        Assert.False(Directory.Exists(Path.Combine(project, "Library")));
        Assert.False(Directory.Exists(Path.Combine(project, "Temp")));
        Assert.True(File.Exists(Path.Combine(project, @"Assets\scene.unity")));
        Assert.True(ProjectScanner.IsUnityProject(project));
    }

    [Fact]
    public void Delete_RefusesNonProjectsAndPathsOutsideProject()
    {
        var project = MakeProject("A");
        Assert.Throws<InvalidOperationException>(() => Cleaner.Delete(root, ["Library"]));
        Assert.Throws<ArgumentException>(() => Cleaner.Delete(project, [@"..\A"]));
        Assert.Throws<ArgumentException>(() => Cleaner.Delete(project, ["."]));
        Assert.True(File.Exists(Path.Combine(project, @"Assets\scene.unity")));
    }

    [Fact]
    public void IsOpenInUnity_DetectsLockedLockfile()
    {
        var project = MakeProject("A");
        var lockFile = Path.Combine(project, @"Temp\UnityLockfile");
        File.WriteAllText(lockFile, "");
        Assert.False(ProjectScanner.IsOpenInUnity(project));

        using (new FileStream(lockFile, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            Assert.True(ProjectScanner.IsOpenInUnity(project));
    }

    [Fact]
    public void FormatBytes_UsesInvariantCulture() =>
        Assert.Equal("1.50 GB", ProjectItem.FormatBytes(3L << 29));
}
