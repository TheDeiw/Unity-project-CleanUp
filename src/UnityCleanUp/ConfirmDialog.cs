using System.Windows;
using System.Windows.Controls;

namespace UnityCleanUp;

/// <summary>A themed replacement for MessageBox, which ignores the app's dark theme.</summary>
public static class ConfirmDialog
{
    public static bool Show(Window owner, string title, string message, string confirmText)
    {
        var dialog = new Window
        {
            Title = title,
            Owner = owner,
            Width = 460,
            SizeToContent = SizeToContent.Height,
            ResizeMode = ResizeMode.NoResize,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            ShowInTaskbar = false,
        };

        var confirm = new Button { Content = confirmText, IsDefault = true, MinWidth = 96, Margin = new Thickness(0, 0, 8, 0) };
        if (Application.Current.TryFindResource("AccentButtonStyle") is Style accent) confirm.Style = accent;
        confirm.Click += (_, _) => dialog.DialogResult = true;
        var cancel = new Button { Content = "Cancel", IsCancel = true, MinWidth = 96 };

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 20, 0, 0) };
        buttons.Children.Add(confirm);
        buttons.Children.Add(cancel);

        var content = new StackPanel { Margin = new Thickness(20) };
        content.Children.Add(new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap });
        content.Children.Add(buttons);
        dialog.Content = content;

        return dialog.ShowDialog() == true;
    }
}
