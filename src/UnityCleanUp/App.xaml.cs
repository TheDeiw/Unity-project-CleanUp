using System.Windows;

namespace UnityCleanUp;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        L.Load();
        Theme.Load();
        SmoothScroll.Enable();
        new MainWindow().Show();
    }
}
