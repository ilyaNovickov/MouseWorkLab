using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Dock.Model.Controls;
using MouseLabAvaloniaDesktop.Services.Abstractions;
using MouseLabAvaloniaDesktop.Services.Implementations;
using MouseLabAvaloniaDesktop.Services.Implementations.Dock;
using MouseLabAvaloniaDesktop.ViewModels.Worktop;
using ProTranslate;

namespace MouseLabAvaloniaDesktop.ViewModels;

public partial class MainViewModel : TranslatedViewModelBase
{
    private DockFactory _dockFactory;
    private DockLayoutService _dockLayout;

    public MainViewModel(ITranslationService translation,
                         MenuViewModel menuViewModel,
                         DockFactory dockFactory,
                         DockLayoutService dockLayout) : base(translation)
    {
        MenuViewModel = menuViewModel;
        MenuViewModel.LayoutResetRequested += MenuViewModel_LayoutResetRequested;
        _dockFactory = dockFactory;
        _dockLayout = dockLayout;
        _dockLayout.LayoutRestored += DockLayout_LayoutRestored;

        IRootDock? created = dockFactory.CreateLayout()
            ?? throw new InvalidOperationException("DockFactory.CreateLayout() вернул null.");
        dockFactory.InitLayout(created);

        Layout = created;
    }

    private void DockLayout_LayoutRestored(IRootDock layout)
    {
        _dockFactory.InitLayout(layout);
        Layout = layout;
    }

    partial void OnLayoutChanged(IRootDock? value) => _dockLayout.CurrentLayout = value;

    public MenuViewModel MenuViewModel { get; }

    private void MenuViewModel_LayoutResetRequested(IRootDock layout) => Layout = layout;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            MenuViewModel.LayoutResetRequested -= MenuViewModel_LayoutResetRequested;
            _dockLayout.LayoutRestored -= DockLayout_LayoutRestored;
        }

        base.Dispose(disposing);
    }

    [ObservableProperty]
    public partial IRootDock? Layout
    {
        get;
        private set;
    }
}

