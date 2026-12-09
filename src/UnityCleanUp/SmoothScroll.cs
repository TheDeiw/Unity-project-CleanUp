using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace UnityCleanUp;

/// <summary>Animates mouse-wheel scrolling in every window. Off when Windows animations are turned off.</summary>
public static class SmoothScroll
{
    sealed class State { public double Current, Target; public bool Running; }

    static readonly ConditionalWeakTable<ScrollViewer, State> States = new();

    public static void Enable() =>
        EventManager.RegisterClassHandler(typeof(Window), UIElement.PreviewMouseWheelEvent, new MouseWheelEventHandler(OnWheel));

    static void OnWheel(object sender, MouseWheelEventArgs e)
    {
        if (e.Handled || !SystemParameters.ClientAreaAnimation) return;
        var viewer = FindViewer(e.OriginalSource as DependencyObject, e.Delta);
        if (viewer == null) return;
        e.Handled = true;

        var s = States.GetOrCreateValue(viewer);
        if (!s.Running) s.Current = s.Target = viewer.VerticalOffset;
        s.Target = Math.Clamp(s.Target - e.Delta / 120.0 * SystemParameters.WheelScrollLines * 20, 0, viewer.ScrollableHeight);
        if (s.Running) return;

        s.Running = true;
        var clock = Stopwatch.StartNew();
        double last = 0;
        EventHandler? tick = null;
        tick = (_, _) =>
        {
            double now = clock.Elapsed.TotalSeconds, dt = Math.Min(now - last, 0.05);
            last = now;
            s.Target = Math.Min(s.Target, viewer.ScrollableHeight); // content may shrink mid-scroll
            s.Current += (s.Target - s.Current) * (1 - Math.Exp(-dt * 16));
            if (Math.Abs(s.Target - s.Current) < 0.5 || !viewer.IsLoaded)
            {
                s.Current = s.Target;
                s.Running = false;
                CompositionTarget.Rendering -= tick;
            }
            viewer.ScrollToVerticalOffset(s.Current);
        };
        CompositionTarget.Rendering += tick;
    }

    /// <summary>The innermost pixel-scrolling viewer under the mouse that can still move that way, so nested lists hand over to the page.</summary>
    static ScrollViewer? FindViewer(DependencyObject? node, int delta)
    {
        for (; node != null; node = node is Visual ? VisualTreeHelper.GetParent(node) : LogicalTreeHelper.GetParent(node))
        {
            if (node is not ScrollViewer viewer || viewer.ScrollableHeight <= 0) continue;
            // Item-based scrolling (e.g. a ComboBox list) keeps the default behavior.
            bool pixels = !viewer.CanContentScroll
                || viewer.TemplatedParent is ItemsControl items && VirtualizingPanel.GetScrollUnit(items) == ScrollUnit.Pixel;
            if (!pixels) return null;
            double target = States.TryGetValue(viewer, out var s) && s.Running ? s.Target : viewer.VerticalOffset;
            if (delta > 0 ? target > 0 : target < viewer.ScrollableHeight) return viewer;
        }
        return null;
    }
}
