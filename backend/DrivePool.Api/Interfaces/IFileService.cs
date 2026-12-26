using DrivePool.Api.DTOs;

namespace DrivePool.Api.Interfaces;

public interface IFileService
{
	Task UploadAsync(UploadRequest request, CancellationToken cancellationToken);
}