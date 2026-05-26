namespace HotelBookingSystem.Infrastructure.Models;

public class StandardRoomModel : RoomModel
{
    public int BedsCount { get; set; }
    public bool HasTv { get; set; }
    public bool HasWiFi { get; set; }
}