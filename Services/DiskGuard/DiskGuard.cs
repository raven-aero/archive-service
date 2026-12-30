using ArchiveService.Configuration;
using ArchiveService.Interfaces;
using ArchiveService.ROs;
using Microsoft.Extensions.Options;
using static ArchiveService.Constants.Constants;

namespace ArchiveService.Services;

// stops the recording before the disk is full, and never deletes anything
public class DiskGuard : IDiskGuard
{
    private readonly IWowzaClient _wowzaClient;
    private readonly ILogger<DiskGuard> _logger;
    private readonly RecordingsOptions _options;

    public DiskGuard(IWowzaClient wowzaClient, IOptions<RecordingsOptions> options, ILogger<DiskGuard> logger)
    {
        this._wowzaClient = wowzaClient;
        this._options = options.Value;
        this._logger = logger;
    }

    // returns null when the recordings folder does not exist
    public DiskStatusRo? GetStatus()
    {
        if (!Directory.Exists(this._options.Folder))
        {
            return null;
        }

        DriveInfo drive = new DriveInfo(Path.GetFullPath(this._options.Folder));
        double freeGb = drive.AvailableFreeSpace / DiskSpace.BytesInGb;
        return new DiskStatusRo
        {
            FreeGb = Math.Round(freeGb, 1),
            MinFreeGb = this._options.MinFreeGb,
            IsDiskLow = freeGb < this._options.MinFreeGb
        };
    }

    public async Task CheckAsync()
    {
        DiskStatusRo? status = this.GetStatus();
        if (status == null)
        {
            return;
        }

        if (status.IsDiskLow)
        {
            this._logger.LogCritical(DiskGuardMessages.DiskLow, status.FreeGb, status.MinFreeGb);
        }

        try
        {
            // asked every time, so a wrong password is found before the disk is low
            List<string> recorders = await this._wowzaClient.GetRecordersAsync();
            if (status.IsDiskLow)
            {
                await this.StopAllAsync(recorders);
            }
        }
        catch (Exception ex)
        {
            this._logger.LogError(DiskGuardMessages.WowzaFailed, ex.Message);
        }
    }

    private async Task StopAllAsync(List<string> recorders)
    {
        foreach (string recorder in recorders)
        {
            try
            {
                await this._wowzaClient.StopRecordingAsync(recorder);
                this._logger.LogWarning(DiskGuardMessages.Stopped, recorder);
            }
            catch (Exception ex)
            {
                // one failure must not stop the others, the next webhook tries again
                this._logger.LogError(DiskGuardMessages.StopFailed, recorder, ex.Message);
            }
        }
    }
}
