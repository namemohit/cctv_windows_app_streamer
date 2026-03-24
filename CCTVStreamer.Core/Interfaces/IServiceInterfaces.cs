using CCTVStreamer.Core.Models;

namespace CCTVStreamer.Core.Interfaces
{
    public interface IDiscoveryService
    {
        event Action<CameraDevice>? DeviceDiscovered;
        Task StartDiscoveryAsync(CancellationToken ct);
        Task<List<CameraChannel>> GetChannelsAsync(string ip, string username, string password, int port);
    }

    public interface IStreamManager
    {
        IntPtr GetLatestFrame(int channelId); // For WPF WriteableBitmap
        void StartStream(CameraChannel channel, string username, string password);
        void StopStream(int channelId);
        void SetHardwareAcceleration(bool enabled);
    }

    public interface ICredentialStorage
    {
        void SaveCredentials(string ip, string username, string password);
        (string username, string password)? GetCredentials(string ip);
    }
}
