using ArchiveService.Models;

namespace ArchiveService.Interfaces;

public interface ILivePictureStore
{
    void Add(LivePicture picture);
    List<LivePicture> GetByDrone(string droneId);
}
