using ArchiveService.Models;

namespace ArchiveService.Interfaces;

public interface IExactStartCalculator
{
    Task<DateTime?> CalculateAsync(Recording recording, string filePath);
}
