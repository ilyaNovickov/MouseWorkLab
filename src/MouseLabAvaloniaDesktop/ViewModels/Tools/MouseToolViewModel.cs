using System;
using MouseLabAvaloniaDesktop.ViewModels.Mouse;

namespace MouseLabAvaloniaDesktop.ViewModels;

public class MouseToolViewModel : ViewModelBase, ISettingsSectionViewModel, IDisposable
{
    private readonly MouseViewModel _mouseViewModel;

    public MouseToolViewModel(MouseViewModel mouseViewModel)
    {
        _mouseViewModel = mouseViewModel;
    }

    public MouseViewModel MouseViewModel => _mouseViewModel;

    public void Reset()
    {
        _mouseViewModel.Reset();
    }

    public void Save()
    {
        (_mouseViewModel as ISettingsSectionViewModel).Save();
    }

    public void Dispose()
    {
        this._mouseViewModel.Dispose();
    }
}
