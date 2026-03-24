using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CCTVStreamer.Core.Interfaces;
using CCTVStreamer.Core.Models;

namespace CCTVStreamer.Wpf.ViewModels
{
    public partial class LiveViewViewModel : ObservableObject
    {
        private readonly IStreamManager _streamManager;

        public ObservableCollection<CameraChannel> VisibleChannels { get; } = new();

        [ObservableProperty]
        private int _gridRows = 1;

        [ObservableProperty]
        private int _gridCols = 1;

        public LiveViewViewModel(IStreamManager streamManager)
        {
            _streamManager = streamManager;
            
            // Subscribe to visible channels changes to update grid
            VisibleChannels.CollectionChanged += (s, e) => UpdateGridLayout();
        }

        private void UpdateGridLayout()
        {
            int count = VisibleChannels.Count;
            if (count <= 1) { GridRows = 1; GridCols = 1; }
            else if (count <= 2) { GridRows = 1; GridCols = 2; }
            else if (count <= 4) { GridRows = 2; GridCols = 2; }
            else if (count <= 6) { GridRows = 2; GridCols = 3; }
            else if (count <= 9) { GridRows = 3; GridCols = 3; }
            else if (count <= 12) { GridRows = 3; GridCols = 4; }
            else { GridRows = 4; GridCols = 4; } // Max 16 for now
        }

        [RelayCommand]
        private void ToggleChannel(CameraChannel channel)
        {
            if (channel.IsSelected)
            {
                if (!VisibleChannels.Contains(channel))
                {
                    VisibleChannels.Add(channel);
                    _streamManager.StartStream(channel, "admin", "admin"); // Simplified
                }
            }
            else
            {
                VisibleChannels.Remove(channel);
                _streamManager.StopStream(channel.ChannelNumber);
            }
        }
    }
}
