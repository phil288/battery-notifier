using System.Windows.Forms;

namespace BatteryNotifier
{
    public interface IPowerStatusProvider
    {
        BatteryChargeStatus BatteryChargeStatus { get; }
        float BatteryLifePercent { get; }
    }

    public class SystemPowerStatusProvider : IPowerStatusProvider
    {
        public BatteryChargeStatus BatteryChargeStatus => SystemInformation.PowerStatus.BatteryChargeStatus;
        public float BatteryLifePercent => SystemInformation.PowerStatus.BatteryLifePercent;
    }
}
