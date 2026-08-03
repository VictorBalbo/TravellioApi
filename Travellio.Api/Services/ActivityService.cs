using Travellio.Api.Repositories;
using Travellio.Domain.DTOs;

namespace Travellio.Api.Services;

public class ActivityService(IActivityRepository activityRepository) : IActivityService
{
    public async Task<ActivityDto> AddOrUpdateAsync(ActivityDto dto, Guid destinationId, CancellationToken cancellationToken)
    {
        var activity = dto.ToEntity(destinationId);
        await activityRepository.AddOrUpdateAsync(activity, cancellationToken);
        return activity.ToDto();
    }

    public async Task<AttachmentDto> SetAttachmentAsync(Guid activityId, AttachmentDto dto, CancellationToken cancellationToken)
    {
        var attachment = dto.ToActivityEntity(activityId);
        var saved = await activityRepository.SetAttachmentAsync(attachment, cancellationToken);
        return saved.ToDto();
    }

    public async Task<bool> DeleteAttachmentAsync(Guid activityId, CancellationToken cancellationToken)
    {
        return await activityRepository.DeleteAttachmentAsync(activityId, cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        return await activityRepository.DeleteAsync(id, cancellationToken);
    }
}
