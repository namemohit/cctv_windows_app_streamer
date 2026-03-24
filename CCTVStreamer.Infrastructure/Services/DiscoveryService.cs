using System.Net;
using System.Net.Sockets;
using System.Text;
using CCTVStreamer.Core.Interfaces;
using CCTVStreamer.Core.Models;
using Serilog;

namespace CCTVStreamer.Infrastructure.Services
{
    public class DiscoveryService : IDiscoveryService
    {
        public event Action<CameraDevice>? DeviceDiscovered;
        private readonly HashSet<string> _discoveredIps = new();

        public async Task StartDiscoveryAsync(CancellationToken ct)
        {
            Log.Information("Starting discovery...");
            // Run ONVIF WS-Discovery and Port Scan in parallel
            await Task.WhenAll(
                RunWSDiscoveryAsync(ct),
                RunPortScanAsync(ct)
            );
        }

        private async Task RunWSDiscoveryAsync(CancellationToken ct)
        {
            // UDP multicast to 239.255.255.250:3702
            // This is a simplified mock-up of WS-Discovery
            const string multicastAddress = "239.255.255.250";
            const int port = 3702;

            try 
            {
                using var client = new UdpClient();
                var endpoint = new IPEndPoint(IPAddress.Parse(multicastAddress), port);
                
                // Send Probe message (simplified)
                string probe = "<s:Envelope ...><s:Body><Probe><Types>dn:NetworkVideoTransmitter</Types></Probe></s:Body></s:Envelope>";
                byte[] data = Encoding.UTF8.GetBytes(probe);
                await client.SendAsync(data, data.Length, endpoint);

                // Listen for responses (mocked for now)
                while (!ct.IsCancellationRequested)
                {
                    // In a real impl, we'd parse the XML for the XAddr (IP)
                    // For now, we'll let the port scan do the heavy lifting or mock results
                    await Task.Delay(5000, ct); 
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "WS-Discovery failed");
            }
        }

        private async Task RunPortScanAsync(CancellationToken ct)
        {
            // MOCK MODE: Add some fake cameras immediately
            OnDeviceFound("192.168.1.10", 554);
            OnDeviceFound("192.168.1.25", 80);
            OnDeviceFound("192.168.1.100", 554);

            // Real discovery logic...
            int[] ports = { 554, 8554, 80, 8080 };

            var tasks = new List<Task>();
            for (int i = 1; i <= 254; i++)
            {
                string ip = baseIp + i;
                tasks.Add(ScanIpAsync(ip, ports, ct));
            }

            await Task.WhenAll(tasks);
        }

        private async Task ScanIpAsync(string ip, int[] ports, CancellationToken ct)
        {
            foreach (var port in ports)
            {
                if (ct.IsCancellationRequested) return;

                try
                {
                    using var tcpClient = new TcpClient();
                    var connectTask = tcpClient.ConnectAsync(ip, port);
                    if (await Task.WhenAny(connectTask, Task.Delay(200, ct)) == connectTask)
                    {
                        await connectTask; // Complete the task
                        OnDeviceFound(ip, port);
                        break; // Move to next IP if one port responds
                    }
                }
                catch { /* Ignore closed ports */ }
            }
        }

        private void OnDeviceFound(string ip, int port)
        {
            lock (_discoveredIps)
            {
                if (_discoveredIps.Add(ip))
                {
                    var device = new CameraDevice { IP = ip, Port = port, Status = "New" };
                    DeviceDiscovered?.Invoke(device);
                }
            }
        }

        public async Task<List<CameraChannel>> GetChannelsAsync(string ip, string username, string password, int port)
        {
            // In a real implementation:
            // 1. Authenticate via ONVIF GetCapabilities
            // 2. Call GetProfiles
            // 3. Fallback to common RTSP paths if ONVIF fails
            
            Log.Information("Querying channels for {IP}...", ip);
            
            // Mocking for now to satisfy the "Mock Mode" requirement
            await Task.Delay(1000); 
            return new List<CameraChannel>
            {
                new CameraChannel { ChannelNumber = 1, Name = "Camera 1", MainStreamUrl = $"rtsp://{username}:{password}@{ip}:{port}/ch1/main", SubStreamUrl = $"rtsp://{username}:{password}@{ip}:{port}/ch1/sub" },
                new CameraChannel { ChannelNumber = 2, Name = "Camera 2", MainStreamUrl = $"rtsp://{username}:{password}@{ip}:{port}/ch2/main", SubStreamUrl = $"rtsp://{username}:{password}@{ip}:{port}/ch2/sub" }
            };
        }
    }
}
