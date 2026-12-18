using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using MouseLabAvaloniaDesktop.Models.Worktop;
using MouseLabAvaloniaDesktop.ViewModels.Worktop;
using ProTranslate;

namespace MouseLabAvaloniaDesktop.Views;

public partial class MovementSettingsView : UserControl
{
    public MovementSettingsView()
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
            var node = worktop.Nodes.First();
            worktop.SelectNode(node);

            var action = new ButtonEventAction
            {
                Buttons = Buttons.Left,
                ButtonAction = ButtonActions.Pressed
            };
            action.TrySetTime(10d);
            action.TrySetWheel(2);
            action.TrySetWheelSpeed(3d);
            worktop.AddMovementAction(node, action);

            var vm = new MovementPropertiesViewModel(translation, worktop);
            Design.SetDataContext(this, vm);
        }
#endif
    }
}
