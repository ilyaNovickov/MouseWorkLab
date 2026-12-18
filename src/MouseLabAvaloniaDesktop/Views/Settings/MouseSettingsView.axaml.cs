using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using MouseLabAvaloniaDesktop.ViewModels.Mouse;

namespace MouseLabAvaloniaDesktop.Views;

public partial class MouseSettingsView : UserControl
{
    public MouseSettingsView()
    {
        InitializeComponent();
#if DEBUG
        if (Design.IsDesignMode)
        {
            var vm = AppServices.Instance.GetRequiredService<MouseViewModel>();
            if (vm is not null)
                DesignDataContext.Set(this, vm);
        }
#endif
    }
}