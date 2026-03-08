using MsiCustomCenter.UI.ViewModels;
using System.Windows.Controls;
using Wpf.Ui.Controls;

namespace MsiCustomCenter.UI.Views;

public partial class PowerModePage : Page
{
    public PowerModeViewModel ViewModel { get; }

    public PowerModePage(PowerModeViewModel viewModel)
    {
        ViewModel = viewModel;
        DataContext = this.ViewModel;
        InitializeComponent();
    }
}
