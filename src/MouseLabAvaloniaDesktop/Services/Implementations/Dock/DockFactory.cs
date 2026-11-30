using System;
using System.Collections.Generic;
using System.ComponentModel;
using Dock.Avalonia.Controls;
using Dock.Model.Controls;
using Dock.Model.Core;
using Dock.Model.Mvvm;
using Dock.Model.Mvvm.Controls;
using Dock.Settings;
using Microsoft.Extensions.DependencyInjection;
using MouseLabAvaloniaDesktop.ViewModels.Worktop;
using MouseLabAvaloniaDesktop.ViewModels.Worktop.Tools;
using ProTranslate;
using ProTranslate.Generated;

namespace MouseLabAvaloniaDesktop.Services.Implementations.Dock;

public class DockFactory : Factory, IDisposable
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ITranslationService _translation;
    private readonly ProTranslateStrings _strings;
    private readonly IObservableLocalizedString _worktopTitle;
    private readonly IObservableLocalizedString _toolsRightTitle;
    private readonly IObservableLocalizedString _documentsTitle;
    private readonly IObservableLocalizedString _emptyContent;
    private readonly IObservableLocalizedString _nodeListTitle;
    private readonly IObservableLocalizedString _connectionListTitle;
    private readonly IObservableLocalizedString _nodePropertiesTitle;
    private readonly IObservableLocalizedString _connectionPropertiesTitle;

    private IRootDock? _rootDock;
    private IDocumentDock? _documentDock;
    private IToolDock? _toolDockRight;
    private ITool? _nodeListTool;
    private ITool? _connectionListTool;
    private ITool? _nodePropertiesTool;
    private ITool? _connectionPropertiesTool;
    private WorktopDocument? _worktopDocument;
    private WorktopViewModel? _worktopContext;

    public DockFactory(IServiceProvider serviceProvider, ITranslationService translation)
    {
        _serviceProvider = serviceProvider;
        _translation = translation;
        _strings = new ProTranslateStrings(translation);
        _worktopTitle = _strings.Observe_DockWorktopTitle();
        _toolsRightTitle = _strings.Observe_DockToolsRightTitle();
        _documentsTitle = _strings.Observe_DockDocumentsTitle();
        _emptyContent = _strings.Observe_DockEmptyContent();
        _nodeListTitle = _strings.Observe_DockNodeListTitle();
        _connectionListTitle = _strings.Observe_DockConnectionListTitle();
        _nodePropertiesTitle = _strings.Observe_DockNodePropertiesTitle();
        _connectionPropertiesTitle = _strings.Observe_DockConnectionPropertiesTitle();

        Subscribe(_worktopTitle, () =>
        {
            if (_worktopDocument is not null)
                _worktopDocument.Title = _worktopTitle.Value;
        });
        Subscribe(_toolsRightTitle, () =>
        {
            if (_toolDockRight is not null)
                _toolDockRight.Title = _toolsRightTitle.Value;
        });
        Subscribe(_documentsTitle, () =>
        {
            if (_documentDock is not null)
                _documentDock.Title = _documentsTitle.Value;
        });
        Subscribe(_emptyContent, () =>
        {
            if (_documentDock is not null)
                _documentDock.EmptyContent = _emptyContent.Value;
        });
        Subscribe(_nodeListTitle, () =>
        {
            if (_nodeListTool is not null)
                _nodeListTool.Title = _nodeListTitle.Value;
        });
        Subscribe(_connectionListTitle, () =>
        {
            if (_connectionListTool is not null)
                _connectionListTool.Title = _connectionListTitle.Value;
        });
        Subscribe(_nodePropertiesTitle, () =>
        {
            if (_nodePropertiesTool is not null)
                _nodePropertiesTool.Title = _nodePropertiesTitle.Value;
        });
        Subscribe(_connectionPropertiesTitle, () =>
        {
            if (_connectionPropertiesTool is not null)
                _connectionPropertiesTool.Title = _connectionPropertiesTitle.Value;
        });
    }

    public event EventHandler? WorktopOpenChanged;

    public bool IsWorktopOpen =>
        _worktopDocument is not null
        && ContainsDockable(_rootDock, _worktopDocument);

    private static bool ContainsDockable(IDockable? root, IDockable target)
    {
        if (root is null)
            return false;

        if (ReferenceEquals(root, target))
            return true;

        if (root is IDock dock && dock.VisibleDockables is not null)
        {
            foreach (IDockable child in dock.VisibleDockables)
            {
                if (ContainsDockable(child, target))
                    return true;
            }
        }

        if (root is IRootDock rootDock && rootDock.Windows is not null)
        {
            foreach (IDockWindow window in rootDock.Windows)
            {
                if (ContainsDockable(window.Layout, target))
                    return true;
            }
        }

        return false;
    }

    public override IRootDock CreateLayout()
    {
        Document doc = CreateWorktopDocument();
        WorktopViewModel worktop = _worktopContext!;

        _nodeListTool = CreateTool("NodeList", _nodeListTitle.Value,
            new NodeListViewModel(_translation, worktop));
        _connectionListTool = CreateTool("ConnectionList", _connectionListTitle.Value,
            new ConnectionListViewModel(_translation, worktop));
        _nodePropertiesTool = CreateTool("NodeProperties", _nodePropertiesTitle.Value,
            new NodePropertiesViewModel(_translation, worktop));
        _connectionPropertiesTool = CreateTool("ConnectionProperties", _connectionPropertiesTitle.Value,
            new ConnectionPropertiesViewModel(_translation, worktop));

        _documentDock = new DocumentDock
        {
            Id = "Documents",
            Title = _documentsTitle.Value,
            IsCollapsable = false,
            Proportion = double.NaN,
            ActiveDockable = doc,
            VisibleDockables = CreateList<IDockable>(doc),
            CanCreateDocument = false
        };

        var tools = new ProportionalDock
        {
            Proportion = 0.2,
            Orientation = Orientation.Vertical,
            VisibleDockables = CreateList<IDockable>(
                _toolDockRight = new ToolDock
                {
                    Id = "ToolDockRight",
                    Title = _toolsRightTitle.Value,
                    ActiveDockable = _nodeListTool,
                    VisibleDockables = CreateList<IDockable>(
                        _nodeListTool, _connectionListTool,
                        _nodePropertiesTool, _connectionPropertiesTool),
                    Alignment = Alignment.Right,
                    GripMode = GripMode.Visible,
                    IsCollapsable = false
                })
        };

        var windowLayout = CreateRootDock();
        windowLayout.Id = "Home";
        windowLayout.Title = "Default";

        var windowLayoutContent = new ProportionalDock
        {
            Orientation = Orientation.Horizontal,
            IsCollapsable = false,
            VisibleDockables = CreateList<IDockable>(
                _documentDock, new ProportionalDockSplitter(), tools)
        };

        windowLayout.IsCollapsable = false;
        windowLayout.VisibleDockables = CreateList<IDockable>(windowLayoutContent);
        windowLayout.ActiveDockable = windowLayoutContent;

        var rootDock = CreateRootDock();
        rootDock.Id = "Root";
        rootDock.IsCollapsable = false;
        rootDock.VisibleDockables = CreateList<IDockable>(windowLayout);
        rootDock.ActiveDockable = windowLayout;
        rootDock.DefaultDockable = windowLayout;

        _rootDock = rootDock;

        WorktopOpenChanged?.Invoke(this, EventArgs.Empty);

        return rootDock;
    }

    public void OpenWorktop()
    {
        if (IsWorktopOpen || _documentDock is null)
            return;

        _worktopDocument ??= CreateWorktopDocument();
        _documentDock.VisibleDockables ??= CreateList<IDockable>();
        _documentDock.VisibleDockables.Add(_worktopDocument);
        _documentDock.ActiveDockable = _worktopDocument;

        WorktopOpenChanged?.Invoke(this, EventArgs.Empty);
    }

    public override void OnDockableAdded(IDockable? dockable)
    {
        base.OnDockableAdded(dockable);
        NotifyIfWorktop(dockable);
    }

    public override void OnDockableRemoved(IDockable? dockable)
    {
        base.OnDockableRemoved(dockable);
        NotifyIfWorktop(dockable);
    }

    public override void OnDockableMoved(IDockable? dockable)
    {
        base.OnDockableMoved(dockable);
        NotifyIfWorktop(dockable);
    }

    public override void OnDockableDocked(IDockable? dockable, DockOperation operation)
    {
        base.OnDockableDocked(dockable, operation);
        NotifyIfWorktop(dockable);
    }

    public override void OnDockableUndocked(IDockable? dockable, DockOperation operation)
    {
        base.OnDockableUndocked(dockable, operation);
        NotifyIfWorktop(dockable);
    }

    private void NotifyIfWorktop(IDockable? dockable)
    {
        if (ReferenceEquals(dockable, _worktopDocument))
            WorktopOpenChanged?.Invoke(this, EventArgs.Empty);
    }

    public override void InitLayout(IDockable layout)
    {
        ContextLocator = new Dictionary<string, Func<object?>>
        {
            ["Home"] = () => layout,
            ["WorktopDocument"] = () => _worktopContext,
            ["NodeList"] = () => _nodeListTool?.Context,
            ["ConnectionList"] = () => _connectionListTool?.Context,
            ["NodeProperties"] = () => _nodePropertiesTool?.Context,
            ["ConnectionProperties"] = () => _connectionPropertiesTool?.Context
        };

        DockableLocator = new Dictionary<string, Func<IDockable?>>
        {
            ["Root"] = () => _rootDock,
            ["Documents"] = () => _documentDock,
            ["WorktopDocument"] = () => _worktopDocument,
            ["ToolDockRight"] = () => _toolDockRight,
            ["NodeList"] = () => _nodeListTool,
            ["ConnectionList"] = () => _connectionListTool,
            ["NodeProperties"] = () => _nodePropertiesTool,
            ["ConnectionProperties"] = () => _connectionPropertiesTool
        };

        HostWindowLocator = new Dictionary<string, Func<IHostWindow?>>
        {
            [nameof(IDockWindow)] = () => DockSettings.UseManagedWindows
                ? new ManagedHostWindow()
                : new HostWindow()
        };

        base.InitLayout(layout);
    }

    public IRootDock ResetLayout()
    {
        if (_rootDock is not null && _rootDock.Close.CanExecute(null))
            _rootDock.Close.Execute(null);

        IRootDock newLayout = CreateLayout();
        InitLayout(newLayout);

        return newLayout;
    }

    public void Dispose()
    {
        (_worktopTitle as IDisposable)?.Dispose();
        (_toolsRightTitle as IDisposable)?.Dispose();
        (_documentsTitle as IDisposable)?.Dispose();
        (_emptyContent as IDisposable)?.Dispose();
        (_nodeListTitle as IDisposable)?.Dispose();
        (_connectionListTitle as IDisposable)?.Dispose();
        (_nodePropertiesTitle as IDisposable)?.Dispose();
        (_connectionPropertiesTitle as IDisposable)?.Dispose();
        _strings.Dispose();
    }

    public override IDockWindow? CreateWindowFrom(IDockable dockable)
    {
        IDockWindow? window = base.CreateWindowFrom(dockable);

        if (window?.Layout is IRootDock root)
        {
            root.IsCollapsable = true;
            MakeToolDocksCollapsable(root);
        }

        return window;
    }

    private static void MakeToolDocksCollapsable(IDockable dockable)
    {
        if (dockable is IToolDock toolDock)
            toolDock.IsCollapsable = true;

        if (dockable is IDock dock && dock.VisibleDockables is not null)
        {
            foreach (IDockable child in dock.VisibleDockables)
                MakeToolDocksCollapsable(child);
        }

        if (dockable is IRootDock rootDock && rootDock.Windows is not null)
        {
            foreach (IDockWindow window in rootDock.Windows)
            {
                if (window.Layout is not null)
                    MakeToolDocksCollapsable(window.Layout);
            }
        }
    }

    private WorktopDocument CreateWorktopDocument()
    {
        _worktopContext ??= _serviceProvider.GetRequiredService<WorktopViewModel>();

        _worktopDocument = new WorktopDocument(this)
        {
            Id = "WorktopDocument",
            Title = _worktopTitle.Value,
            CanFloat = true,
            CanDrag = true,
            CanDrop = true,
            CanClose = true,
            CanPin = true,
            Context = _worktopContext
        };

        return _worktopDocument;
    }

    private sealed class WorktopDocument : Document
    {
        private readonly DockFactory _owner;

        public WorktopDocument(DockFactory owner) => _owner = owner;

        public override bool OnClose()
        {
            bool closed = base.OnClose();
            _owner.WorktopOpenChanged?.Invoke(_owner, EventArgs.Empty);
            return closed;
        }
    }

    private ITool CreateTool(string id, string title, object context)
    {
        ITool tool = base.CreateTool();
        tool.Id = id;
        tool.Title = title;
        tool.Context = context;
        tool.CanClose = false;
        return tool;
    }

    private static void Subscribe(IObservableLocalizedString value, Action handler)
    {
        if (value is INotifyPropertyChanged notify)
            notify.PropertyChanged += (_, _) => handler();
    }
}
