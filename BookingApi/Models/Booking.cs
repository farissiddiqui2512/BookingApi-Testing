namespace BookingApi.Models;
public class Booking {
  public int Id { get; set; }
  public int VenueId { get; set; }
  public DateOnly EventDate { get; set; }
  public int Guests { get; set; }
  public int Amount { get; set; } // PKR
  public string Status { get; set; } = "pending"; // pending, paid, cancelled
  public Venue? Venue { get; set; }
}
