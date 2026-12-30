using System.Globalization;
using System.Text.Json;
using StackExchange.Redis;
using Travellio.Domain.DTOs;

namespace Travellio.Api.Services.PlaceProviders;

public class CachedPlaceProvider(ILogger<CachedPlaceProvider> logger, IConnectionMultiplexer? redis = null)
    : ICachedPlaceProvider
{
    private readonly IDatabase? _redis = redis?.GetDatabase();
    private readonly TimeSpan _maxWaitTime = TimeSpan.FromSeconds(3);

    private const string PlaceKeyPrefix = "place";
    private readonly TimeSpan _placeDefaultTtl = TimeSpan.FromDays(7);
    private const int PlaceJitterMaxHours = 168; // 7 days

    // Bump the version whenever the key layout changes, so old keys just expire instead of being misread.
    private const string AutoCompleteKeyPrefix = "autocomplete:v2";
    private readonly TimeSpan _autoCompleteDefaultTtl = TimeSpan.FromMinutes(60);
    private const int AutoCompleteJitterMaxMins = 60; // 1 hour


    public string ProviderName { get; } = nameof(CachedPlaceProvider);
    public int Priority { get; } = 0;

    public async Task<Place?> GetPlaceDetailsAsync(string placeId, string? sessionToken,
        CancellationToken cancellationToken)
    {
        if (_redis is null)
        {
            return null;
        }

        try
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cts.CancelAfter(_maxWaitTime);

            var placeKey = $"{PlaceKeyPrefix}:{placeId}";
            var value = await _redis.StringGetAsync(placeKey).WaitAsync(cts.Token);

            return value.IsNullOrEmpty ? null : JsonSerializer.Deserialize<Place>(value.ToString());
        }
        catch (OperationCanceledException)
        {
            logger.LogWarning("Redis operation cancelled");
        }
        catch (Exception e)
        {
            logger.LogWarning("Redis operation error {Message} during {Operation}", e.Message,
                nameof(GetPlaceDetailsAsync));
        }

        return null;
    }

    public async Task<bool> SetPlaceDetailsAsync(Place place, CancellationToken cancellationToken)
    {
        if (_redis is null)
        {
            return false;
        }

        try
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cts.CancelAfter(_maxWaitTime);

            var random = Random.Shared;
            var jitter = TimeSpan.FromHours(random.Next(0, PlaceJitterMaxHours));
            var ttl = _placeDefaultTtl + jitter;

            var placeKey = $"{PlaceKeyPrefix}:{place.Id}";
            var placeJson = JsonSerializer.Serialize(place);
            return await _redis.StringSetAsync(placeKey, placeJson, ttl).WaitAsync(cts.Token);
        }
        catch (OperationCanceledException)
        {
            logger.LogWarning("Redis operation cancelled");
        }
        catch (Exception e)
        {
            logger.LogWarning("Redis operation error {Message} during {Operation}", e.Message,
                nameof(SetPlaceDetailsAsync));
        }

        return false;
    }

    public async Task<IEnumerable<AutoComplete>?> GetAutoCompleteAsync(
        string text,
        string sessionToken,
        double lat,
        double lng,
        double radius,
        string language,
        string locationType,
        CancellationToken cancellationToken)
    {
        if (_redis is null)
        {
            return null;
        }

        try
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cts.CancelAfter(_maxWaitTime);

            var autoCompleteKey = BuildAutoCompleteKey(text, lat, lng, radius, language, locationType);
            var value = await _redis.StringGetAsync(autoCompleteKey).WaitAsync(cts.Token);

            return value.IsNullOrEmpty ? null : JsonSerializer.Deserialize<IEnumerable<AutoComplete>>(value.ToString());
        }
        catch (OperationCanceledException)
        {
            logger.LogWarning("Redis operation cancelled");
        }
        catch (Exception e)
        {
            logger.LogWarning("Redis operation error {Message} during {Operation}", e.Message,
                nameof(GetAutoCompleteAsync));
        }

        return null;
    }

    public async Task<bool> SetAutoCompleteAsync(
        IEnumerable<AutoComplete> autoCompletes,
        string text,
        double lat,
        double lng,
        double radius,
        string language,
        string locationType,
        CancellationToken cancellationToken)
    {
        if (_redis is null)
        {
            return false;
        }

        try
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cts.CancelAfter(_maxWaitTime);

            var random = Random.Shared;
            var jitter = TimeSpan.FromMinutes(random.Next(0, AutoCompleteJitterMaxMins));
            var ttl = _autoCompleteDefaultTtl + jitter;

            var autoCompleteKey = BuildAutoCompleteKey(text, lat, lng, radius, language, locationType);
            var autoCompleteJson = JsonSerializer.Serialize(autoCompletes);
            return await _redis.StringSetAsync(autoCompleteKey, autoCompleteJson, ttl).WaitAsync(cts.Token);
        }
        catch (OperationCanceledException)
        {
            logger.LogWarning("Redis operation cancelled");
        }
        catch (Exception e)
        {
            logger.LogWarning("Redis operation error {Message} during {Operation}", e.Message,
                nameof(SetAutoCompleteAsync));
        }

        return false;
    }

    /// <summary>
    /// Builds the autocomplete cache key: <c>autocomplete:v2:{language}:{locationTypes}:{area}:{text}</c>.
    /// The search center is snapped to a grid whose step depends on the radius tier, so nearby searches
    /// share an entry while searches in other cities (or with another radius tier) don't.
    /// </summary>
    public static string BuildAutoCompleteKey(string text, double lat, double lng, double radius, string language,
        string locationType)
    {
        var normalizedText = string.Join(' ',
            text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)).ToLowerInvariant();

        var normalizedLocationTypes = string.Join(',', locationType
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(t => t.ToLowerInvariant())
            .Distinct()
            .Order(StringComparer.Ordinal));

        return string.Join(':', AutoCompleteKeyPrefix, language.ToLowerInvariant(), normalizedLocationTypes,
            BuildAreaKey(lat, lng, radius), normalizedText);
    }

    /// <summary>
    /// Grid step in degrees per radius tier (1° of latitude ≈ 111 km). Tiers instead of a step derived
    /// straight from the radius, so small radius variations (e.g. from map zoom) still hit the same key.
    /// </summary>
    private static decimal GetGridStep(double radius) => radius switch
    {
        <= 2_000 => 0.01m, // ~1 km cells
        <= 10_000 => 0.05m, // ~5 km cells
        <= 50_000 => 0.2m, // ~20 km cells
        _ => 1m, // ~100 km cells
    };

    private static string BuildAreaKey(double lat, double lng, double radius)
    {
        // The controller binds missing coordinates as 0,0: treat it as "no location bias".
        if (lat == 0 && lng == 0)
        {
            return "global";
        }

        var step = GetGridStep(radius);
        var snappedLat = Math.Round((decimal)lat / step) * step;
        var snappedLng = Math.Round((decimal)lng / step) * step;

        return string.Create(CultureInfo.InvariantCulture, $"{step}:{snappedLat}:{snappedLng}");
    }
}
