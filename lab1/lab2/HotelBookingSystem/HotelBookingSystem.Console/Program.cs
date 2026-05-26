using HotelBookingSystem.Common;

Console.WriteLine("hotel booking system test lab2");
Console.WriteLine();

CrudServiceAsync<StandardRoom> roomService = new CrudServiceAsync<StandardRoom>("rooms.json");

object lockObject = new object();
int createdCount = 0;

SemaphoreSlim semaphore = new SemaphoreSlim(3);

AutoResetEvent autoResetEvent = new AutoResetEvent(false);

Task waitingTask = Task.Run(() =>
{
    Console.WriteLine("waiting for signal...");
    autoResetEvent.WaitOne();
    Console.WriteLine("signal received");
});

Parallel.For(0, 1000, i =>
{
    StandardRoom room = StandardRoom.CreateNew();

    roomService.CreateAsync(room).Wait();

    lock (lockObject)
    {
        createdCount++;
    }

    semaphore.Wait();

    try
    {
        if (i % 250 == 0)
        {
            Console.WriteLine($"created rooms: {createdCount}");
        }
    }
    finally
    {
        semaphore.Release();
    }

    if (i == 999)
    {
        autoResetEvent.Set();
    }
});

waitingTask.Wait();

Console.WriteLine();
Console.WriteLine($"total created rooms: {createdCount}");

IEnumerable<StandardRoom> rooms = await roomService.ReadAllAsync();

double minPrice = rooms.Min(r => r.PricePerNight);
double maxPrice = rooms.Max(r => r.PricePerNight);
double averagePrice = rooms.Average(r => r.PricePerNight);

int minBeds = rooms.Min(r => r.BedsCount);
int maxBeds = rooms.Max(r => r.BedsCount);
double averageBeds = rooms.Average(r => r.BedsCount);

Console.WriteLine();
Console.WriteLine("statistics for price:");
Console.WriteLine($"min price: {minPrice}");
Console.WriteLine($"max price: {maxPrice}");
Console.WriteLine($"average price: {averagePrice}");

Console.WriteLine();
Console.WriteLine("statistics for beds:");
Console.WriteLine($"min beds: {minBeds}");
Console.WriteLine($"max beds: {maxBeds}");
Console.WriteLine($"average beds: {averageBeds}");

Console.WriteLine();
Console.WriteLine("pagination test:");

IEnumerable<StandardRoom> firstPage = await roomService.ReadAllAsync(1, 10);

foreach (StandardRoom room in firstPage)
{
    Console.WriteLine(room);
}

Console.WriteLine();
Console.WriteLine("ienumerable test:");

int counter = 0;

foreach (StandardRoom room in roomService)
{
    counter++;

    if (counter <= 5)
    {
        Console.WriteLine(room);
    }
}

Console.WriteLine();
Console.WriteLine("saving collection to file...");

await roomService.SaveAsync();

Console.WriteLine("collection saved to rooms.json");
Console.WriteLine("program finished");