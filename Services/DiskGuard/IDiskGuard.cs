using ArchiveService.ROs;

namespace ArchiveService.Interfaces;

public interface IDiskGuard
{
    DiskStatusRo? GetStatus();
    Task CheckAsync();
}
