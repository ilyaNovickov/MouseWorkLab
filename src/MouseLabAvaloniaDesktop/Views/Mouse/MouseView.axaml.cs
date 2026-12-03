using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using MouseLabAvaloniaDesktop.ViewModels.Mouse;

namespace MouseLabAvaloniaDesktop.Views;

public partial class MouseView : UserControl
{
    public MouseView()
    {
        InitializeComponent();
#if DEBUG
        if (Design.IsDesignMode)
        {
            var vm = AppServices.Instance.GetRequiredService<MouseViewModel>();
            Design.SetDataContext(this, vm);
        }
#endif
    }
}
