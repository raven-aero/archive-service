namespace ArchiveService.Configuration;

public class WowzaOptions
{
    public const string SectionName = "Wowza";

    public string BaseUrl { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;

    // comes from the environment variable Wowza__Password, never from a file in git
    public string Password { get; set; } = string.Empty;
}
