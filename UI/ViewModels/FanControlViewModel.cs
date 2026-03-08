using CommunityToolkit.Mvvm.ComponentModel;
using MsiCustomCenter.Core.EC;

namespace MsiCustomCenter.UI.ViewModels;

public partial class FanControlViewModel : ObservableObject
{
    private readonly IECController _ecController;

    [ObservableProperty]
    private int _cpuFanSpeedPercentage;

    [ObservableProperty]
    private int _gpuFanSpeedPercentage;

    partial void OnCpuFanSpeedPercentageChanged(int value)
    {
        ApplyFanSpeeds();
    }

    partial void OnGpuFanSpeedPercentageChanged(int value)
    {
        ApplyFanSpeeds();
    }

    public FanControlViewModel(IECController ecController)
    {
        _ecController = ecController;
        _cpuFanSpeedPercentage = 50;
        _gpuFanSpeedPercentage = 50;
    }

    private void ApplyFanSpeeds()
    {
        try
        {
            _ecController.SetFanSpeed(CpuFanSpeedPercentage, GpuFanSpeedPercentage);
        }
        catch (System.Exception)
        {
            // Ignore
        }
    }
}
