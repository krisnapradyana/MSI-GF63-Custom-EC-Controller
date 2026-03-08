using MsiCustomCenter.UI.ViewModels;
using System.Windows.Controls;
using Wpf.Ui.Controls;

namespace MsiCustomCenter.UI.Views;

public partial class FanControlPage : Page
{
    public FanControlViewModel ViewModel { get; }

    public FanControlPage(FanControlViewModel viewModel)
    {
        ViewModel = viewModel;
        DataContext = this.ViewModel;
        InitializeComponent();
    }
}
