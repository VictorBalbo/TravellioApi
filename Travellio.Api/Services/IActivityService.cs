using Travellio.Domain.DTOs;

namespace Travellio.Api.Services;

public interface IActivityService
{
    Task<ActivityDto> AddOrUpdateAsync(ActivityDto dto, Guid destinationId, CancellationToken cancellationToken);
    Task<AttachmentDto> SetAttachmentAsync(Guid activityId, AttachmentDto dto, CancellationToken cancellationToken);
    Task<bool> DeleteAttachmentAsync(Guid activityId, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
