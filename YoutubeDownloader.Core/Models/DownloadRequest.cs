namespace YoutubeDownloader.Core.Models;

public sealed record DownloadRequest(string VideoUrl, string? OutputDirectory, bool AudioOnly = false, bool ForceOverwrites = true, bool HighCompatibilityMode = true);
