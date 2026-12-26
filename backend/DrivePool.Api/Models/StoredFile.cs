namespace DrivePool.Api.Models;

public class StoredFile
{
	public string Id { get; set; }
	public string FileName { get; set; }
	public string AccountId { get; set; }
	public long Size { get; set; }
	public DateTimeOffset UploadedAt { get; set; }
	public string StorageReference { get; set; }
}