using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using MouseLabAvaloniaDesktop.ViewModels.Worktop;
using ProTranslate;

namespace MouseLabAvaloniaDesktop.Views;

public partial class ConnectionListView : UserControl
{
    public ConnectionListView()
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
            worktop.SelectConnection(worktop.Connections.First());

            var vm = new ConnectionListViewModel(translation, worktop);
            Design.SetDataContext(this, vm);
        }
#endif
    }
}
