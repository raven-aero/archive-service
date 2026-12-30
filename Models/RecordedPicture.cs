namespace ArchiveService.Models;

public class RecordedPicture
{
    // seconds from the beginning of the file
    public required double Second { get; init; }
    public required string Hash { get; init; }
}
