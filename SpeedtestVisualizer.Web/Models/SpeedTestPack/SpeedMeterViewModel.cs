using SpeedtestVisualizer.Misc.Objects;

namespace SpeedtestVisualizer.Web.Models.SpeedTestPack
{
    public class SpeedMeterViewModel
    {
        public float LastDownstreamMbps { get; set; }
        public float LastUpstreamMbps { get; set; }
        public SpeedtestResult? LastResult { get; set; }
    }
}