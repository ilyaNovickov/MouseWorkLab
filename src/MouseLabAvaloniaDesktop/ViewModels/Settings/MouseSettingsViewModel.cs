using System;
using MouseLabAvaloniaDesktop.ViewModels.Mouse;
using ProTranslate;

namespace MouseLabAvaloniaDesktop.ViewModels;

public class MouseSettingsViewModel : TranslatedViewModelBase, ISettingsSectionViewModel
{
    private readonly MouseViewModel _mouseViewModel;

    public MouseSettingsViewModel(MouseViewModel mouseViewModel, ITranslationService translation) : base(translation)
    {
        _mouseViewModel = mouseViewModel;
    }

    public MouseViewModel MouseViewModel => _mouseViewModel;

    public void Reset()
    {
        this._mouseViewModel.Reset();
    }

    public void Save()
    {
        (this._mouseViewModel as ISettingsSectionViewModel).Save();
    }

    protected override void Dispose(bool disposing)
    {
        _mouseViewModel.Dispose();
        base.Dispose(disposing);
    }
}
