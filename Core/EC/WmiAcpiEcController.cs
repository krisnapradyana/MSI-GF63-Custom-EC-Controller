using System;
using System.Diagnostics;
using System.Management;

namespace MsiCustomCenter.Core.EC
{
    public class WmiAcpiEcController : IECController
    {
        private const string WmiNamespace = @"\\.\root\WMI";
        
        // Typical MSI WMI ACPI queries (can vary slightly by laptop model, but often generalized)
        // You might need to adjust the class name `MSI_ACPI` based on the specific WMI provider your GF63 exposes.
        // Let's implement a base structure. Often, classes like Bzh, AcpiApi, etc. are used.

        public int GetCpuTemperature()
        {
            return QueryWmi("MSI_CPU_Temperature");
        }

        public int GetGpuTemperature()
        {
            return QueryWmi("MSI_GPU_Temperature");
        }

        public int GetCpuFanSpeed()
        {
            return QueryWmi("MSI_CPU_Fan_Speed");
        }

        public int GetGpuFanSpeed()
        {
            return QueryWmi("MSI_GPU_Fan_Speed");
        }

        public void SetFanSpeed(int cpuSpeedPercentage, int gpuSpeedPercentage)
        {
            // Set fan speeds
            ExecuteWmiMethod("MSI_Set_Fan_Speed", "CPU", cpuSpeedPercentage);
            ExecuteWmiMethod("MSI_Set_Fan_Speed", "GPU", gpuSpeedPercentage);
        }

        public void SetPowerMode(PowerMode mode)
        {
            ExecuteWmiMethod("MSI_Set_Power_Mode", "Mode", (int)mode);
        }

        public void EnableCoolerBoost(bool enable)
        {
            ExecuteWmiMethod("MSI_Set_Cooler_Boost", "Enable", enable ? 1 : 0);
        }

        private int QueryWmi(string className, string propertyName = "Value")
        {
            try
            {
                using var searcher = new ManagementObjectSearcher(WmiNamespace, $"SELECT * FROM {className}");
                foreach (ManagementObject obj in searcher.Get())
                {
                    return Convert.ToInt32(obj[propertyName]);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"WMI Query Failed: {className} - {ex.Message}");
            }
            return -1; // Indicate error or unsupported
        }

        private void ExecuteWmiMethod(string className, string paramName, int value)
        {
            try
            {
                using var searcher = new ManagementObjectSearcher(WmiNamespace, $"SELECT * FROM {className}");
                foreach (ManagementObject obj in searcher.Get())
                {
                    // This is a placeholder structure. Specific execution requires exact method names from the ACPI DSDT table.
                    // E.g. obj.InvokeMethod("SetValue", new object[] { value });
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"WMI Method Failed: {className} - {ex.Message}");
            }
        }
    }
}
