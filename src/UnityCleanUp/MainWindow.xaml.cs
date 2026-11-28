using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Microsoft.Win32;

namespace UnityCleanUp;

public partial class MainWindow : Window
{
    static readonly string LastFolderFile = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "UnityCleanUp", "last-folder.txt");

    readonly ObservableCollection<ProjectItem> projects = [];
    CancellationTokenSource? operation;

    public MainWindow()
    {
        InitializeComponent();
        ProjectGrid.ItemsSource = projects;
        try { FolderBox.Text = File.ReadAllText(LastFolderFile).Trim(); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        UpdateSummary();
    }

    void Browse_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog { Title = "Choose a folder with Unity projects" };
        if (Directory.Exists(FolderBox.Text)) dialog.InitialDirectory = FolderBox.Text;
        if (dialog.ShowDialog(this) == true) FolderBox.Text = dialog.FolderName;
    }

    void Cancel_Click(object sender, RoutedEventArgs e) => operation?.Cancel();

    // Rows are never "selected" (checkboxes do that); the theme's selection color hides the text.
    void ProjectGrid_SelectionChanged(object sender, SelectionChangedEventArgs e) => ProjectGrid.UnselectAll();

    async void Analyze_Click(object sender, RoutedEventArgs e)
    {
        var root = FolderBox.Text.Trim().Trim('"');
        if (!Directory.Exists(root))
        {
            StatusText.Text = "Folder not found. Choose an existing folder.";
            return;
        }
        root = Path.GetFullPath(root);
        SaveLastFolder(root);

        projects.Clear();
        var view = CollectionViewSource.GetDefaultView(projects);
        view.SortDescriptions.Clear();
        UpdateSummary();

        var ct = BeginOperation();
        try
        {
            ProgressBar.IsIndeterminate = true;
            var scanProgress = new Progress<(string Dir, int Found)>(p =>
                StatusText.Text = $"Searching for projects… {p.Found} found  ·  {p.Dir}");
            var paths = await Task.Run(() => ProjectScanner.FindProjects(root, scanProgress, ct), ct);

            foreach (var path in paths)
            {
                var name = Path.GetRelativePath(root, path);
                if (name == ".") name = Path.GetFileName(path);
                projects.Add(new ProjectItem(path, name, ProjectScanner.ReadUnityVersion(path), ProjectScanner.IsOpenInUnity(path)) { IsLocked = true });
            }

            if (paths.Count == 0)
            {
                StatusText.Text = "No Unity projects found in this folder.";
                return;
            }

            ProgressBar.IsIndeterminate = false;
            ProgressBar.Maximum = paths.Count;
            ProgressBar.Value = 0;
            StatusText.Text = $"Measuring {paths.Count} projects…";

            int done = 0;
            var items = projects.ToList();
            // A few projects at once keeps SSDs busy without thrashing HDDs too badly.
            var options = new ParallelOptions { MaxDegreeOfParallelism = 4, CancellationToken = ct };
            await Task.Run(() => Parallel.ForEachAsync(items, options, async (item, token) =>
            {
                ProjectSizes? sizes = null;
                string? error = null;
                try { sizes = ProjectScanner.Measure(item.Path, token); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { error = "Could not read"; }

                await Dispatcher.InvokeAsync(() =>
                {
                    if (sizes != null) item.SetSizes(sizes);
                    item.Error = error;
                    ProgressBar.Value = ++done;
                    StatusText.Text = $"Measured {done} of {items.Count}  ·  {item.Name}";
                    UpdateSummary();
                });
            }), ct);

            view.SortDescriptions.Add(new SortDescription(nameof(ProjectItem.Total), ListSortDirection.Descending));
            StatusText.Text = $"Found {items.Count} Unity projects. Pick what to clean.";
        }
        catch (OperationCanceledException)
        {
            StatusText.Text = "Analysis cancelled.";
        }
        finally
        {
            EndOperation();
        }
    }

    async void ClearBuildCache_Click(object sender, RoutedEventArgs e) =>
        await Clean([(ProjectItem)((FrameworkElement)sender).DataContext], full: false);

    async void FullClean_Click(object sender, RoutedEventArgs e) =>
        await Clean([(ProjectItem)((FrameworkElement)sender).DataContext], full: true);

    async void LightSelected_Click(object sender, RoutedEventArgs e) => await Clean(SelectedProjects(), full: false);

    async void FullSelected_Click(object sender, RoutedEventArgs e) => await Clean(SelectedProjects(), full: true);

    // Checked/Unchecked (not Click) so keyboard, mouse and screen readers all update the selection summary.
    void RowCheck_Changed(object sender, RoutedEventArgs e) => UpdateSummary();

    void SelectAll_Changed(object sender, RoutedEventArgs e)
    {
        bool on = SelectAllBox.IsChecked == true;
        foreach (var p in projects) p.IsChecked = on && p.CanSelect;
        UpdateSummary();
    }

    List<ProjectItem> SelectedProjects() => projects.Where(p => p.IsChecked && p.CanSelect).ToList();

    async Task Clean(List<ProjectItem> targets, bool full)
    {
        long SizeOf(ProjectItem p) => full ? p.FullClean : p.BuildCache;

        // The editor may have been opened after the analysis.
        var open = targets.Where(p => ProjectScanner.IsOpenInUnity(p.Path)).ToList();
        foreach (var p in open) (p.IsOpen, p.IsChecked) = (true, false);
        targets = targets.Except(open).Where(p => SizeOf(p) > 0).ToList();
        if (targets.Count == 0)
        {
            StatusText.Text = open.Count > 0 ? $"\"{open[0].Name}\" is open in Unity. Close it first." : "Nothing to clean.";
            UpdateSummary();
            return;
        }

        long expected = targets.Sum(SizeOf);
        var what = targets.Count == 1 ? $"\"{targets[0].Name}\"" : $"{targets.Count} projects";
        var (projectsOpen, each) = targets.Count == 1 ? ("The project opens", "the project") : ("Projects open", "each project");
        var skipped = open.Count > 0 ? $"\n\n{open.Count} project(s) open in Unity will be skipped." : "";
        var message = full
            ? $"Delete Library, Temp, obj and Logs in {what}?\n\nThis frees {ProjectItem.FormatBytes(expected)}. " +
              $"Your assets, scenes and settings are not touched, but Unity will fully reimport {each} the next time you open it.{skipped}"
            : $"Delete the build cache (Library\\Bee) in {what}?\n\nThis frees {ProjectItem.FormatBytes(expected)}. " +
              $"{projectsOpen} without a reimport; scripts recompile and the next build takes longer.{skipped}";
        if (!ConfirmDialog.Show(this, full ? "Full clean" : "Light clean", message, "Delete")) return;

        var folders = full ? ProjectScanner.FullCleanFolders : ProjectScanner.BuildCacheFolders;
        var ct = BeginOperation();
        long freed = 0;
        int failed = 0;
        bool cancelled = false;
        try
        {
            ProgressBar.Maximum = Math.Max(expected, 1);
            for (int i = 0; i < targets.Count && !cancelled; i++)
            {
                var item = targets[i];
                long before = freed;
                var counter = targets.Count > 1 ? $" ({i + 1} of {targets.Count})" : "";
                var progress = new Progress<long>(bytes =>
                {
                    ProgressBar.Value = before + bytes;
                    StatusText.Text = $"Deleting in \"{item.Name}\"{counter}…  {ProjectItem.FormatBytes(before + bytes)} of {ProjectItem.FormatBytes(expected)}";
                });

                var result = await Task.Run(() => Cleaner.Delete(item.Path, folders, progress, ct));
                (freed, failed, cancelled) = (freed + result.FreedBytes, failed + result.FailedFiles, result.Cancelled);
                item.SetSizes(await Task.Run(() => ProjectScanner.Measure(item.Path)));
                item.IsChecked = false;
            }

            var done = $"Freed {ProjectItem.FormatBytes(freed)} in {what}.";
            StatusText.Text = cancelled ? $"Cancelled. {done}"
                : failed > 0 ? $"{done} {failed} files could not be deleted (in use or no access)."
                : done;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            StatusText.Text = $"Cleaning stopped after freeing {ProjectItem.FormatBytes(freed)}: {ex.Message}";
        }
        finally
        {
            EndOperation();
        }
    }

    CancellationToken BeginOperation()
    {
        operation = new CancellationTokenSource();
        AnalyzeButton.IsEnabled = BrowseButton.IsEnabled = FolderBox.IsEnabled = false;
        CancelButton.IsEnabled = true;
        foreach (var p in projects) p.IsLocked = true;
        UpdateSummary();
        return operation.Token;
    }

    void EndOperation()
    {
        operation?.Dispose();
        operation = null;
        AnalyzeButton.IsEnabled = BrowseButton.IsEnabled = FolderBox.IsEnabled = true;
        CancelButton.IsEnabled = false;
        ProgressBar.IsIndeterminate = false;
        ProgressBar.Value = 0;
        foreach (var p in projects) p.IsLocked = false;
        UpdateSummary();
    }

    void UpdateSummary()
    {
        var selected = SelectedProjects();
        long selectedLight = selected.Sum(p => p.BuildCache), selectedFull = selected.Sum(p => p.FullClean);
        bool idle = operation == null;
        SelectAllBox.IsEnabled = idle && projects.Count > 0;
        LightSelectedButton.IsEnabled = idle && selectedLight > 0;
        FullSelectedButton.IsEnabled = idle && selectedFull > 0;
        LightSelectedButton.Content = selected.Count > 0 ? $"Light clean selected · {ProjectItem.FormatBytes(selectedLight)}" : "Light clean selected";
        FullSelectedButton.Content = selected.Count > 0 ? $"Full clean selected · {ProjectItem.FormatBytes(selectedFull)}" : "Full clean selected";
        // Only when idle: while an operation runs every row is locked, which would otherwise clear the selection.
        if (selected.Count == 0 && idle) SelectAllBox.IsChecked = false;
    }

    void Help_Click(object sender, RoutedEventArgs e) => ConfirmDialog.Show(this, "How it works", HelpText, "Got it", cancelText: null);

    const string HelpText = """
        Unity keeps caches inside every project and can always rebuild them from Assets, Packages and ProjectSettings. Deleting them is safe.

        Build cache → Light clean
        Library\Bee: compiled scripts and build artifacts. Light clean deletes it; the project opens without a reimport and the next build is slower. It grows with every build, so on projects you have built it is usually the biggest part of Library.

        All cache → Full clean
        Library, Temp, obj and Logs: everything Unity can regenerate. Full clean deletes it and frees the most; Unity reimports the project on next open, which can take from minutes to an hour. The active build platform and the last open scene reset.

        Never touched
        Assets, Packages, ProjectSettings and UserSettings.

        Tips
        • Projects open in Unity are skipped. Close the Editor first.
        • Tick several projects to clean them at once.
        • The bar under the size shows how much of the project is cache.
        """;

    static void SaveLastFolder(string folder)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(LastFolderFile)!);
            File.WriteAllText(LastFolderFile, folder);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
    }
}
