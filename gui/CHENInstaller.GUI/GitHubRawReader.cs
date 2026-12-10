namespace CHENInstaller.GUI;

public static class GitHubRawReader
{
    private const string BaseRawUrl =
        "https://raw.githubusercontent.com/IsaacWines/CHEN-Installer-Source/refs/heads/main/";

    private static readonly HttpClient httpClient = new(
        new HttpClientHandler { AllowAutoRedirect = false }
    );

    public static async Task<string> ReadTextFileAsync(string repoPath)
    {
        string cleanPath = repoPath.Replace('\\', '/');
        bool isCatalog = cleanPath == "installers.json";
        bool isInstaller = cleanPath.StartsWith("powershell/", StringComparison.Ordinal);
        if ((!isCatalog && !isInstaller) ||
            cleanPath.Split('/').Any(part => part.Length == 0 || part is "." or ".." ||
                part.Any(c => !char.IsAsciiLetterOrDigit(c) && c is not ('.' or '_' or '-'))))
        {
            throw new ArgumentException("Invalid public repository path.", nameof(repoPath));
        }

        using HttpResponseMessage response = await httpClient.GetAsync(BaseRawUrl + cleanPath);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
    }

    public static async Task DownloadFileAsync(string repoPath, string outputPath)
    {
        string text = await ReadTextFileAsync(repoPath);
        string? folder = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrWhiteSpace(folder))
        {
            Directory.CreateDirectory(folder);
        }
        await File.WriteAllTextAsync(outputPath, text);
    }
}
