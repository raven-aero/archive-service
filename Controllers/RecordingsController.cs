using ArchiveService.Interfaces;
using Microsoft.AspNetCore.Mvc;
using static ArchiveService.Constants.Constants;

namespace ArchiveService.Controllers;

[ApiController]
[Route(ArchiveApi.Route)]
public class RecordingsController : ControllerBase
{
    private readonly IRecordingScanner _recordingScanner;

    public RecordingsController(IRecordingScanner recordingScanner)
    {
        this._recordingScanner = recordingScanner;
    }

    // Wowza calls this when a recording file is finished
    [HttpPost(ArchiveApi.RecordingsWebhookEndpoint)]
    public async Task<IActionResult> RecordingFinished()
    {
        await this._recordingScanner.ScanAsync();
        return Ok();
    }
}
