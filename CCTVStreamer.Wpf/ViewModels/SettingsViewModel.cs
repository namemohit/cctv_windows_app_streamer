using CommunityToolkit.Mvvm.ComponentModel;

namespace CCTVStreamer.Wpf.ViewModels
{
    public partial class SettingsViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _snapshotDir = "Pictures\\CCTVSnapshots";

        [ObservableProperty]
        private string _recordingDir = "Videos\\CCTVRecordings";

        [ObservableProperty]
        private int _maxStreams = 32;

        [ObservableProperty]
        private string _transport = "TCP"; // TCP / UDP
    }
}
