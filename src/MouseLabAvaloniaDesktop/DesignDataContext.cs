#if DEBUG
using System;
using Avalonia;
using Avalonia.Controls;

namespace MouseLabAvaloniaDesktop;

internal static class DesignDataContext
{
    public static void Set(Control control, object viewModel)
    {
        Design.SetDataContext(control, viewModel);
        IDisposable? disposable = viewModel as IDisposable;
        control.Unloaded += (_, _) =>
        {
            disposable?.Dispose();
            disposable = null;
        };
    }
}
#endif
