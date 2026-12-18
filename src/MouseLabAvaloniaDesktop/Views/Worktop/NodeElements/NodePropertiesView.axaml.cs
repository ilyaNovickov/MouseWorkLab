using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using MouseLabAvaloniaDesktop.ViewModels.Worktop;
using ProTranslate;

namespace MouseLabAvaloniaDesktop.Views;

public partial class NodePropertiesView : UserControl
{
    public NodePropertiesView()
    {
        InitializeComponent();
#if DEBUG
        if (Design.IsDesignMode)
        {
            var worktop = AppServices.Instance.GetRequiredService<WorktopViewModel>();
            var translation = AppServices.Instance.GetRequiredService<ITranslationService>();

            worktop.SetMode(WorkspaceMode.SelectAndMove);
            worktop.AddNodeAt(50, 50);
            worktop.AddNodeAt(150, 150);
            worktop.SelectNode(worktop.Nodes.First());

            var vm = new NodePropertiesViewModel(translation, worktop);
            DesignDataContext.Set(this, vm);
        }
#endif
    }
}
