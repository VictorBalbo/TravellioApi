using Microsoft.AspNetCore.Http;
using Travellio.Domain.DTOs;

namespace Travellio.Api.Services;

public interface IAttachmentStorageService
{
    Task<UploadedImage> UploadFileAsync(IFormFile file, CancellationToken cancellationToken);
}