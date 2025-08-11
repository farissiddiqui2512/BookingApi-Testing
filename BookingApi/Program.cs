using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;

namespace BookingApi;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // (No Swagger, No DB)
        var app = builder.Build();

        // --- In-memory models/storage ---
        var venues = new List<Venue>();   // empty to start
        var bookings = new List<Booking>();
        int venueSeq = 1, bookingSeq = 1;

        app.MapGet("/", () => "Mini Venue API is running");

        app.MapGet("/api/venues", () => venues);

        app.MapGet("/api/venues/{id:int}", (int id) =>
        {
            var v = venues.FirstOrDefault(x => x.Id == id);
            return v is null ? Results.NotFound("Venue not found") : Results.Ok(v);
        });

        app.MapPost("/api/venues", (VenueCreate dto) =>
        {
            if (string.IsNullOrWhiteSpace(dto.Name) || dto.Capacity <= 0 || dto.BasePrice <= 0)
                return Results.BadRequest("Invalid venue data.");

            var v = new Venue { Id = venueSeq++, Name = dto.Name.Trim(), Capacity = dto.Capacity, BasePrice = dto.BasePrice };
            venues.Add(v);
            return Results.Created($"/api/venues/{v.Id}", v);
        });

        app.MapGet("/api/venues/{id:int}/availability", (int id, string date) =>
        {
            if (!DateOnly.TryParse(date, out var d)) return Results.BadRequest("Use date=YYYY-MM-DD");
            if (!venues.Any(x => x.Id == id)) return Results.NotFound("Venue not found");

            var taken = bookings.Any(b => b.VenueId == id && b.EventDate == d && b.Status != "cancelled");
            return Results.Ok(new { available = !taken });
        });

        app.MapGet("/api/bookings", () => bookings);

        app.MapPost("/api/bookings", (BookingCreate dto) =>
        {
            var venue = venues.FirstOrDefault(x => x.Id == dto.VenueId);
            if (venue is null) return Results.NotFound("Venue not found");
            if (!DateOnly.TryParse(dto.EventDate, out var date))
                return Results.BadRequest("EventDate must be YYYY-MM-DD.");

            var taken = bookings.Any(b => b.VenueId == dto.VenueId && b.EventDate == date && b.Status != "cancelled");
            if (taken) return Results.BadRequest("Date not available.");

            var b = new Booking {
                Id = bookingSeq++,
                VenueId = venue.Id,
                EventDate = date,
                Guests = dto.Guests,
                Amount = venue.BasePrice,
                Status = "pending"
            };
            bookings.Add(b);
            return Results.Created($"/api/bookings/{b.Id}", b);
        });

        app.Run();
    }
}

// --- Models/DTOs ---
public class Venue
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Capacity { get; set; }
    public int BasePrice { get; set; }
}

public class Booking
{
    public int Id { get; set; }
    public int VenueId { get; set; }
    public DateOnly EventDate { get; set; }
    public int Guests { get; set; }
    public int Amount { get; set; }
    public string Status { get; set; } = "pending";
}

public class VenueCreate
{
    public string Name { get; set; } = "";
    public int Capacity { get; set; }
    public int BasePrice { get; set; }
}

public class BookingCreate
{
    public int VenueId { get; set; }
    public string EventDate { get; set; } = "";
    public int Guests { get; set; }
}
