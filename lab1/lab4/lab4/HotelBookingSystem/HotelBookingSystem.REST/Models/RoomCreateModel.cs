namespace HotelBookingSystem.REST.Models;

public class RoomCreateModel
{
    public int Number { get; set; }
    public double PricePerNight { get; set; }
    public bool IsAvailable { get; set; } = true;

    public string RoomType { get; set; } = string.Empty;

    public int BedsCount { get; set; }
    public bool HasTv { get; set; }
    public bool HasWiFi { get; set; }

    public bool HasJacuzzi { get; set; }
    public bool HasMiniBar { get; set; }
    public int RoomsCount { get; set; }
}