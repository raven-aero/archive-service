namespace ArchiveService.Models;

public class LivePicture
{
    public required string DroneId { get; init; }

    // the time Wowza wrote in the live stream for this picture
    public required DateTime Utc { get; init; }

    // identifies the picture, the same picture has the same hash in the MP4 file
    public required string Hash { get; init; }
}
