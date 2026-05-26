namespace HotelBookingSystem.REST.Models;

public class BookingOrderCreateModel
{
    public Guid GuestId { get; set; }
    public Guid RoomId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}