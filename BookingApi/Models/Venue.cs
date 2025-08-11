namespace BookingApi.Models;
public class Venue {
  public int Id { get; set; }
  public string Name { get; set; } = "";
  public int Capacity { get; set; }
  public int BasePrice { get; set; } // PKR
}
