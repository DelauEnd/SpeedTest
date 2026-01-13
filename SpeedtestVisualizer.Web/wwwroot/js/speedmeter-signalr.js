// wwwroot/js/speedmeter-signalr.js

const connection = new signalR.HubConnectionBuilder()
    .withUrl("/speedTestHub")
    .build();

connection.on("ReceiveProgress", (downstreamMbps, upstreamMbps) => {
    updateSpeedMeter(downstreamMbps, upstreamMbps);
});

async function startSignalR() {
    try {
        await connection.start();
        console.log("SignalR Connected");
    } catch (err) {
        console.error(err);
        setTimeout(startSignalR, 2000);
    }
}

startSignalR();

function updateSpeedMeter(downstreamMbps, upstreamMbps) {
    const valueDown = document.getElementById('speedmeter-value-down');
    const valueUp = document.getElementById('speedmeter-value-up');
    valueDown.textContent = downstreamMbps + ' Mbps';
    valueUp.textContent = upstreamMbps + ' Mbps';
}
