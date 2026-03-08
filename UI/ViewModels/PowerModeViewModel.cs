using CommunityToolkit.Mvvm.ComponentModel;
using MsiCustomCenter.Core.EC;

namespace MsiCustomCenter.UI.ViewModels;

public partial class PowerModeViewModel : ObservableObject
{
    private readonly IECController _ecController;

    [ObservableProperty]
    private PowerMode _currentMode;

    [ObservableProperty]
    private bool _isCoolerBoostEnabled;

    partial void OnCurrentModeChanged(PowerMode value)
    {
        try
        {
            _ecController.SetPowerMode(value);
        }
        catch (System.Exception) {}
    }

    partial void OnIsCoolerBoostEnabledChanged(bool value)
    {
        try
        {
            _ecController.EnableCoolerBoost(value);
        }
        catch (System.Exception) {}
    }

    public PowerModeViewModel(IECController ecController)
    {
        _ecController = ecController;
        // Default values
        _currentMode = PowerMode.Comfort;
        _isCoolerBoostEnabled = false;
    }
}
