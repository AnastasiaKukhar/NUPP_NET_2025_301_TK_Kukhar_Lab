namespace HotelBookingSystem.Common;

public class BookingOrder : IEntity
{
    // properties
    public Guid Id { get; set; }
    public Guest Guest { get; set; }
    public Room Room { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    // delegate
    public delegate void BookingHandler(string message);

    // event
    public event BookingHandler? BookingCreated;

    // constructor
    public BookingOrder(Guest guest, Room room, DateTime startDate, DateTime endDate)
    {
        Id = Guid.NewGuid();
        Guest = guest;
        Room = room;
        StartDate = startDate;
        EndDate = endDate;
    }

    // methods
    public void CreateBooking()
    {
        Room.BookRoom();
        BookingCreated?.Invoke($"Booking created for {Guest.FullName}");
    }

    public double CalculateTotalPrice()
    {
        int days = (EndDate - StartDate).Days;
        return days * Room.PricePerNight;
    }

    public override string ToString()
    {
        return $"Booking: {Guest.FullName}, room #{Room.Number}, from {StartDate.ToShortDateString()} to {EndDate.ToShortDateString()}, total price: {CalculateTotalPrice()}";
    }
}