using DrivePool.Api.Interfaces;
using DrivePool.Api.DTOs;

namespace DrivePool.Api.Services;
public class FileService : IFileService
{
    public async Task UploadAsync(UploadRequest request, CancellationToken cancellationToken)
    {
        var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
        var filePath = Path.Combine(uploadPath, request.File.FileName);
        var fileId = Guid.NewGuid().ToString();
        Directory.CreateDirectory(uploadPath);
        try
        {
            using var fileStream = new FileStream(filePath, FileMode.Create);
            await request.File.CopyToAsync(fileStream, cancellationToken);
        }
        catch (OperationCanceledException)
        {
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }

            throw;
        }
        catch (Exception)
        {
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
            throw;
        }
    }
}