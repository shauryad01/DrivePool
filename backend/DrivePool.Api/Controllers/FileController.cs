using DrivePool.Api.DTOs;
using DrivePool.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class FileController : ControllerBase
{
    private readonly IFileService _fileService;

    public FileController(IFileService fileService)
    {
        _fileService = fileService;
    }
    
    [HttpPost]
    public async Task<IActionResult> Upload([FromForm] UploadRequest request, CancellationToken cancellationToken)
    {
        await _fileService.UploadAsync(request, cancellationToken);
        return Ok(new { message = "Uploaded", request.FileName, request.AccountId });
    }
}