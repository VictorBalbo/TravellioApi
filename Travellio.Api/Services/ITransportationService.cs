using Travellio.Domain.DTOs;

namespace Travellio.Api.Services;

public interface ITransportationService
{
    Task<TransportationDto> AddOrUpdateAsync(TransportationDto dto, Guid tripId, CancellationToken cancellationToken);
    Task<AttachmentDto> SetAttachmentAsync(Guid transportationId, AttachmentDto dto, CancellationToken cancellationToken);
    Task<bool> DeleteAttachmentAsync(Guid transportationId, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}