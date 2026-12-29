using ArchiveService.DTOs;
using ArchiveService.Interfaces;
using ArchiveService.Models;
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
}
