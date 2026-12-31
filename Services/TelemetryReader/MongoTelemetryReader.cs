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
        List<TelemetryPacket> before = await this.FindBeforeAsync(droneId, utc, ct);
        List<TelemetryPacket> after = await this.FindAfterAsync(droneId, utc, ct);
        if (before.Count == 0 && after.Count == 0)
        {
            return null;
        }

        return new TelemetryAroundRo
        {
            Before = before.LastOrDefault(),
            After = after.FirstOrDefault(),
            UsualIntervalMs = MedianIntervalMs(before.Concat(after).ToList())
        };
    }

    // a packet exactly at this moment counts as before
    private async Task<List<TelemetryPacket>> FindBeforeAsync(string droneId, DateTime utc, CancellationToken ct)
    {
        DateTime earliest = utc.AddSeconds(-TelemetryAround.MaxDistanceSeconds);

        List<TelemetryPacket> packets = await this._telemetryCollection
            .Find(packet => packet.DroneId == droneId && packet.ArrivalUtc >= earliest && packet.ArrivalUtc <= utc)
            .SortByDescending(packet => packet.ArrivalUtc)
            .Limit(TelemetryAround.PacketsPerSide)
            .ToListAsync(ct);

        packets.Reverse();
        return packets;
    }

    private async Task<List<TelemetryPacket>> FindAfterAsync(string droneId, DateTime utc, CancellationToken ct)
    {
        DateTime latest = utc.AddSeconds(TelemetryAround.MaxDistanceSeconds);

        return await this._telemetryCollection
            .Find(packet => packet.DroneId == droneId && packet.ArrivalUtc > utc && packet.ArrivalUtc <= latest)
            .SortBy(packet => packet.ArrivalUtc)
            .Limit(TelemetryAround.PacketsPerSide)
            .ToListAsync(ct);
    }

    // null when there are too few packets to tell
    private static double? MedianIntervalMs(List<TelemetryPacket> packets)
    {
        List<double> intervals = new List<double>();
        for (int i = 1; i < packets.Count; i++)
        {
            intervals.Add((packets[i].ArrivalUtc - packets[i - 1].ArrivalUtc).TotalMilliseconds);
        }

        if (intervals.Count == 0)
        {
            return null;
        }

        intervals.Sort();
        return intervals[intervals.Count / 2];
    }
}
