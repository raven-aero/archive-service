using ArchiveService.Models;

namespace ArchiveService.Interfaces;

public interface ILiveStreamReader
{
    Task<LivePicture> ReadNewestPictureAsync(string droneId, string playbackUrl, CancellationToken ct);
}
