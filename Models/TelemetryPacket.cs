using System.Text.Json.Serialization;
using MongoDB.Bson.Serialization.Attributes;

namespace ArchiveService.Models;

[BsonIgnoreExtraElements]
public class TelemetryPacket
{
    [BsonElement("droneId")]
    public string DroneId { get; set; } = string.Empty;

    [BsonElement("arrivalUtc")]
    public DateTime ArrivalUtc { get; set; }

    [BsonElement("klvUtc")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTime? KlvUtc { get; set; }

    [BsonElement("telemetry")]
    public Dictionary<string, double> Telemetry { get; set; } = new();
}
