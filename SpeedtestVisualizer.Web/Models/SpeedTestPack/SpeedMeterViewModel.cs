using SpeedtestVisualizer.Misc.Objects;

namespace SpeedtestVisualizer.Web.Models.SpeedTestPack
{
    public class SpeedMeterViewModel
    {
        public float LastDownstreamMbps { get; set; }
        public float LastUpstreamMbps { get; set; }
        public SpeedtestResult? LastResult { get; set; }

        public List<float> DownstreamResults { get; set; } = new();
        public List<float> UpstreamResults { get; set; } = new();
        public float MinDownstreamMbps { get; set; }
        public float MaxDownstreamMbps { get; set; }
        public float MinUpstreamMbps { get; set; }
        public float MaxUpstreamMbps { get; set; }
    }
}