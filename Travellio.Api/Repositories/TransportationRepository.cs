using Microsoft.EntityFrameworkCore;
using Travellio.Domain.Entities;
using Travellio.Infrastructure.DbContexts;

namespace Travellio.Api.Repositories;

public class TransportationRepository(AppDbContext context)
    : BaseRepository<Transportation>(context), ITransportationRepository
{
    public async Task<ICollection<Transportation>> GetAllAsync(Guid tripId, CancellationToken cancellationToken)
    {
        return await DbSet.Where(destination => destination.TripId == tripId).ToListAsync(cancellationToken);
    }

    public async Task<Transportation?> GetByIdAsync(Guid tripId, Guid id, CancellationToken cancellationToken)
    {
        var transportation =
            await DbSet
                .Where(d => d.TripId == tripId && d.Id == id)
                .Include(d => d.Legs)
                .Include(d => d.Arrival)
                .Include(d => d.Departure)
                .FirstOrDefaultAsync(cancellationToken);

        return transportation;
    }

    public override async Task AddOrUpdateAsync(Transportation entity, CancellationToken cancellationToken)
    {
        var existing = await DbSet
            .Include(t => t.Legs)
            .FirstOrDefaultAsync(t => t.Id == entity.Id, cancellationToken);

        if (existing is null)
        {
            await DbSet.AddAsync(entity, cancellationToken);
        }
        else
        {
            Context.Entry(existing).CurrentValues.SetValues(entity);
            Context.Set<Leg>().RemoveRange(existing.Legs);
            foreach (var leg in entity.Legs)
                existing.Legs.Add(leg);
        }

        await Context.SaveChangesAsync(cancellationToken);
    }

    public async Task<Attachment> SetAttachmentAsync(Attachment attachment, CancellationToken cancellationToken)
    {
        var existing = await Context.Set<Attachment>()
            .FirstOrDefaultAsync(a => a.TransportationId == attachment.TransportationId, cancellationToken);

        if (existing is null)
        {
            await Context.Set<Attachment>().AddAsync(attachment, cancellationToken);
            existing = attachment;
        }
        else
        {
            existing.Url = attachment.Url;
            existing.FileName = attachment.FileName;
            existing.ContentType = attachment.ContentType;
        }

        await Context.SaveChangesAsync(cancellationToken);
        return existing;
    }

    public async Task<bool> DeleteAttachmentAsync(Guid transportationId, CancellationToken cancellationToken)
    {
        var deleted = await Context.Set<Attachment>()
            .Where(a => a.TransportationId == transportationId)
            .ExecuteDeleteAsync(cancellationToken);
        return deleted > 0;
    }
}