using System;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace SCLogMate.Core.Telemetry;

public sealed class SdkVersionStatusDto
{
    [JsonPropertyName("currentTag")] public string CurrentTag { get; set; } = SdkUpdateChecker.CurrentSdkTag;
    [JsonPropertyName("currentVersion")] public string CurrentVersion { get; set; } = SdkUpdateChecker.CurrentSdkVersion;
    [JsonPropertyName("latestTag")] public string? LatestTag { get; set; }
    [JsonPropertyName("updateAvailable")] public bool UpdateAvailable { get; set; }
    [JsonPropertyName("releaseUrl")] public string ReleaseUrl { get; set; } = SdkUpdateChecker.ReleasesPageUrl;
    [JsonPropertyName("docsUrl")] public string DocsUrl { get; set; } = SdkUpdateChecker.DocsUrl;
    [JsonPropertyName("checkedAtUtc")] public string? CheckedAtUtc { get; set; }
    [JsonPropertyName("error")] public string? Error { get; set; }
}

/// <summary>
/// Checks CIG's official GitHub repository (cig-oss/starcitizen-sdk) for newer Star Citizen SDK releases.
/// </summary>
public static class SdkUpdateChecker
{
    public const string CurrentSdkTag = "sc-5.0.4";
    public const string CurrentSdkVersion = "5.0.4";
    public const string DocsUrl = "https://developers.robertsspaceindustries.com/sc/sdk/5.0.0/telemetry/";
    public const string ReleasesPageUrl = "https://github.com/cig-oss/starcitizen-sdk/releases";
    private const string LatestReleaseApiUrl = "https://api.github.com/repos/cig-oss/starcitizen-sdk/releases/latest";

    private static readonly HttpClient Http = CreateHttpClient();
    private static readonly object CacheLock = new();
    private static SdkVersionStatusDto? _cached;
    private static DateTime _lastCheckUtc = DateTime.MinValue;

    private static HttpClient CreateHttpClient()
    {
        var c = new HttpClient { Timeout = TimeSpan.FromSeconds(8) };
        c.DefaultRequestHeaders.UserAgent.ParseAdd("SCLogMate/1.5 (+https://github.com/gOOvER/SCLogMate)");
        c.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
        return c;
    }

    public static async Task<SdkVersionStatusDto> CheckLatestAsync(bool forceRefresh = false, CancellationToken ct = default)
    {
        lock (CacheLock)
        {
            if (!forceRefresh && _cached != null && (DateTime.UtcNow - _lastCheckUtc).TotalMinutes < 30)
                return _cached;
        }

        var status = new SdkVersionStatusDto
        {
            CurrentTag = CurrentSdkTag,
            CurrentVersion = CurrentSdkVersion,
            ReleaseUrl = ReleasesPageUrl,
            DocsUrl = DocsUrl,
            CheckedAtUtc = DateTime.UtcNow.ToString("O")
        };

        try
        {
            using var resp = await Http.GetAsync(LatestReleaseApiUrl, ct).ConfigureAwait(false);
            if (!resp.IsSuccessStatusCode)
            {
                status.Error = $"GitHub API HTTP {(int)resp.StatusCode}";
                return CacheAndReturn(status);
            }

            var json = await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.TryGetProperty("tag_name", out var tagProp))
            {
                var latestTag = tagProp.GetString()?.Trim();
                status.LatestTag = latestTag;
                if (!string.IsNullOrWhiteSpace(latestTag))
                {
                    status.UpdateAvailable = !string.Equals(latestTag, CurrentSdkTag, StringComparison.OrdinalIgnoreCase);
                }
            }
            if (doc.RootElement.TryGetProperty("html_url", out var urlProp) && !string.IsNullOrWhiteSpace(urlProp.GetString()))
            {
                status.ReleaseUrl = urlProp.GetString()!;
            }
        }
        catch (Exception ex)
        {
            status.Error = ex.Message;
            Logger.Log($"[SDK-CHECK] Konnte neueste Star Citizen SDK Version nicht prüfen: {ex.Message}");
        }

        return CacheAndReturn(status);
    }

    private static SdkVersionStatusDto CacheAndReturn(SdkVersionStatusDto status)
    {
        lock (CacheLock)
        {
            _cached = status;
            _lastCheckUtc = DateTime.UtcNow;
        }
        return status;
    }
}
