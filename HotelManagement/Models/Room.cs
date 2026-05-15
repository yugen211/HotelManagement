namespace HotelManagement.Models {
  public class Room {
    public int Id { get; set; }
    public int Floor { get; set; }
    public string Number { get; set; }
    public string Category { get; set; }
    public string Status { get; set; }
    public double PricePerNight { get; set; }
  }
}