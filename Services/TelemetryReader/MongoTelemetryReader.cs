using ArchiveService.Configuration;
using ArchiveService.Interfaces;
using ArchiveService.Models;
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
}
