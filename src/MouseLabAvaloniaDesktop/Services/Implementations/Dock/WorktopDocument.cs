using System;
using Dock.Model.Mvvm.Controls;

namespace MouseLabAvaloniaDesktop.Services.Implementations.Dock;

internal sealed class WorktopDocument : Document
{
    private readonly DockFactory _owner;

    public WorktopDocument(DockFactory owner) => _owner = owner;

    public override bool OnClose()
    {
        bool closed = base.OnClose();
        _owner.NotifyWorktopOpenChanged();
        return closed;
    }
}
