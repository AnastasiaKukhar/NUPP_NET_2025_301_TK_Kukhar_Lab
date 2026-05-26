namespace HotelBookingSystem.Common;

public class LuxuryRoom : Room
{
    private static int _lastNumber = 500;
    // properties
    public bool HasJacuzzi { get; set; }
    public bool HasMiniBar { get; set; }
    public int RoomsCount { get; set; }

    // constructor
    public LuxuryRoom(int number, double pricePerNight, int roomsCount)
        : base(number, pricePerNight)
    {
        RoomsCount = roomsCount;
        HasJacuzzi = true;
        HasMiniBar = true;
    }

    public static LuxuryRoom CreateNew()
    {
        int number = Interlocked.Increment(ref _lastNumber);
        double price = Random.Shared.Next(3000, 8000);
        int roomsCount = Random.Shared.Next(2, 6);

        return new LuxuryRoom(number, price, roomsCount);
    }

    // methods
    public string GetLuxuryInfo()
    {
        return $"Luxury room #{Number}, rooms: {RoomsCount}, price: {PricePerNight}";
    }

    public override string ToString()
    {
        return $"Luxury room #{Number}, rooms: {RoomsCount}, jacuzzi: {HasJacuzzi}, minibar: {HasMiniBar}";
    }
}