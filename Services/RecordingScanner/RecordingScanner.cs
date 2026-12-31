using ArchiveService.Configuration;
using ArchiveService.Interfaces;
using ArchiveService.Models;
using Microsoft.Extensions.Options;
using static ArchiveService.Constants.Constants;

namespace ArchiveService.Services;

public class RecordingScanner : IRecordingScanner
{
    private readonly IRecordingFileReader _fileReader;
    private readonly IExactStartCalculator _exactStartCalculator;
    private readonly IRecordingsDatabase _recordingsDatabase;
    private readonly ILogger<RecordingScanner> _logger;
    private readonly string _folder;

    // Wowza reports several files together, and two scans would work on the same files
    private readonly SemaphoreSlim _scanLock = new SemaphoreSlim(1, 1);

    public RecordingScanner(
        IRecordingFileReader fileReader,
        IExactStartCalculator exactStartCalculator,
        IRecordingsDatabase recordingsDatabase,
        IOptions<RecordingsOptions> options,
        ILogger<RecordingScanner> logger)
    {
        this._fileReader = fileReader;
        this._exactStartCalculator = exactStartCalculator;
        this._recordingsDatabase = recordingsDatabase;
        this._folder = options.Value.Folder;
        this._logger = logger;
    }

    public async Task ScanAsync()
    {
        await this._scanLock.WaitAsync();
        try
        {
            await this.ScanFolderAsync();
        }
        finally
        {
            this._scanLock.Release();
        }
    }

    private async Task ScanFolderAsync()
    {
        if (!Directory.Exists(this._folder))
        {
            this._logger.LogWarning(RecordingScannerMessages.FolderMissing, this._folder);
            return;
        }

        List<string> registered = await this._recordingsDatabase.GetFileNamesAsync();
        foreach (string filePath in Directory.GetFiles(this._folder, RecordingFiles.SearchPattern))
        {
            bool isFinished = !File.Exists(filePath + RecordingFiles.UnfinishedSuffix);
            if (isFinished && !registered.Contains(Path.GetFileName(filePath)))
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
            await this.SetExactStartAsync(recording, filePath);
            if (await this._recordingsDatabase.SaveAsync(recording))
            {
                this._logger.LogInformation(RecordingScannerMessages.Registered, recording.FileName, recording.StartUtc, recording.StartIsExact);
            }
        }
        catch (Exception ex)
        {
            // one bad file must not stop the others, the next scan tries it again
            this._logger.LogError(ex, RecordingScannerMessages.RegisterFailed, filePath);
        }
    }

    // without an exact start the recording keeps the Wowza time
    private async Task SetExactStartAsync(Recording recording, string filePath)
    {
        try
        {
            DateTime? exactStart = await this._exactStartCalculator.CalculateAsync(recording, filePath);
            if (exactStart != null)
            {
                recording.EndUtc += exactStart.Value - recording.StartUtc;
                recording.StartUtc = exactStart.Value;
                recording.StartIsExact = true;
            }
        }
        catch (Exception ex)
        {
            this._logger.LogWarning(ex, RecordingScannerMessages.ExactStartFailed, filePath);
        }
    }
}
