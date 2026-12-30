using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.Configuration.Attributes;
using GeoTimeZone;
using Microsoft.EntityFrameworkCore;
using Travellio.Domain.Entities;
using Travellio.Infrastructure.DbContexts;

namespace Travellio.Airports.Services;

public class AirportImporter(AppDbContext dbContext, ILogger<AirportImporter> logger)
{
    private readonly DbSet<Airport> _dbSet = dbContext.Airports;

    public async Task ImportAsync(string filePath, CancellationToken ct = default)
    {
        using var reader = new StreamReader(filePath);
        using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            MissingFieldFound = null,
            BadDataFound = null,
        });

        var airports = new List<Airport>();

        await foreach (var record in csv.GetRecordsAsync<AirportCsvRecord>(ct))
        {
            if (string.IsNullOrWhiteSpace(record.IataCode))
            {
                continue;
            }

            airports.Add(new Airport
            {
                Name = record.Name,
                Lat = record.LatitudeDeg,
                Lng = record.LongitudeDeg,
                CountryCode = record.IsoCountry,
                City = string.IsNullOrWhiteSpace(record.Municipality) ? null : record.Municipality,
                IataCode = record.IataCode.Trim(),
                TimeZone = LookupTimeZone(record.LatitudeDeg, record.LongitudeDeg),
            });
        }

        var existingCodes = await _dbSet
            .Select(a => a.IataCode)
            .ToHashSetAsync(StringComparer.OrdinalIgnoreCase, ct);

        var newAirports = airports
            .Where(a => !existingCodes.Contains(a.IataCode))
            .ToList();

        // Backfill airports imported before the time zone column existed.
        var missingTimeZone = await _dbSet
            .Where(a => a.TimeZone == null)
            .ToListAsync(ct);

        foreach (var airport in missingTimeZone)
        {
            airport.TimeZone = LookupTimeZone(airport.Lat, airport.Lng);
        }

        if (newAirports.Count == 0 && missingTimeZone.Count == 0)
        {
            logger.LogInformation("No new airports to import");
            return;
        }

        await _dbSet.AddRangeAsync(newAirports, ct);
        await dbContext.SaveChangesAsync(ct);

        logger.LogInformation("Imported {Count} airports, backfilled time zone for {BackfilledCount}",
            newAirports.Count, missingTimeZone.Count);
    }

    private string? LookupTimeZone(decimal lat, decimal lng)
    {
        try
        {
            return TimeZoneLookup.GetTimeZone((double)lat, (double)lng).Result;
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning(ex, "Could not resolve time zone for coordinates {Lat}, {Lng}", lat, lng);
            return null;
        }
    }
}

file sealed class AirportCsvRecord
{
    [Name("name")] public string Name { get; init; } = "";

    [Name("latitude_deg")] public decimal LatitudeDeg { get; init; }

    [Name("longitude_deg")] public decimal LongitudeDeg { get; init; }

    [Name("iso_country")] public string IsoCountry { get; init; } = "";

    [Name("municipality")] public string Municipality { get; init; } = "";

    [Name("icao_code")] public string IcaoCode { get; init; } = "";

    [Name("iata_code")] public string IataCode { get; init; } = "";
}