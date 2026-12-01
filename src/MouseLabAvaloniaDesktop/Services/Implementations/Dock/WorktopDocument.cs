using Dock.Model.Mvvm.Controls;

namespace MouseLabAvaloniaDesktop.Services.Implementations.Dock;

internal sealed class WorktopDocument : Document
{
    public override bool OnClose()
    {
        bool closed = base.OnClose();
        (Factory as DockFactory)?.NotifyWorktopOpenChanged();
        return closed;
    }
}
