namespace ArchiveService.Interfaces;

public interface IWowzaClient
{
    Task<List<string>> GetRecordersAsync();
    Task StopRecordingAsync(string recorderName);
}
