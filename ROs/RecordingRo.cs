namespace ArchiveService.ROs;

public class RecordingRo
{
    public required DateTime StartUtc { get; init; }
    public required DateTime EndUtc { get; init; }
    public required bool StartIsExact { get; init; }
    public required string VideoUrl { get; init; }
}
