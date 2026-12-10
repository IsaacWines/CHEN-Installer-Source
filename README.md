# CHEN Installer Source

The WinForms launcher runs PowerShell installers from the [public catalog](installers.json).

[**Download CHEN Installer GUI for Windows x64**](https://github.com/IsaacWines/CHEN-Installer-Source/releases/latest/download/CHENInstaller.GUI.exe) · [Release notes and SHA-256](https://github.com/IsaacWines/CHEN-Installer-Source/releases/latest)

## Quick Start

1. Run `CHENInstaller.GUI.exe`. The download includes the .NET runtime.
2. Click **Refresh**, check the installers you want, and click **Install Selected**.
3. Follow progress in the log panel. Use **Open Logs** to find the full output.

## Documentation

| Guide | What it covers |
| --- | --- |
| [Craft App Suite](docs/craftsuite-installer.md) | App selection, the optional ArtCraft Launcher, and install scopes |
| [Desktop installers](docs/desktop-installers.md) | [ArcGIS Pro](docs/desktop-installers.md#arcgis-pro-for-texas-am), [Steam](docs/desktop-installers.md#steam), [ParkControl and HWiNFO](docs/desktop-installers.md#system-control-tools) |
| [Git and Python](docs/chocolatey-installers.md) | Chocolatey setup, Git updates, and Python version and PATH management |
| [Launcher and development](docs/launcher-development.md) | Build the [WinForms GUI](gui/CHENInstaller.GUI/), edit the installer catalog, and report progress from scripts |
