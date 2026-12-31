using ArchiveService.DTOs;
using ArchiveService.Interfaces;
using static ArchiveService.Constants.Constants;

namespace ArchiveService.Services;

public class UavManagerClient : IUavManagerClient
{
    private readonly HttpClient _httpClient;

    public UavManagerClient(HttpClient httpClient)
    {
        this._httpClient = httpClient;
    }

    public async Task<List<UavDeviceDto>> GetDevicesAsync(CancellationToken ct)
    {
        List<UavDeviceDto>? devices = await this._httpClient.GetFromJsonAsync<List<UavDeviceDto>>(UavManagerApi.Devices, ct);
        return devices ?? new List<UavDeviceDto>();
    }
}
