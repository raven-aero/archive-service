using ArchiveService.Configuration;
using ArchiveService.Interfaces;
using ArchiveService.Models;
using Microsoft.Extensions.Options;
using static ArchiveService.Constants.Constants;

namespace ArchiveService.Services;

public class RecordingScanner : IRecordingScanner
{
    private readonly IRecordingFileReader _fileReader;
    private readonly IRecordingsDatabase _recordingsDatabase;
    private readonly ILogger<RecordingScanner> _logger;
    private readonly string _folder;

    public RecordingScanner(
        IRecordingFileReader fileReader,
        IRecordingsDatabase recordingsDatabase,
        IOptions<RecordingsOptions> options,
        ILogger<RecordingScanner> logger)
    {
        this._fileReader = fileReader;
        this._recordingsDatabase = recordingsDatabase;
        this._folder = options.Value.Folder;
        this._logger = logger;
    }

    public async Task ScanAsync()
    {
        if (!Directory.Exists(this._folder))
        {
            this._logger.LogWarning(RecordingScannerMessages.FolderMissing, this._folder);
            return;
        }

        List<string> registered = await this._recordingsDatabase.GetFileNamesAsync();
        foreach (string filePath in Directory.GetFiles(this._folder, RecordingFiles.SearchPattern))
        {
            if (!registered.Contains(Path.GetFileName(filePath)))
            {
                await this.RegisterAsync(filePath);
            }
        }
    }

    private async Task RegisterAsync(string filePath)
    {
        try
        {
            Recording recording = await this._fileReader.ReadAsync(filePath);
            if (await this._recordingsDatabase.SaveAsync(recording))
            {
                this._logger.LogInformation(RecordingScannerMessages.Registered, recording.FileName);
            }
        }
        catch (Exception ex)
        {
            // one bad file must not stop the others, the next scan tries it again
            this._logger.LogError(ex, RecordingScannerMessages.RegisterFailed, filePath);
        }
    }
}
