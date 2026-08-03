using Travellio.Domain.DTOs;

namespace Travellio.Api.Services;

public interface IAccommodationService
{
    Task<AccommodationDto> AddOrUpdateAsync(AccommodationDto dto, Guid destinationId, CancellationToken cancellationToken);
    Task<AttachmentDto> SetAttachmentAsync(Guid accommodationId, AttachmentDto dto, CancellationToken cancellationToken);
    Task<bool> DeleteAttachmentAsync(Guid accommodationId, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
