using ArchiveService.Configuration;
using ArchiveService.DTOs;
using ArchiveService.Interfaces;
using ArchiveService.Models;
using ArchiveService.ROs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using static ArchiveService.Constants.Constants;

namespace ArchiveService.Controllers;

[ApiController]
[Route(ArchiveApi.Route)]
public class RecordingsController : ControllerBase
{
    private readonly IRecordingScanner _recordingScanner;
    private readonly IRecordingsDatabase _recordingsDatabase;
    private readonly IDiskGuard _diskGuard;
    private readonly string _folder;

    public RecordingsController(
        IRecordingScanner recordingScanner,
        IRecordingsDatabase recordingsDatabase,
        IDiskGuard diskGuard,
        IOptions<RecordingsOptions> options)
    {
        this._diskGuard = diskGuard;
        this._folder = options.Value.Folder;
        this._recordingScanner = recordingScanner;
        this._recordingsDatabase = recordingsDatabase;
    }

    [HttpGet(ArchiveApi.RecordingsEndpoint)]
    public async Task<IActionResult> GetRecordings([FromQuery] RecordingsRequestDto request, CancellationToken ct)
    {
        List<Recording> recordings = await this._recordingsDatabase.FindAsync(request.DroneId, request.From, request.To, ct);
        return Ok(recordings.Select(recording => new RecordingRo
        {
            StartUtc = recording.StartUtc,
            EndUtc = recording.EndUtc,
            StartIsExact = recording.StartIsExact,
            VideoUrl = string.Format(ArchiveApi.RecordingVideoUrl, recording.FileName)
        }));
    }

    [HttpGet(ArchiveApi.RecordingVideoEndpoint)]
    public async Task<IActionResult> GetVideo(string fileName, CancellationToken ct)
    {
        // the name comes from outside, so only a registered file is opened
        bool isRegistered = await this._recordingsDatabase.ExistsAsync(fileName, ct);
        string filePath = Path.GetFullPath(Path.Combine(this._folder, fileName));
        if (!isRegistered || !System.IO.File.Exists(filePath))
        {
            return NotFound(new { message = string.Format(RecordingFiles.NotFound, fileName) });
        }

        // the player can ask for one part of the file and jump to any minute
        return PhysicalFile(filePath, RecordingFiles.ContentType, enableRangeProcessing: true);
    }

    [HttpGet(ArchiveApi.RecordingsStatusEndpoint)]
    public IActionResult GetStatus()
    {
        DiskStatusRo? status = this._diskGuard.GetStatus();
        return status == null ? NotFound(new { message = RecordingScannerMessages.NoFolder }) : Ok(status);
    }

    // Wowza calls this when a recording file is finished
    [HttpPost(ArchiveApi.RecordingsWebhookEndpoint)]
    public async Task<IActionResult> RecordingFinished()
    {
        // first the disk, because a full disk can also break MongoDB and then the scan fails
        await this._diskGuard.CheckAsync();
        await this._recordingScanner.ScanAsync();
        return Ok();
    }
}
