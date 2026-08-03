namespace Travellio.Domain.Entities;

public class Attachment : IBaseEntity
{
    public required Guid Id { get; set; }
    public required string Url { get; set; }
    public required string FileName { get; set; }
    public string? ContentType { get; set; }

    // Foreign Keys
    public Guid? AccommodationId { get; set; }
    public Guid? TransportationId { get; set; }
    public Guid? ActivityId { get; set; }
}
