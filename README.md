# CCTV Streamer (WPF / .NET 8)

A high-performance Windows desktop application for CCTV discovery and live viewing.

## Architecture

- **WPF + .NET 8**: Modern Windows desktop framework.
- **MVVM**: Separation of concerns using `CommunityToolkit.Mvvm`.
- **FFmpeg**: Hardware-accelerated video decoding (via `FFmpeg.AutoGen`).
- **ONVIF**: Standardized camera discovery and control.

## Project Structure

- `CCTVStreamer.Wpf`: UI, ViewModels, and Application composition.
- `CCTVStreamer.Core`: Task-agnostic models and service interfaces.
- `CCTVStreamer.Infrastructure`: Concrete service implementations (FFmpeg, Discovery, etc.).

## How to Build

1. Open `CCTVStreamer.sln` in **Visual Studio 2022**.
2. Restore NuGet packages.
3. Ensure you have **FFmpeg shared libraries** (.dll) in your search path or copy them to the build output folder.
4. Run the project.

## Mock Mode

The application starts in **Mock Mode** by default for demonstration:
- Several fake IP cameras are "discovered" in Tab 1.
- Connecting with any credentials will enumerate 2 channels.
- Tab 2 will show simulated stream activity.

## Dependencies

- `CommunityToolkit.Mvvm`
- `FFmpeg.AutoGen`
- `onvif-dotnet`
- `Serilog`
- `Microsoft.Extensions.DependencyInjection`
