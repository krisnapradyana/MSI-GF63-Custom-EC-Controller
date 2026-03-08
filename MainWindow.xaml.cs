using MsiCustomCenter.UI.ViewModels;
using System;
using System.Windows;
using Wpf.Ui;
using Wpf.Ui.Abstractions;
using Wpf.Ui.Controls;

namespace MsiCustomCenter;

public partial class MainWindow : FluentWindow
{
    public MainWindowViewModel ViewModel { get; }

    public MainWindow(MainWindowViewModel viewModel)
    {
        ViewModel = viewModel;
        DataContext = this.ViewModel;
        
        InitializeComponent();

        foreach (var item in ViewModel.MenuItems)
        {
            RootNavigation.MenuItems.Add(item);
        }

        RootNavigation.SelectionChanged += RootNavigation_SelectionChanged;

        Loaded += (s, e) => RootNavigation.Navigate(typeof(UI.Views.DashboardPage));
    }

    private void RootNavigation_SelectionChanged(NavigationView sender, RoutedEventArgs args)
    {
        if (sender.SelectedItem is NavigationViewItem item && item.TargetPageType != null)
        {
            var page = App.GetService(item.TargetPageType) as System.Windows.Controls.Page;
            if (page != null)
            {
                // Navigate bypassing the WPF UI internal PageService dictionary
                sender.Navigate(page.GetType()); 
                // Alternatively, just inject the Page's content if Navigate() still demands PageService:
                // sender.Content = page; 
            }
        }
    }
}