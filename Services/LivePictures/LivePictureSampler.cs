using ArchiveService.DTOs;
using ArchiveService.Interfaces;
using ArchiveService.Models;
using static ArchiveService.Constants.Constants;

namespace ArchiveService.Services;

public class LivePictureSampler : BackgroundService
{
    private readonly IUavManagerClient _uavManagerClient;
    private readonly ILiveStreamReader _liveStreamReader;
    private readonly ILivePictureStore _livePictureStore;
    private readonly ILogger<LivePictureSampler> _logger;

    public LivePictureSampler(
        IUavManagerClient uavManagerClient,
        ILiveStreamReader liveStreamReader,
        ILivePictureStore livePictureStore,
        ILogger<LivePictureSampler> logger)
    {
        this._uavManagerClient = uavManagerClient;
        this._liveStreamReader = liveStreamReader;
        this._livePictureStore = livePictureStore;
        this._logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        using PeriodicTimer timer = new PeriodicTimer(TimeSpan.FromSeconds(LivePictures.IntervalSeconds));
        do
        {
            await this.SampleAllDronesAsync(ct);
        }
        while (await timer.WaitForNextTickAsync(ct));
    }

    private async Task SampleAllDronesAsync(CancellationToken ct)
    {
        try
        {
            foreach (UavDeviceDto device in await this._uavManagerClient.GetDevicesAsync(ct))
            {
                UavChannelDto? video = device.Channels.Find(channel => channel.Type == UavManagerApi.VideoChannelType);
                if (video?.PlaybackUrl != null)
                {
                    await this.SampleDroneAsync(device.Id, video.PlaybackUrl, ct);
                }
            }
        }
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            this._logger.LogWarning(LivePictureMessages.DevicesFailed, ex.Message);
        }
    }

    private async Task SampleDroneAsync(string droneId, string playbackUrl, CancellationToken ct)
    {
        try
        {
            LivePicture picture = await this._liveStreamReader.ReadNewestPictureAsync(droneId, playbackUrl, ct);
            this._livePictureStore.Add(picture);
            this._logger.LogInformation(LivePictureMessages.Saved, droneId, picture.Utc);
        }
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            // one drone without a live stream must not stop the others
            this._logger.LogWarning(LivePictureMessages.SampleFailed, droneId, ex.Message);
        }
    }
}
