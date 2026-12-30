using ArchiveService.Models;

namespace ArchiveService.Interfaces;

public interface IRecordingsDatabase
{
    Task<List<string>> GetFileNamesAsync();
    Task<bool> SaveAsync(Recording recording);
}
