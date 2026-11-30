using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Dock.Model.Controls;
using MouseLabAvaloniaDesktop.Services.Abstractions;
using MouseLabAvaloniaDesktop.Services.Implementations.Dock;
using MouseLabAvaloniaDesktop.ViewModels.Worktop;
using ProTranslate;

namespace MouseLabAvaloniaDesktop.ViewModels;

public partial class MainViewModel : TranslatedViewModelBase
{
    private DockFactory _dockFactory;

    public MainViewModel(ITranslationService translation,
                        MenuViewModel menuViewModel,
                        DockFactory dockFactory) : base(translation)
    {
        MenuViewModel = menuViewModel;
        MenuViewModel.LayoutResetRequested += MenuViewModel_LayoutResetRequested;
        _dockFactory = dockFactory;
        IRootDock? created = dockFactory.CreateLayout()
            ?? throw new InvalidOperationException("DockFactory.CreateLayout() вернул null.");
        dockFactory.InitLayout(created);

        Layout = created;
    }

    public MenuViewModel MenuViewModel { get; }

    private void MenuViewModel_LayoutResetRequested(IRootDock layout) => Layout = layout;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            MenuViewModel.LayoutResetRequested -= MenuViewModel_LayoutResetRequested;

        base.Dispose(disposing);
    }

    [ObservableProperty]
    public partial IRootDock? Layout
    {
        get;
        private set;
    }
}

