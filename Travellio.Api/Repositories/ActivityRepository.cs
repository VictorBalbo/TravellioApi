using Microsoft.EntityFrameworkCore;
using Travellio.Domain.Entities;
using Travellio.Infrastructure.DbContexts;

namespace Travellio.Api.Repositories;

public class ActivityRepository(AppDbContext context) : BaseRepository<Activity>(context), IActivityRepository
{
    public async Task<ICollection<Activity>> GetAllAsync(Guid destinationId, CancellationToken cancellationToken)
    {
        return await DbSet.Where(a => a.DestinationId == destinationId).ToListAsync(cancellationToken);
    }

    public async Task<Attachment> SetAttachmentAsync(Attachment attachment, CancellationToken cancellationToken)
    {
        var existing = await Context.Set<Attachment>()
            .FirstOrDefaultAsync(a => a.ActivityId == attachment.ActivityId, cancellationToken);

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

    public async Task<bool> DeleteAttachmentAsync(Guid activityId, CancellationToken cancellationToken)
    {
        var deleted = await Context.Set<Attachment>()
            .Where(a => a.ActivityId == activityId)
            .ExecuteDeleteAsync(cancellationToken);
        return deleted > 0;
    }
}