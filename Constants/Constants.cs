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
        public const string RecordingsEndpoint = "recordings";
        public const string RecordingsStatusEndpoint = "recordings/status";
        public const string RecordingsWebhookEndpoint = "recordings/webhook";
        public const string RecordingVideoEndpoint = "recordings/{fileName}/video";
        public const string RecordingVideoUrl = "/api/archive/v1/recordings/{0}/video";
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
        public const string ContentType = "video/mp4";
        public const string NotFound = "Recording {0} was not found.";

        // Wowza keeps <file name>.tmp next to the file until the recording ends
        public const string UnfinishedSuffix = ".tmp";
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

    public static class Ffmpeg
    {
        public const string Command = "ffmpeg";
        public const string InputArgument = "-i";
        public static readonly string[] OnlyErrorsArguments = ["-v", "error"];

        // stop after 5 seconds without an answer, the value is in microseconds
        public static readonly string[] NetworkArguments = ["-v", "error", "-rw_timeout", "5000000"];
        public static readonly string[] OnePictureArguments = ["-frames:v", "1"];

        // hash only the picture itself, without the wrapping that is different in HLS and in MP4
        public static readonly string[] HashArguments =
            ["-map", "0:v:0", "-c", "copy", "-bsf:v", "h264_mp4toannexb,filter_units=pass_types=1-5", "-f", "framemd5", "-"];

        public const char ValueSeparator = ',';
        public const int TimeColumn = 2;
        public const int HashColumn = 5;

        // the output starts with comments, and one of them has the length of a time unit: "#tb 0: 1/90000"
        public const char CommentPrefix = '#';
        public const string TimeUnitPrefix = "#tb 0: 1/";
    }

    public static class Hls
    {
        public const string TimeTag = "#EXT-X-PROGRAM-DATE-TIME:";
    }

    public static class UavManagerApi
    {
        // appsettings.json key
        public const string BaseUrlKey = "UavManager:BaseUrl";
        public const string Devices = "devices";
        public const string VideoChannelType = "MULTIMEDIA";
    }

    public static class LivePictures
    {
        public const int IntervalSeconds = 20;
        public const int KeepMinutes = 60;
    }

    public static class ExactStart
    {
        public const int MinPictures = 3;

        // after a reconnect the first picture can come 15 seconds after the Wowza time
        public const int MaxDistanceSeconds = 30;
    }

    public static class LivePictureMessages
    {
        public const string Saved = "Live picture saved: drone {DroneId} at {Utc:O}";
        public const string SampleFailed = "No live picture for drone {DroneId}: {Error}";
        public const string DevicesFailed = "Could not get the drones from uav-manager: {Error}";
    }

    public static class WowzaApi
    {
        public const string Recorders =
            "v2/servers/_defaultServer_/vhosts/_defaultVHost_/applications/live/instances/_definst_/streamrecorders";
        public const string StopRecording = Recorders + "/{0}/actions/stopRecording";

        // without it Wowza answers in XML
        public const string JsonContentType = "application/json";
        public const int TimeoutSeconds = 10;
    }

    public static class DiskSpace
    {
        public const double BytesInGb = 1024 * 1024 * 1024;
    }

    public static class DiskGuardMessages
    {
        public const string DiskLow = "DISK ALMOST FULL: {FreeGb} GB left, the limit is {MinFreeGb} GB. Stopping the recording. Free some space and start it again.";
        public const string Stopped = "Recording stopped: {Recorder}";
        public const string StopFailed = "Recording {Recorder} could not be stopped: {Error}";
        public const string WowzaFailed = "The request to Wowza failed, so it cannot stop the recording when the disk is low. Check the Wowza settings. {Error}";
    }

    public static class RecordingScannerMessages
    {
        public const string FolderMissing = "Recordings folder '{Folder}' was not found, no recordings are registered.";
        public const string NoFolder = "The recordings folder was not found.";
        public const string Registered = "Recording registered: {FileName}, start {StartUtc:O}, exact: {StartIsExact}";
        public const string ExactStartFailed = "No exact start for {FilePath}, the Wowza time is used.";
        public const string RegisterFailed = "Recording {FilePath} could not be registered.";
    }

    public static class TelemetryAround
    {
        // enough for 5 packets on each side, also for a drone that sends one packet per second
        public const int MaxDistanceSeconds = 10;
        public const int PacketsPerSide = 5;
        public const string NotFound = "No telemetry for drone {0} within {1} seconds of {2:O}.";
    }

    public static class ValidationLimits
    {
        public const int MaxRangeMinutes = 60;
        public const int MaxRecordingsRangeDays = 31;
    }

    public static class ValidationMessages
    {
        public const string TimeZoneMissing = "From and To must include a time zone, for example 2026-12-29T10:00:00Z.";
        public const string UtcTimeZoneMissing = "Utc must include a time zone, for example 2026-12-29T10:00:00Z.";
        public const string RangeReversed = "From must be earlier than To.";
        public const string RangeTooLong = "The range is too long, the maximum is {0} minutes. Ask for several ranges one after the other.";
        public const string RecordingsRangeTooLong = "The range is too long, the maximum is {0} days.";
    }
}
