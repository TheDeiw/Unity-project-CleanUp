using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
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
    readonly List<GlobalCache> caches = GlobalCache.All();
    CancellationTokenSource? operation;

    public MainWindow(bool analyze = false)
    {
        InitializeComponent();
        FlowDirection = L.Direction;
        FitActionsColumn();
        LanguageBox.ItemsSource = L.Languages.Select(l => new KeyValuePair<string, string>(l.Key, l.Key == "" ? L.T("Auto") : l.Value)).ToList();
        LanguageBox.SelectedValue = L.Saved;
        LanguageBox.SelectionChanged += Language_Changed;
        ProjectGrid.ItemsSource = projects;
        CacheList.ItemsSource = caches;
        Nav.SelectedIndex = 0;
        try { FolderBox.Text = File.ReadAllText(LastFolderFile).Trim(); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        UpdateSummary();
        if (analyze) Loaded += (_, _) => Analyze_Click(this, new RoutedEventArgs());
    }

    // DataGrid does not size this column to long translations by itself, so measure the two buttons.
    void FitActionsColumn()
    {
        double Measure(string key)
        {
            var button = new Button { Content = L.T(key), FontSize = ProjectGrid.FontSize };
            button.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            return button.DesiredSize.Width;
        }
        ActionsColumn.Width = Math.Max(220, Measure("LightClean") + Measure("FullClean") + 76);
    }

    void Menu_Click(object sender, RoutedEventArgs e) => SetSidebar(collapse: Sidebar.Width > 60);

    // Narrow windows need the room for the size columns; the user can still expand the menu.
    void Window_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        const double narrow = 1150;
        if (e.WidthChanged && (e.PreviousSize.Width == 0 || e.PreviousSize.Width >= narrow) != (e.NewSize.Width >= narrow))
            SetSidebar(collapse: e.NewSize.Width < narrow);
    }

    void SetSidebar(bool collapse)
    {
        Sidebar.Width = collapse ? 56 : 210;
        NavProjectsText.Visibility = NavCachesText.Visibility = LanguageBox.Visibility = collapse ? Visibility.Collapsed : Visibility.Visible;
    }

    async void Nav_Changed(object sender, SelectionChangedEventArgs e)
    {
        bool showCaches = Nav.SelectedIndex == 1;
        CachesPage.Visibility = showCaches ? Visibility.Visible : Visibility.Collapsed;
        PickerRow.Visibility = ProjectGrid.Visibility = BottomBar.Visibility = showCaches ? Visibility.Collapsed : Visibility.Visible;
        if (showCaches) await MeasureCaches();
        else if (IsLoaded) StatusText.Text = projects.Count > 0 ? L.T("Found", projects.Count) : L.T("StartHint");
    }

    async Task MeasureCaches()
    {
        var ct = BeginOperation();
        try
        {
            ProgressBar.IsIndeterminate = true;
            StatusText.Text = L.T("MeasuringShort");
            foreach (var cache in caches) (cache.Size, cache.Packages) = (null, null);
            foreach (var cache in caches)
            {
                cache.Size = await Task.Run(() => CacheSize(cache.Path, ct), ct);
                if (cache.IsAssetStore) cache.Packages = await Task.Run(() => GlobalCache.FindPackages(cache.Path), ct);
            }
            StatusText.Text = L.T("CachesTotal", ProjectItem.FormatBytes(caches.Sum(c => c.Size ?? 0)));
        }
        catch (OperationCanceledException) { StatusText.Text = L.T("AnalysisCancelled"); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { StatusText.Text = L.T("CouldNotRead"); }
        finally { EndOperation(); }
    }

    // A linked cache folder is never deleted, so it is not counted either.
    static long CacheSize(string path, CancellationToken ct) =>
        Directory.Exists(path) && !new DirectoryInfo(path).Attributes.HasFlag(FileAttributes.ReparsePoint)
            ? ProjectScanner.GetFolderSize(path, ct) : 0;

    void OpenFolder_Click(object sender, RoutedEventArgs e)
    {
        var path = ((FrameworkElement)sender).DataContext switch { ProjectItem p => p.Path, GlobalCache c => c.Path, _ => null };
        if (!Directory.Exists(path)) { StatusText.Text = L.T("FolderNotFound"); return; }
        try { Process.Start(new ProcessStartInfo(path) { UseShellExecute = true }); }
        catch (Win32Exception ex) { StatusText.Text = ex.Message; }
    }

    async void CleanCache_Click(object sender, RoutedEventArgs e)
    {
        var cache = (GlobalCache)((FrameworkElement)sender).DataContext;
        // A running Editor reads these folders.
        bool UnityRunning() => Process.GetProcessesByName("Unity").Length > 0;
        if (UnityRunning()) { StatusText.Text = L.T("UnityRunning"); return; }

        long expected = cache.Size ?? 0;
        var message = L.T("CacheConfirm", cache.Name, ProjectItem.FormatBytes(expected)) + "\n\n" + cache.Description;
        if (!ConfirmDialog.Show(this, L.T("Clean"), message, L.T("Delete"), L.T("Cancel"))) return;
        if (UnityRunning()) { StatusText.Text = L.T("UnityRunning"); return; }

        var ct = BeginOperation();
        try
        {
            ProgressBar.Maximum = Math.Max(expected, 1);
            var progress = new Progress<long>(bytes =>
            {
                ProgressBar.Value = bytes;
                StatusText.Text = L.T("Deleting", cache.Name, ProjectItem.FormatBytes(bytes), ProjectItem.FormatBytes(expected));
            });
            var result = await Task.Run(() => Cleaner.DeleteFolder(cache.Path, progress, ct));
            cache.Size = await Task.Run(() => CacheSize(cache.Path, default));
            if (cache.IsAssetStore) cache.Packages = await Task.Run(() => GlobalCache.FindPackages(cache.Path));

            var done = L.T("Freed", ProjectItem.FormatBytes(result.FreedBytes), $"\"{cache.Name}\"");
            if (result.Cancelled) done = L.T("CancelledStatus") + " " + done;
            if (result.FailedFiles > 0) done += " " + L.T("Failed", result.FailedFiles);
            StatusText.Text = done;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            StatusText.Text = ex.Message;
        }
        finally { EndOperation(); }
    }

    async void DeletePackage_Click(object sender, RoutedEventArgs e)
    {
        var package = (AssetPackage)((FrameworkElement)sender).DataContext;
        var cache = caches.First(c => c.IsAssetStore);
        if (Process.GetProcessesByName("Unity").Length > 0) { StatusText.Text = L.T("UnityRunning"); return; }
        var message = L.T("CacheConfirm", package.Name, package.SizeText) + "\n\n" + cache.Description;
        if (!ConfirmDialog.Show(this, L.T("Delete"), message, L.T("Delete"), L.T("Cancel"))) return;

        try
        {
            if (!Cleaner.DeletePackage(cache.Path, package.Path)) { StatusText.Text = L.T("Failed", 1); return; }
            StatusText.Text = L.T("Freed", package.SizeText, $"\"{package.Name}\"");
            cache.Packages = cache.Packages?.Where(p => p != package).ToList();
            cache.Size = await Task.Run(() => CacheSize(cache.Path, default));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            StatusText.Text = ex.Message;
        }
    }

    // Strings are read when the window is built, so a language change rebuilds it.
    void Language_Changed(object sender, SelectionChangedEventArgs e)
    {
        L.Save((string)LanguageBox.SelectedValue);
        var window = new MainWindow(analyze: projects.Count > 0);
        Application.Current.MainWindow = window;
        window.Show();
        Close();
    }

    void Browse_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog { Title = L.T("BrowseTitle") };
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
            StatusText.Text = L.T("FolderNotFound");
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
                StatusText.Text = L.T("Searching", p.Found, p.Dir));
            var paths = await Task.Run(() => ProjectScanner.FindProjects(root, scanProgress, ct), ct);

            foreach (var path in paths)
            {
                var name = Path.GetRelativePath(root, path);
                if (name == ".") name = Path.GetFileName(path);
                projects.Add(new ProjectItem(path, name, ProjectScanner.ReadUnityVersion(path), ProjectScanner.IsOpenInUnity(path)) { IsLocked = true });
            }

            if (paths.Count == 0)
            {
                StatusText.Text = L.T("NoProjects");
                return;
            }

            ProgressBar.IsIndeterminate = false;
            ProgressBar.Maximum = paths.Count;
            ProgressBar.Value = 0;
            StatusText.Text = L.T("Measuring", paths.Count);

            int done = 0;
            var items = projects.ToList();
            // A few projects at once keeps SSDs busy without thrashing HDDs too badly.
            var options = new ParallelOptions { MaxDegreeOfParallelism = 4, CancellationToken = ct };
            await Task.Run(() => Parallel.ForEachAsync(items, options, async (item, token) =>
            {
                ProjectSizes? sizes = null;
                string? error = null;
                try { sizes = ProjectScanner.Measure(item.Path, token); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { error = L.T("CouldNotRead"); }

                await Dispatcher.InvokeAsync(() =>
                {
                    if (sizes != null) item.SetSizes(sizes);
                    item.Error = error;
                    ProgressBar.Value = ++done;
                    StatusText.Text = L.T("Measured", done, items.Count, item.Name);
                    UpdateSummary();
                });
            }), ct);

            view.SortDescriptions.Add(new SortDescription(nameof(ProjectItem.Total), ListSortDirection.Descending));
            StatusText.Text = L.T("Found", items.Count);
        }
        catch (OperationCanceledException)
        {
            StatusText.Text = L.T("AnalysisCancelled");
            foreach (var p in projects.Where(p => !p.IsMeasured)) p.Error ??= L.T("NotMeasured");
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
            StatusText.Text = open.Count > 0 ? L.T("IsOpenStatus", open[0].Name) : L.T("NothingToClean");
            UpdateSummary();
            return;
        }

        long expected = targets.Sum(SizeOf);
        var what = targets.Count == 1 ? $"\"{targets[0].Name}\"" : L.T("ProjectsCount", targets.Count);
        var message = L.T(full ? "FullConfirm" : "LightConfirm", what, ProjectItem.FormatBytes(expected));
        if (open.Count > 0) message += "\n\n" + L.T("Skipped", open.Count);
        if (!ConfirmDialog.Show(this, L.T(full ? "FullClean" : "LightClean"), message, L.T("Delete"), L.T("Cancel"))) return;

        var folders = full ? ProjectScanner.FullCleanFolders : ProjectScanner.BuildCacheFolders;
        var ct = BeginOperation();
        long freed = 0;
        int failed = 0, skipped = 0;
        bool cancelled = false;
        try
        {
            ProgressBar.Maximum = Math.Max(expected, 1);
            for (int i = 0; i < targets.Count && !cancelled; i++)
            {
                var item = targets[i];
                // Unity may have been started while the dialog was open or during an earlier project.
                if (ProjectScanner.IsOpenInUnity(item.Path))
                {
                    (item.IsOpen, item.IsChecked) = (true, false);
                    skipped++;
                    continue;
                }

                long before = freed;
                var name = targets.Count > 1 ? $"{item.Name} ({i + 1}/{targets.Count})" : item.Name;
                var progress = new Progress<long>(bytes =>
                {
                    ProgressBar.Value = before + bytes;
                    StatusText.Text = L.T("Deleting", name, ProjectItem.FormatBytes(before + bytes), ProjectItem.FormatBytes(expected));
                });

                var result = await Task.Run(() => Cleaner.Delete(item.Path, folders, progress, ct));
                (freed, failed, cancelled) = (freed + result.FreedBytes, failed + result.FailedFiles, result.Cancelled);
                item.SetSizes(await Task.Run(() => ProjectScanner.Measure(item.Path)));
                item.IsChecked = false;
            }

            var done = L.T("Freed", ProjectItem.FormatBytes(freed), what);
            if (cancelled) done = L.T("CancelledStatus") + " " + done;
            if (failed > 0) done += " " + L.T("Failed", failed);
            if (skipped > 0) done += " " + L.T("Skipped", skipped);
            StatusText.Text = done;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            StatusText.Text = L.T("Stopped", ProjectItem.FormatBytes(freed), ex.Message);
        }
        finally
        {
            EndOperation();
        }
    }

    CancellationToken BeginOperation()
    {
        operation = new CancellationTokenSource();
        AnalyzeButton.IsEnabled = BrowseButton.IsEnabled = FolderBox.IsEnabled = LanguageBox.IsEnabled = false;
        CancelButton.IsEnabled = true;
        foreach (var p in projects) p.IsLocked = true;
        foreach (var c in caches) c.IsLocked = true;
        Nav.IsEnabled = false;
        UpdateSummary();
        return operation.Token;
    }

    void EndOperation()
    {
        operation?.Dispose();
        operation = null;
        AnalyzeButton.IsEnabled = BrowseButton.IsEnabled = FolderBox.IsEnabled = LanguageBox.IsEnabled = true;
        CancelButton.IsEnabled = false;
        ProgressBar.IsIndeterminate = false;
        ProgressBar.Value = 0;
        foreach (var p in projects) p.IsLocked = false;
        foreach (var c in caches) c.IsLocked = false;
        Nav.IsEnabled = true;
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
        LightSelectedButton.Content = selected.Count > 0 ? $"{L.T("LightSelected")} · {ProjectItem.FormatBytes(selectedLight)}" : L.T("LightSelected");
        FullSelectedButton.Content = selected.Count > 0 ? $"{L.T("FullSelected")} · {ProjectItem.FormatBytes(selectedFull)}" : L.T("FullSelected");
        // Only when idle: while an operation runs every row is locked, which would otherwise clear the selection.
        if (selected.Count == 0 && idle) SelectAllBox.IsChecked = false;
    }

    void Help_Click(object sender, RoutedEventArgs e) =>
        ConfirmDialog.Show(this, L.T("HelpTitle"), L.T("HelpText"), L.T("GotIt"), cancelText: null);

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
