using System.IO;
using System.Windows;

namespace UnityCleanUp;

/// <summary>One small text file per setting in %LOCALAPPDATA%\UnityCleanUp. Failures are ignored: settings are a convenience.</summary>
public static class Settings
{
    static readonly string Folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "UnityCleanUp");

    public static string Read(string name)
    {
        try { return File.ReadAllText(Path.Combine(Folder, name)).Trim(); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return ""; }
    }

    public static void Write(string name, string value)
    {
        try
        {
            Directory.CreateDirectory(Folder);
            File.WriteAllText(Path.Combine(Folder, name), value);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
    }
}

/// <summary>Light, Dark or System (follows Windows). Dark by default.</summary>
public static class Theme
{
    public static readonly string[] Modes = ["System", "Light", "Dark"];

    public static string Saved { get; private set; } = "Dark";

    public static void Load() => Apply(Settings.Read("theme.txt"));

    public static void Save(string mode)
    {
        Apply(mode);
        Settings.Write("theme.txt", Saved);
    }

    static void Apply(string mode)
    {
        Saved = Modes.Contains(mode) ? mode : "Dark";
#pragma warning disable WPF0001 // ThemeMode is marked experimental in some SDKs
        Application.Current.ThemeMode = new ThemeMode(Saved);
#pragma warning restore WPF0001
    }
}
