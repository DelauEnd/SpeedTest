using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace SpeedtestVisualizer.Web.Hubs
{
    public class SpeedTestHub : Hub
    {
        // Called by server to send progress to clients
        public async Task SendProgress(float downstreamMbps, float upstreamMbps)
        {
            await Clients.All.SendAsync("ReceiveProgress", downstreamMbps, upstreamMbps);
        }
    }
}
