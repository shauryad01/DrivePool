
namespace DrivePool.Api.Models.Files;

public class FileItem
{
    public string Name { get; set; } = string.Empty;

    public string Path { get; set; } = string.Empty;

    public long Size { get; set; }

    public string? MimeType { get; set; }

    public DateTimeOffset? ModifiedAt { get; set; }

    public bool IsDirectory { get; set; }

    public string? Id { get; set; }
}
