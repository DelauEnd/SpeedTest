using Microsoft.AspNetCore.Mvc;
using SpeedtestVisualizer.Web.Models.SpeedTestPack;
using SpeedtestVisualizer.Misc.Objects;
using Microsoft.EntityFrameworkCore;
using SpeedtestVisualizer.Misc.Contexts;
using Microsoft.AspNetCore.SignalR;
using SpeedtestVisualizer.Web.Hubs;

namespace SpeedtestVisualizer.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly SpeedtestVisualizerContext _context;
        private readonly IConfiguration _configuration;
        private readonly IHubContext<SpeedTestHub> _hubContext;
        public HomeController(SpeedtestVisualizerContext context, IConfiguration configuration, IHubContext<SpeedTestHub> hubContext)
        {
            _context = context;
            _configuration = configuration;
            _hubContext = hubContext;
        }

        public IActionResult Index()
        {
            return View(new SpeedMeterViewModel());
        }


        [HttpPost]
        public async Task<IActionResult> PackTest()
        {
            int packCount = int.Parse(_configuration["SpeedTestSingleCheckConfiguration:PackCount"]);
            string downloadUri = _configuration["SpeedTestSingleCheckConfiguration:Download:Uri"];
            string uploadUri = _configuration["SpeedTestSingleCheckConfiguration:Upload:Uri"];
            int uploadSize = int.Parse(_configuration["SpeedTestSingleCheckConfiguration:Upload:ByteArraySize"]);

            // Downstream tests
            double[] downstreamResults = new double[packCount];
            for (int i = 0; i < packCount; i++)
            {
                downstreamResults[i] = await MeasureDownloadSpeed(downloadUri);
                await _hubContext.Clients.All.SendAsync("ReceiveProgress", Math.Round(downstreamResults[i] / 1024 / 1024, 2), 0);
            }
            double avgDown = Math.Round(downstreamResults.Average() / 1024 / 1024, 2);
            double minDown = Math.Round(downstreamResults.Min() / 1024 / 1024, 2);
            double maxDown = Math.Round(downstreamResults.Max() / 1024 / 1024, 2);
            await _hubContext.Clients.All.SendAsync("ReceiveProgress", avgDown, 0);

            // Upstream tests
            double[] upstreamResults = new double[packCount];
            for (int i = 0; i < packCount; i++)
            {
                upstreamResults[i] = await MeasureUploadSpeed(uploadUri, uploadSize);
                await _hubContext.Clients.All.SendAsync("ReceiveProgress", avgDown, Math.Round(upstreamResults[i] / 1024 / 1024, 2));
            }
            double avgUp = Math.Round(upstreamResults.Average() / 1024 / 1024, 2);
            double minUp = Math.Round(upstreamResults.Min() / 1024 / 1024, 2);
            double maxUp = Math.Round(upstreamResults.Max() / 1024 / 1024, 2);
            await _hubContext.Clients.All.SendAsync("ReceiveProgress", avgDown, avgUp);

            var model = new SpeedMeterViewModel
            {
                LastDownstreamMbps = (float)avgDown,
                LastUpstreamMbps = (float)avgUp,
                DownstreamResults = downstreamResults.Select(x => (float)Math.Round(x / 1024 / 1024, 2)).ToList(),
                UpstreamResults = upstreamResults.Select(x => (float)Math.Round(x / 1024 / 1024, 2)).ToList(),
                MinDownstreamMbps = (float)minDown,
                MaxDownstreamMbps = (float)maxDown,
                MinUpstreamMbps = (float)minUp,
                MaxUpstreamMbps = (float)maxUp
            };
            return View("Index", model);
        }



        private async Task<double> MeasureDownloadSpeed(string uri)
        {
            using var client = new HttpClient();
            var watch = System.Diagnostics.Stopwatch.StartNew();
            var response = await client.GetAsync(uri);
            watch.Stop();
            var bytes = await response.Content.ReadAsByteArrayAsync();
            return bytes.LongLength / watch.Elapsed.TotalSeconds;
        }

        private async Task<double> MeasureUploadSpeed(string uri, int size)
        {
            using var client = new HttpClient();
            var bytes = new byte[size];
            new Random().NextBytes(bytes);
            var content = new MultipartFormDataContent();
            var fileContent = new StreamContent(new MemoryStream(bytes));
            fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
            content.Add(fileContent, "file", "upload.bin");
            var watch = System.Diagnostics.Stopwatch.StartNew();
            await client.PostAsync(uri, content);
            watch.Stop();
            return bytes.LongLength / watch.Elapsed.TotalSeconds;
        }
    }
}
