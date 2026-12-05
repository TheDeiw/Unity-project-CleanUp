using System.Windows;
using System.Windows.Controls;

namespace UnityCleanUp;

/// <summary>A themed replacement for MessageBox, which ignores the app's dark theme.</summary>
public static class ConfirmDialog
{
    /// <summary>Shows a modal message. Pass <paramref name="cancelText"/> = null for a single-button info dialog.</summary>
    public static bool Show(Window owner, string title, string message, string confirmText, string? cancelText)
    {
        var dialog = new Window
        {
            Title = title,
            Owner = owner,
            Width = 480,
            SizeToContent = SizeToContent.Height,
            ResizeMode = ResizeMode.NoResize,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            ShowInTaskbar = false,
            FlowDirection = owner.FlowDirection,
        };

        var confirm = new Button { Content = confirmText, IsDefault = true, MinWidth = 96 };
        if (Application.Current.TryFindResource("AccentButtonStyle") is Style accent) confirm.Style = accent;
        confirm.Click += (_, _) => dialog.DialogResult = true;

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 20, 0, 0) };
        buttons.Children.Add(confirm);
        if (cancelText != null)
            buttons.Children.Add(new Button { Content = cancelText, IsCancel = true, MinWidth = 96, Margin = new Thickness(8, 0, 0, 0) });
        else
            confirm.IsCancel = true; // Esc closes an info dialog

        var content = new StackPanel { Margin = new Thickness(20) };
        // Long translations scroll instead of pushing the buttons off a small screen.
        content.Children.Add(new ScrollViewer
        {
            Content = FormatMessage(message),
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            MaxHeight = Math.Max(160, SystemParameters.WorkArea.Height - 180),
        });
        content.Children.Add(buttons);
        dialog.Content = content;

        return dialog.ShowDialog() == true;
    }

    /// <summary>Paragraphs are separated by blank lines; in a multi-line paragraph the first line is a bold heading.</summary>
    static TextBlock FormatMessage(string message)
    {
        var text = new TextBlock { TextWrapping = TextWrapping.Wrap };
        var paragraphs = message.ReplaceLineEndings("\n").Split("\n\n");
        for (int i = 0; i < paragraphs.Length; i++)
        {
            if (i > 0) text.Inlines.Add(new System.Windows.Documents.LineBreak());
            var lines = paragraphs[i].Split('\n');
            for (int j = 0; j < lines.Length; j++)
            {
                if (j > 0) text.Inlines.Add(new System.Windows.Documents.LineBreak());
                var run = new System.Windows.Documents.Run(lines[j]);
                if (j == 0 && lines.Length > 1) run.FontWeight = FontWeights.SemiBold;
                text.Inlines.Add(run);
            }
            if (i < paragraphs.Length - 1) text.Inlines.Add(new System.Windows.Documents.LineBreak());
        }
        return text;
    }
}
