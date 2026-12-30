using MongoDB.Bson.Serialization.Attributes;

namespace ArchiveService.Models;

[BsonIgnoreExtraElements]
public class Recording
{
    [BsonElement("droneId")]
    public string DroneId { get; set; } = string.Empty;

    [BsonElement("fileName")]
    public string FileName { get; set; } = string.Empty;

    [BsonElement("startUtc")]
    public DateTime StartUtc { get; set; }

    [BsonElement("endUtc")]
    public DateTime EndUtc { get; set; }

    // false: the time Wowza wrote in the file, it can be a few seconds late
    [BsonElement("startIsExact")]
    public bool StartIsExact { get; set; }
}
