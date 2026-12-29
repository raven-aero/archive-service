using ArchiveService.Configuration;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using static ArchiveService.Constants.Constants;

namespace ArchiveService.Services;

public class ConnectionCheck
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(ConnectionCheckConfig.TimeoutSeconds);

    private readonly MongoOptions _mongo;
    private readonly ILogger<ConnectionCheck> _logger;

    public ConnectionCheck(IOptions<MongoOptions> mongo, ILogger<ConnectionCheck> logger)
    {
        this._mongo = mongo.Value;
        this._logger = logger;
    }

    public async Task<bool> RunAsync()
    {
        try
        {
            var settings = MongoClientSettings.FromConnectionString(this._mongo.ConnectionString);
            settings.ServerSelectionTimeout = Timeout;
            using var client = new MongoClient(settings);

            // MongoDB accepts any database name, so a missing collection means a wrong name
            var collections = await client.GetDatabase(this._mongo.Database).ListCollectionNames().ToListAsync();
            if (!collections.Contains(Collections.TelemetryPackets))
            {
                this._logger.LogError(ConnectionMessages.MongoCollectionMissing, this._mongo.Database, Collections.TelemetryPackets);
                return false;
            }

            this._logger.LogInformation(ConnectionMessages.MongoConnected, this._mongo.Database);
            return true;
        }
        catch (Exception e) when (e is MongoException or TimeoutException)
        {
            // only the error type is logged, the full message may show the connection string
            this._logger.LogError(ConnectionMessages.MongoFailed, this._mongo.Database, e.GetType().Name);
            return false;
        }
    }
}
