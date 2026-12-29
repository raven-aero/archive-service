using ArchiveService.Configuration;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using static ArchiveService.Constants.Constants;

namespace ArchiveService.Services;

public class ConnectionCheck
{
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
            MongoClient client = new MongoClient(this._mongo.ConnectionString);
            IMongoDatabase database = client.GetDatabase(this._mongo.Database);
            List<string> collections = await database.ListCollectionNames().ToListAsync();

            // MongoDB accepts any database name, so a missing collection means a wrong name
            if (!collections.Contains(Collections.TelemetryPackets))
            {
                this._logger.LogError(ConnectionMessages.CollectionMissing, this._mongo.Database, Collections.TelemetryPackets);
                return false;
            }

            this._logger.LogInformation(ConnectionMessages.Connected, this._mongo.Database);
            return true;
        }
        catch (Exception ex)
        {
            // only the error type is logged, the full message may show the connection string
            this._logger.LogError(ConnectionMessages.Failed, this._mongo.Database, ex.GetType().Name);
            return false;
        }
    }
}
