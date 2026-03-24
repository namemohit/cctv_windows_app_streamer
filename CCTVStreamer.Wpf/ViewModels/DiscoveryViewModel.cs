using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CCTVStreamer.Core.Interfaces;
using CCTVStreamer.Core.Models;

namespace CCTVStreamer.Wpf.ViewModels
{
    public partial class DiscoveryViewModel : ObservableObject
    {
        private readonly IDiscoveryService _discoveryService;

        [ObservableProperty]
        private bool _isScanning;

        [ObservableProperty]
        private bool _isConnectDialogOpen;

        [ObservableProperty]
        private CameraDevice? _selectedDevice;

        [ObservableProperty]
        private string _username = "admin";

        [ObservableProperty]
        private string _password = "";

        public ObservableCollection<CameraDevice> DiscoveredDevices { get; } = new();

        public DiscoveryViewModel(IDiscoveryService discoveryService)
        {
            _discoveryService = discoveryService;
            _discoveryService.DeviceDiscovered += OnDeviceDiscovered;
            
            // Auto-start discovery
            _ = StartDiscoveryAsync();
        }

        private void OnDeviceDiscovered(CameraDevice device)
        {
            App.Current.Dispatcher.Invoke(() => DiscoveredDevices.Add(device));
        }

        [RelayCommand]
        private async Task StartDiscoveryAsync()
        {
            IsScanning = true;
            DiscoveredDevices.Clear();
            await _discoveryService.StartDiscoveryAsync(CancellationToken.None);
            IsScanning = false;
        }

        [RelayCommand]
        private void OpenConnectDialog(CameraDevice device)
        {
            SelectedDevice = device;
            IsConnectDialogOpen = true;
        }

        [RelayCommand]
        private async Task ConnectAsync()
        {
            if (SelectedDevice == null) return;

            // Show progress...
            var channels = await _discoveryService.GetChannelsAsync(
                SelectedDevice.IP, Username, Password, SelectedDevice.Port);
            
            SelectedDevice.Channels = channels;
            SelectedDevice.IsAuthenticated = true;
            SelectedDevice.Status = "Authenticated";
            
            IsConnectDialogOpen = false;
            // Notify user of success...
        }
    }
}
