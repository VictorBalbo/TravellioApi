using Travellio.Api.Repositories;
using Travellio.Domain.DTOs;

namespace Travellio.Api.Services;

public class AccommodationService(IAccommodationRepository accommodationRepository) : IAccommodationService
{
    public async Task<AccommodationDto> AddOrUpdateAsync(AccommodationDto dto, Guid destinationId, CancellationToken cancellationToken)
    {
        var accommodation = dto.ToEntity(destinationId);
        await accommodationRepository.AddOrUpdateAsync(accommodation, cancellationToken);
        return accommodation.ToDto();
    }

    public async Task<AttachmentDto> SetAttachmentAsync(Guid accommodationId, AttachmentDto dto, CancellationToken cancellationToken)
    {
        var attachment = dto.ToAccommodationEntity(accommodationId);
        var saved = await accommodationRepository.SetAttachmentAsync(attachment, cancellationToken);
        return saved.ToDto();
    }

    public async Task<bool> DeleteAttachmentAsync(Guid accommodationId, CancellationToken cancellationToken)
    {
        return await accommodationRepository.DeleteAttachmentAsync(accommodationId, cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        return await accommodationRepository.DeleteAsync(id, cancellationToken);
    }
}
