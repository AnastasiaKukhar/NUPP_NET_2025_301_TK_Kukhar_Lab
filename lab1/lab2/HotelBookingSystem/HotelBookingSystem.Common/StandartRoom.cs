namespace HotelBookingSystem.Common;

public class StandardRoom : Room
{
    private static int _lastNumber = 100;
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

    public static StandardRoom CreateNew()
    {
        int number = Interlocked.Increment(ref _lastNumber);
        double price = Random.Shared.Next(800, 3000);
        int bedsCount = Random.Shared.Next(1, 5);

        return new StandardRoom(number, price, bedsCount);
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