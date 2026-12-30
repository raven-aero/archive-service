namespace ArchiveService.Configuration;

public class RecordingsOptions
{
    public const string SectionName = "Recordings";

    public string Folder { get; set; } = string.Empty;

    // the recording stops when less than this is free
    public double MinFreeGb { get; set; }
}
