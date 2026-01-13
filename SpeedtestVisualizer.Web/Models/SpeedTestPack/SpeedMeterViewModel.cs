using SpeedtestVisualizer.Misc.Objects;

namespace SpeedtestVisualizer.Web.Models.SpeedTestPack
{
    public class SpeedMeterViewModel
    {
        public float LastSpeedMbps { get; set; }
        public SpeedtestResult? LastResult { get; set; }
    }
}