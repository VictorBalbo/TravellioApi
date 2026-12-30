using Travellio.Api.Services.PlaceProviders;

namespace Travellio.Tests;

public class AutoCompleteCacheKeyTests
{
    private const double RomeLat = 41.9028, RomeLng = 12.4964;
    private const double SaoPauloLat = -23.5505, SaoPauloLng = -46.6333;

    private static string Key(string text = "pizzaria", double lat = SaoPauloLat, double lng = SaoPauloLng,
        double radius = 5_000, string language = "pt", string locationType = "") =>
        CachedPlaceProvider.BuildAutoCompleteKey(text, lat, lng, radius, language, locationType);

    [Fact]
    public void SameTextInDifferentCities_ProducesDifferentKeys()
    {
        Assert.NotEqual(Key(lat: RomeLat, lng: RomeLng), Key(lat: SaoPauloLat, lng: SaoPauloLng));
    }

    [Fact]
    public void NearbyPointsInTheSameCell_ShareTheKey()
    {
        // ~1 km apart, with a 5 km radius (0.05° grid)
        Assert.Equal(Key(lat: -23.5505, lng: -46.6333), Key(lat: -23.5600, lng: -46.6400));
    }

    [Fact]
    public void SmallRadiusVariationsInTheSameTier_ShareTheKey()
    {
        Assert.Equal(Key(radius: 4_870), Key(radius: 5_120));
    }

    [Fact]
    public void DifferentRadiusTiers_ProduceDifferentKeys()
    {
        Assert.NotEqual(Key(radius: 1_000), Key(radius: 50_000));
    }

    [Fact]
    public void DifferentLocationTypes_ProduceDifferentKeys()
    {
        Assert.NotEqual(Key(locationType: ""), Key(locationType: "airport"));
    }

    [Fact]
    public void LocationTypes_AreNormalized()
    {
        Assert.Equal(Key(locationType: "airport,train_station"), Key(locationType: " Train_Station, airport,"));
    }

    [Fact]
    public void Text_IsNormalized()
    {
        Assert.Equal(Key(text: "pizzaria  bella"), Key(text: "  Pizzaria Bella "));
    }

    [Fact]
    public void NoLocation_UsesGlobalArea()
    {
        Assert.Equal("autocomplete:v2:pt::global:pizzaria", Key(lat: 0, lng: 0));
    }

    [Fact]
    public void Coordinates_AreFormattedWithInvariantCulture()
    {
        var previous = Thread.CurrentThread.CurrentCulture;
        Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("pt-BR");
        try
        {
            Assert.Equal("autocomplete:v2:pt::0.05:-23.55:-46.65:pizzaria", Key());
        }
        finally
        {
            Thread.CurrentThread.CurrentCulture = previous;
        }
    }
}
