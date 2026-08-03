using Travellio.Domain.Entities;

namespace Travellio.Domain.DTOs;

public record AttachmentDto(Guid Id, string Url, string FileName, string? ContentType);

public static class AttachmentMapper
{
    extension(AttachmentDto dto)
    {
        public Attachment ToAccommodationEntity(Guid accommodationId)
            => dto.ToEntity(accommodationId: accommodationId);

        public Attachment ToActivityEntity(Guid activityId)
            => dto.ToEntity(activityId: activityId);

        public Attachment ToTransportationEntity(Guid transportationId)
            => dto.ToEntity(transportationId: transportationId);

        private Attachment ToEntity(Guid? accommodationId = null, Guid? activityId = null,
            Guid? transportationId = null) => new()
        {
            Id = dto.Id,
            Url = dto.Url,
            FileName = dto.FileName,
            ContentType = dto.ContentType,
            AccommodationId = accommodationId,
            ActivityId = activityId,
            TransportationId = transportationId
        };
    }

    extension(Attachment entity)
    {
        public AttachmentDto ToDto() => new(entity.Id, entity.Url, entity.FileName, entity.ContentType);
    }
}