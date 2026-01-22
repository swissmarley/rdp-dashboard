# RDP Dashboard

A Windows WPF dashboard that lists RemoteApp `.rdp` files as clickable tiles. It supports custom icons per app, theme/color/font customization, and can export a portable, client-ready dashboard as a zip.

## Features

- Discover RemoteApp `.rdp` files and launch them with a double-click
- Per-app custom icons stored in a portable `icons/` folder
- Theme, accent color, and font customization (admin/master dashboard)
- Export selected apps into a portable zip package (client dashboard)
- Client mode automatically hides admin-only controls

## Requirements

- Windows 10/11
- .NET 8 SDK (for building)
- Visual Studio 2022 (recommended)

## Quick Start

1. Open `RdpDashboard.sln` in Visual Studio.
2. Build and run the `RdpDashboard` project.
3. Go to **Settings** and choose the folder containing your `.rdp` files.
4. Double-click a tile to launch the RemoteApp.

## Admin vs Client Mode

- **Admin mode**: When no `settings.json` is found next to the executable, the app uses `%AppData%\RdpDashboard` and shows Settings/Export tools.
- **Client mode**: When a `settings.json` exists next to the executable, the app runs in portable mode and hides admin-only UI.

## Custom Icons

- Use **Set Icon** on any app tile.
- The image is copied into `icons/` and referenced in `settings.json`.
- Supported formats: `.png`, `.ico`, `.jpg`, `.jpeg`.

## Export a Client Dashboard

1. Select apps (checkbox on each tile).
2. Click **Export**.
3. Choose a `.zip` destination.

The exported zip contains:

- `RdpDashboard.exe` and dependencies
- `apps/` with the selected `.rdp` files
- `icons/` with any custom icons
- `settings.json` configured for portable/client mode

## App Icon (Windows Explorer)

The project uses `RdpDashboard/icon.ico` as the executable icon. You can replace it with your own `.ico` file.

## Project Structure

```
RdpDashboard.sln
RdpDashboard/
  App.xaml
  MainWindow.xaml
  SettingsWindow.xaml
  Models/
  Services/
  icon.ico
```

## Build

```bash
dotnet build RdpDashboard.sln -c Release
```

## Publish (optional)

For a portable build:

```bash
dotnet publish RdpDashboard/RdpDashboard.csproj -c Release -r win-x64 --self-contained false
```

Then export from the published output folder for a smaller client package.

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.
