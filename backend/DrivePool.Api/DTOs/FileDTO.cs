using Microsoft.AspNetCore.Http;

namespace DrivePool.Api.DTOs;

public class UploadRequest
{
    public string FileName { get; set; }
    public string AccountId { get; set; }
    public IFormFile File { get; set; }
}