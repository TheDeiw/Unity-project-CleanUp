using System.Globalization;
using System.Resources;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;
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

    public static string Saved { get; private set; } = "";

    /// <summary>Native name of the language in use, for the language menu button.</summary>
    public static string CurrentName
    {
        get
        {
            for (var c = CultureInfo.CurrentUICulture; c.Name != ""; c = c.Parent)
                if (Languages.TryGetValue(c.Name, out var name)) return name;
            return Languages["en"];
        }
    }

    public static FlowDirection Direction =>
        CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;

    public static void Load() => Apply(Settings.Read("language.txt"));

    /// <summary>Switches the language and updates every {l:Loc} text in open windows.</summary>
    public static void Save(string code)
    {
        Apply(code);
        Settings.Write("language.txt", Saved);
        Translator.Instance.Refresh();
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

/// <summary>Binding source for {l:Loc}: raising "Item[]" re-reads every localized text.</summary>
public sealed class Translator : INotifyPropertyChanged
{
    public static readonly Translator Instance = new();
    public event PropertyChangedEventHandler? PropertyChanged;
    public string this[string key] => L.T(key);
    internal void Refresh() => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[]"));
}

/// <summary>XAML: Text="{l:Loc Key}". A binding, so it follows language changes.</summary>
public sealed class LocExtension(string key) : MarkupExtension
{
    public override object ProvideValue(IServiceProvider serviceProvider) =>
        new Binding($"[{key}]") { Source = Translator.Instance, Mode = BindingMode.OneWay }.ProvideValue(serviceProvider);
}
