using Travellio.Domain.Entities;

namespace Travellio.Api.Repositories;

public interface ITransportationRepository : IRepository<Transportation>
{
    Task<ICollection<Transportation>> GetAllAsync(Guid tripId, CancellationToken cancellationToken);
    Task<Transportation?> GetByIdAsync(Guid tripId, Guid id, CancellationToken cancellationToken);
    Task<Attachment> SetAttachmentAsync(Attachment attachment, CancellationToken cancellationToken);
    Task<bool> DeleteAttachmentAsync(Guid transportationId, CancellationToken cancellationToken);
}