using System.Diagnostics;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using MouseLabAvaloniaDesktop.ViewModels.Worktop;
using MouseLabAvaloniaDesktop.ViewModels.Worktop.NodesAndMore;
using ProTranslate;

namespace MouseLabAvaloniaDesktop.Views;

public partial class ConnectionPropertiesToolView : UserControl
{
    public ConnectionPropertiesToolView()
    {
        InitializeComponent();

#if DEBUG
        if (Design.IsDesignMode)
        {
            var worktopViewModel = AppServices.Instance.GetRequiredService<WorktopViewModel>();
            var translation = AppServices.Instance.GetRequiredService<ITranslationService>();

            worktopViewModel.SetMode(WorkspaceMode.SelectAndMove);
            worktopViewModel.AddNodeAt(50, 50);
            worktopViewModel.AddNodeAt(150, 150);
            var conn = worktopViewModel.Connections.First();


            Debug.WriteLine("TEST");
            ConnectionPropertiesViewModel vm = new(translation, worktopViewModel);
            if (vm is not null)
            {
                Design.SetDataContext(this, vm);


                worktopViewModel.SelectConnection(conn);
                conn.Kind = Models.Worktop.ConnectionKinds.Curved;
            }
        }
#endif
    }
}
