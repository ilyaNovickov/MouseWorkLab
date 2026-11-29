using System.Collections.Generic;
using CommunityToolkit.Mvvm.Input;
using MouseLabAvaloniaDesktop.ViewModels.Worktop.NodesAndMore;
using ProTranslate;

namespace MouseLabAvaloniaDesktop.ViewModels.Worktop.Tools;

public partial class NodeListViewModel : WorktopToolViewModel
{
    public NodeListViewModel(ITranslationService translation, WorktopViewModel worktop)
        : base(translation, worktop)
    {
    }

    public IReadOnlyCollection<NodeViewModel> Nodes => Worktop.Nodes;

    public NodeViewModel? SelectedNode
    {
        get => Worktop.SelectedNode;
        set
        {
            if (value is null || ReferenceEquals(value, Worktop.SelectedNode))
                return;

            Worktop.SetMode(WorkspaceMode.SelectAndMove);
            Worktop.SelectNode(value);
        }
    }

    protected override void OnWorktopPropertyChanged(string? propertyName)
    {
        if (propertyName == nameof(WorktopViewModel.SelectedNode))
        {
            OnPropertyChanged(nameof(SelectedNode));
            DeleteNodeCommand.NotifyCanExecuteChanged();
        }
    }

    [RelayCommand]
    private void AddNode() => Worktop.AddNodeToEnd();

    [RelayCommand(CanExecute = nameof(CanDeleteNode))]
    private void DeleteNode()
    {
        if (Worktop.SelectedNode is not null)
            Worktop.DeleteNodeFromTool(Worktop.SelectedNode);
    }

    private bool CanDeleteNode() => Worktop.SelectedNode is not null;
}
