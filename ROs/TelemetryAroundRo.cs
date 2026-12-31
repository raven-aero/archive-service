using ArchiveService.Models;

namespace ArchiveService.ROs;

public class TelemetryAroundRo
{
    public TelemetryPacket? Before { get; init; }
    public TelemetryPacket? After { get; init; }

    // the normal time between two packets of this drone, around this moment
    public double? UsualIntervalMs { get; init; }
}
