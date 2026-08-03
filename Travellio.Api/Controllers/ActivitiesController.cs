using Microsoft.AspNetCore.Mvc;
using Travellio.Api.Queries;
using Travellio.Api.Services;
using Travellio.Domain.DTOs;

namespace Travellio.Api.Controllers;

[ApiController]
[Route("Api/Trips/{tripId:guid}/Destinations/{destinationId:guid}/[controller]")]
public class ActivitiesController(IActivityService activityService, IActivityQuery activityQuery)
    : ControllerBase
{
    // GET: Api/Trips/{tripId}/Destinations/{destinationId}/Activities
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ActivityDto>>> GetActivities(Guid tripId, Guid destinationId,
        CancellationToken cancellationToken)
    {
        var activities = await activityQuery.GetAllAsync(destinationId, cancellationToken);
        if (activities.Count == 0)
            return NotFound();

        return Ok(activities);
    }

    // GET: Api/Trips/{tripId}/Destinations/{destinationId}/Activities/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ActivityDto>> GetActivity(Guid tripId, Guid destinationId, Guid id,
        CancellationToken cancellationToken)
    {
        var activity = await activityQuery.GetByIdAsync(destinationId, id, true, cancellationToken);
        if (activity == null)
            return NotFound();

        return Ok(activity);
    }

    // POST: Api/Trips/{tripId}/Destinations/{destinationId}/Activities
    [HttpPost]
    public async Task<ActionResult<ActivityDto>> PostActivity(Guid tripId, Guid destinationId, ActivityDto activity,
        CancellationToken cancellationToken)
    {
        var activityDto = await activityService.AddOrUpdateAsync(activity, destinationId, cancellationToken);
        return CreatedAtAction(nameof(GetActivity), new { tripId, destinationId, id = activityDto.Id }, activityDto);
    }

    // POST: Api/Trips/{tripId}/Destinations/{destinationId}/Activities/{id}/Attachment
    [HttpPost("{id:guid}/Attachment")]
    public async Task<ActionResult<AttachmentDto>> PostAttachment(Guid tripId, Guid destinationId, Guid id,
        AttachmentDto attachment, CancellationToken cancellationToken)
    {
        var attachmentDto = await activityService.SetAttachmentAsync(id, attachment, cancellationToken);
        return Ok(attachmentDto);
    }

    // DELETE: Api/Trips/{tripId}/Destinations/{destinationId}/Activities/{id}/Attachment
    [HttpDelete("{id:guid}/Attachment")]
    public async Task<ActionResult> DeleteAttachment(Guid tripId, Guid destinationId, Guid id,
        CancellationToken cancellationToken)
    {
        var deleted = await activityService.DeleteAttachmentAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    // DELETE: Api/Trips/{tripId}/Destinations/{destinationId}/Activities/{id}
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> DeleteActivity(Guid tripId, Guid destinationId, Guid id,
        CancellationToken cancellationToken)
    {
        var deleted = await activityService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
