using System.Diagnostics;
using System.Text.Json;

namespace CHENInstaller.GUI;

public partial class MainFrame : Form
{
    private readonly List<InstallerDefinition> installers = new();
    private static readonly string LogRoot = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "CHENInstaller",
        "Logs"
    );
    private string? logFilePath;

    public MainFrame()
    {
        InitializeComponent();
        SetupInitialState();
    }

    private void SetupInitialState()
    {
        titleLabel.Text = "CHEN Installer Tool";

        logTextBox.Clear();

        InitializeLogFile();
        AppendLog("Ready.");

        installProgressBar.Minimum = 0;
        installProgressBar.Maximum = 100;
        installProgressBar.Value = 0;

        softwareCheckListBox.Items.Clear();
    }

    private async void MainFrame_Load(object sender, EventArgs e)
    {
        await LoadInstallersFromJsonAsync();
    }

    private async Task LoadInstallersFromJsonAsync()
    {
        softwareCheckListBox.Items.Clear();
        installers.Clear();

        try
        {
            AppendLog("Downloading installer list from public GitHub repo.");

            string jsonText = await GitHubRawReader.ReadTextFileAsync("installers.json");

            List<InstallerDefinition>? loadedInstallers =
                JsonSerializer.Deserialize<List<InstallerDefinition>>(
                    jsonText,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }
                );

            if (loadedInstallers == null || loadedInstallers.Count == 0)
            {
                AppendLog("No installers found in GitHub installers.json.");
                return;
            }

            foreach (InstallerDefinition installer in loadedInstallers)
            {
                if (!installer.Enabled)
                {
                    continue;
                }

                installers.Add(installer);
                softwareCheckListBox.Items.Add(installer);
            }

            AppendLog($"Loaded {installers.Count} installer(s).");
        }
        catch (Exception ex)
        {
            AppendLog($"ERROR loading installers from GitHub: {ex.Message}");
        }
    }

    private async void installButton_Click(object sender, EventArgs e)
    {
        if (softwareCheckListBox.CheckedItems.Count == 0)
        {
            AppendLog("No software selected.");
            return;
        }

        List<InstallerDefinition> selectedInstallers = softwareCheckListBox.CheckedItems
            .OfType<InstallerDefinition>()
            .ToList();

        installButton.Enabled = false;
        refreshButton.Enabled = false;
        openLogsButton.Enabled = false;
        softwareCheckListBox.Enabled = false;
        installProgressBar.Value = 0;

        try
        {
            int totalItems = selectedInstallers.Count;
            int completedItems = 0;

            foreach (InstallerDefinition installer in selectedInstallers)
            {
                AppendLog($"Starting: {installer.Name}");

                int exitCode = await RunInstallerAsync(installer);

                completedItems++;

                int progressValue = (int)((completedItems / (double)totalItems) * 100);
                installProgressBar.Value = Math.Min(progressValue, 100);

                if (exitCode == 0)
                {
                    AppendLog($"Finished successfully: {installer.Name}");
                }
                else
                {
                    AppendLog($"Installer exited with code {exitCode}: {installer.Name}");
                }
            }

            AppendLog("Install process finished.");
        }
        catch (Exception ex)
        {
            AppendLog($"ERROR: {ex.Message}");
            installProgressBar.Value = 0;
        }
        finally
        {
            installButton.Enabled = true;
            refreshButton.Enabled = true;
            openLogsButton.Enabled = true;
            softwareCheckListBox.Enabled = true;
        }
    }

    private async void refreshButton_Click(object sender, EventArgs e)
    {
        AppendLog("Refreshing installer list.");
        installProgressBar.Value = 0;

        await LoadInstallersFromJsonAsync();
    }

    private void openLogsButton_Click(object sender, EventArgs e)
    {
        try
        {
            string logFolder = GetLogFolder();

            if (!Directory.Exists(logFolder))
            {
                Directory.CreateDirectory(logFolder);
            }

            Process.Start(new ProcessStartInfo
            {
                FileName = logFolder,
                UseShellExecute = true
            });

            AppendLog($"Opened logs folder: {logFolder}");
        }
        catch (Exception ex)
        {
            AppendLog($"ERROR opening logs folder: {ex.Message}");
        }
    }

    private async Task<int> RunInstallerAsync(InstallerDefinition installer)
    {
        string scriptPath = await DownloadScriptFromGitHubAsync(installer);
        string workingDirectory = Path.GetDirectoryName(scriptPath) ?? AppContext.BaseDirectory;

        if (!File.Exists(scriptPath))
        {
            AppendLog($"ERROR: Script download failed: {scriptPath}");
            return -1;
        }

        ProcessStartInfo startInfo = CreateProcessStartInfo(installer, scriptPath, workingDirectory);

        string networkRoot = GetNetworkRoot();

        if (!string.IsNullOrWhiteSpace(networkRoot))
        {
            startInfo.Environment["CHEN_NETWORK_ROOT"] = networkRoot;
            AppendLog("Using the supplied network root.");
        }
        else
        {
            AppendLog("No network root entered.");
        }

        startInfo.Environment["CHEN_LOG_ROOT"] = LogRoot;
        startInfo.Environment["CHEN_GUI_LOG_FILE"] = logFilePath ?? "";

        AppendLog($"Running script: {scriptPath}");

        using Process process = new Process();
        process.StartInfo = startInfo;

        process.OutputDataReceived += (sender, args) =>
        {
            if (!string.IsNullOrWhiteSpace(args.Data))
            {
                HandleProcessOutput(args.Data);
            }
        };

        process.ErrorDataReceived += (sender, args) =>
        {
            if (!string.IsNullOrWhiteSpace(args.Data))
            {
                Invoke(() => AppendLog($"ERROR: {args.Data}"));
            }
        };

        process.Start();
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        await process.WaitForExitAsync();

        return process.ExitCode;
    }


    private async Task<string> DownloadScriptFromGitHubAsync(InstallerDefinition installer)
    {
        if (string.IsNullOrWhiteSpace(installer.ScriptPath))
        {
            throw new InvalidOperationException($"No script path configured for {installer.Name}.");
        }

        string scriptCacheFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "CHENInstaller",
            "Scripts"
        );

        Directory.CreateDirectory(scriptCacheFolder);

        string fileName = Path.GetFileName(installer.ScriptPath);

        if (string.IsNullOrWhiteSpace(fileName))
        {
            throw new InvalidOperationException($"Invalid script path: {installer.ScriptPath}");
        }

        string scriptPath = Path.Combine(scriptCacheFolder, fileName);

        AppendLog($"Downloading script: {installer.ScriptPath}");
        await GitHubRawReader.DownloadFileAsync(installer.ScriptPath, scriptPath);

        if (installer.ScriptType.Equals("powershell", StringComparison.OrdinalIgnoreCase) ||
            installer.ScriptType.Equals("ps1", StringComparison.OrdinalIgnoreCase))
        {
            string commonPath = Path.Combine(scriptCacheFolder, "common.ps1");

            AppendLog("Downloading shared PowerShell helper: powershell/common.ps1");
            await GitHubRawReader.DownloadFileAsync("powershell/common.ps1", commonPath);
        }

        return scriptPath;
    }

    private ProcessStartInfo CreateProcessStartInfo(
        InstallerDefinition installer,
        string scriptPath,
        string workingDirectory)
    {
        string scriptType = installer.ScriptType.Trim().ToLower();
        string arguments = installer.Arguments ?? "";

        if (scriptType == "batch" || scriptType == "bat" || scriptType == "cmd")
        {
            string cmdArguments = string.IsNullOrWhiteSpace(arguments)
                ? $"/c \"\"{scriptPath}\"\""
                : $"/c \"\"{scriptPath}\" {arguments}\"";

            return new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = cmdArguments,
                WorkingDirectory = workingDirectory,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };
        }

        if (scriptType == "powershell" || scriptType == "ps1")
        {
            string psArguments = string.IsNullOrWhiteSpace(arguments)
                ? $"-NoProfile -ExecutionPolicy Bypass -File \"{scriptPath}\""
                : $"-NoProfile -ExecutionPolicy Bypass -File \"{scriptPath}\" {arguments}";

            return new ProcessStartInfo
            {
                FileName = "powershell.exe",
                Arguments = psArguments,
                WorkingDirectory = workingDirectory,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };
        }

        throw new InvalidOperationException($"Unsupported script type: {installer.ScriptType}");
    }

    private string GetNetworkRoot()
    {
        string networkRoot = serverRootTextBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(networkRoot))
        {
            return "";
        }

        // Normalize forward slashes to backslashes.
        networkRoot = networkRoot.Replace('/', '\\');

        // Make sure it starts like a UNC path.
        if (!networkRoot.StartsWith(@"\\"))
        {
            networkRoot = @"\\" + networkRoot.TrimStart('\\');
        }

        // Make sure it ends with one backslash.
        if (!networkRoot.EndsWith(@"\"))
        {
            networkRoot += @"\";
        }

        return networkRoot;
    }

    private string GetLogFolder()
    {
        return LogRoot;
    }

    private void InitializeLogFile()
    {
        if (!Directory.Exists(LogRoot))
        {
            Directory.CreateDirectory(LogRoot);
        }

        string fileName = $"CHENInstaller_{DateTime.Now:yyyyMMdd_HHmmss}.log";
        logFilePath = Path.Combine(LogRoot, fileName);

        string startLine = $"===== CHEN Installer Log Started {DateTime.Now:yyyy-MM-dd HH:mm:ss} =====";
        File.AppendAllText(logFilePath, startLine + Environment.NewLine);
    }

    private void HandleProcessOutput(string line)
    {
        if (InvokeRequired)
        {
            Invoke(() => HandleProcessOutput(line));
            return;
        }

        if (TryReadProgressLine(line, out int percent, out string message))
        {
            SetProgressBar(percent);

            if (!string.IsNullOrWhiteSpace(message))
            {
                AppendLog(message);
            }

            return;
        }

        AppendLog(line);
    }

    private bool TryReadProgressLine(string line, out int percent, out string message)
    {
        percent = 0;
        message = "";

        if (!line.StartsWith("CHEN_PROGRESS|"))
        {
            return false;
        }

        string[] parts = line.Split('|', 3);

        if (parts.Length < 3)
        {
            return false;
        }

        if (!int.TryParse(parts[1], out percent))
        {
            return false;
        }

        percent = Math.Clamp(percent, 0, 100);
        message = parts[2];

        return true;
    }

    private void SetProgressBar(int percent)
    {
        if (installProgressBar.InvokeRequired)
        {
            installProgressBar.Invoke(() => SetProgressBar(percent));
            return;
        }

        installProgressBar.Value = Math.Clamp(percent, 0, 100);
    }
    private void AppendLog(string message)
    {
        if (logTextBox.InvokeRequired)
        {
            logTextBox.Invoke(() => AppendLog(message));
            return;
        }

        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        string logLine = $"[{timestamp}] {message}";

        logTextBox.AppendText(logLine + Environment.NewLine);

        try
        {
            if (string.IsNullOrWhiteSpace(logFilePath))
            {
                InitializeLogFile();
            }

            if (string.IsNullOrWhiteSpace(logFilePath))
            {
                logTextBox.AppendText($"[{timestamp}] ERROR: Log file path was not initialized." + Environment.NewLine);
                return;
            }

            File.AppendAllText(logFilePath, logLine + Environment.NewLine);
        }
        catch (Exception ex)
        {
            string errorLine = $"[{timestamp}] ERROR writing to log file: {ex.Message}";
            logTextBox.AppendText(errorLine + Environment.NewLine);
        }
    }

    private void serverRootTextBox_TextChanged(object sender, EventArgs e)
    {

    }
}
