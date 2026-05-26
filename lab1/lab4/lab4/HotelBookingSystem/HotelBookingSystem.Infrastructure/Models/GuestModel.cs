namespace HotelBookingSystem.Infrastructure.Models;

public class GuestModel
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public List<BookingOrderModel> BookingOrders { get; set; } = new();
}