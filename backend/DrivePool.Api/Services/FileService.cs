using DrivePool.Api.Interfaces;
using DrivePool.Api.DTOs;
using DrivePool.Api.Data;
using DrivePool.Api.Models;

namespace DrivePool.Api.Services;
public class FileService : IFileService
{
    private readonly DrivePoolDbContext _db;

    public FileService(DrivePoolDbContext db){
        _db = db;
    }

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
            var storedFile = new StoredFile{
                Id = fileId,
                FileName = request.File.FileName,
                AccountId = request.AccountId,
                Size = request.File.Length,
                UploadedAt = DateTimeOffset.UtcNow,
                StorageReference = filePath
            };
            _db.StoredFiles.Add(storedFile);
            await _db.SaveChangesAsync(cancellationToken);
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