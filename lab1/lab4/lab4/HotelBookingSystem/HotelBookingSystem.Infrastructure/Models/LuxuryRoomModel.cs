namespace HotelBookingSystem.Infrastructure.Models;

public class LuxuryRoomModel : RoomModel
{
    public bool HasJacuzzi { get; set; }
    public bool HasMiniBar { get; set; }
    public int RoomsCount { get; set; }
}