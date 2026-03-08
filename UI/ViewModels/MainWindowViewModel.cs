using CommunityToolkit.Mvvm.ComponentModel;
using Wpf.Ui.Controls;
using System.Collections.ObjectModel;
using MsiCustomCenter.UI.Views;
using Wpf.Ui;

namespace MsiCustomCenter.UI.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    [ObservableProperty]
    private string _applicationTitle = "MSI Custom Center";

    [ObservableProperty]
    private ObservableCollection<object> _menuItems = new()
    {
        new NavigationViewItem()
        {
            Content = "Dashboard",
            Icon = new SymbolIcon { Symbol = SymbolRegular.Home24 },
            TargetPageType = typeof(DashboardPage)
        },
        new NavigationViewItem()
        {
            Content = "Fan Control",
            Icon = new SymbolIcon { Symbol = SymbolRegular.DeveloperBoard24 },
            TargetPageType = typeof(FanControlPage)
        },
        new NavigationViewItem()
        {
            Content = "Power Modes",
            Icon = new SymbolIcon { Symbol = SymbolRegular.Battery1024 },
            TargetPageType = typeof(PowerModePage)
        }
    };

    public MainWindowViewModel()
    {
    }
}
