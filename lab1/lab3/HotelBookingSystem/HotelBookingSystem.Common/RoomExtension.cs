namespace HotelBookingSystem.Common;

public static class RoomExtensions
{
    // extension method
    public static string GetAvailabilityText(this Room room)
    {
        return room.IsAvailable ? "Available" : "Booked";
    }
}