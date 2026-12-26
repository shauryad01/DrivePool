using DrivePool.Api.DTOs;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class FileController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Upload([FromForm] UploadRequest request, CancellationToken cancellationToken)
    {
        var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
        var filePath = Path.Combine(uploadPath, request.File.FileName);
        Directory.CreateDirectory(uploadPath);
        try
        {
            using var fileStream = new FileStream(filePath, FileMode.Create);
            await request.File.CopyToAsync(fileStream, cancellationToken);
        }
        catch (Exception ex)
        {
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
            return StatusCode(500, new { message = "Not Uploaded", request.FileName, request.AccountId });
        }
        return Ok(new { message = "Uploaded", request.FileName, request.AccountId });
    }
}