using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using CCTVStreamer.Core.Interfaces;
using CCTVStreamer.Core.Models;
using FFmpeg.AutoGen;
using Serilog;

namespace CCTVStreamer.Infrastructure.Services
{
    public unsafe class StreamManager : IStreamManager
    {
        private readonly ConcurrentDictionary<int, StreamWorker> _workers = new();
        private bool _hardwareAcceleration = true;

        public void StartStream(CameraChannel channel, string username, string password)
        {
            var worker = new StreamWorker(channel, username, password, _hardwareAcceleration);
            if (_workers.TryAdd(channel.ChannelNumber, worker))
            {
                worker.Start();
            }
        }

        public void StopStream(int channelId)
        {
            if (_workers.TryRemove(channelId, out var worker))
            {
                worker.Stop();
            }
        }

        public IntPtr GetLatestFrame(int channelId)
        {
            if (_workers.TryGetValue(channelId, out var worker))
            {
                return worker.LatestFrameBuffer;
            }
            return IntPtr.Zero;
        }

        public void SetHardwareAcceleration(bool enabled)
        {
            _hardwareAcceleration = enabled;
        }

        private class StreamWorker
        {
            private readonly CameraChannel _channel;
            private readonly string _url;
            private bool _hwAccel;
            private CancellationTokenSource? _cts;
            public IntPtr LatestFrameBuffer { get; private set; }

            public StreamWorker(CameraChannel channel, string user, string pass, bool hwAccel)
            {
                _channel = channel;
                _url = channel.SubStreamUrl; // Use sub-stream by default
                _hwAccel = hwAccel;
            }

            public void Start()
            {
                _cts = new CancellationTokenSource();
                Task.Run(() => DecodeLoop(_cts.Token));
            }

            public void Stop()
            {
                _cts?.Cancel();
            }

            private void DecodeLoop(CancellationToken ct)
            {
                // Here we would initialize FFmpeg.AutoGen:
                // 1. ffmpeg.avformat_open_input
                // 2. Find stream info
                // 3. Find decoder
                // 4. Loop: av_read_frame -> avcodec_send_packet -> avcodec_receive_frame
                // 5. Convert to BGRA (SwsContext) and copy to LatestFrameBuffer

                Log.Information("Simulating stream for {Name} at {Url}", _channel.Name, _url);

                try
                {
                    // FOR MOCK MODE: Just simulate frame updates
                    while (!ct.IsCancellationRequested)
                    {
                        // Simulate decoding time
                        Thread.Sleep(33); // ~30fps
                        
                        // In real life, we'd update LatestFrameBuffer here
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Stream error for {Name}", _channel.Name);
                    _channel.Status = StreamStatus.Error;
                }
            }
        }
    }
}
