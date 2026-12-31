using ArchiveService.Configuration;
using ArchiveService.Interfaces;
using ArchiveService.Models;
using Microsoft.Extensions.Options;
using static ArchiveService.Constants.Constants;

namespace ArchiveService.Services;

public class HlsLiveStreamReader : ILiveStreamReader
{
    // both the HLS lists and the ffmpeg output mark comments with it
    private const char CommentPrefix = '#';

    private readonly HttpClient _httpClient;
    private readonly LiveStreamOptions _options;

    public HlsLiveStreamReader(HttpClient httpClient, IOptions<LiveStreamOptions> options)
    {
        this._httpClient = httpClient;
        this._options = options.Value;
    }

    // Wowza writes a time for every live segment, and it belongs to the first picture of the segment
    public async Task<LivePicture> ReadNewestPictureAsync(string droneId, string playbackUrl, CancellationToken ct)
    {
        Uri playlistUrl = this.BuildPlaylistUrl(playbackUrl);
        string[] playlist = await this.ReadLinesAsync(playlistUrl, ct);
        Uri segmentListUrl = new Uri(playlistUrl, playlist.Last(line => !IsComment(line)));
        string[] segmentList = await this.ReadLinesAsync(segmentListUrl, ct);

        string timeLine = segmentList.Last(line => line.StartsWith(Hls.TimeTag));
        Uri segmentUrl = new Uri(segmentListUrl, segmentList.Last(line => !IsComment(line)));

        return new LivePicture
        {
            DroneId = droneId,
            Utc = DateTimeOffset.Parse(timeLine.Substring(Hls.TimeTag.Length)).UtcDateTime,
            Hash = await HashFirstPictureAsync(segmentUrl)
        };
    }

    private Uri BuildPlaylistUrl(string playbackUrl)
    {
        UriBuilder url = new UriBuilder(playbackUrl);
        if (!string.IsNullOrEmpty(this._options.Host))
        {
            url.Host = this._options.Host;
        }
        return url.Uri;
    }

    private async Task<string[]> ReadLinesAsync(Uri url, CancellationToken ct)
    {
        string text = await this._httpClient.GetStringAsync(url, ct);
        return text.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }

    private static bool IsComment(string line)
    {
        return line.StartsWith(CommentPrefix);
    }

    // ffmpeg prints one line for a picture, and the hash is one of the values in it
    private static async Task<string> HashFirstPictureAsync(Uri segmentUrl)
    {
        string output = await CommandRunner.RunAsync(
            Ffmpeg.Command, [.. Ffmpeg.NetworkArguments, Ffmpeg.InputArgument, segmentUrl.ToString(), .. Ffmpeg.OnePictureArguments, .. Ffmpeg.HashArguments]);

        string pictureLine = output.Split('\n').Last(line => !IsComment(line) && line.Contains(Ffmpeg.ValueSeparator));
        return pictureLine.Split(Ffmpeg.ValueSeparator)[Ffmpeg.HashColumn].Trim();
    }
}
