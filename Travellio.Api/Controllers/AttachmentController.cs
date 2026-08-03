using Microsoft.AspNetCore.Mvc;
using Travellio.Api.Services;
using Travellio.Domain.DTOs;

namespace Travellio.Api.Controllers;

[ApiController]
[Route("Api/[controller]")]
public class AttachmentController(IAttachmentStorageService attachmentStorageService) : ControllerBase
{
    // POST: Api/Attachment
    [HttpPost]
    [RequestSizeLimit(AttachmentContentTypes.MaxFileSizeBytes)]
    public async Task<ActionResult<UploadedImage>> PostAttachment(IFormFile file, CancellationToken cancellationToken)
    {
        switch (file.Length)
        {
            case 0:
                return BadRequest("File is empty.");
            case > AttachmentContentTypes.MaxFileSizeBytes:
                return BadRequest(
                    $"File exceeds the maximum allowed size of {AttachmentContentTypes.MaxFileSizeBytes / 1024 / 1024}MB.");
        }

        if (!AttachmentContentTypes.Extensions.ContainsKey(file.ContentType))
        {
            return BadRequest(
                $"Unsupported content type '{file.ContentType}'. Allowed types: {string.Join(", ", AttachmentContentTypes.Extensions.Keys)}.");
        }

        var uploadedImage = await attachmentStorageService.UploadFileAsync(file, cancellationToken);
        return Ok(uploadedImage);
    }
}