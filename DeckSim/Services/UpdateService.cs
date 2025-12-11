using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Windows;

namespace DeckSim.Services;

public static class UpdateConfig
{
    public const string Owner = "quinc";
    public const string Repo = "decksim";
    public const string InstallerName = "decksim_installer.exe";
}

public sealed class UpdateService
{
    private readonly HttpClient _httpClient;

    public UpdateService()
    {
        _httpClient = new HttpClient();
        _httpClient.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("DeckSim", "1.0"));
    }

    public async Task<bool> UpdateFromGithubAsync(IProgress<string>? progress = null, CancellationToken cancellationToken = default)
    {
        try
        {
            progress?.Report("Checking latest release...");
            var release = await GetLatestReleaseAsync(cancellationToken);
            if (release?.assets is null || release.assets.Length == 0)
            {
                progress?.Report("No assets found on latest release.");
                return false;
            }

            var asset = release.assets.FirstOrDefault(a =>
                a.name.Equals(UpdateConfig.InstallerName, StringComparison.OrdinalIgnoreCase));
            if (asset is null)
            {
                progress?.Report($"Asset {UpdateConfig.InstallerName} not found in latest release.");
                return false;
            }

            var tempPath = Path.Combine(Path.GetTempPath(), UpdateConfig.InstallerName);
            progress?.Report("Downloading installer...");
            await DownloadAsync(asset.browser_download_url, tempPath, cancellationToken);
            progress?.Report("Launcher downloaded. Updating...");

            var currentExe = Process.GetCurrentProcess().MainModule?.FileName
                             ?? throw new InvalidOperationException("Unable to locate current executable path.");

            var psi = new ProcessStartInfo
            {
                FileName = tempPath,
                Arguments = $"--self-replace \"{currentExe}\"",
                UseShellExecute = false
            };
            Process.Start(psi);
            Application.Current.Shutdown();
            return true;
        }
        catch (Exception ex)
        {
            progress?.Report($"Update failed: {ex.Message}");
            return false;
        }
    }

    private async Task DownloadAsync(string url, string destinationPath, CancellationToken cancellationToken)
    {
        await using var responseStream = await _httpClient.GetStreamAsync(url, cancellationToken);
        await using var fileStream = File.Create(destinationPath);
        await responseStream.CopyToAsync(fileStream, cancellationToken);
    }

    private async Task<GitHubRelease?> GetLatestReleaseAsync(CancellationToken cancellationToken)
    {
        var url = $"https://api.github.com/repos/{UpdateConfig.Owner}/{UpdateConfig.Repo}/releases/latest";
        await using var stream = await _httpClient.GetStreamAsync(url, cancellationToken);
        return await JsonSerializer.DeserializeAsync<GitHubRelease>(stream, cancellationToken: cancellationToken);
    }
}

public sealed class GitHubRelease
{
    public string? tag_name { get; set; }
    public string? name { get; set; }
    public GitHubAsset[]? assets { get; set; }
}

public sealed class GitHubAsset
{
    public string name { get; set; } = string.Empty;
    public string browser_download_url { get; set; } = string.Empty;
}
