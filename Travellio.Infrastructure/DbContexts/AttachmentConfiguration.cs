using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Travellio.Domain.Entities;

namespace Travellio.Infrastructure.DbContexts;

public class AttachmentConfiguration : BaseEntityConfiguration<Attachment>
{
    public override void Configure(EntityTypeBuilder<Attachment> builder)
    {
        base.Configure(builder);

        builder.Property(p => p.Url)
            .IsRequired()
            .HasMaxLength(500);
        builder.Property(p => p.FileName)
            .IsRequired()
            .HasMaxLength(255);
        builder.Property(p => p.ContentType)
            .HasMaxLength(100);

        // Accommodation → Attachment (1:0..1)
        builder
            .HasOne<Accommodation>()
            .WithOne(a => a.Attachment)
            .HasForeignKey<Attachment>(a => a.AccommodationId)
            .OnDelete(DeleteBehavior.Cascade);

        // Transportation → Attachment (1:0..1)
        builder
            .HasOne<Transportation>()
            .WithOne(t => t.Attachment)
            .HasForeignKey<Attachment>(a => a.TransportationId)
            .OnDelete(DeleteBehavior.Cascade);

        // Activity → Attachment (1:0..1)
        builder
            .HasOne<Activity>()
            .WithOne(a => a.Attachment)
            .HasForeignKey<Attachment>(a => a.ActivityId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.ToTable(t => t.HasCheckConstraint(
            "ck_attachment_exactly_one_owner",
            "(accommodation_id IS NOT NULL)::int + (transportation_id IS NOT NULL)::int + (activity_id IS NOT NULL)::int = 1"));
    }
}