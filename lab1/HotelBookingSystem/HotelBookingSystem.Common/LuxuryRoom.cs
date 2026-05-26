namespace HotelBookingSystem.Common;

public class LuxuryRoom : Room
{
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