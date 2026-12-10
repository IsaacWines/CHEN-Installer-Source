# Git and Python Installers

## Git Installer

[The Git installer](../powershell/git_installer.ps1) installs or upgrades Git for Windows using Chocolatey. It does not open its own GUI, so output stays visible in the main CHEN Installer GUI terminal.

### Requirements

- Windows
- PowerShell 5.1 or newer
- Administrator rights
- Chocolatey installed and available as `choco.exe`
- `powershell/common.ps1` in the same folder as `git_installer.ps1`

The main CHEN Installer GUI should be launched as Administrator before running this installer. The script intentionally does not self-elevate because spawning a separate elevated process can break terminal output capture in the parent GUI.

### Behavior

The Git installer:

- loads `powershell/common.ps1`
- checks for Administrator rights
- checks that Chocolatey is available
- installs Git with Chocolatey if it is missing
- upgrades Git with Chocolatey if it is already installed
- adds `C:\Program Files\Git\cmd` to the machine-level `Path` if needed
- verifies the install by running `git --version`
- sends progress updates to the CHEN GUI progress bar
- writes normal status and Chocolatey output to the CHEN GUI terminal

### Chocolatey Command Used

Install or upgrade pattern:

```powershell
choco install git -y --no-progress --execution-timeout=2700
choco upgrade git -y --no-progress --execution-timeout=2700
```

If a custom Chocolatey source is needed, the script supports:

```powershell
.\powershell\git_installer.ps1 -ChocolateySource "https://your-choco-source.example/api/v2/"
```

### Manual Test

From the repository root on a Windows machine running as Administrator:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\powershell\git_installer.ps1
```

After install, open a new terminal and check:

```powershell
git --version
where git
```

## Python Version Manager

[The Python Version Manager](../powershell/python_manager.ps1) opens a WinForms GUI for installing, uninstalling, and managing multiple system Python versions through Chocolatey.

### Requirements

- Windows
- PowerShell 5.1 or newer
- Administrator rights
- Chocolatey installed and available as `choco.exe`
- `powershell/common.ps1` in the same folder as `python_manager.ps1`

The script self-elevates when it is not already running as Administrator. Administrator rights are required because the script installs system software and edits the machine-level `Path` environment variable.

### Supported Python Versions

| GUI Label | Chocolatey Package | Install Folder | Group |
|---|---|---|---|
| Python 3.14 | `python314` | `C:\Python314` | Recommended |
| Python 3.13 | `python313` | `C:\Python313` | Recommended |
| Python 3.12 | `python312` | `C:\Python312` | Recommended |
| Python 3.11 | `python311` | `C:\Python311` | Older Compatibility |
| Python 3.10 | `python310` | `C:\Python310` | Older Compatibility |

### GUI Actions

| Button | Behavior |
|---|---|
| Install / Update + Make Default | Installs or upgrades the selected Python version with Chocolatey, then makes that version the managed default on the system `Path`. |
| Uninstall + Remove PATH | Uninstalls the selected Chocolatey Python package and removes that version's managed `Path` entries. |
| Make Selected Default PATH | Removes other managed Python entries from the system `Path`, then adds the selected version's install folder and `Scripts` folder. |
| Remove Selected From PATH | Removes only the selected Python version from the system `Path`. This does not uninstall Python. |
| Refresh Status | Rechecks whether each managed Python version is installed and whether it is currently on the system `Path`. |
| Remove ALL Managed Python PATH Entries | Removes all managed `C:\Python310` through `C:\Python314` entries from the system `Path`. This does not uninstall Python. |
| Open System Environment Variables | Opens the Windows advanced system settings panel. |

### PATH Management Behavior

The Python manager intentionally avoids putting every installed Python version on the system `Path` at the same time. Only one managed Python version should be the default `python`/`pip` target.

When a version is made default, the script removes these managed entries first:

```text
C:\Python310
C:\Python310\Scripts
C:\Python311
C:\Python311\Scripts
C:\Python312
C:\Python312\Scripts
C:\Python313
C:\Python313\Scripts
C:\Python314
C:\Python314\Scripts
```

Then it adds only the selected version's entries. For example, setting Python 3.14 as default adds:

```text
C:\Python314
C:\Python314\Scripts
```

This prevents PATH ordering conflicts where the wrong `python.exe` or `pip.exe` is found first.

### Chocolatey Commands Used

The Python manager wraps Chocolatey with enhanced exit-code handling.

Install or upgrade pattern:

```powershell
choco upgrade <package> -y --no-progress --params "/InstallDir:<install-folder>" --use-package-exit-codes
```

Uninstall pattern:

```powershell
choco uninstall <package> -y --no-progress --use-package-exit-codes
```

Valid Chocolatey success or soft-success exit codes handled by the script:

```text
0, 1605, 1614, 1641, 3010
```

### Optional Arguments

The script supports an optional custom Chocolatey source:

```powershell
.\powershell\python_manager.ps1 -ChocolateySource "https://your-choco-source.example/api/v2/"
```

For troubleshooting elevation behavior, the script also supports:

```powershell
.\powershell\python_manager.ps1 -NoSelfElevate
```

### Manual Test

From the repository root on a Windows machine:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\powershell\python_manager.ps1
```

Recommended checks after opening the Python manager:

1. Click `Refresh Status`.
2. Select a Python version.
3. Click `Install / Update + Make Default`.
4. Open a new terminal and run:

```powershell
python --version
pip --version
where python
where pip
```

5. Use `Remove Selected From PATH` or `Remove ALL Managed Python PATH Entries` if the default needs to be reset.
