using Travellio.Domain.Entities;

namespace Travellio.Api.Repositories;

public interface IAccommodationRepository : IRepository<Accommodation>
{
    Task<ICollection<Accommodation>> GetAllAsync(Guid destinationId, CancellationToken cancellationToken);
    Task<Attachment> SetAttachmentAsync(Attachment attachment, CancellationToken cancellationToken);
    Task<bool> DeleteAttachmentAsync(Guid accommodationId, CancellationToken cancellationToken);
}
