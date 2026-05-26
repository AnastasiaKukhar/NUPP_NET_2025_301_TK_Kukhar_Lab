namespace HotelBookingSystem.REST.Models;

public class RoomResponseModel
{
    public Guid Id { get; set; }
    public int Number { get; set; }
    public double PricePerNight { get; set; }
    public bool IsAvailable { get; set; }
    public string RoomType { get; set; } = string.Empty;
}