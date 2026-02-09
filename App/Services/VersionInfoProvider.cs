using App.Dtos;
using Microsoft.Extensions.Caching.Memory;

namespace App.Services;

public class VersionInfoProvider(
    IWebHostEnvironment environment,
    IMemoryCache cache
    ) : IVersionInfoProvider
{
    private const string VersionFile = "/app/release.txt";
    private const string UnknownValue = "unknown";

    public async Task<VersionInfoDtoOut> GetVersionInfo()
    {
        var versionInfo = await cache.GetOrCreateAsync(VersionFile, _ => ParseVersionFile()) ??
            new VersionInfoDtoOut // because of nullable
            {
                EnvironmentName = environment.EnvironmentName,
                Commit = UnknownValue,
                Tag = UnknownValue,
                Timestamp = DateTime.MinValue,
            };

        return versionInfo;
    }

    private static async Task<(string, string, DateTime)> GetCommitAndTagFromFile()
    {
        if (!File.Exists(VersionFile))
        {
            return (UnknownValue, UnknownValue, DateTime.MinValue);
        }

        var text = await File.ReadAllTextAsync(VersionFile);
        var parts = text.Split(',');

        var (commit, tag, timestamp) = parts switch
        {
            [var c, var t, var ts] => (c, t, ts),
            [var c, var t] => (c, t, UnknownValue),
            [var c] => (c, UnknownValue, UnknownValue),
            _ => (UnknownValue, UnknownValue, UnknownValue)
        };

        // trim and remove trailing new lines from commit, tag and timestamp
        commit = commit.Trim().TrimEnd(Environment.NewLine.ToCharArray());
        tag = tag.Trim().TrimEnd(Environment.NewLine.ToCharArray());
        timestamp = timestamp.Trim().TrimEnd(Environment.NewLine.ToCharArray());
        if (!DateTime.TryParse(timestamp, out var parsedTimestamp))
        {
            parsedTimestamp = DateTime.MinValue;
        }

        return (commit, tag, parsedTimestamp);
    }

    private async Task<VersionInfoDtoOut> ParseVersionFile()
    {
        var (commit, tag, timestamp) = await GetCommitAndTagFromFile();

        return new VersionInfoDtoOut
        {
            EnvironmentName = environment.EnvironmentName,
            Commit = commit,
            Tag = tag,
            Timestamp = timestamp,
        };
    }
}
