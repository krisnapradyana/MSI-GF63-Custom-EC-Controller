using System;

namespace MsiCustomCenter.Core.EC
{
    public enum PowerMode
    {
        Eco = 0,
        Comfort = 1,
        Sport = 2,
        Turbo = 3,
        CoolerBoost = 4
    }

    public interface IECController
    {
        int GetCpuTemperature();
        int GetGpuTemperature();
        int GetCpuFanSpeed();
        int GetGpuFanSpeed();
        void SetFanSpeed(int cpuSpeedPercentage, int gpuSpeedPercentage);
        void SetPowerMode(PowerMode mode);
        void EnableCoolerBoost(bool enable);
    }
}
