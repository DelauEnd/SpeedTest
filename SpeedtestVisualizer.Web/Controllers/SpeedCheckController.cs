using Microsoft.AspNetCore.Mvc;
using SpeedtestVisualizer.Web.Models.SpeedTestPack;
using SpeedtestVisualizer.Misc.Objects;
using Microsoft.EntityFrameworkCore;
using SpeedtestVisualizer.Misc.Contexts;

namespace SpeedtestVisualizer.Web.Controllers
{
    public class SpeedCheckController : Controller
    {
        private readonly SpeedtestVisualizerContext _context;
        public SpeedCheckController(SpeedtestVisualizerContext context)
        {
            _context = context;
        }

        public IActionResult SpeedMeter()
        {
            var lastResult = _context.SpeedtestResults
                .OrderByDescending(r => r.MeasuringTimestamp)
                .FirstOrDefault();
                var model = new SpeedMeterViewModel
                {
                    LastResult = lastResult,
                    LastDownstreamMbps = lastResult != null ? (float)Math.Round(lastResult.DownstreamBps / 1_000_000.0, 2) : 0f,
                    LastUpstreamMbps = lastResult != null ? (float)Math.Round(lastResult.UpstreamBps / 1_000_000.0, 2) : 0f
                };
            return View(model);
        }
    }
}
