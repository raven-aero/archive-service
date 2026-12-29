namespace ArchiveService.Constants;

public static class Constants
{
    public static class SwaggerConfig
    {
        public const string Title = "Archive API";
        public const string Version = "v1";
        public const string Description = "Reads recorded telemetry from the archive";
        public const string Endpoint = "/swagger/v1/swagger.json";
        public const string RoutePrefix = "";
        public const string LocalUrl = "http://localhost:5200";
    }

    public static class Logging
    {
        public const string SwaggerUrl = "Swagger UI is running at: {0}";
        public const string ApplicationStarting = "Archive API is starting...";
        public const string ApplicationStopped = "Archive API stopped, MongoDB is not ready.";
    }

    public static class ExitCodes
    {
        public const int Success = 0;
        public const int StartupFailed = 1;
    }

    public static class ArchiveApi
    {
        public const string Route = "api/archive/v1";
        public const string TelemetryEndpoint = "telemetry";
        public const string TelemetryAroundEndpoint = "telemetry/around";
        public const string RecordingsWebhookEndpoint = "recordings/webhook";
    }

    public static class MongoConfig
    {
        // the MongoDB default is up to 16 MB in one batch, more than a full hour of telemetry
        public const int BatchSize = 1000;
    }

    public static class Collections
    {
        public const string TelemetryPackets = "telemetry_packets";
        public const string Recordings = "recordings";
    }

    public static class ConnectionMessages
    {
        public const string Connected = "MongoDB connected: database {Database}.";
        public const string Failed = "MongoDB connection failed, database {Database}: {Error}. Check the Mongo settings.";
        public const string CollectionMissing = "MongoDB database {Database} has no {Collection} collection. Check the name, or run create-indexes.js.";
    }

    public static class RecordingFiles
    {
        // Wowza file name: <droneId>_<channelId>.stream.stream_<time>_<part>.mp4
        public const string SearchPattern = "*_*.mp4";
        public const char DroneIdSeparator = '_';
    }

    public static class Ffprobe
    {
        public const string Command = "ffprobe";
        public static readonly string[] Arguments =
            ["-v", "quiet", "-of", "json", "-show_entries", "format=duration:format_tags=creation_time"];

        // field names in the ffprobe answer
        public const string FormatField = "format";
        public const string TagsField = "tags";
        public const string CreationTimeField = "creation_time";
        public const string DurationField = "duration";
    }

    public static class RecordingScannerMessages
    {
        public const string FolderMissing = "Recordings folder '{Folder}' was not found, no recordings are registered.";
        public const string Registered = "Recording registered: {FileName}";
        public const string RegisterFailed = "Recording {FilePath} could not be registered.";
    }

    public static class TelemetryAround
    {
        // the slowest drone sends one packet per second, so one lost packet is still fine
        public const int MaxDistanceSeconds = 2;
        public const string NotFound = "No telemetry for drone {0} within {1} seconds of {2:O}.";
    }

    public static class ValidationLimits
    {
        public const int MaxRangeMinutes = 60;
    }

    public static class ValidationMessages
    {
        public const string TimeZoneMissing = "From and To must include a time zone, for example 2026-12-29T10:00:00Z.";
        public const string UtcTimeZoneMissing = "Utc must include a time zone, for example 2026-12-29T10:00:00Z.";
        public const string RangeReversed = "From must be earlier than To.";
        public const string RangeTooLong = "The range is too long, the maximum is {0} minutes. Ask for several ranges one after the other.";
    }
}
