using ArchiveService.Models;

namespace ArchiveService.Interfaces;

public interface IRecordingFileReader
{
    Task<Recording> ReadAsync(string filePath);
}
