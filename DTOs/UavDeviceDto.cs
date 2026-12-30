namespace ArchiveService.DTOs;

public class UavDeviceDto
{
    public string Id { get; set; } = string.Empty;
    public List<UavChannelDto> Channels { get; set; } = new();
}

public class UavChannelDto
{
    public string Type { get; set; } = string.Empty;
    public string? PlaybackUrl { get; set; }
}
