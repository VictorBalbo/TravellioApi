using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Travellio.Domain.DTOs;
using Travellio.Domain.Entities;
using Travellio.Infrastructure.DbContexts;

namespace Travellio.IntegrationTests;

public class TransportationTests(ApiFactory factory) : IClassFixture<ApiFactory>, IAsyncLifetime
{
    private readonly HttpClient _client = factory.CreateClient();

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public async ValueTask InitializeAsync()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Trips.RemoveRange(db.Trips);
        await db.SaveChangesAsync();
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private async Task SeedAsync(params object[] entities)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.AddRange(entities);
        await db.SaveChangesAsync();
    }

    private static Trip NewTrip() => new()
    {
        Id = Guid.CreateVersion7(),
        Name = "Test Trip",
        StartDate = new DateOnly(2026, 6, 1),
        EndDate = new DateOnly(2026, 6, 15),
    };

    private static Transportation NewTransportation(Guid tripId) => new()
    {
        Id = Guid.CreateVersion7(),
        TripId = tripId,
        Legs = [],
    };

    private static string BaseUrl(Guid tripId) => $"/Api/Trips/{tripId}/Transportations";

    // POST /Api/Trips/{tripId}/Transportations/{id}/Attachment

    [Fact]
    public async Task PostAttachment_WhenNoneExists_CreatesAttachment()
    {
        // Arrange
        var trip = NewTrip();
        var transportation = NewTransportation(trip.Id);
        await SeedAsync(trip, transportation);

        var dto = new AttachmentDto(Guid.Empty, "https://example.com/ticket.pdf", "ticket.pdf", "application/pdf");

        // Act
        var response = await _client.PostAsJsonAsync($"{BaseUrl(trip.Id)}/{transportation.Id}/Attachment", dto,
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<AttachmentDto>(JsonOptions,
            cancellationToken: TestContext.Current.CancellationToken);
        Assert.Equal("https://example.com/ticket.pdf", created!.Url);

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var saved = await db.Set<Attachment>()
            .SingleAsync(a => a.TransportationId == transportation.Id, TestContext.Current.CancellationToken);
        Assert.Equal("ticket.pdf", saved.FileName);
    }

    [Fact]
    public async Task PostAttachment_WhenOneExists_UpdatesInPlace()
    {
        // Arrange
        var trip = NewTrip();
        var transportation = NewTransportation(trip.Id);
        await SeedAsync(trip, transportation);

        var url = $"{BaseUrl(trip.Id)}/{transportation.Id}/Attachment";
        await _client.PostAsJsonAsync(url,
            new AttachmentDto(Guid.Empty, "https://example.com/original.pdf", "original.pdf", "application/pdf"),
            cancellationToken: TestContext.Current.CancellationToken);

        // Act
        var response = await _client.PostAsJsonAsync(url,
            new AttachmentDto(Guid.Empty, "https://example.com/updated.pdf", "updated.pdf", "application/pdf"),
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var attachments = await db.Set<Attachment>()
            .Where(a => a.TransportationId == transportation.Id)
            .ToListAsync(TestContext.Current.CancellationToken);
        Assert.Single(attachments);
        Assert.Equal("updated.pdf", attachments[0].FileName);
    }

    [Fact]
    public async Task GetById_WhenAttachmentExists_ReturnsAttachment()
    {
        // Arrange
        var trip = NewTrip();
        var transportation = NewTransportation(trip.Id);
        var attachment = new Attachment
        {
            Id = Guid.CreateVersion7(),
            Url = "https://example.com/ticket.pdf",
            FileName = "ticket.pdf",
            ContentType = "application/pdf",
            TransportationId = transportation.Id,
        };
        await SeedAsync(trip, transportation, attachment);

        // Act
        var response = await _client.GetAsync($"{BaseUrl(trip.Id)}/{transportation.Id}",
            TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var dto = await response.Content.ReadFromJsonAsync<TransportationDto>(JsonOptions,
            cancellationToken: TestContext.Current.CancellationToken);
        Assert.Equal("ticket.pdf", dto!.Attachment?.FileName);
    }

    // DELETE /Api/Trips/{tripId}/Transportations/{id}/Attachment

    [Fact]
    public async Task DeleteAttachment_WhenNotFound_Returns404()
    {
        // Arrange
        var trip = NewTrip();
        var transportation = NewTransportation(trip.Id);
        await SeedAsync(trip, transportation);

        // Act
        var response = await _client.DeleteAsync($"{BaseUrl(trip.Id)}/{transportation.Id}/Attachment",
            TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DeleteAttachment_WhenExists_RemovesFromDatabase()
    {
        // Arrange
        var trip = NewTrip();
        var transportation = NewTransportation(trip.Id);
        var attachment = new Attachment
        {
            Id = Guid.CreateVersion7(),
            Url = "https://example.com/ticket.pdf",
            FileName = "ticket.pdf",
            ContentType = "application/pdf",
            TransportationId = transportation.Id,
        };
        await SeedAsync(trip, transportation, attachment);

        // Act
        var response = await _client.DeleteAsync($"{BaseUrl(trip.Id)}/{transportation.Id}/Attachment",
            TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.False(await db.Set<Attachment>()
            .AnyAsync(a => a.TransportationId == transportation.Id, TestContext.Current.CancellationToken));
    }
}