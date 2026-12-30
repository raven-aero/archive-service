using ArchiveService.DTOs;
using ArchiveService.Interfaces;
using static ArchiveService.Constants.Constants;

namespace ArchiveService.Services;

public class WowzaClient : IWowzaClient
{
    private readonly HttpClient _httpClient;

    public WowzaClient(HttpClient httpClient)
    {
        this._httpClient = httpClient;
    }

    public async Task<List<string>> GetRecordersAsync()
    {
        StreamRecordersDto? answer = await this._httpClient.GetFromJsonAsync<StreamRecordersDto>(WowzaApi.Recorders);
        return answer!.StreamRecorder.Select(recorder => recorder.RecorderName).ToList();
    }

    // Wowza also closes the file, so it can be played
    public async Task StopRecordingAsync(string recorderName)
    {
        HttpResponseMessage response = await this._httpClient.PutAsync(string.Format(WowzaApi.StopRecording, recorderName), null);
        response.EnsureSuccessStatusCode();
    }
}
