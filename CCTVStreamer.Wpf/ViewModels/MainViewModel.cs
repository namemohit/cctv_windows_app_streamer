using CommunityToolkit.Mvvm.ComponentModel;

namespace CCTVStreamer.Wpf.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private object? _currentView;

        private readonly DiscoveryViewModel _discoveryViewModel;
        private readonly LiveViewViewModel _liveViewViewModel;
        private readonly SettingsViewModel _settingsViewModel;

        public MainViewModel(
            DiscoveryViewModel discovery,
            LiveViewViewModel liveView,
            SettingsViewModel settings)
        {
            _discoveryViewModel = discovery;
            _liveViewViewModel = liveView;
            _settingsViewModel = settings;
            
            // Default view
            CurrentView = _discoveryViewModel;
        }

        public void ShowDiscovery() => CurrentView = _discoveryViewModel;
        public void ShowLiveView() => CurrentView = _liveViewViewModel;
        public void ShowSettings() => CurrentView = _settingsViewModel;
    }
}
