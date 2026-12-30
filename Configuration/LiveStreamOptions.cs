namespace ArchiveService.Configuration;

public class LiveStreamOptions
{
    public const string SectionName = "LiveStream";

    // replaces the host of the live links, because localhost inside Docker is the container itself; empty keeps the link
    public string Host { get; set; } = string.Empty;
}
