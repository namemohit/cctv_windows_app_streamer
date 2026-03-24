using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using CCTVStreamer.Core.Interfaces;
using CCTVStreamer.Infrastructure.Services;
using CCTVStreamer.Wpf.ViewModels;
using Serilog;

namespace CCTVStreamer.Wpf
{
    public partial class App : Application
    {
        public static IServiceProvider? ServiceProvider { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            Log.Logger = new LoggerConfiguration()
                .WriteTo.Debug()
                .WriteTo.File("logs/cctv.log", rollingInterval: RollingInterval.Day)
                .CreateLogger();

            var services = new ServiceCollection();
            ConfigureServices(services);
            ServiceProvider = services.BuildServiceProvider();

            var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            // Services
            services.AddSingleton<IDiscoveryService, DiscoveryService>();
            services.AddSingleton<IStreamManager, StreamManager>();
            
            // ViewModels
            services.AddSingleton<MainViewModel>();
            services.AddSingleton<DiscoveryViewModel>();
            services.AddSingleton<LiveViewViewModel>();
            services.AddSingleton<SettingsViewModel>();

            // Windows
            services.AddSingleton<MainWindow>(s => new MainWindow
            {
                DataContext = s.GetRequiredService<MainViewModel>()
            });
        }

        protected override void OnExit(ExitEventArgs e)
        {
            Log.CloseAndFlush();
            base.OnExit(e);
        }
    }
}
