using System;
using System.Collections.Specialized;
using System.ComponentModel;
using Dock.Model.Controls;
using Dock.Model.Core;
using Dock.Model.Mvvm;
using Dock.Model.Mvvm.Controls;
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
        && _documentDock?.VisibleDockables?.Contains(_worktopDocument) == true;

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

        /*
                _toolDockRight = CreateToolDock();
                _toolDockRight.Id = "ToolDockRight";
                _toolDockRight.Title = _toolsRightTitle.Value;
                _toolDockRight.IsCollapsable = false;
                _toolDockRight.VisibleDockables = CreateList<IDockable>(
                    _nodeListTool, _connectionListTool, _nodePropertiesTool, _connectionPropertiesTool);
                _toolDockRight.ActiveDockable = _nodeListTool;


                _documentDock = CreateDocumentDock();
                _documentDock.Id = "Documents";
                _documentDock.Title = _documentsTitle.Value;
                _documentDock.IsCollapsable = false;
                _documentDock.CanCreateDocument = false;
                _documentDock.EmptyContent = _emptyContent.Value;
                _documentDock.ActiveDockable = doc;
                _documentDock.VisibleDockables = CreateList<IDockable>(doc);

                _rootDock = CreateRootDock();
                _rootDock.Id = "Root";
                _rootDock.IsCollapsable = false;
                _rootDock.ActiveDockable = _documentDock;
                _rootDock.DefaultDockable = _documentDock;
                _rootDock.VisibleDockables = CreateList<IDockable>(_documentDock, new ProportionalDockSplitter(), _toolDockRight);

                WorktopOpenChanged?.Invoke(this, EventArgs.Empty);

                return _rootDock;
                */

        _documentDock = new DocumentDock
        {
            Id = "Files",
            Title = "Files",
            IsCollapsable = false,
            Proportion = double.NaN,
            ActiveDockable = doc,
            VisibleDockables = CreateList<IDockable>
            (
                doc
            ),
            CanCreateDocument = true,
        };

        var tools = new ProportionalDock
        {
            Proportion = 0.2,
            Orientation = Orientation.Vertical,
            VisibleDockables = CreateList<IDockable>
            (
                (_toolDockRight = new ToolDock
                {
                    ActiveDockable = _nodeListTool,
                    VisibleDockables = CreateList<IDockable>
                    (
                        _nodeListTool, _connectionListTool, _nodePropertiesTool, _connectionPropertiesTool
                    ),
                    Alignment = Alignment.Right,
                    GripMode = GripMode.Visible
                })
            )
        };

        var windowLayout = CreateRootDock();
        windowLayout.Title = "Default";
        var windowLayoutContent = new ProportionalDock
        {
            Orientation = Orientation.Horizontal,
            IsCollapsable = false,
            VisibleDockables = CreateList<IDockable>
            (
                _documentDock,
                new ProportionalDockSplitter(),
                tools
            )
        };
        windowLayout.IsCollapsable = false;
        windowLayout.VisibleDockables = CreateList<IDockable>(windowLayoutContent);
        windowLayout.ActiveDockable = windowLayoutContent;

        var rootDock = CreateRootDock();

        rootDock.IsCollapsable = false;
        rootDock.VisibleDockables = CreateList<IDockable>(windowLayout);
        rootDock.ActiveDockable = windowLayout;
        rootDock.DefaultDockable = windowLayout;

        _rootDock = rootDock;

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

    public override void InitLayout(IDockable layout)
    {
        base.InitLayout(layout);
    }

    public IRootDock ResetLayout()
    {
        if (_rootDock is not null && _rootDock.Close.CanExecute(null))
            _rootDock.Close.Execute(null);

        IRootDock? newLayout = CreateLayout();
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

    private WorktopDocument CreateWorktopDocument()
    {
        _worktopContext ??= _serviceProvider.GetRequiredService<WorktopViewModel>();

        _worktopDocument = new WorktopDocument(this)
        {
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
