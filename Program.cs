using ArchiveService.Configuration;
using ArchiveService.Services;
using Microsoft.Extensions.Options;
using static ArchiveService.Constants.Constants;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOptions<MongoOptions>()
    .BindConfiguration(MongoOptions.SectionName)
    .Validate(options => options.IsComplete(), SettingsMessages.MongoSettingsMissing);
builder.Services.AddSingleton<ConnectionCheck>();
builder.Services.AddControllers();

await using var app = builder.Build();

try
{
    var connectionCheck = app.Services.GetRequiredService<ConnectionCheck>();
    if (!await connectionCheck.RunAsync())
        return ExitCodes.StartupFailed;
}
catch (OptionsValidationException e)
{
    app.Logger.LogCritical(SettingsMessages.InvalidSettings, e.Message);
    return ExitCodes.StartupFailed;
}

app.MapControllers();

await app.RunAsync();
return ExitCodes.Success;
