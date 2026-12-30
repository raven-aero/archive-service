using ArchiveService.Configuration;
using ArchiveService.Interfaces;
using ArchiveService.Services;
using static ArchiveService.Constants.Constants;
using static ArchiveService.Constants.Constants.Logging;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.Configure<MongoOptions>(builder.Configuration.GetSection(MongoOptions.SectionName));
builder.Services.Configure<RecordingsOptions>(builder.Configuration.GetSection(RecordingsOptions.SectionName));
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

// Register recordings that were added while the service was down
await app.Services.GetRequiredService<IRecordingScanner>().ScanAsync();

app.Run();
return ExitCodes.Success;
