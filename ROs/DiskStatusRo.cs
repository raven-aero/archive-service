namespace ArchiveService.ROs;

public class DiskStatusRo
{
    public required double FreeGb { get; init; }
    public required double MinFreeGb { get; init; }
    public required bool IsDiskLow { get; init; }
}
