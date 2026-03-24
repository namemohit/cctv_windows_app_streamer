namespace CCTVStreamer.Core.Models
{
    public enum StreamStatus
    {
        Disconnected,
        Connecting,
        Live,
        Error
    }

    public class CameraChannel
    {
        public int ChannelNumber { get; set; }
        public string Name { get; set; } = string.Empty;
        public string MainStreamUrl { get; set; } = string.Empty;
        public string SubStreamUrl { get; set; } = string.Empty;
        public StreamStatus Status { get; set; } = StreamStatus.Disconnected;
        public bool IsSelected { get; set; } = true;
    }

    public class CameraDevice
    {
        public string IP { get; set; } = string.Empty;
        public int Port { get; set; } = 554;
        public string Brand { get; set; } = "Unknown";
        public string Model { get; set; } = "Unknown";
        public bool IsAuthenticated { get; set; }
        public List<CameraChannel> Channels { get; set; } = new();
        public string Status { get; set; } = "New"; // New / Authenticated / Error
    }
}
