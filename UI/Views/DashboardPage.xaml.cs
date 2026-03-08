using MsiCustomCenter.UI.ViewModels;
using System.Windows.Controls;
using Wpf.Ui.Controls;

namespace MsiCustomCenter.UI.Views;

public partial class DashboardPage : Page
{
    public DashboardViewModel ViewModel { get; }

    public DashboardPage(DashboardViewModel viewModel)
    {
        ViewModel = viewModel;
        DataContext = this.ViewModel;
        InitializeComponent();
    }
}
