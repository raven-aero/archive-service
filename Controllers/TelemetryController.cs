using ArchiveService.DTOs;
using ArchiveService.Interfaces;
using ArchiveService.Models;
using ArchiveService.ROs;
using Microsoft.AspNetCore.Mvc;
using static ArchiveService.Constants.Constants;

namespace ArchiveService.Controllers;

[ApiController]
[Route(ArchiveApi.Route)]
public class TelemetryController : ControllerBase
{
    private readonly ITelemetryReader _telemetryReader;

    public TelemetryController(ITelemetryReader telemetryReader)
    {
        this._telemetryReader = telemetryReader;
    }

    [HttpGet(ArchiveApi.TelemetryEndpoint)]
    public IActionResult GetTelemetry([FromQuery] TelemetryRequestDto request)
    {
        IAsyncEnumerable<TelemetryPacket> packets = this._telemetryReader.GetPackets(request.DroneId, request.From, request.To);
        return Ok(packets);
    }

    [HttpGet(ArchiveApi.TelemetryAroundEndpoint)]
    public async Task<IActionResult> GetTelemetryAround([FromQuery] TelemetryAroundRequestDto request, CancellationToken ct)
    {
        TelemetryAroundRo? around = await this._telemetryReader.FindAroundAsync(request.DroneId, request.Utc, ct);
        if (around == null)
        {
            return NotFound(new { message = string.Format(TelemetryAround.NotFound, request.DroneId, TelemetryAround.MaxDistanceSeconds, request.Utc) });
        }

        return Ok(around);
    }
}
