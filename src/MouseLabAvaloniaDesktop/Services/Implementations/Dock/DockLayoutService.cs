using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using Dock.Model.Controls;
using Dock.Model.Core;
using Dock.Serializer.SystemTextJson;

namespace MouseLabAvaloniaDesktop.Services.Implementations.Dock;

public sealed class DockLayoutService
{
    private readonly IDockSerializer _serializer;

    public DockLayoutService()
    {
        _serializer = DockSystemTextJsonGenerated.CreateSerializer(typeof(ObservableCollection<>));
    }

    public IRootDock? CurrentLayout { get; set; }

    public event Action<IRootDock>? LayoutRestored;

    public string? Serialize()
    {
        if (CurrentLayout is null)
            return null;

        var contexts = new Dictionary<IDockable, object?>();
        ClearContexts(CurrentLayout, contexts);

        try
        {
            return _serializer.Serialize<IRootDock>(CurrentLayout);
        }
        catch
        {
            return null;
        }
        finally
        {
            RestoreContexts(contexts);
        }
    }

    public void Restore(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return;

        IRootDock? layout;
        try
        {
            layout = _serializer.Deserialize<IRootDock?>(json);
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            return;
        }

        if (layout is not null)
            LayoutRestored?.Invoke(layout);
    }

    private static void ClearContexts(IDockable? dockable, Dictionary<IDockable, object?> contexts)
    {
        if (dockable is null)
            return;

        if (dockable.Context is not null)
        {
            contexts[dockable] = dockable.Context;
            dockable.Context = null;
        }

        if (dockable is IDock dock && dock.VisibleDockables is not null)
        {
            foreach (IDockable child in dock.VisibleDockables)
                ClearContexts(child, contexts);
        }

        if (dockable is IRootDock root && root.Windows is not null)
        {
            foreach (IDockWindow window in root.Windows)
                ClearContexts(window.Layout, contexts);
        }
    }

    private static void RestoreContexts(Dictionary<IDockable, object?> contexts)
    {
        foreach (KeyValuePair<IDockable, object?> pair in contexts)
            pair.Key.Context = pair.Value;
    }
}
