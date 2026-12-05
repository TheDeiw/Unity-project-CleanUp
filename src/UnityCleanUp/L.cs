using System.Globalization;
using System.IO;
using System.Resources;
using System.Windows;
using System.Windows.Markup;

namespace UnityCleanUp;

/// <summary>Localized strings from Strings*.resx and the language choice.</summary>
public static class L
{
    public static readonly ResourceManager Resources = new("UnityCleanUp.Strings", typeof(L).Assembly);

    /// <summary>"" follows the Windows display language; unsupported languages fall back to English.</summary>
    public static readonly Dictionary<string, string> Languages = new()
    {
        [""] = "Auto", ["en"] = "English", ["uk"] = "Українська", ["zh-Hans"] = "简体中文", ["hi"] = "हिन्दी",
        ["es"] = "Español", ["fr"] = "Français", ["ar"] = "العربية", ["pt"] = "Português", ["ja"] = "日本語",
        ["de"] = "Deutsch", ["ko"] = "한국어",
    };

    static readonly CultureInfo SystemCulture = CultureInfo.CurrentUICulture;

    static readonly string SettingFile = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "UnityCleanUp", "language.txt");

    public static string Saved { get; private set; } = "";

    public static FlowDirection Direction =>
        CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;

    public static void Load()
    {
        try { Apply(File.ReadAllText(SettingFile).Trim()); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { Apply(""); }
    }

    public static void Save(string code)
    {
        Apply(code);
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SettingFile)!);
            File.WriteAllText(SettingFile, Saved);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
    }

    static void Apply(string code)
    {
        Saved = Languages.ContainsKey(code) ? code : "";
        var culture = Saved == "" ? SystemCulture : CultureInfo.GetCultureInfo(Saved);
        CultureInfo.CurrentUICulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
    }

    public static string T(string key, params object[] args)
    {
        var text = Resources.GetString(key) ?? key;
        return args.Length == 0 ? text : string.Format(CultureInfo.InvariantCulture, text, args);
    }
}

/// <summary>XAML: Text="{l:Loc Key}".</summary>
public sealed class LocExtension(string key) : MarkupExtension
{
    public override object ProvideValue(IServiceProvider serviceProvider) => L.T(key);
}
