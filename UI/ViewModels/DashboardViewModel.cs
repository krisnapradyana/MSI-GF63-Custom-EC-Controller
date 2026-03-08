using CommunityToolkit.Mvvm.ComponentModel;
using MsiCustomCenter.Core.EC;
using System;
using System.Windows.Threading;

namespace MsiCustomCenter.UI.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
    private readonly IECController _ecController;
    private readonly DispatcherTimer _timer;

    [ObservableProperty]
    private int _cpuTemperature;

    [ObservableProperty]
    private int _gpuTemperature;

    [ObservableProperty]
    private int _cpuFanSpeed;

    [ObservableProperty]
    private int _gpuFanSpeed;

    public DashboardViewModel(IECController ecController)
    {
        _ecController = ecController;

        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _timer.Tick += Timer_Tick;
        _timer.Start();

        UpdateSensors();
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        UpdateSensors();
    }

    private void UpdateSensors()
    {
        try
        {
            CpuTemperature = _ecController.GetCpuTemperature();
            GpuTemperature = _ecController.GetGpuTemperature();
            CpuFanSpeed = _ecController.GetCpuFanSpeed();
            GpuFanSpeed = _ecController.GetGpuFanSpeed();
        }
        catch (Exception)
        {
            // Ignore for now, might be standard PC without MSI EC
        }
    }
}
