using ArchiveService.Interfaces;
using ArchiveService.Models;
using static ArchiveService.Constants.Constants;

namespace ArchiveService.Services;

public class ExactStartCalculator : IExactStartCalculator
{
    private readonly ILivePictureStore _livePictureStore;
    private readonly IRecordingFileReader _fileReader;

    public ExactStartCalculator(ILivePictureStore livePictureStore, IRecordingFileReader fileReader)
    {
        this._livePictureStore = livePictureStore;
        this._fileReader = fileReader;
    }

    // returns null when there are not enough live pictures of this recording
    public async Task<DateTime?> CalculateAsync(Recording recording, string filePath)
    {
        List<LivePicture> livePictures = this._livePictureStore.GetByDrone(recording.DroneId);
        if (livePictures.Count < ExactStart.MinPictures)
        {
            return null;
        }

        List<RecordedPicture> recordedPictures = await this._fileReader.ReadPicturesAsync(filePath);
        List<DateTime> starts = FindStarts(livePictures, recordedPictures, recording.StartUtc);
        if (starts.Count < ExactStart.MinPictures)
        {
            return null;
        }

        // the middle result, so one picture with a wrong time changes nothing
        starts.Sort();
        return starts[starts.Count / 2];
    }

    private static List<DateTime> FindStarts(List<LivePicture> livePictures, List<RecordedPicture> recordedPictures, DateTime wowzaStart)
    {
        ILookup<string, LivePicture> livePicturesByHash = livePictures.ToLookup(picture => picture.Hash);
        List<DateTime> starts = new List<DateTime>();

        foreach (RecordedPicture recorded in recordedPictures)
        {
            foreach (LivePicture live in livePicturesByHash[recorded.Hash])
            {
                DateTime start = live.Utc.AddSeconds(-recorded.Second);

                // a video that plays in a loop has the same picture many times, only one is near the Wowza time
                if (Math.Abs((start - wowzaStart).TotalSeconds) <= ExactStart.MaxDistanceSeconds)
                {
                    starts.Add(start);
                }
            }
        }

        return starts;
    }
}
