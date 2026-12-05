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
    public void DeleteFolder_RemovesCache_ButNotALinkedOne()
    {
        var cache = Path.Combine(root, "cache");
        WriteFile(cache, @"sub\a.bin", 40);
        var link = Path.Combine(root, "linked");
        System.Diagnostics.Process.Start("cmd", $"/c mklink /J \"{link}\" \"{cache}\"").WaitForExit();

        Assert.Equal(0, Cleaner.DeleteFolder(link).FreedBytes);
        Assert.True(File.Exists(Path.Combine(cache, @"sub\a.bin")));
        Directory.Delete(link);

        Assert.Equal(40, Cleaner.DeleteFolder(cache).FreedBytes);
        Assert.False(Directory.Exists(cache));
    }

    [Fact]
    public void AssetPackages_AreListed_AndDeletedOneByOne()
    {
        var cache = Path.Combine(root, "store");
        WriteFile(cache, @"PubA\Cat\Big.unitypackage", 50);
        WriteFile(cache, @"PubB\Cat\Small.unitypackage", 5);
        WriteFile(cache, @"PubB\Cat\notes.txt", 1);

        var packages = GlobalCache.FindPackages(cache);
        Assert.Equal(["Big", "Small"], packages.Select(p => p.Name));
        Assert.Equal("PubA", packages[0].Publisher);

        Assert.True(Cleaner.DeletePackage(cache, packages[0].Path));
        Assert.Equal(["Small"], GlobalCache.FindPackages(cache).Select(p => p.Name));
        Assert.Throws<ArgumentException>(() => Cleaner.DeletePackage(cache, Path.Combine(cache, @"PubB\Cat\notes.txt")));
        Assert.Throws<ArgumentException>(() => Cleaner.DeletePackage(cache, Path.Combine(root, "other.unitypackage")));
    }

    [Fact]
    public void Delete_DoesNotFollowJunctions()
    {
        var project = MakeProject("A");
        var outside = Path.Combine(root, "outside");
        WriteFile(outside, @"Bee\keep.bin", 10);
        Directory.Delete(Path.Combine(project, "Library"), recursive: true);
        var link = Path.Combine(project, "Library");
        System.Diagnostics.Process.Start("cmd", $"/c mklink /J \"{link}\" \"{outside}\"").WaitForExit();
        Assert.True(Directory.Exists(link));

        Cleaner.Delete(project, ProjectScanner.FullCleanFolders);
        Cleaner.Delete(project, ProjectScanner.BuildCacheFolders);

        Assert.True(File.Exists(Path.Combine(outside, @"Bee\keep.bin")));
        Directory.Delete(link); // remove the junction itself before cleanup
    }

    [Fact]
    public void Translations_HaveAllKeysAndSamePlaceholders()
    {
        static Dictionary<string, string> Load(string code) =>
            L.Resources.GetResourceSet(System.Globalization.CultureInfo.GetCultureInfo(code), true, tryParents: false)!
                .Cast<System.Collections.DictionaryEntry>().ToDictionary(e => (string)e.Key, e => (string)e.Value!);
        static string Holes(string s) => string.Join(",", System.Text.RegularExpressions.Regex.Matches(s, @"\{\d\}").Select(m => m.Value).Order());

        var english = L.Resources.GetResourceSet(System.Globalization.CultureInfo.InvariantCulture, true, false)!
            .Cast<System.Collections.DictionaryEntry>().ToDictionary(e => (string)e.Key, e => (string)e.Value!);
        foreach (var code in L.Languages.Keys.Where(c => c is not "" and not "en"))
        {
            var translated = Load(code);
            Assert.Equal(english.Keys.Order(), translated.Keys.Order());
            foreach (var (key, text) in english) Assert.True(Holes(text) == Holes(translated[key]), $"{code}:{key}");
        }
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
