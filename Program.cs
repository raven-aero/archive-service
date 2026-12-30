using System.Net;
using ArchiveService.Configuration;
using ArchiveService.Interfaces;
using ArchiveService.Services;
using Microsoft.Extensions.Options;
using static ArchiveService.Constants.Constants;
using static ArchiveService.Constants.Constants.Logging;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.Configure<MongoOptions>(builder.Configuration.GetSection(MongoOptions.SectionName));
builder.Services.Configure<RecordingsOptions>(builder.Configuration.GetSection(RecordingsOptions.SectionName));
builder.Services.Configure<WowzaOptions>(builder.Configuration.GetSection(WowzaOptions.SectionName));
builder.Services.Configure<LiveStreamOptions>(builder.Configuration.GetSection(LiveStreamOptions.SectionName));
builder.Services.AddSingleton<ConnectionCheck>();
builder.Services.AddSingleton<ITelemetryReader, MongoTelemetryReader>();
builder.Services.AddSingleton<IRecordingFileReader, RecordingFileReader>();
builder.Services.AddSingleton<IRecordingsDatabase, MongoRecordingsDatabase>();
builder.Services.AddSingleton<IRecordingScanner, RecordingScanner>();
builder.Services.AddSingleton<ILivePictureStore, LivePictureStore>();
builder.Services.AddSingleton<IExactStartCalculator, ExactStartCalculator>();
builder.Services.AddHttpClient<ILiveStreamReader, HlsLiveStreamReader>();
builder.Services.AddHttpClient<IUavManagerClient, UavManagerClient>(client =>
    client.BaseAddress = new Uri(builder.Configuration[UavManagerApi.BaseUrlKey]!));
builder.Services.AddSingleton<IDiskGuard, DiskGuard>();
builder.Services.AddHttpClient<IWowzaClient, WowzaClient>((services, client) =>
{
    client.BaseAddress = new Uri(services.GetRequiredService<IOptions<WowzaOptions>>().Value.BaseUrl);
    client.DefaultRequestHeaders.Accept.ParseAdd(WowzaApi.JsonContentType);
    client.Timeout = TimeSpan.FromSeconds(WowzaApi.TimeoutSeconds);
}).ConfigurePrimaryHttpMessageHandler(services =>
{
    WowzaOptions wowza = services.GetRequiredService<IOptions<WowzaOptions>>().Value;
    return new HttpClientHandler { Credentials = new NetworkCredential(wowza.Username, wowza.Password) };
});
builder.Services.AddHostedService<LivePictureSampler>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc(SwaggerConfig.Version, new()
    {
        Title = SwaggerConfig.Title,
        Version = SwaggerConfig.Version,
        Description = SwaggerConfig.Description
    });
});

var app = builder.Build();
var logger = app.Services.GetRequiredService<ILogger<Program>>();

logger.LogInformation(ApplicationStarting);

// Do not start without the archive database
var connectionCheck = app.Services.GetRequiredService<ConnectionCheck>();
if (!await connectionCheck.RunAsync())
{
    logger.LogError(ApplicationStopped);
    return ExitCodes.StartupFailed;
}

// Configure HTTP pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(SwaggerConfig.Endpoint, $"{SwaggerConfig.Title} {SwaggerConfig.Version}");
        options.RoutePrefix = SwaggerConfig.RoutePrefix;
    });

    logger.LogInformation(SwaggerUrl, SwaggerConfig.LocalUrl);
}

app.MapControllers();

// The disk may have filled up while the service was down
await app.Services.GetRequiredService<IDiskGuard>().CheckAsync();

// Register recordings that were added while the service was down
await app.Services.GetRequiredService<IRecordingScanner>().ScanAsync();

app.Run();
return ExitCodes.Success;
