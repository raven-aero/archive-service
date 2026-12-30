namespace ArchiveService.DTOs;

// the Wowza answer, one item for every stream that is recorded now
public class StreamRecordersDto
{
    public List<StreamRecorderDto> StreamRecorder { get; init; } = new();
}

public class StreamRecorderDto
{
    public string RecorderName { get; init; } = string.Empty;
}
