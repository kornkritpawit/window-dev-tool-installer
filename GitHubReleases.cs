using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace DevToolInstaller;

/// <summary>
/// Looks up installer downloads on GitHub Releases at run time, so installers
/// don't need a pinned version number that goes stale.
/// </summary>
public static class GitHubReleases
{
    private static readonly HttpClient _httpClient = CreateClient();

    /// <summary>
    /// Returns the download URL of the newest stable release asset whose file name
    /// matches <paramref name="assetNamePattern"/>, or null if there is none.
    /// </summary>
    public static async Task<string?> FindAssetUrlAsync(string repository, string assetNamePattern, CancellationToken cancellationToken = default)
    {
        var json = await _httpClient.GetStringAsync(
            $"https://api.github.com/repos/{repository}/releases?per_page=30", cancellationToken);

        if (JsonNode.Parse(json) is not JsonArray releases)
        {
            return null;
        }

        foreach (var release in releases)
        {
            if (release?["prerelease"]?.GetValue<bool>() == true || release?["assets"] is not JsonArray assets)
            {
                continue;
            }

            foreach (var asset in assets)
            {
                var name = asset?["name"]?.GetValue<string>();
                if (name != null && Regex.IsMatch(name, assetNamePattern))
                {
                    return asset!["browser_download_url"]?.GetValue<string>();
                }
            }
        }

        return null;
    }

    private static HttpClient CreateClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
        // GitHub's API rejects requests without a User-Agent
        client.DefaultRequestHeaders.UserAgent.ParseAdd("installer/1.0");
        return client;
    }
}
