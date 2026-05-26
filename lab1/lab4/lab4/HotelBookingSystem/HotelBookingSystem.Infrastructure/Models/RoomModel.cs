namespace HotelBookingSystem.Infrastructure.Models;

public class RoomModel
{
    public Guid Id { get; set; }
    public int Number { get; set; }
    public double PricePerNight { get; set; }
    public bool IsAvailable { get; set; }

    public List<BookingOrderModel> BookingOrders { get; set; } = new();
}