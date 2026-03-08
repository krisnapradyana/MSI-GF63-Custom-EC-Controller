using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MsiCustomCenter.Core.EC;
using MsiCustomCenter.UI.ViewModels;
using MsiCustomCenter.UI.Views;
using System;
using System.Windows;
using Wpf.Ui;
using Wpf.Ui.Abstractions;

namespace MsiCustomCenter;

public partial class App : Application
{
    private static readonly IHost _host = Host
        .CreateDefaultBuilder()
        .ConfigureServices((context, services) =>
        {
            services.AddSingleton<IECController, WmiAcpiEcController>();


            services.AddSingleton<MainWindow>();
            services.AddSingleton<MainWindowViewModel>();

            services.AddTransient<DashboardPage>();
            services.AddTransient<DashboardViewModel>();
            
            services.AddTransient<FanControlPage>();
            services.AddTransient<FanControlViewModel>();
            
            services.AddTransient<PowerModePage>();
            services.AddTransient<PowerModeViewModel>();
        }).Build();

    public static T? GetService<T>() where T : class
    {
        return _host.Services.GetService(typeof(T)) as T;
    }

    public static object? GetService(Type type)
    {
        return _host.Services.GetService(type);
    }

    protected override async void OnStartup(StartupEventArgs e)
    {
        await _host.StartAsync();

        var mainWindow = GetService<MainWindow>();
        mainWindow?.Show();

        base.OnStartup(e);
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        await _host.StopAsync();
        _host.Dispose();

        base.OnExit(e);
    }
}
