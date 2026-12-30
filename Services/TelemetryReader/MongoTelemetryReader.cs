using ArchiveService.Configuration;
using ArchiveService.Interfaces;
using ArchiveService.Models;
using ArchiveService.ROs;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using static ArchiveService.Constants.Constants;

namespace ArchiveService.Services;

public class MongoTelemetryReader : ITelemetryReader
{
    private readonly IMongoCollection<TelemetryPacket> _telemetryCollection;

    public MongoTelemetryReader(IOptions<MongoOptions> options)
    {
        MongoClient client = new MongoClient(options.Value.ConnectionString);
        IMongoDatabase database = client.GetDatabase(options.Value.Database);
        this._telemetryCollection = database.GetCollection<TelemetryPacket>(Collections.TelemetryPackets);
    }

    // MongoDB does the search, and the packets arrive in small batches
    public IAsyncEnumerable<TelemetryPacket> GetPackets(string droneId, DateTime from, DateTime to)
    {
        FindOptions options = new FindOptions { BatchSize = MongoConfig.BatchSize };

        return this._telemetryCollection
            .Find(packet => packet.DroneId == droneId && packet.ArrivalUtc >= from && packet.ArrivalUtc < to, options)
            .SortBy(packet => packet.ArrivalUtc)
            .ToAsyncEnumerable();
    }

    public async Task<TelemetryAroundRo?> FindAroundAsync(string droneId, DateTime utc, CancellationToken ct)
    {
        TelemetryPacket? before = await this.FindLastBeforeAsync(droneId, utc, ct);
        TelemetryPacket? after = await this.FindFirstAfterAsync(droneId, utc, ct);
        if (before == null && after == null)
        {
            return null;
        }

        return new TelemetryAroundRo { Before = before, After = after };
    }

    // a packet exactly at this moment counts as before
    private async Task<TelemetryPacket?> FindLastBeforeAsync(string droneId, DateTime utc, CancellationToken ct)
    {
        DateTime earliest = utc.AddSeconds(-TelemetryAround.MaxDistanceSeconds);

        return await this._telemetryCollection
            .Find(packet => packet.DroneId == droneId && packet.ArrivalUtc >= earliest && packet.ArrivalUtc <= utc)
            .SortByDescending(packet => packet.ArrivalUtc)
            .FirstOrDefaultAsync(ct);
    }

    private async Task<TelemetryPacket?> FindFirstAfterAsync(string droneId, DateTime utc, CancellationToken ct)
    {
        DateTime latest = utc.AddSeconds(TelemetryAround.MaxDistanceSeconds);

        return await this._telemetryCollection
            .Find(packet => packet.DroneId == droneId && packet.ArrivalUtc > utc && packet.ArrivalUtc <= latest)
            .SortBy(packet => packet.ArrivalUtc)
            .FirstOrDefaultAsync(ct);
    }
}
