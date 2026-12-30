using ArchiveService.Models;
using ArchiveService.ROs;

namespace ArchiveService.Interfaces;

public interface ITelemetryReader
{
    IAsyncEnumerable<TelemetryPacket> GetPackets(string droneId, DateTime from, DateTime to);
    Task<TelemetryAroundRo?> FindAroundAsync(string droneId, DateTime utc, CancellationToken ct);
}
