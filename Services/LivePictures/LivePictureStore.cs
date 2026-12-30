using ArchiveService.Interfaces;
using ArchiveService.Models;
using static ArchiveService.Constants.Constants;

namespace ArchiveService.Services;

// kept in memory only, and only for the last hour
public class LivePictureStore : ILivePictureStore
{
    private readonly List<LivePicture> _pictures = new();
    private readonly Lock _lock = new();

    public void Add(LivePicture picture)
    {
        DateTime oldest = DateTime.UtcNow.AddMinutes(-LivePictures.KeepMinutes);

        lock (this._lock)
        {
            this._pictures.RemoveAll(saved => saved.Utc < oldest);
            this._pictures.Add(picture);
        }
    }

    public List<LivePicture> GetByDrone(string droneId)
    {
        lock (this._lock)
        {
            return this._pictures.Where(picture => picture.DroneId == droneId).ToList();
        }
    }
}
