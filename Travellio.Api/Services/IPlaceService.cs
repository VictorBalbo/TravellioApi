using Travellio.Domain.DTOs;

namespace Travellio.Api.Services;

public interface IPlaceService
{
    Task<Place?> GetPlaceDetails(string placeId, string? sessionToken, CancellationToken cancellationToken);

    Task<Place?> GetPlaceDetails(string placeId, CancellationToken cancellationToken) =>
        GetPlaceDetails(placeId, null, cancellationToken);

    Task<IEnumerable<AutoComplete>?> GetAutoComplete(string text, string sessionToken, double lat,
        double lng, double radius, string language, string locationType, CancellationToken cancellationToken);
}