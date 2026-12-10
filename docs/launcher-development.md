# Launcher and Development

## Build the GUI

The [WinForms project](../gui/CHENInstaller.GUI/) is built with the **.NET 8 SDK** on Windows. From the repository root, run this PowerShell command to publish the same self-contained Windows x64 application:

```powershell
dotnet publish gui/CHENInstaller.GUI/CHENInstaller.GUI.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -p:DebugType=None -p:DebugSymbols=false -o artifacts/publish
```

The executable is `artifacts/publish/CHENInstaller.GUI.exe`. The [GUI release workflow](../.github/workflows/publish-gui.yml) builds the executable from the checked-in source and publishes it with a SHA-256 checksum. The GUI accepts a network share only at runtime when one is needed by a selected installer. Logs are written under `%LOCALAPPDATA%\CHENInstaller\Logs`.

## Installer Metadata

The root [installers.json](../installers.json) file controls which installers appear in the CHEN Installer GUI. Each entry contains:

| Field | Purpose |
|---|---|
| `name` | Display name shown in the CHEN Installer GUI. |
| `scriptType` | Script runtime. Current PowerShell installers use `powershell`. |
| `scriptPath` | Path to the installer script relative to the repository root. |
| `arguments` | Optional command-line arguments passed to the script. |
| `enabled` | Whether the installer should appear in the GUI. |

Current enabled installer entries:

| Installer | Script |
| --- | --- |
| MATLAB Installer | [powershell/matlab_installer.ps1](../powershell/matlab_installer.ps1) |
| FIJI Installer | [powershell/fiji_installer.ps1](../powershell/fiji_installer.ps1) |
| FIJI Uninstaller | [powershell/fiji_uninstaller.ps1](../powershell/fiji_uninstaller.ps1) |
| COMSOL Un/Installer | [powershell/COMSOL/COMSOL_installer.ps1](../powershell/COMSOL/COMSOL_installer.ps1) |
| Python Version Manager | [powershell/python_manager.ps1](../powershell/python_manager.ps1) |
| Git Installer | [powershell/git_installer.ps1](../powershell/git_installer.ps1) |
| Office 2024 PTB Installer | [powershell/office2024_ptb_installer.ps1](../powershell/office2024_ptb_installer.ps1) |
| PDFgear Installer | [powershell/pdfgear_installer.ps1](../powershell/pdfgear_installer.ps1) |
| Craft App Suite + Optional Launcher | [powershell/craftsuite_installer.ps1](../powershell/craftsuite_installer.ps1) |
| ArcGIS Pro Installer (TAMU) | [powershell/arcgispro_tamu_installer.ps1](../powershell/arcgispro_tamu_installer.ps1) |
| Steam Installer | [powershell/steam_installer.ps1](../powershell/steam_installer.ps1) |
| System Control Tools (ParkControl + HWiNFO) | [powershell/system_control_installer.ps1](../powershell/system_control_installer.ps1) |

Example metadata entry:

```json
{
  "name": "Craft App Suite + Optional Launcher",
  "scriptType": "powershell",
  "scriptPath": "powershell/craftsuite_installer.ps1",
  "arguments": "",
  "enabled": true
}
```

## Shared PowerShell Helpers

Shared helper functions are in [powershell/common.ps1](../powershell/common.ps1).

Installer scripts should dot-source `common.ps1` when they need shared behavior such as:

- sending progress back to the parent GUI with `Send-GuiProgress`
- checking for administrator rights with `Test-IsAdmin`
- creating shortcuts with `New-Shortcut`
- downloading files with `Invoke-FileDownload`
- extracting zip archives with `Expand-ZipToFolder`
- prompting for network roots with `Get-GuiNetworkRoot`

For example, load the helper beside your script.

```powershell
$ScriptDirectory = Split-Path -Parent $MyInvocation.MyCommand.Definition
. (Join-Path $ScriptDirectory "common.ps1")
```

## Progress Output Format

Installer scripts should report progress using the shared `Send-GuiProgress` function when possible. This keeps the CHEN Installer GUI informed about the current step and completion percentage.

Example:

```powershell
Send-GuiProgress -Percent 50 -Message "Installing Python 3.14..."
```

`Send-GuiProgress` writes progress messages in this format:

```text
CHEN_PROGRESS|<percent>|<message>
```

Normal `Write-Host`, Chocolatey output, and script output should still appear in the main GUI terminal.

## Development Notes

- Keep installer scripts idempotent when possible.
- Prefer predictable install folders for software that must be managed later.
- Avoid silently changing system-wide settings unless the GUI label clearly says what will happen.
- When editing the machine-level `Path`, preserve unrelated existing entries.
- If an installer requires Administrator rights, check early and fail clearly or self-elevate only when parent GUI output capture will not be affected.
- Keep `installers.json` paths relative to the repository root.
