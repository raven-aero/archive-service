using ArchiveService.Configuration;
using ArchiveService.Interfaces;
using ArchiveService.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using static ArchiveService.Constants.Constants;

namespace ArchiveService.Services;

public class MongoRecordingsDatabase : IRecordingsDatabase
{
    private readonly IMongoCollection<Recording> _recordingsCollection;

    public MongoRecordingsDatabase(IOptions<MongoOptions> options)
    {
        MongoClient client = new MongoClient(options.Value.ConnectionString);
        IMongoDatabase database = client.GetDatabase(options.Value.Database);
        this._recordingsCollection = database.GetCollection<Recording>(Collections.Recordings);
    }

    public async Task<List<string>> GetFileNamesAsync()
    {
        return await this._recordingsCollection
            .Find(recording => true)
            .Project(recording => recording.FileName)
            .ToListAsync();
    }

    // returns false when the file is already registered
    public async Task<bool> SaveAsync(Recording recording)
    {
        try
        {
            await this._recordingsCollection.InsertOneAsync(recording);
            return true;
        }
        catch (MongoWriteException ex) when (ex.WriteError?.Category == ServerErrorCategory.DuplicateKey)
        {
            return false;
        }
    }
}
