using ArchiveService.Models;

namespace ArchiveService.Interfaces;

public interface IRecordingsDatabase
{
    Task<List<string>> GetFileNamesAsync();
    Task<bool> SaveAsync(Recording recording);
    Task<bool> ExistsAsync(string fileName, CancellationToken ct);
    Task<List<Recording>> FindAsync(string droneId, DateTime from, DateTime to, CancellationToken ct);
}
