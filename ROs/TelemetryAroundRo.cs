using ArchiveService.Models;

namespace ArchiveService.ROs;

public class TelemetryAroundRo
{
    public TelemetryPacket? Before { get; init; }
    public TelemetryPacket? After { get; init; }
}
