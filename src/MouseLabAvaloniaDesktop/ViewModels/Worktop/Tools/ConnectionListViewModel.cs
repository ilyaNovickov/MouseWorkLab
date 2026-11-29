using System.Collections.Generic;
using CommunityToolkit.Mvvm.Input;
using MouseLabAvaloniaDesktop.ViewModels.Worktop.NodesAndMore;
using ProTranslate;

namespace MouseLabAvaloniaDesktop.ViewModels.Worktop.Tools;

public partial class ConnectionListViewModel : WorktopToolViewModel
{
    public ConnectionListViewModel(ITranslationService translation, WorktopViewModel worktop)
        : base(translation, worktop)
    {
    }

    public IReadOnlyCollection<ConnectionViewModel> Connections => Worktop.Connections;

    public ConnectionViewModel? SelectedConnection
    {
        get => Worktop.SelectedConnection;
        set
        {
            if (value is null || ReferenceEquals(value, Worktop.SelectedConnection))
                return;

            Worktop.SetMode(WorkspaceMode.SelectAndMove);
            Worktop.SelectConnection(value);
        }
    }

    protected override void OnWorktopPropertyChanged(string? propertyName)
    {
        if (propertyName == nameof(WorktopViewModel.SelectedConnection))
            OnPropertyChanged(nameof(SelectedConnection));
    }
}
