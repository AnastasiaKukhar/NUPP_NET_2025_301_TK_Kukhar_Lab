namespace HotelBookingSystem.Common;

public class StandardRoom : Room
{
    //properties
    public int BedsCount { get; set; }
    public bool HasTv { get; set; }
    public bool HasWiFi { get; set; }

    // constructor
    public StandardRoom(int number, double pricePerNight, int bedsCount)
        : base(number, pricePerNight)
    {
        BedsCount = bedsCount;
        HasTv = true;
        HasWiFi = true;
    }

    // methods
    public string GetRoomInfo()
    {
        return $"Standard room #{Number}, beds: {BedsCount}, price: {PricePerNight}";
    }

    public override string ToString()
    {
        return $"Standard room #{Number}, beds: {BedsCount}, Wi-Fi: {HasWiFi}, TV: {HasTv}";
    }
}