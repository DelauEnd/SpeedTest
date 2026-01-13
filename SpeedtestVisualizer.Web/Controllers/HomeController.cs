using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SpeedtestVisualizer.Misc.Contexts;
using SpeedtestVisualizer.Models;
using SpeedtestVisualizer.Models.Home;

namespace SpeedtestVisualizer.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly SpeedtestVisualizerContext _context;

    public HomeController(ILogger<HomeController> logger, SpeedtestVisualizerContext context)
    {
        _logger = logger;
        _context = context;
    }

    public IActionResult Index()
    {
        var view = new IndexViewModel();
        view.SpeedtestResults = _context.SpeedtestResults.Where(x => x.MeasuringTimestamp > DateTime.Now.AddDays(-1)).ToList();
        return View(view);
    }
    [HttpGet]
    public IActionResult GetLatestSpeedtestResults(string? startDate, string? endDate)
    {
        DateTime start, end;
        var query = _context.SpeedtestResults.AsQueryable();
        if (!string.IsNullOrEmpty(startDate) && DateTime.TryParse(startDate, out start))
        {
            query = query.Where(x => x.MeasuringTimestamp >= start);
        }
        else
        {
            start = DateTime.Now.AddDays(-1);
            query = query.Where(x => x.MeasuringTimestamp >= start);
        }
        if (!string.IsNullOrEmpty(endDate) && DateTime.TryParse(endDate, out end))
        {
            // Add 1 day to include the end date fully
            end = end.AddDays(1);
            query = query.Where(x => x.MeasuringTimestamp < end);
        }
        var results = query
            .OrderByDescending(x => x.MeasuringTimestamp)
            .Select(x => new {
                measuringTimestamp = x.MeasuringTimestamp.ToString("yyyy-MM-dd HH:mm:ss"),
                downstreamBps = x.DownstreamBps,
                upstreamBps = x.UpstreamBps
            })
            .ToList();
        return Json(results);
    }
}