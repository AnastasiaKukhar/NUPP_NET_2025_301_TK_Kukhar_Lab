using HotelBookingSystem.Common;

Console.WriteLine("hotel booking system test");

// creating crud service for rooms
CrudService<Room> roomService = new CrudService<Room>();

// creating rooms
StandardRoom standardRoom = new StandardRoom(101, 1200, 2);
LuxuryRoom luxuryRoom = new LuxuryRoom(201, 3000, 3);

// create
roomService.Create(standardRoom);
roomService.Create(luxuryRoom);

Console.WriteLine("all rooms after create:");
foreach (Room room in roomService.ReadAll())
{
    Console.WriteLine(room);
    Console.WriteLine($"status: {room.GetAvailabilityText()}");
}

Console.WriteLine();

// read
Room foundRoom = roomService.Read(standardRoom.Id);

Console.WriteLine("found room by id:");
Console.WriteLine(foundRoom);

Console.WriteLine();

// update
standardRoom.PricePerNight = 1500;
roomService.Update(standardRoom);

Console.WriteLine("all rooms after update:");
foreach (Room room in roomService.ReadAll())
{
    Console.WriteLine(room);
}

Console.WriteLine();

// remove
roomService.Remove(luxuryRoom);

Console.WriteLine("all rooms after remove:");
foreach (Room room in roomService.ReadAll())
{
    Console.WriteLine(room);
}

Console.WriteLine();

// static method
Console.WriteLine($"total rooms created: {Room.GetTotalRooms()}");

Console.WriteLine();

// creating guest
Guest guest = new Guest(
    "Ivan Petrenko",
    "+380501112233",
    "ivan.petrenko@gmail.com"
);

Console.WriteLine("guest info:");
Console.WriteLine(guest.GetGuestInfo());

Console.WriteLine();

// creating booking
BookingOrder booking = new BookingOrder(
    guest,
    standardRoom,
    new DateTime(2026, 5, 25),
    new DateTime(2026, 5, 28)
);

// method for event
static void ShowBookingMessage(string message)
{
    Console.WriteLine($"event message: {message}");
}

// event subscription
booking.BookingCreated += ShowBookingMessage;

// creating booking and calling event
booking.CreateBooking();

Console.WriteLine();

Console.WriteLine("booking info:");
Console.WriteLine(booking);

Console.WriteLine();

Console.WriteLine("room status after booking:");
Console.WriteLine(standardRoom.GetAvailabilityText());

Console.WriteLine();

// testing save and load with guests
CrudService<Guest> guestService = new CrudService<Guest>();

Guest guest1 = new Guest(
    "Olena Shevchenko",
    "+380672223344",
    "olena.shevchenko@gmail.com"
);

Guest guest2 = new Guest(
    "Andrii Kovalenko",
    "+380931112244",
    "andrii.kovalenko@gmail.com"
);

guestService.Create(guest);
guestService.Create(guest1);
guestService.Create(guest2);

string filePath = "guests.json";

// save to file
guestService.Save(filePath);

Console.WriteLine($"guests saved to file: {filePath}");

Console.WriteLine();

// load from file
CrudService<Guest> loadedGuestService = new CrudService<Guest>();
loadedGuestService.Load(filePath);

Console.WriteLine("loaded guests from file:");
foreach (Guest loadedGuest in loadedGuestService.ReadAll())
{
    Console.WriteLine(loadedGuest);
}

Console.WriteLine();

Console.WriteLine("program finished");