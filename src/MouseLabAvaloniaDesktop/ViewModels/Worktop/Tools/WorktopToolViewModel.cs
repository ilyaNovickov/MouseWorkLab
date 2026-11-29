using System.ComponentModel;
using MouseLabAvaloniaDesktop.ViewModels.Worktop;
using ProTranslate;

namespace MouseLabAvaloniaDesktop.ViewModels.Worktop.Tools;

public abstract class WorktopToolViewModel : TranslatedViewModelBase
{
    protected WorktopToolViewModel(ITranslationService translation, WorktopViewModel worktop)
        : base(translation)
    {
        Worktop = worktop;
        Worktop.PropertyChanged += Worktop_PropertyChanged;
    }

    protected WorktopViewModel Worktop { get; }

    protected virtual void OnWorktopPropertyChanged(string? propertyName)
    {
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            Worktop.PropertyChanged -= Worktop_PropertyChanged;

        base.Dispose(disposing);
    }

    private void Worktop_PropertyChanged(object? sender, PropertyChangedEventArgs e) =>
        OnWorktopPropertyChanged(e.PropertyName);
}
