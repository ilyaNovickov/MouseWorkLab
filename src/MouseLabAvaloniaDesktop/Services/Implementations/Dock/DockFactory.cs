using System;
using System.Collections.Specialized;
using System.ComponentModel;
using Dock.Model.Controls;
using Dock.Model.Core;
using Dock.Model.Mvvm;
using Dock.Model.Mvvm.Controls;
using Microsoft.Extensions.DependencyInjection;
using MouseLabAvaloniaDesktop.ViewModels.Worktop;
using ProTranslate;
using ProTranslate.Generated;

namespace MouseLabAvaloniaDesktop.Services.Implementations.Dock;

public class DockFactory : Factory, IDisposable
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ProTranslateStrings _strings;
    private readonly IObservableLocalizedString _worktopTitle;
    private readonly IObservableLocalizedString _toolsRightTitle;
    private readonly IObservableLocalizedString _documentsTitle;
    private readonly IObservableLocalizedString _emptyContent;

    private IRootDock? _rootDock;
    private IDocumentDock? _documentDock;
    private IToolDock? _toolDockRight;
    private WorktopDocument? _worktopDocument;
    private WorktopViewModel? _worktopContext;

    public DockFactory(IServiceProvider serviceProvider, ITranslationService translation)
    {
        _serviceProvider = serviceProvider;
        _strings = new ProTranslateStrings(translation);
        _worktopTitle = _strings.Observe_DockWorktopTitle();
        _toolsRightTitle = _strings.Observe_DockToolsRightTitle();
        _documentsTitle = _strings.Observe_DockDocumentsTitle();
        _emptyContent = _strings.Observe_DockEmptyContent();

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
    }

    public event EventHandler? WorktopOpenChanged;

    public bool IsWorktopOpen =>
        _worktopDocument is not null
        && _documentDock?.VisibleDockables?.Contains(_worktopDocument) == true;

    public override IRootDock CreateLayout()
    {
        Document doc = CreateWorktopDocument();

        _toolDockRight = CreateToolDock();
        _toolDockRight.Id = "ToolDockRight";
        _toolDockRight.Title = _toolsRightTitle.Value;
        _toolDockRight.IsCollapsable = false;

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
        _rootDock.VisibleDockables = CreateList<IDockable>(_documentDock);

        WorktopOpenChanged?.Invoke(this, EventArgs.Empty);

        return _rootDock;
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

    private static void Subscribe(IObservableLocalizedString value, Action handler)
    {
        if (value is INotifyPropertyChanged notify)
            notify.PropertyChanged += (_, _) => handler();
    }
}
