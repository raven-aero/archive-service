using ArchiveService.DTOs;

namespace ArchiveService.Interfaces;

public interface IUavManagerClient
{
    Task<List<UavDeviceDto>> GetDevicesAsync(CancellationToken ct);
}
