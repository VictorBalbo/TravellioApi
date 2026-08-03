using Microsoft.AspNetCore.Mvc;
using Travellio.Api.Queries;
using Travellio.Api.Services;
using Travellio.Domain.DTOs;

namespace Travellio.Api.Controllers;

[ApiController]
[Route("Api/Trips/{tripId:guid}/[controller]")]
public class TransportationsController(
    ITransportationService transportationService,
    ITransportationQuery transportationQuery) : ControllerBase
{
    // GET: Api/Trips/1/Transportations
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TransportationDto>>> GetTransportations(Guid tripId,
        CancellationToken cancellationToken)
    {
        var transportations = await transportationQuery.GetAllAsync(tripId, cancellationToken);
        if (transportations.Count == 0)
            return NotFound();

        return Ok(transportations);
    }

    // GET: Api/Trips/{tripId}/Transportations/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TransportationDto>> GetTransportation(Guid tripId, Guid id,
        CancellationToken cancellationToken)
    {
        var transportation = await transportationQuery.GetByIdAsync(tripId, id, true, cancellationToken);
        if (transportation == null)
            return NotFound();

        return Ok(transportation);
    }

    // POST: Api/Trips/{tripId}/Transportations
    [HttpPost]
    public async Task<ActionResult<TransportationDto>> PostTransportation(Guid tripId,
        TransportationDto transportation, CancellationToken cancellationToken)
    {
        var transportationDto = await transportationService.AddOrUpdateAsync(transportation, tripId, cancellationToken);
        return CreatedAtAction(nameof(GetTransportation), new { tripId, id = transportationDto.Id },
            transportationDto);
    }

    // POST: Api/Trips/{tripId}/Transportations/{id}/Attachment
    [HttpPost("{id:guid}/Attachment")]
    public async Task<ActionResult<AttachmentDto>> PostAttachment(Guid tripId, Guid id, AttachmentDto attachment,
        CancellationToken cancellationToken)
    {
        var attachmentDto = await transportationService.SetAttachmentAsync(id, attachment, cancellationToken);
        return Ok(attachmentDto);
    }

    // DELETE: Api/Trips/{tripId}/Transportations/{id}/Attachment
    [HttpDelete("{id:guid}/Attachment")]
    public async Task<ActionResult> DeleteAttachment(Guid tripId, Guid id, CancellationToken cancellationToken)
    {
        var deleted = await transportationService.DeleteAttachmentAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    // DELETE: Api/Trips/{tripId}/Transportations/{id}
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> DeleteTransportation(Guid tripId, Guid id, CancellationToken cancellationToken)
    {
        var deleted = await transportationService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}