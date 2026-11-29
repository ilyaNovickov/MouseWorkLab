using System;
using Dock.Model.Controls;
using Dock.Model.Core;
using Dock.Model.Mvvm;
using Dock.Model.Mvvm.Controls;
using Microsoft.Extensions.DependencyInjection;
using MouseLabAvaloniaDesktop.ViewModels.Worktop;

namespace MouseLabAvaloniaDesktop.Services.Implementations.Dock;

public class DockFactory : Factory
{
    private IServiceProvider _serviceProvider;

    public DockFactory(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    private IRootDock? _rootDock;
    private IDocumentDock? _documentDock;
    private IToolDock? _toolDockRight;

    public override IRootDock CreateLayout()
    {
        Document doc = new Document();
        doc.Title = "Рабочая поверхность";
        doc.CanFloat = true;
        doc.CanDrag = true;
        doc.CanDrop = true;
        doc.CanClose = true;
        doc.CanPin = true;
        doc.Context = _serviceProvider.GetRequiredService<WorktopViewModel>();

        // Док для инструментов Правый
        _toolDockRight = CreateToolDock();
        _toolDockRight.Id = "ToolDockRight";
        _toolDockRight.Title = "Инструменты Правый";
        _toolDockRight.IsCollapsable = false;

        // Пустой док с документами
        _documentDock = CreateDocumentDock();
        _documentDock.Id = "Documents";
        _documentDock.Title = "Документы";
        _documentDock.IsCollapsable = false;
        _documentDock.CanCreateDocument = false;
        _documentDock.EmptyContent = "Нет открытых документов";
        _documentDock.ActiveDockable = doc;
        _documentDock.VisibleDockables = CreateList<IDockable>(doc);

        _rootDock = CreateRootDock();
        _rootDock.Id = "Root";
        _rootDock.IsCollapsable = false;
        _rootDock.ActiveDockable = _documentDock;
        _rootDock.DefaultDockable = _documentDock;
        _rootDock.VisibleDockables = CreateList<IDockable>(_documentDock);

        return _rootDock;
    }

    public override void InitLayout(IDockable layout)
    {
        base.InitLayout(layout);
    }

    // рефактор ?
    /// <summary>
    /// Сброс макета к значениям по умолчанию
    /// </summary>
    public IRootDock ResetLayout()
    {
        if (_rootDock is not null && _rootDock.Close.CanExecute(null))
            _rootDock.Close.Execute(null);

        IRootDock? newLayout = CreateLayout();
        return newLayout;
    }
}
