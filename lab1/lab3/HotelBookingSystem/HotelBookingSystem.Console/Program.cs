using HotelBookingSystem.Common;
using HotelBookingSystem.Infrastructure;
using HotelBookingSystem.Infrastructure.Models;

Console.WriteLine("hotel booking system database test");

HotelBookingSystemContext context = new HotelBookingSystemContext();

IRepository<GuestModel> guestRepository = new Repository<GuestModel>(context);
IRepository<RoomModel> roomRepository = new Repository<RoomModel>(context);
IRepository<BookingOrderModel> bookingRepository = new Repository<BookingOrderModel>(context);

ICrudServiceAsync<GuestModel> guestService = new CrudServiceAsync<GuestModel>(guestRepository);
ICrudServiceAsync<RoomModel> roomService = new CrudServiceAsync<RoomModel>(roomRepository);
ICrudServiceAsync<BookingOrderModel> bookingService = new CrudServiceAsync<BookingOrderModel>(bookingRepository);

// creating guests
GuestModel guest1 = new GuestModel
{
    Id = Guid.NewGuid(),
    FullName = "Ivan Petrenko",
    PhoneNumber = "+380501112233",
    Email = "ivan.petrenko@gmail.com"
};

GuestModel guest2 = new GuestModel
{
    Id = Guid.NewGuid(),
    FullName = "Olena Shevchenko",
    PhoneNumber = "+380672223344",
    Email = "olena.shevchenko@gmail.com"
};

GuestModel guest3 = new GuestModel
{
    Id = Guid.NewGuid(),
    FullName = "Andrii Kovalenko",
    PhoneNumber = "+380931112244",
    Email = "andrii.kovalenko@gmail.com"
};

GuestModel guest4 = new GuestModel
{
    Id = Guid.NewGuid(),
    FullName = "Maria Bondarenko",
    PhoneNumber = "+380661234567",
    Email = "maria.bondarenko@gmail.com"
};

// creating rooms
RoomModel room1 = new StandardRoomModel
{
    Id = Guid.NewGuid(),
    Number = 101,
    PricePerNight = 1200,
    IsAvailable = true,
    BedsCount = 2,
    HasTv = true,
    HasWiFi = true
};

RoomModel room2 = new StandardRoomModel
{
    Id = Guid.NewGuid(),
    Number = 102,
    PricePerNight = 1500,
    IsAvailable = true,
    BedsCount = 3,
    HasTv = true,
    HasWiFi = true
};

RoomModel room3 = new StandardRoomModel
{
    Id = Guid.NewGuid(),
    Number = 103,
    PricePerNight = 1000,
    IsAvailable = true,
    BedsCount = 1,
    HasTv = true,
    HasWiFi = true
};

RoomModel room4 = new LuxuryRoomModel
{
    Id = Guid.NewGuid(),
    Number = 201,
    PricePerNight = 3500,
    IsAvailable = true,
    HasJacuzzi = true,
    HasMiniBar = true,
    RoomsCount = 2
};

RoomModel room5 = new LuxuryRoomModel
{
    Id = Guid.NewGuid(),
    Number = 202,
    PricePerNight = 5000,
    IsAvailable = true,
    HasJacuzzi = true,
    HasMiniBar = true,
    RoomsCount = 3
};

RoomModel room6 = new LuxuryRoomModel
{
    Id = Guid.NewGuid(),
    Number = 203,
    PricePerNight = 7000,
    IsAvailable = true,
    HasJacuzzi = true,
    HasMiniBar = true,
    RoomsCount = 4
};

// adding guests to database
await guestService.CreateAsync(guest1);
await guestService.CreateAsync(guest2);
await guestService.CreateAsync(guest3);
await guestService.CreateAsync(guest4);

// adding rooms to database
await roomService.CreateAsync(room1);
await roomService.CreateAsync(room2);
await roomService.CreateAsync(room3);
await roomService.CreateAsync(room4);
await roomService.CreateAsync(room5);
await roomService.CreateAsync(room6);

// creating bookings
BookingOrderModel booking1 = new BookingOrderModel
{
    Id = Guid.NewGuid(),
    GuestId = guest1.Id,
    RoomId = room1.Id,
    StartDate = new DateTime(2026, 5, 25, 0, 0, 0, DateTimeKind.Utc),
    EndDate = new DateTime(2026, 5, 28, 0, 0, 0, DateTimeKind.Utc),
    TotalPrice = 3600
};

