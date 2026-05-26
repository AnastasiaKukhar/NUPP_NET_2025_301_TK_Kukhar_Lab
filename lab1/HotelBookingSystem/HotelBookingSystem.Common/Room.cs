namespace HotelBookingSystem.Common;

public class Room : IEntity
{
    // properties
    public Guid Id { get; set; }
    public int Number { get; set; }
    public double PricePerNight { get; set; }
    public bool IsAvailable { get; set; }

    // static field
    public static int TotalRooms;

    // static constructor
    static Room()
    {
        TotalRooms = 0;
    }

    // constructor
    public Room(int number, double pricePerNight)
    {
        Id = Guid.NewGuid();
        Number = number;
        PricePerNight = pricePerNight;
        IsAvailable = true;

        TotalRooms++;
    }

    // methods
    public void BookRoom()
    {
        IsAvailable = false;
    }

    public void FreeRoom()
    {
        IsAvailable = true;
    }
    public override string ToString()
    {
        return $"Room #{Number}, price: {PricePerNight}, available: {IsAvailable}";
    }

    // static method
    public static int GetTotalRooms()
    {
        return TotalRooms;
    }

}