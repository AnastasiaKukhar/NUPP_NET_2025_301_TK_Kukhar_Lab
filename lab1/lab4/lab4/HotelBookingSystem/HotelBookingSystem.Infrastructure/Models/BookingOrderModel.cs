namespace HotelBookingSystem.Infrastructure.Models;

public class BookingOrderModel
{
    public Guid Id { get; set; }

    public Guid GuestId { get; set; }
    public GuestModel? Guest { get; set; } = null!;

    public Guid RoomId { get; set; }
    public RoomModel? Room { get; set; } = null!;

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public double TotalPrice { get; set; }
}