BookingOrderModel booking2 = new BookingOrderModel
{
    Id = Guid.NewGuid(),
    GuestId = guest2.Id,
    RoomId = room2.Id,
    StartDate = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc),
    EndDate = new DateTime(2026, 6, 4, 0, 0, 0, DateTimeKind.Utc),
    TotalPrice = 4500
};

BookingOrderModel booking3 = new BookingOrderModel
{
    Id = Guid.NewGuid(),
    GuestId = guest3.Id,
    RoomId = room4.Id,
    StartDate = new DateTime(2026, 6, 10, 0, 0, 0, DateTimeKind.Utc),
    EndDate = new DateTime(2026, 6, 12, 0, 0, 0, DateTimeKind.Utc),
    TotalPrice = 7000
};

BookingOrderModel booking4 = new BookingOrderModel
{
    Id = Guid.NewGuid(),
    GuestId = guest4.Id,
    RoomId = room5.Id,
    StartDate = new DateTime(2026, 7, 5, 0, 0, 0, DateTimeKind.Utc),
    EndDate = new DateTime(2026, 7, 9, 0, 0, 0, DateTimeKind.Utc),
    TotalPrice = 20000
};

// adding bookings to database
await bookingService.CreateAsync(booking1);
await bookingService.CreateAsync(booking2);
await bookingService.CreateAsync(booking3);
await bookingService.CreateAsync(booking4);

// updating room availability
room1.IsAvailable = false;
room2.IsAvailable = false;
room4.IsAvailable = false;
room5.IsAvailable = false;

await roomService.UpdateAsync(room1);
await roomService.UpdateAsync(room2);
await roomService.UpdateAsync(room4);
await roomService.UpdateAsync(room5);

Console.WriteLine("data added to database");

Console.WriteLine();
Console.WriteLine("all guests:");

IEnumerable<GuestModel> guests = await guestService.ReadAllAsync();

foreach (GuestModel item in guests)
{
    Console.WriteLine($"{item.FullName}, {item.PhoneNumber}, {item.Email}");
}

Console.WriteLine();
Console.WriteLine("all rooms:");

IEnumerable<RoomModel> rooms = await roomService.ReadAllAsync();

foreach (RoomModel item in rooms)
{
    Console.WriteLine($"room #{item.Number}, price: {item.PricePerNight}, available: {item.IsAvailable}");
}

Console.WriteLine();
Console.WriteLine("all bookings:");

IEnumerable<BookingOrderModel> bookings = await bookingService.ReadAllAsync();

foreach (BookingOrderModel item in bookings)
{
    Console.WriteLine($"booking id: {item.Id}");
    Console.WriteLine($"guest id: {item.GuestId}");
    Console.WriteLine($"room id: {item.RoomId}");
    Console.WriteLine($"from: {item.StartDate.ToShortDateString()} to {item.EndDate.ToShortDateString()}");
    Console.WriteLine($"total price: {item.TotalPrice}");
    Console.WriteLine();
}

Console.WriteLine("pagination test for rooms:");

IEnumerable<RoomModel> firstPage = await roomService.ReadAllAsync(1, 3);

foreach (RoomModel item in firstPage)
{
    Console.WriteLine($"room #{item.Number}, price: {item.PricePerNight}");
}

Console.WriteLine();
Console.WriteLine("pagination test for guests:");

IEnumerable<GuestModel> guestPage = await guestService.ReadAllAsync(1, 2);

foreach (GuestModel item in guestPage)
{
    Console.WriteLine($"{item.FullName}, {item.Email}");
}

Console.WriteLine();
Console.WriteLine("statistics:");

IEnumerable<RoomModel> allRooms = await roomService.ReadAllAsync();

double minPrice = allRooms.Min(r => r.PricePerNight);
double maxPrice = allRooms.Max(r => r.PricePerNight);
double averagePrice = allRooms.Average(r => r.PricePerNight);

Console.WriteLine($"min room price: {minPrice}");
Console.WriteLine($"max room price: {maxPrice}");
Console.WriteLine($"average room price: {averagePrice}");

Console.WriteLine();
Console.WriteLine("program finished");