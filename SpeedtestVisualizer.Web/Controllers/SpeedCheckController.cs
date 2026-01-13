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
        private readonly IConfiguration _configuration;
        public SpeedCheckController(SpeedtestVisualizerContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public IActionResult SpeedMeter()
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
            }
            double avgDown = Math.Round(downstreamResults.Average() / 1_000_000.0, 2);

            // Upstream tests
            double[] upstreamResults = new double[packCount];
            for (int i = 0; i < packCount; i++)
            {
                upstreamResults[i] = await MeasureUploadSpeed(uploadUri, uploadSize);
            }
            double avgUp = Math.Round(upstreamResults.Average() / 1_000_000.0, 2);

            var model = new SpeedMeterViewModel
            {
                LastDownstreamMbps = (float)avgDown,
                LastUpstreamMbps = (float)avgUp
            };
            return View("SpeedMeter", model);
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
