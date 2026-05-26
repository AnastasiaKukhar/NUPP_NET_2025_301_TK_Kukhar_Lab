namespace HotelBookingSystem.Infrastructure.Models;

public class RoomModel
{
    public Guid Id { get; set; }
    public int Number { get; set; }
    public double PricePerNight { get; set; }
    public bool IsAvailable { get; set; }

    public BookingOrderModel? BookingOrder { get; set; }
}