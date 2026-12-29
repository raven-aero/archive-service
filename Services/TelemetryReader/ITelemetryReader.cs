using ArchiveService.Models;

namespace ArchiveService.Interfaces;

public interface ITelemetryReader
{
    IAsyncEnumerable<TelemetryPacket> GetPackets(string droneId, DateTime from, DateTime to);
}
